# Keyboard And UI Flow

## 1. 目的

這份文件描述目前 `Form1` 實作中的實際鍵盤導覽、畫面切換、焦點狀態與 Frontend/Backend 差異。內容以現有程式為準，不以理想設計為準。

---

## 2. 畫面與焦點狀態

### 2.1 ViewMode

`Form1` 內有 3 個畫面狀態：

- `Home`
  - 顯示 `_homePanel`
- `Completed`
  - 顯示 `_completedPanel`
- `OrderDetail`
  - 顯示 `_detailPanel`

### 2.2 FocusTarget

鍵盤模式下，焦點不完全依賴 WinForms 原生 tab，而是由 `Form1` 自己維護：

- `HomeButton`
- `CompletedButton`
- `PageLeftButton`
- `PageRightButton`
- `PageMenuButton`
- `OrderList`
- `CompletedReturnButton`

`_currentView` + `_currentFocus` 才是真正的操作狀態機。

---

## 3. Backend 與 Frontend 差異

### 3.1 Backend 模式

來源：

- `App.config` 的 `orderSource=backend`
- `AppSettingsOrderSourceQuery.GetOrderSource()`
- `BackendStationStrategy.IsKeyboardMode = true`

效果：

- 開啟 `KeyPreview`
- `ProcessCmdKey()` 與 `OnFormKeyDown()` 成為主輸入入口
- Home 卡片不顯示 frontend action panel
- `DEL` 在 Home 卡片層不會刪掉整張訂單
- 進 detail 後用鍵盤逐項處理 item

### 3.2 Frontend 模式

來源：

- `App.config` 的 `orderSource=frontend`
- `FrontendStationStrategy.IsKeyboardMode = false`

效果：

- 不走 backend 鍵盤流程
- 卡片上可直接：
  - 點 item 切換 done
  - 點 Print
  - 點 Complete
- completed 卡片上的 return icon 可以直接點

---

## 4. Raw Input 鍵盤映射

`RawInputKeyboardRemapper` 會在 `OnHandleCreated()` 註冊 raw input，並在 `WndProc()` 攔 `WM_INPUT`。

目前裝置目標：

- `USB\\VID_0F39&PID_0203\\5&2BA6BF56&0&4`

映射表：

- `1` ~ `0` -> 保持原數字熱鍵用途
- `A` -> `Up`
- `B` -> `Down`
- `C` -> `Left`
- `D` -> `Right`
- `E` -> `Home`
- `F` -> `End`
- `Z` -> `Enter`

注意：

- 若 mapped key 與 source key 相同，例如數字鍵，`RawInputKeyboardRemapper` 會放過，不重送。
- 為避免同一按鍵被處理兩次，`Form1.ProcessCmdKey()` 會利用 `_suppressedLegacyKeys` 壓掉原始 legacy key 路徑。

---

## 5. Header 導覽規則

Header 按鈕順序：

1. `HomeButton`
2. `CompletedButton`
3. `PageLeftButton`
4. `PageRightButton`
5. `PageMenuButton`

規則：

- `Left` / `Right`
  - 在 header 之間移動焦點
- `Down`
  - `Home` 視圖時進入首頁卡片
  - `Completed` 視圖時進入完成卡片
- `Enter`
  - 觸發目前 header 按鈕行為
- `Home`
  - 若當前在 Completed 視圖，會透過 `HandleHomeKeyInCompletedView()` 回到 Home

按鈕實際行為：

- `HomeButton` -> `ShowHome()`
- `CompletedButton` -> `ShowCompleted()`
- `PageLeftButton` -> `ChangePage(-1)`
- `PageRightButton` -> `ChangePage(1)`
- `PageMenuButton` -> `LoadDemoState()`

---

## 6. Home 視圖鍵盤流

### 6.1 基本規則

Home 畫面每頁固定：

- `CardsPerPage = 10`
- `HomeColumns = 5`

所以鍵盤移動是 5 欄 2 列概念。

### 6.2 OrderList 焦點時

- `Left` / `Right`
  - 左右移動卡片選取
- `Up` / `Down`
  - 以上下列方式移動
- `Enter`
  - `EnterInlineEdit()`，進入 detail
- `Home` / `End`
  - 焦點回 `HomeButton`
- `Delete`
  - 目前不刪訂單，`HandleKeyboardDeleteOnHome()` 是空實作
- `0` ~ `9`
  - 由 `KeyboardNavigationService.TryMapOrderHotKey()` 對應頁內第 1~10 張卡

### 6.3 邊界規則

- 在首頁卡片第一列按 `Up`
  - 焦點回 `HomeButton`
- 在當頁第一張卡按 `Left`
  - 焦點跳到 `PageMenuButton`
- 若目前選取不在當頁可視範圍
  - `TryGetLocalHomeSelection()` 會自動校正到當頁第一張卡

---

## 7. Detail 視圖鍵盤流

進入方式：

- Backend Home 卡片上按 `Enter`

進入後：

- `_currentView = OrderDetail`
- `_selectedItemIndex = 0`
- `RefreshDetailItems()`

按鍵規則：

- `Up`
  - item 選取往上
