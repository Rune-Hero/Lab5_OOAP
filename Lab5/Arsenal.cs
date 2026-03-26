using System;
using System.Collections.Generic;

namespace Lab5
{
    class Arsenal
    {
        private List<Weapon> arsenal = new();
        private Weapon? currentWeapon;

        public void CreateWeapon(int type, int year)
        {
            currentWeapon = type switch
            {
                1 => new Pistol(year),
                2 => new Rifle(year),
                3 => new SniperRifle(year),
                _ => null
            };

            if (currentWeapon == null)
                Console.WriteLine("Невірний вибір!");
        }

        public void AddAccessory(int type)
        {
            if (currentWeapon == null)
            {
                Console.WriteLine("Спочатку створіть зброю!");
                return;
            }

            Weapon? newWeapon = type switch
            {
                1 => new Scope(currentWeapon),
                2 => new Silencer(currentWeapon),
                3 => new NightVision(currentWeapon),
                _ => null
            };

            if (newWeapon == null)
            {
                Console.WriteLine("Невірний вибір!");
                return;
            }

            if (newWeapon.GetWeight() <= newWeapon.GetMaxWeight())
            {
                currentWeapon = newWeapon;
                Console.WriteLine("Аксесуар додано!");
            }
            else
            {
                Console.WriteLine("Перевищено вагу! Аксесуар не додано.");
            }
        }

        public void Save()
        {
            if (currentWeapon != null)
            {
                arsenal.Add(currentWeapon);
                Console.WriteLine("Зброю збережено в арсенал.");
            }
            else
            {
                Console.WriteLine("Немає що зберігати!");
            }
        }

        public void ShowCurrent()
        {
            if (currentWeapon != null)
            {
                Console.WriteLine("\nПоточна зброя: " + currentWeapon.GetDescription() +
                                  $" | Ціна: {currentWeapon.GetCost():F2}" +
                                  $" | Вага: {currentWeapon.GetWeight():F2}/{currentWeapon.GetMaxWeight():F2} кг");
            }
            else
            {
                Console.WriteLine("\nПоточна зброя не вибрана.");
            }
        }

        public void ShowAll()
        {
            if (arsenal.Count == 0)
            {
                Console.WriteLine("Арсенал порожній.");
                return;
            }

            Console.WriteLine("\n--- Арсенал ---");

            int i = 1;
            foreach (var w in arsenal)
            {
                Console.WriteLine($"{i++}. {w.GetDescription()} | Ціна: {w.GetCost():F2}");
            }
        }

        public void ShowMostExpensive()
        {
            if (arsenal.Count == 0)
            {
                Console.WriteLine("Арсенал порожній.");
                return;
            }

            Weapon most = arsenal[0];

            foreach (var w in arsenal)
            {
                if (w.GetCost() > most.GetCost())
                    most = w;
            }

            Console.WriteLine("\nНайдорожча: " + most.GetDescription() + $" | {most.GetCost():F2}");
        }

        public void ShowWithDepreciation()
        {
            if (arsenal.Count == 0)
            {
                Console.WriteLine("Арсенал порожній.");
                return;
            }

            Console.WriteLine("\n--- Переоцінка ---");

            foreach (var w in arsenal)
            {
                Console.WriteLine($"{w.GetDescription()}");
                Console.WriteLine($"  Було:  {w.GetCost():F2}");
                Console.WriteLine($"  Стало: {w.GetAdjustedCost():F2}");
            }
        }

        public bool HasCurrentWeapon()
        {
            return currentWeapon != null;
        }
    }
}