using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ProjectADV16_3.Productions;

namespace ProjectADV16_3.Entities
{
    public class Concern
    {
        private static int autoInc = 1;

        public int Id { get; set; }
        public string Name { get; set; }
        public List<Production> ProductionList { get; set; }
        public Warehouse Warehouse { get; set; }
        public double AvailableElectricity { get; set; }

        public Concern(string name, Warehouse warehouse)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Назва концерну не може бути порожньою.");

            if (warehouse == null)
                throw new ArgumentException("Склад не може бути null.");

            Id = autoInc++;
            Name = name;
            ProductionList = new List<Production>();
            Warehouse = warehouse;
            AvailableElectricity = 0;
        }

        public void AddProduction(Production production)
        {
            if (production == null)
                throw new ArgumentException("Виробництво не може бути null.");

            ProductionList.Add(production);
        }

        public void RunDay()
        {
            double electricity = 0;

            foreach (var powerPlant in ProductionList.OfType<PowerPlant>())
            {
                powerPlant.Produce(Warehouse, ref electricity);
            }

            foreach (var production in ProductionList.Where(p => p is not PowerPlant))
            {
                production.Produce(Warehouse, ref electricity);
            }

            AvailableElectricity = electricity;
        }
    }
}