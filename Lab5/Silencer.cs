using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    class Silencer : WeaponDecorator
    {
        public Silencer(Weapon weapon) : base(weapon) { }

        public override double GetCost()
        {
            return weapon.GetCost() + 200;
        }

        public override double GetWeight()
        {
            return weapon.GetWeight() + 0.7;
        }

        public override string GetDescription()
        {
            return weapon.GetDescription() + ", глушник";
        }

    }
}
