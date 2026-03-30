# KDS Sample 架構說明

## 1. 專案定位

這個專案是 .NET Framework 4.8.1 的 WinForms KDS 範例，UI 以 `Form1` 為主，搭配 `MaterialSkin` 做出 KDS 首頁、完成頁、明細頁，以及 Backend/Frontend 兩種站台操作模式。

目前整體是「偏向 Clean Architecture 的分層」，但不是完全嚴格版本：

- `Presentation` 透過 `KitchenOrderApplicationService` 操作用例。
- `Application` 使用 `Domain` 規則與 `Ports`。
- `Infrastructure/Adapter` 角色主要落在 `Services` 內的檔案。
- 但 `Application` 直接依賴了 `Services/HomeOrderQueue.cs`，所以它不是完全純粹的同心圓依賴。

---

## 2. 實際可編譯結構

### 2.1 入口與組裝根

- `Program.cs`
  - WinForms 入口，直接 `Application.Run(new Form1())`
- `Form1.cs`
  - 真正的 composition root
  - 在建構子內組裝 repository、query、domain service、application service、print/log/localization/keyboard 服務

### 2.2 Presentation 層

- `Form1.cs`
  - 主流程控制、頁面切換、鍵盤事件分派、卡片重建、detail list 同步
- `Form1.Designer.cs`
  - Home / Completed / Detail 三個主區塊與 top bar
- `Controls/OrderCardControl.cs`
  - 訂單卡片 UI，支援 Home 與 Completed 顯示模式
- `Controls/FocusableMaterialButton.cs`
  - Header 焦點框按鈕
- `Controls/PrintButton.cs`
  - 自繪列印按鈕
- `Controls/ToastNotificationControl.cs`
  - 列印成功、還原成功等提示
- `Controls/LoadingOverlayControl.cs`
  - 啟動畫面 overlay
- `Presentation/ViewModels/OrderItemViewModel.cs`
  - Detail list 的畫面用 ViewModel

### 2.3 Application 層

- `Application/KitchenOrderApplicationService.cs`
  - 用例主協調者
  - 管理 Home queue、Completed orders、DTO 映射、列印後狀態切換、完成/還原流程
- `Application/DTOs/*`
  - `OrderCardDto`
  - `OrderDetailDto`
  - `OrderItemDto`
  - `PrintItemsResultDto`
- `Application/Ports/*`
  - `IOrderRepository`
  - `IOrderSourceQuery`
  - `IMenuTextLocalizer`

### 2.4 Domain 層

- `Domain/Entities/Order.cs`
  - 訂單 aggregate root
- `Domain/Entities/Product.cs`
  - 訂單品項
- `Domain/Enums/OrderEnums.cs`
  - `OrderSource` / `OrderType` / `OrderStatus` / `ItemStatus`
- `Domain/OrderDomainService.cs`
  - 切換 done、delete、print 後狀態、detail 離開是否可完成

### 2.5 Services 層實際扮演的角色

這個資料夾同時混了幾種責任：

- Infrastructure adapter
  - `OrderJsonLoader.cs`
  - `AppSettingsOrderSourceQuery.cs`
  - `FileMenuTextLocalizer.cs`
- Domain/Application supporting service
  - `HomeOrderQueue.cs`
  - `OrderSlaColorService.cs`
- Device / interaction service
  - `RawInputKeyboardRemapper.cs`
  - `KeyboardNavigationService.cs`
- Output / side effect service
  - `SelectedMenuPrintService.cs`
  - `OrderLogService.cs`
- UI strategy
  - `IStationStrategy.cs`
  - `BackendStationStrategy.cs`
  - `FrontendStationStrategy.cs`

---

## 3. 實際依賴方向

目前程式的依賴關係比較接近下面這樣：

1. `Program` -> `Form1`
2. `Form1` -> `Application` / `Domain` / `Services` / `Controls`
3. `KitchenOrderApplicationService` -> `Domain` / `Application.Ports` / `Services.HomeOrderQueue`
4. `Services` 內的 adapter 實作 `Application.Ports`
5. `OrderCardControl` 與 `Form1` 直接吃 `Application.DTOs`

重點是：

- `Form1` 很厚，承擔了 UI、流程控制、物件組裝三種責任。
- `KitchenOrderApplicationService` 已經把大部分業務操作集中起來。
- `HomeOrderQueue` 放在 `Services`，但實際上比較像 Application 內部狀態管理元件。

---

## 4. 執行時主流程

### 4.1 啟動流程

1. `Program.Main()` 建立 `Form1`
2. `Form1` 建立：
   - `OrderJsonLoader`
   - `AppSettingsOrderSourceQuery`
   - `OrderDomainService`
   - `KitchenOrderApplicationService`
   - `FileMenuTextLocalizer`
   - keyboard / print / log / SLA 相關 service
