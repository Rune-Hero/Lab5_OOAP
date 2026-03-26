using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    class SniperRifle : Weapon
    {
        public SniperRifle(int year) 
        {
            name = "Снайперська гвинтівка";
            this.year = year;
            range = 800;
            damage = 90;
            weight = 6.5;
            baseCost = 2500;
            maxWeight = 10;
        }
    }
}
