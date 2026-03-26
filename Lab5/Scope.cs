using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    class Scope : WeaponDecorator
    {
        public Scope(Weapon weapon) : base(weapon) { }

        public override double GetCost()
        {
            return weapon.GetCost() + 300;
        }

        public override double GetWeight()
        {
            return weapon.GetWeight() + 0.5;
        }

        public override string GetDescription()
        {
            return weapon.GetDescription() + ", приціл";
        }

    }
}
