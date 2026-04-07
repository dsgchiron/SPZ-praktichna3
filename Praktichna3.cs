using System;

namespace prak03
{
    class River
    {
        public string Name;
        public string Continent;
        public double Length;
        public double BasinArea;
        public int CountriesCount;
        public double AverageDischarge;
        public bool IsNavigable;
        public double GetDischargePerKm()
        {
            if (Length > 0)
                return AverageDischarge / Length;
            else
                return 0;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введіть назву ріки: ");
            string sName = Console.ReadLine();

            Console.Write("Введіть назву континенту: ");
            string sContinent = Console.ReadLine();

            Console.Write("Введіть довжину ріки (км): ");
            string sLength = Console.ReadLine();

            Console.Write("Введіть площу басейну (кв. км): ");
            string sBasinArea = Console.ReadLine();

            Console.Write("Введіть кількість країн, якими протікає ріка: ");
            string sCountriesCount = Console.ReadLine();

            Console.Write("Введіть середню витрату води (куб. м/с): ");
            string sAverageDischarge = Console.ReadLine();

            Console.Write("Чи є ріка судноплавною? (y-так, n-ні): ");
            ConsoleKeyInfo keyIsNavigable = Console.ReadKey();
            Console.WriteLine();
            River MyRiver = new River();
            MyRiver.Name = sName;
            MyRiver.Continent = sContinent;
            MyRiver.Length = double.Parse(sLength);
            MyRiver.BasinArea = double.Parse(sBasinArea);
            MyRiver.CountriesCount = int.Parse(sCountriesCount);
            MyRiver.AverageDischarge = double.Parse(sAverageDischarge);
            MyRiver.IsNavigable = keyIsNavigable.Key == ConsoleKey.Y ? true : false;
            double dischargePerKm = MyRiver.GetDischargePerKm();
            Console.WriteLine("\n--------------------------------");
            Console.WriteLine("Дані про ріку:");
            Console.WriteLine("--------------------------------");
            Console.WriteLine("Назва: " + MyRiver.Name);
            Console.WriteLine("Континент: " + MyRiver.Continent);
            Console.WriteLine("Довжина: " + MyRiver.Length.ToString("0.00") + " км");
            Console.WriteLine("Площа басейну: " + MyRiver.BasinArea.ToString("0.00") + " кв. км");
            Console.WriteLine("Протікає через країн: " + MyRiver.CountriesCount);
            Console.WriteLine("Середня витрата води: " + MyRiver.AverageDischarge.ToString("0.00") + " куб. м/с");

            Console.WriteLine(MyRiver.IsNavigable ? "Ріка є судноплавною" : "Ріка не є судноплавною");

            Console.WriteLine();
            Console.WriteLine("Витрата води на 1 км довжини: " + dischargePerKm.ToString("0.000") + " (куб. м/с)/км");

            Console.ReadKey();
        }
    }
}