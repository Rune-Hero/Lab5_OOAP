using System;
using System.Text;

namespace Lab5
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Arsenal arsenal = new Arsenal();
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("--- Меню ---");
                arsenal.ShowCurrent();
                Console.WriteLine("\n1 - Створити зброю");
                Console.WriteLine("2 - Додати аксесуар");
                Console.WriteLine("3 - Зберегти в арсенал");
                Console.WriteLine("4 - Показати арсенал");
                Console.WriteLine("5 - Найдорожчий комплект");
                Console.WriteLine("6 - Переоцінка (знос)");
                Console.WriteLine("0 - Вихід");
                Console.Write("Ваш вибір: ");

                int choice = int.Parse(Console.ReadLine() ?? "0");

                switch (choice)
                {
                    case 1:
                        CreateWeaponMenu(arsenal);
                        break;

                    case 2:
                        AddAccessoryMenu(arsenal);
                        break;

                    case 3:
                        arsenal.Save();
                        break;

                    case 4:
                        arsenal.ShowAll();
                        break;

                    case 5:
                        arsenal.ShowMostExpensive();
                        break;

                    case 6:
                        arsenal.ShowWithDepreciation();
                        break;

                    case 0:
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Невірний вибір!");
                        break;
                }

                Console.WriteLine("\nНатисніть Enter для продовження...");
                Console.ReadLine();
            }
        }

        static void CreateWeaponMenu(Arsenal arsenal)
        {
            Console.WriteLine("\n--- Вибір зброї ---");
            Console.WriteLine("1 - Пістолет");
            Console.WriteLine("2 - Автомат");
            Console.WriteLine("3 - Снайперська гвинтівка");
            Console.Write("Ваш вибір: ");
            int type = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Рік випуску: ");
            int year = int.Parse(Console.ReadLine() ?? "2000");

            arsenal.CreateWeapon(type, year);
        }

        static void AddAccessoryMenu(Arsenal arsenal)
        {
            if (!arsenal.HasCurrentWeapon())
            {
                Console.WriteLine("Спочатку створіть зброю!");
                Console.ReadLine();
                return;
            }

            Console.WriteLine("\n--- Аксесуари ---");
            Console.WriteLine("1 - Приціл (+300)");
            Console.WriteLine("2 - Глушник (+200)");
            Console.WriteLine("3 - Нічне бачення (+500)");
            Console.Write("Ваш вибір: ");

            int type = int.Parse(Console.ReadLine() ?? "0");

            arsenal.AddAccessory(type);
        }
    }
}