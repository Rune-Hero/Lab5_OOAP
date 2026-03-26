using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    class Pistol : Weapon
    {
        public Pistol(int year) 
        {
            name = "Пістолет";
            this.year = year;
            range = 120;
            damage = 40;
            weight = 1.2;
            baseCost = 500;
            maxWeight = 4;
        }
    }
}
