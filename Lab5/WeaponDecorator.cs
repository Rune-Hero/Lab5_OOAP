using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    abstract class WeaponDecorator : Weapon
    {
        protected Weapon weapon;

        public WeaponDecorator(Weapon weapon)
        {
            this.weapon = weapon;
        }

        public override double GetCost()
        {
            return weapon.GetCost();
        }

        public override double GetWeight()
        {
            return weapon.GetWeight();
        }
        public override double GetMaxWeight()
        {
            return weapon.GetMaxWeight();
        }

        public override string GetDescription()
        {
            return weapon.GetDescription();
        }

        public override double GetAdjustedCost()
        {
            return weapon.GetAdjustedCost() + (GetCost() - weapon.GetCost());
        }
    }
}
