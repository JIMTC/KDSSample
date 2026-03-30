using System;
using System.Windows.Forms;

namespace KDSSample.Services
{
    /// <summary>
    /// Encapsulates keyboard navigation rules so Form code can focus on UI updates.
    /// </summary>
    public sealed class KeyboardNavigationService
    {
        public bool TryMapOrderHotKey(Keys key, out int index)
        {
            index = -1;

            switch (key)
            {
                case Keys.D1:
                case Keys.NumPad1:
                    index = 0;
                    return true;
                case Keys.D2:
                case Keys.NumPad2:
                    index = 1;
                    return true;
                case Keys.D3:
                case Keys.NumPad3:
                    index = 2;
                    return true;
                case Keys.D4:
                case Keys.NumPad4:
                    index = 3;
                    return true;
                case Keys.D5:
                case Keys.NumPad5:
                    index = 4;
                    return true;
                case Keys.D6:
                case Keys.NumPad6:
                    index = 5;
                    return true;
                case Keys.D7:
                case Keys.NumPad7:
                    index = 6;
                    return true;
                case Keys.D8:
                case Keys.NumPad8:
                    index = 7;
                    return true;
                case Keys.D9:
                case Keys.NumPad9:
                    index = 8;
                    return true;
                case Keys.D0:
                case Keys.NumPad0:
                    index = 9;
                    return true;
                default:
                    return false;
            }
        }

        public void HandleButtonKeys(
            KeyEventArgs e,
            bool isHomeView,
            bool isCompletedView,
            bool isFocusCompletedButton,
            bool isFocusHomeButton,
            Action focusOrderListFirst,
            Action navigateCompletedButton,
            Action navigateHomeButton,
            Action ensureHomeView,
            Action<int> selectOrderByHotKey)
        {
            switch (e.KeyCode)
            {
                case Keys.Right:
                    if (isHomeView && isFocusCompletedButton)
                    {
                        focusOrderListFirst();
                        MarkHandled(e, suppress: true);
                    }
                    break;
                case Keys.Enter:
                    if (isFocusCompletedButton && isHomeView)
                    {
                        navigateCompletedButton();
                    }
                    else if (isFocusHomeButton && isCompletedView)
                    {
                        navigateHomeButton();
                    }

                    MarkHandled(e, suppress: true);
                    break;
            }

            if (TryMapOrderHotKey(e.KeyCode, out var mappedIndex))
            {
                ensureHomeView();
                selectOrderByHotKey(mappedIndex);
                MarkHandled(e, suppress: true);
            }
        }

        public void HandleHomeKeys(
            KeyEventArgs e,
            int selectedHomeIndex,
            Action focusCompletedButton,
            Action<int, int> moveHomeSelection,
            Action deleteSelectedOrder,
            Action enterInlineEdit,
            Action navigateCompletedButton,
            Action<int> selectOrderByHotKey)
        {
            if (selectedHomeIndex == 0 && (e.KeyCode == Keys.Left || e.KeyCode == Keys.Up))
            {
                focusCompletedButton();
                MarkHandled(e, suppress: true);
                return;
            }

            if (e.KeyCode == Keys.End || e.KeyCode == Keys.Home)
            {
                focusCompletedButton();
                MarkHandled(e, suppress: true);
                return;
            }

            if (TryMapOrderHotKey(e.KeyCode, out var mappedIndex))
            {
                selectOrderByHotKey(mappedIndex);
                MarkHandled(e, suppress: true);
                return;
            }

            switch (e.KeyCode)
            {
                case Keys.Left:
                    moveHomeSelection(-1, 0);
                    e.Handled = true;
                    break;
                case Keys.Right:
                    moveHomeSelection(1, 0);
                    e.Handled = true;
                    break;
                case Keys.Up:
                    moveHomeSelection(0, -1);
                    e.Handled = true;
                    break;
                case Keys.Down:
                    moveHomeSelection(0, 1);
                    e.Handled = true;
                    break;
                case Keys.Delete:
                    deleteSelectedOrder();
                    MarkHandled(e, suppress: true);
                    break;
                case Keys.Enter:
                    enterInlineEdit();
                    MarkHandled(e, suppress: true);
                    break;
                case Keys.C:
                    navigateCompletedButton();
                    e.Handled = true;
                    break;
            }
        }

        public void HandleHomeKeyInCompletedView(
            bool isKeyboardMode,
            bool isCompletedView,
            Action navigateHomeButton,
            Action showHome,
            Action focusOrderListFirst)
        {
            if (!isKeyboardMode || !isCompletedView)
            {
                navigateHomeButton();
                return;
            }

            showHome();
            focusOrderListFirst();
        }

        public void HandleDetailKeys(
            KeyEventArgs e,
            bool hasSelectedOrder,
            bool hasItems,
            Action moveSelectionUp,
            Action moveSelectionDown,
            Action toggleSelectedItemDone,
            Action exitInlineEdit,
            Action deleteSelectedItem,
            Action printSelectedDoneItems)
        {
            if (!hasSelectedOrder)
            {
                exitInlineEdit();
                return;
            }

            switch (e.KeyCode)
            {
                case Keys.Up:
                    if (hasItems)
                    {
                        moveSelectionUp();
                    }

                    MarkHandled(e, suppress: true);
                    break;
                case Keys.Down:
                    if (hasItems)
                    {
                        moveSelectionDown();
                    }

                    MarkHandled(e, suppress: true);
                    break;
                case Keys.Enter:
                    toggleSelectedItemDone();
                    MarkHandled(e, suppress: true);
                    break;
                case Keys.End:
                    exitInlineEdit();
                    MarkHandled(e, suppress: true);
                    break;
                case Keys.Delete:
                    deleteSelectedItem();
                    MarkHandled(e, suppress: true);
                    break;
                case Keys.P:
                    printSelectedDoneItems();
                    e.Handled = true;
                    break;
            }
        }

        private static void MarkHandled(KeyEventArgs e, bool suppress)
        {
            e.Handled = true;
            e.SuppressKeyPress = suppress;
        }
    }
}
