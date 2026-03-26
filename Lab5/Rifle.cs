using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    class Rifle : Weapon
    {
        public Rifle(int year) 
        {
            name = "Автомат";
            this.year = year;
            range = 500;
            damage = 70;
            weight = 4.2;
            baseCost = 1200;
            maxWeight = 8;

        }
    }
}
