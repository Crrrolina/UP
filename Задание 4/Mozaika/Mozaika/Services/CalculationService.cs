using System;

namespace MosaicCompany.Services
{
    public class CalculationService
    {
        public int CalculateProductQuantity(int rawMaterialAmount, double materialLossPercentage)
        {
            // Проверка входных параметров
            if (rawMaterialAmount <= 0 || materialLossPercentage < 0)
            {
                return -1;
            }

            try
            {
                // Упрощенный расчет для тестирования
                double materialPerUnit = 20.0; // 20 единиц на изделие
                double totalMaterialNeeded = materialPerUnit * (1 + materialLossPercentage / 100);
                int productQuantity = (int)(rawMaterialAmount / totalMaterialNeeded);

                return productQuantity > 0 ? productQuantity : 0;
            }
            catch
            {
                return -1;
            }
        }
    }
}