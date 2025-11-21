using Microsoft.VisualStudio.TestTools.UnitTesting;
using MosaicCompany.Services;

namespace MosaicCompanyTests
{
    [TestClass]
    public class CalculationTests
    {
        [TestMethod]
        public void CalculateProductQuantity_NormalData_ReturnsCorrectQuantity()
        {
            // Arrange
            var calculator = new CalculationService();

            // Act
            int result = calculator.CalculateProductQuantity(1000, 5.0);

            // Assert
            Assert.AreEqual(47, result);
        }

        [TestMethod]
        public void CalculateProductQuantity_ZeroRawMaterial_ReturnsError()
        {
            // Arrange
            var calculator = new CalculationService();

            // Act
            int result = calculator.CalculateProductQuantity(0, 5.0);

            // Assert
            Assert.AreEqual(-1, result);
        }

        [TestMethod]
        public void CalculateProductQuantity_HighLossPercentage_ReturnsReducedQuantity()
        {
            // Arrange
            var calculator = new CalculationService();

            // Act
            int result = calculator.CalculateProductQuantity(1000, 50.0);

            // Assert
            Assert.AreEqual(33, result);
        }

        [TestMethod]
        public void CalculateProductQuantity_NegativeLoss_ReturnsError()
        {
            // Arrange
            var calculator = new CalculationService();

            // Act
            int result = calculator.CalculateProductQuantity(1000, -10.0);

            // Assert
            Assert.AreEqual(-1, result);
        }
    }
}