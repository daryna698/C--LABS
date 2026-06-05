using System;

namespace ThemisAppeal.FeeCalculator
{
    public class FeeCalcs
    {
        public decimal CalculateFee(string caseType, bool isAppeal)
        {
            decimal baseFee = 0;

            switch (caseType)
            {
                case "Civil": // Цивільна
                    baseFee = 1211.20m; // Прожитковий мінімум * к-ть
                    break;
                case "Administrative": // Адміністративна
                    baseFee = 3028.00m;
                    break;
                case "Criminal": // Кримінальна
                    baseFee = 0m; // Зазвичай безкоштовно для позивача
                    break;
                default:
                    baseFee = 605.60m;
                    break;
            }

            // Якщо це апеляція, коефіцієнт 150% від ставки
            if (isAppeal && baseFee > 0)
            {
                return baseFee * 1.5m;
            }

            return baseFee;
        }
    }
}