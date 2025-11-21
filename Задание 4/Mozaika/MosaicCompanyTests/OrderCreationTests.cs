using Microsoft.VisualStudio.TestTools.UnitTesting;
using MosaicCompany.Services;
using System.Collections.Generic;

namespace MosaicCompanyTests
{
    [TestClass]
    public class OrderCreationTests
    {
        [TestMethod]
        public void ValidateOrder_ValidData_ReturnsTrue()
        {
            // Arrange
            var service = new OrderValidationService();
            var orderItems = new List<OrderValidationService.OrderItem>
            {
                new OrderValidationService.OrderItem { ProductId = 1, ProductName = "Плитка", Quantity = 10, Price = 100m }
            };

            // Act
            bool isValid = service.ValidateOrder(1, orderItems);

            // Assert
            Assert.IsTrue(isValid);
        }

        [TestMethod]
        public void ValidateOrder_NoPartner_ReturnsFalse()
        {
            // Arrange
            var service = new OrderValidationService();
            var orderItems = new List<OrderValidationService.OrderItem>
            {
                new OrderValidationService.OrderItem { ProductId = 1, ProductName = "Плитка", Quantity = 10, Price = 100m }
            };

            // Act
            bool isValid = service.ValidateOrder(null, orderItems);

            // Assert
            Assert.IsFalse(isValid);
        }

        [TestMethod]
        public void ValidateOrder_NoProducts_ReturnsFalse()
        {
            // Arrange
            var service = new OrderValidationService();
            var orderItems = new List<OrderValidationService.OrderItem>();

            // Act
            bool isValid = service.ValidateOrder(1, orderItems);

            // Assert
            Assert.IsFalse(isValid);
        }

        [TestMethod]
        public void CalculateTotal_MultipleItems_ReturnsCorrectSum()
        {
            // Arrange
            var service = new OrderValidationService();
            var orderItems = new List<OrderValidationService.OrderItem>
            {
                new OrderValidationService.OrderItem { ProductId = 1, Quantity = 2, Price = 100m },
                new OrderValidationService.OrderItem { ProductId = 2, Quantity = 3, Price = 50m }
            };

            // Act
            decimal total = service.CalculateTotal(orderItems);

            // Assert
            Assert.AreEqual(350m, total);
        }
    }
}