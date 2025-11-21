using System.Collections.Generic;

namespace MosaicCompany.Services
{
    public class OrderValidationService
    {
        public class OrderItem
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; } = string.Empty;
            public int Quantity { get; set; }
            public decimal Price { get; set; }
        }

        public bool ValidateOrder(int? partnerId, List<OrderItem> orderItems)
        {
            if (partnerId == null || partnerId <= 0)
                return false;

            if (orderItems == null || orderItems.Count == 0)
                return false;

            foreach (var item in orderItems)
            {
                if (item.Quantity <= 0 || item.Price < 0)
                    return false;
            }

            return true;
        }

        public decimal CalculateTotal(List<OrderItem> orderItems)
        {
            decimal total = 0;
            foreach (var item in orderItems)
            {
                total += item.Quantity * item.Price;
            }
            return total;
        }
    }
}