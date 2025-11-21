using Microsoft.VisualStudio.TestTools.UnitTesting;
using Mozaika.Services;

namespace MosaicCompanyTests
{
    [TestClass]
    public class ProductionTests
    {
        [TestMethod]
        public void CheckMaterialsAvailability_EnoughMaterials_ReturnsTrue()
        {
            // Arrange
            var service = new ProductionService();

            // Act
            bool result = service.CheckMaterialsAvailability(2); // Четный ID

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void CheckMaterialsAvailability_InsufficientMaterials_ReturnsFalse()
        {
            // Arrange
            var service = new ProductionService();

            // Act
            bool result = service.CheckMaterialsAvailability(1); // Нечетный ID

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void UpdateOrderStatus_ValidStatus_ReturnsTrue()
        {
            // Arrange
            var service = new ProductionService();

            // Act
            bool result = service.UpdateOrderStatus(1, "В производстве");

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void UpdateOrderStatus_InvalidStatus_ReturnsFalse()
        {
            // Arrange
            var service = new ProductionService();

            // Act
            bool result = service.UpdateOrderStatus(1, "Несуществующий статус");

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void CanStartProduction_ValidStatus_ReturnsTrue()
        {
            // Arrange
            var service = new ProductionService();

            // Act
            bool result = service.CanStartProduction("Черновик");

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void CanStartProduction_InvalidStatus_ReturnsFalse()
        {
            // Arrange
            var service = new ProductionService();

            // Act
            bool result = service.CanStartProduction("Готово");

            // Assert
            Assert.IsFalse(result);
        }
    }
}