3. `InitializeRuntime()`
4. 由 `AppSettingsOrderSourceQuery` 讀 `App.config` 的 `orderSource`
5. 決定 `FrontendStationStrategy` 或 `BackendStationStrategy`
6. `BuildLayout()`
7. `LoadDemoState()`
8. `OrderJsonLoader.LoadOrders(...)`
9. `KitchenOrderApplicationService.Initialize(...)`
10. `RebuildHomeCards()` + `ShowHome()`

### 4.2 首頁資料流

1. `Form1` 呼叫 `GetHomeCards()`
2. `KitchenOrderApplicationService` 把 `Order` 映射成 `OrderCardDto`
3. `Form1` 建立 `OrderCardControl`
4. `IStationStrategy.ConfigureCard(...)` 決定卡片是否開啟 Frontend 行為
5. `OrderSlaColorService` 每 3 秒更新卡片 SLA 顏色與 elapsed time

### 4.3 Detail 流程

1. Backend 模式在 Home 卡片按 `Enter` 進 detail
2. `EnterInlineEdit()` 切到 `ViewMode.OrderDetail`
3. `GetOrderDetail()` 取得 DTO
4. `MapToItemViewModel()` 轉成 list 顯示格式
5. `ToggleSelectedItemDone()` / `DeleteSelectedItem()` / `PrintSelectedDoneItems()` 操作目前訂單
6. 操作後同步更新：
   - `_itemsList`
   - 對應 home card
   - 必要時自動完成訂單

### 4.4 完成流程

訂單完成有兩條路：

- Backend detail 離開時
  - `TryCompleteOnDetailExit()`
  - 條件：全部 item 為 `Done` / `Printed` / `Deleted`
- 一般完成檢查
  - `CheckAndCompleteCurrentOrder()`
  - 條件：全部 item 必須為 `Printed` / `Deleted`

完成後：

1. `HomeOrderQueue.CompleteOrderAt(...)`
2. 訂單從 Home 移到 `_completedOrders`
3. `CompletedAt` 設為現在時間
4. Home/Completed 卡片重新整理

### 4.5 已完成訂單還原

1. 在 Completed 頁選中卡片或按 return icon
2. `ReturnCompletedOrder()`
3. `KitchenOrderApplicationService.ReturnCompletedOrder(...)`
4. `OrderDomainService.ResetItemsToPending(...)`
5. 訂單狀態改回 `InProgress`
6. 回到 Home 清單尾端

---

## 5. Backend / Frontend 模式差異

### Backend

- `BackendStationStrategy.IsKeyboardMode = true`
- 啟用 `KeyPreview` 與 `OnFormKeyDown`
- Home 卡片不顯示 frontend action button
- 主要依靠 Raw Input remap + 鍵盤導覽
- Detail 才能逐項操作 item

### Frontend

- `FrontendStationStrategy.IsKeyboardMode = false`
- Home 卡片開啟：
  - item click 切換 done
  - Print
  - Complete
- `OrderCardControl.EnableFrontendMode()` 會開 action panel
- 在卡片上就能直接做部分流程，不一定要進 detail

---

## 6. 鍵盤與裝置相關元件

- `RawInputKeyboardRemapper`
  - 註冊 `WM_INPUT`
  - 只針對指定裝置 `USB\\VID_0F39&PID_0203...`
  - 把 `A/B/C/D/E/F/Z` remap 成方向鍵、Home、End、Enter
- `KeyboardNavigationService`
  - 管理熱鍵數字 0-9 對應頁面內卡片索引
  - 管理 detail / completed 的共通鍵盤規則
- `Form1`
  - 真正的焦點狀態機
  - 用 `ViewMode` + `FocusTarget` 決定按鍵分派

---

## 7. 設定與外部資源

`App.config` 目前控制：

- `orderSource`
- `frontendOrdersFile`
- `backendOrdersFile`
- `ticketPrinterName`
- `enablePrinting`
- `menuLanguage`
- `menuFallbackLanguage`
- `menuLocalizationFolder`

外部檔案：

- `frontend-orders.json`
- `backend-orders.json`
- `Localization/Menu/en-US.json`
- `Localization/Menu/zh-TW.json`
- `orders.log`（執行時輸出）

---

## 8. 目前架構上的實話

這份專案現在最接近的是：

- UI 很厚的 WinForms 應用
- Application service 已經集中核心用例
- 部分 clean architecture 邊界已經建立
- 但還沒有完全把 infrastructure、interaction、state management 分乾淨

特別要注意：

- `Form1` 是目前最大的協調中心，也最容易持續膨脹。
- `Services` 資料夾名稱過大，裡面混了 adapter、state、device、strategy、output。
- `Models` 資料夾目前沒有進 `.csproj`，不是實際執行架構的一部分。
- `bk` 也是備份檔，不在編譯路徑內。

如果後續還要擴充，最值得先整理的是：

1. 把 `HomeOrderQueue` 移到 `Application/Internal` 或類似位置
2. 把 `Services` 分成 `Infrastructure` / `Interaction` / `Printing`
3. 把 `Form1` 的流程拆成 presenter/controller 類別