- `Down`
  - item 選取往下
- `Enter`
  - `ToggleSelectedItemDone()`
- `Delete`
  - `DeleteSelectedItem()`
- `P`
  - `PrintSelectedDoneItems()`
- `End`
  - `ExitInlineEdit()`

### 7.1 Item 狀態切換

`OrderDomainService.ToggleItemDone()` 目前只允許：

- `Pending <-> Done`

以下狀態不會再切換：

- `Printed`
- `Deleted`

### 7.2 Delete 規則

`DeleteSelectedItem()` 實際上是切換 item 狀態：

- `Deleted -> Pending`
- 其他 -> `Deleted`

不是從清單中真的移除。

### 7.3 Print 規則

`PrintSelectedDoneItems()` 只會列印：

- 使用者選取的 item
- 且 item 目前是 `Done`

列印成功後：

1. `SelectedMenuPrintService.PrintSelectedItems(...)`
2. `KitchenOrderApplicationService.PrintDoneItemsWithResult(...)`
3. item 狀態 `Done -> Printed`
4. `OrderLogService.LogPrint(...)`
5. 更新 detail 與 home card

### 7.4 Detail 離開規則

`End` 觸發 `ExitInlineEdit()`

離開時有兩條路：

- 如果全部 item 都是 `Done` / `Printed` / `Deleted`
  - `TryCompleteOnDetailExit()` 成功
  - 訂單直接進 `Completed`
- 否則
  - 回 Home
  - 焦點留在原本卡片

---

## 8. 自動完成條件

除了 detail 離開的條件外，系統在以下操作後也會檢查是否自動完成：

- `ToggleSelectedItemDone()`
- `DeleteSelectedItem()`
- `PrintSelectedDoneItems()`
- Frontend item click toggle

檢查方法：

- `CheckAndCompleteCurrentOrder()`
- `IsCurrentOrderReadyToComplete(homeIndex, true)`

注意這裡 `requirePrintForCompletion = true`，所以自動完成條件比 detail exit 更嚴格：

- `Printed` 或 `Deleted` 才算完成
- 單純 `Done` 還不夠

---

## 9. Completed 視圖鍵盤流

進入方式：

- `NavigateToButton(FocusTarget.CompletedButton)`
- `ShowCompleted()`

### 9.1 初始狀態

- Backend 模式下不自動選中完成卡片
- 焦點先落在 `CompletedButton`
- 按 `Down` 才會進到 completed card list

### 9.2 Completed card list 規則

- `Left` / `Up`
  - 若目前是第一張卡，焦點回 `CompletedButton`
  - 否則往前移
- `Right` / `Down`
  - 往後移
- `Enter`
  - `ReturnCompletedOrder()`
- `End`
  - 焦點回 `CompletedButton`
- `Home`
  - 回 Home 視圖

### 9.3 ReturnCompletedOrder 流程

1. 依 `_selectedCompletedIndex` 找到 completed order
2. `KitchenOrderApplicationService.ReturnCompletedOrder(...)`
3. `ResetItemsToPending(...)`
4. 訂單回 Home
5. 顯示 restore toast

---

## 10. Frontend UI Flow

Frontend 模式的主流程比較偏點擊式：

### 10.1 Home card 點 item

1. `OrderCardControl.OnItemsPanelMouseClick()`
2. `ItemToggleRequested`
3. `Form1.HandleFrontendItemToggle(homeIndex, itemIndex)`
4. `TryToggleItemDone(...)`
5. 更新 home card
6. 若該卡正好也是 detail 選中的卡，再同步 detail

### 10.2 Home card 點 Print

1. `FrontendStationStrategy.ConfigureCard(...)`
2. `PrintRequested`
3. `HandleFrontendPrint(homeIndex)`
4. 自動挑出所有 `IsPrintableDone` item
5. 呼叫 `PrintSelectedDoneItems()`

### 10.3 Home card 點 Complete

1. `CompleteRequested`
2. `HandleFrontendComplete(homeIndex)`
3. `ExecuteCompleteOrder(homeIndex)`

這條路不會檢查 item 是否真的都 printed，屬於 UI 上直接完成的操作。

---

## 11. 分頁規則

分頁只作用在：

- `Home`
- `Completed`

不作用在：

- `OrderDetail`

規則：

- 每頁 `10` 張卡
- `PageLeftButton` / `PageRightButton` 會調整 page index
- Home 分頁切換後，選取索引會被校正到新頁可見範圍
- Completed 分頁主要是透過 scroll 對齊目前頁面

---

## 12. 目前流程上的幾個關鍵事實

- 真正的鍵盤狀態機在 `Form1`，不是 `KeyboardNavigationService`。
- `KeyboardNavigationService` 只負責部分共通規則與數字熱鍵映射。
- Backend 的 `Delete` 在 Home 卡片層目前故意無效。
- Detail 離開完成條件，和自動完成條件，並不完全相同。
- Frontend 的 `Complete` 可以直接完成整張訂單，條件比 Backend 流程寬鬆。
- Completed 頁的 `CompletedReturnButton` 焦點列舉值已存在，但目前實際主流程大多仍以卡片選取為主。

