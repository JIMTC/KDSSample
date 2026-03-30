using System;
using System.Collections.Generic;
using System.Linq;
using KDSSample.Application.DTOs;
using KDSSample.Application.Ports;
using KDSSample.Domain;
using KDSSample.Domain.Entities;
using KDSSample.Services;

namespace KDSSample.Application
{
    public class KitchenOrderApplicationService
    {
        private readonly HomeOrderQueue _homeQueue = new HomeOrderQueue();
        private readonly List<Order> _completedOrders = new List<Order>();
        private readonly OrderDomainService _domainService;
        private readonly IMenuTextLocalizer _menuTextLocalizer;
        private readonly int _homeCapacity;

        public KitchenOrderApplicationService(
            OrderDomainService domainService,
            int homeCapacity,
            IMenuTextLocalizer menuTextLocalizer)
        {
            _domainService = domainService ?? throw new ArgumentNullException("domainService");
            _homeCapacity = homeCapacity;
            _menuTextLocalizer = menuTextLocalizer ?? new PassThroughMenuTextLocalizer();
        }

        public void Initialize(IEnumerable<Order> incomingOrders)
        {
            _completedOrders.Clear();
            _homeQueue.Initialize(incomingOrders ?? Enumerable.Empty<Order>(), _homeCapacity);
        }

        public bool TryCompleteOrder(int homeIndex, out int nextSelectedHomeIndex)
        {
            nextSelectedHomeIndex = 0;

            if (!HasHomeOrder(homeIndex))
            {
                return false;
            }

            _homeQueue.CompleteOrderAt(homeIndex, _homeCapacity, _completedOrders);
            nextSelectedHomeIndex = NormalizeHomeIndexAfterMutation(homeIndex);
            return true;
        }

        public bool TryCompleteOnDetailExit(int homeIndex, out int nextSelectedHomeIndex)
        {
            nextSelectedHomeIndex = 0;

            if (!HasHomeOrder(homeIndex))
            {
                return false;
            }

            var order = _homeQueue.HomeOrders[homeIndex];
            if (!_domainService.CanCompleteOnDetailExit(order))
            {
                return false;
            }

            return TryCompleteOrder(homeIndex, out nextSelectedHomeIndex);
        }

        public bool TryDeleteOrderFromHome(int homeIndex, out int nextSelectedHomeIndex)
        {
            nextSelectedHomeIndex = 0;
            var removed = _homeQueue.RemoveOrderAt(homeIndex, _homeCapacity);
            if (!removed)
            {
                return false;
            }

            nextSelectedHomeIndex = NormalizeHomeIndexAfterMutation(homeIndex);
            return true;
        }

        public bool TryToggleItemDone(int homeIndex, int selectedItemIndex, out int normalizedItemIndex)
        {
            normalizedItemIndex = selectedItemIndex;

            if (!HasHomeOrder(homeIndex))
            {
                return false;
            }

            var order = _homeQueue.HomeOrders[homeIndex];
            return _domainService.ToggleItemDone(order, selectedItemIndex, out normalizedItemIndex);
        }

        public bool TryDeleteItem(int homeIndex, ref int selectedItemIndex)
        {
            if (!HasHomeOrder(homeIndex))
            {
                return false;
            }

            var order = _homeQueue.HomeOrders[homeIndex];
            return _domainService.DeleteItem(order, ref selectedItemIndex);
        }

        public int HomeOrderCount => _homeQueue.HomeOrders.Count;

        public OrderDetailDto GetOrderDetail(int homeIndex)
        {
            if (!HasHomeOrder(homeIndex))
            {
                return new OrderDetailDto();
            }

            var order = _homeQueue.HomeOrders[homeIndex];
            return new OrderDetailDto
            {
                OrderId = order.OrderId,
                Items = order.Items
                    .Select(item => MapToItemDto(item, _menuTextLocalizer))
                    .ToList()
            };
        }

        public PrintItemsResultDto PrintDoneItemsWithResult(int homeIndex, IEnumerable<int> selectedIndices)
        {
            var result = new PrintItemsResultDto();

            if (!HasHomeOrder(homeIndex))
            {
                return result;
            }

            var order = _homeQueue.HomeOrders[homeIndex];
            var printedIndices = _domainService.MarkDoneItemsAsPrinted(order, selectedIndices);

            result.OrderId = order.OrderId;
            result.PrintedIndices = printedIndices.ToList();
            result.PrintedItemNames = printedIndices
                .Where(i => i >= 0 && i < order.Items.Count)
                .Select(i => order.Items[i].ProductName)
                .ToList();

            return result;
        }

        public IReadOnlyList<OrderCardDto> GetHomeCards()
        {
            return _homeQueue.HomeOrders.Select(MapToCardDto).ToList();
        }

        public IReadOnlyList<OrderCardDto> GetCompletedCards()
        {
            return _completedOrders.Select(MapToCardDto).ToList();
        }

        public bool ReturnCompletedOrder(int completedIndex)
        {
            if (completedIndex < 0 || completedIndex >= _completedOrders.Count)
            {
                return false;
            }

            var order = _completedOrders[completedIndex];
            _domainService.ResetItemsToPending(order);
            order.Status = OrderStatus.InProgress;
            _homeQueue.ReturnOrderToHome(order);
            _completedOrders.RemoveAt(completedIndex);
            return true;
        }

        public bool TryGetHomeCard(int homeIndex, out OrderCardDto card)
        {
            card = null;
            if (!HasHomeOrder(homeIndex))
            {
                return false;
            }

            card = MapToCardDto(_homeQueue.HomeOrders[homeIndex]);
            return true;
        }

        public bool IsCurrentOrderReadyToComplete(int homeIndex, bool requirePrintForCompletion)
        {
            if (!HasHomeOrder(homeIndex))
            {
                return false;
            }

            var order = _homeQueue.HomeOrders[homeIndex];
            return order.IsReadyToComplete(requirePrintForCompletion);
        }

        private bool HasHomeOrder(int homeIndex)
        {
            return homeIndex >= 0 && homeIndex < _homeQueue.HomeOrders.Count;
        }

        private int NormalizeHomeIndexAfterMutation(int preferredIndex)
        {
            if (_homeQueue.HomeOrders.Count == 0)
            {
                return 0;
            }

            return Math.Max(0, Math.Min(preferredIndex, _homeQueue.HomeOrders.Count - 1));
        }

        private OrderCardDto MapToCardDto(Order order)
        {
            return new OrderCardDto
            {
                OrderId = order.OrderId,
                OrderType = order.OrderType,
                Status = order.Status,
                Zone = order.Zone,
                CreatedAt = order.CreatedAt,
                CompletedAt = order.CompletedAt,
                Items = order.Items
                    .Select(item => MapToItemDto(item, _menuTextLocalizer))
                    .ToList()
            };
        }

        private static OrderItemDto MapToItemDto(Product item, IMenuTextLocalizer localizer)
        {
            return new OrderItemDto
            {
                ProductName = localizer.LocalizeProductName(item.ProductName),
                Modifiers = localizer.LocalizeModifier(item.Modifiers),
                Quantity = item.Quantity > 0 ? item.Quantity : 1,
                ItemStatus = item.ItemStatus,
                IsPrintableDone = item.ItemStatus == ItemStatus.Done
            };
        }

        private sealed class PassThroughMenuTextLocalizer : IMenuTextLocalizer
        {
            public string LocalizeProductName(string sourceText)
            {
                return sourceText;
            }

            public string LocalizeModifier(string sourceText)
            {
                return sourceText;
            }

            public string LocalizeUi(string key)
            {
                return key;
            }
        }
    }
}