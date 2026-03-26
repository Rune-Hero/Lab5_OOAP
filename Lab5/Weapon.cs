using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    abstract class Weapon
    {
        protected string name;
        protected int year;
        protected double range;
        protected double damage;
        protected double weight;
        protected double baseCost;
        protected double maxWeight;

        public virtual string GetDescription()
        {
            return name + " (" + year + " року) ";
        }

        public virtual int GetYear()
        {
            return year;
        }

        public virtual double GetWeight()
        {
            return weight;
        }

        public virtual double GetCost()
        {
            return baseCost;
        }

        public virtual double GetMaxWeight()
        {
            return maxWeight;
        }

        public virtual double GetAdjustedCost()
        {
            int currentYear = DateTime.Now.Year;
            int age = currentYear - year;

            double depreciation = age * 0.02;
            if (depreciation > 0.5) depreciation = 0.5;

            return baseCost * (1 - depreciation);
        }

    }
}
