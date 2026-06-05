using System.Reflection;
using ThemisAppeal.Services.Interfaces;

namespace ThemisAppeal.Services.Implementations
{
    public class FeeService : IFeeService
    {
        public decimal CalculateCourtFee(string caseType, bool isAppeal)
        {
            // 1. Шукаємо файл DLL. Ми припускаємо, що він лежить поруч із запущеною програмою.
            var dllName = "ThemisAppeal.FeeCalculator.dll";
            var assemblyPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dllName);

            if (!File.Exists(assemblyPath))
            {
                // Якщо файлу немає, повертаємо -1 або кидаємо помилку (для демо повернемо дефолт)
                return 0;
            }

            // 2. Завантажуємо збірку (Assembly) в пам'ять
            var assembly = Assembly.LoadFrom(assemblyPath);

            // 3. Шукаємо потрібний клас за його повним іменем
            var type = assembly.GetType("ThemisAppeal.FeeCalculator.FeeCalcs");
            if (type == null) return 0;

            // 4. Створюємо екземпляр цього класу (new FeeCalcs())
            var instance = Activator.CreateInstance(type);

            // 5. Знаходимо метод CalculateFee
            var method = type.GetMethod("CalculateFee");
            if (method == null) return 0;

            // 6. Викликаємо метод, передаючи параметри
            var result = method.Invoke(instance, new object[] { caseType, isAppeal });

            return (decimal)result;
        }
    }
}