namespace Mozaika.Services
{
    public class ProductionService
    {
        public bool CheckMaterialsAvailability(int orderId)
        {
            // Имитация проверки материалов
            return orderId % 2 == 0; // Четные ID - материалы есть, нечетные - нет
        }

        public bool UpdateOrderStatus(int orderId, string newStatus)
        {
            // Допустимые статусы из вашей БД
            string[] allowedStatuses = { "Черновик", "Ожидание предоплаты", "В производстве", "Готово", "Отменена" };

            foreach (string status in allowedStatuses)
            {
                if (status == newStatus)
                    return true;
            }

            return false;
        }

        public bool CanStartProduction(string currentStatus)
        {
            return currentStatus == "Черновик" || currentStatus == "Ожидание предоплаты";
        }
    }
}