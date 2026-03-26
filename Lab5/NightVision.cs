using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    class NightVision : WeaponDecorator
    {
        public NightVision(Weapon weapon) : base(weapon) { }

        public override double GetCost()
        {
            return weapon.GetCost() + 500;
        }

        public override double GetWeight()
        {
            return weapon.GetWeight() + 1.0;
        }

        public override string GetDescription()
        {
            return weapon.GetDescription() + ", прилад нічного бачення";
        }
    }
}
