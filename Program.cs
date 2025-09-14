using System;

namespace Lab01
{
    class Program
    {
        static void Main(string[] args)
        {
            Subscriber abonent = new Subscriber();

            // Введення даних
            Console.Write("Введіть ПІБ абонента: ");
            abonent.FullName = Console.ReadLine();

            Console.Write("Введіть номер телефону: ");
            abonent.PhoneNumber = Console.ReadLine();

            Console.Write("Введіть адресу: ");
            abonent.Address = Console.ReadLine();

            Console.Write("Введіть тарифний план: ");
            abonent.TariffPlan = Console.ReadLine();

            Console.Write("Введіть кількість використаних хвилин: ");
            abonent.MinutesUsed = int.Parse(Console.ReadLine());

            Console.Write("Введіть кількість використаних МБ інтернету: ");
            abonent.InternetUsedMb = int.Parse(Console.ReadLine());

            Console.Write("Введіть місячну абонплату (грн): ");
            abonent.MonthlyFee = decimal.Parse(Console.ReadLine());

            Console.Write("Введіть дату підключення (рррр-мм-дд): ");
            abonent.ConnectionDate = DateTime.Parse(Console.ReadLine());

            // Обробка даних
            decimal cost = abonent.CostPerMinute();

            // Вивід даних
            Console.WriteLine("\n===== Дані абонента =====");
            Console.WriteLine($"ПІБ: {abonent.FullName}");
            Console.WriteLine($"Номер телефону: {abonent.PhoneNumber}");
            Console.WriteLine($"Адреса: {abonent.Address}");
            Console.WriteLine($"Тарифний план: {abonent.TariffPlan}");
            Console.WriteLine($"Використані хвилини: {abonent.MinutesUsed}");
            Console.WriteLine($"Використано інтернету (МБ): {abonent.InternetUsedMb}");
            Console.WriteLine($"Місячна абонплата: {abonent.MonthlyFee} грн");
            Console.WriteLine($"Дата підключення: {abonent.ConnectionDate.ToShortDateString()}");

            Console.WriteLine($"\nСередня вартість хвилини: {cost:F2} грн");
        }
    }
}
