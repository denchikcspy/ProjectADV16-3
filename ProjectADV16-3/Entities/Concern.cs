using System;
using System.Collections.Generic;
using System.Linq;
using ProjectADV16_3.Productions;

namespace ProjectADV16_3.Entities
{
    public class Concern : Entity
    {
        private readonly List<Production> productions;

        public IReadOnlyList<Production> ProductionList => productions;
        public Warehouse Warehouse { get; }
        public double GeneratedElectricity { get; private set; }
        public double AvailableElectricity { get; private set; }
        public int CurrentDay { get; private set; }

        public Concern(string name, Warehouse warehouse)
            : base(name)
        {
            if (warehouse == null)
                throw new ArgumentException("Склад не може бути null.");

            Warehouse = warehouse;
            productions = new List<Production>();
            GeneratedElectricity = 0;
            AvailableElectricity = 0;
            CurrentDay = 0;
        }

        public Concern(int id, string name, Warehouse warehouse)
            : base(id, name)
        {
            if (warehouse == null)
                throw new ArgumentException("Склад не може бути null.");

            Warehouse = warehouse;
            productions = new List<Production>();
            GeneratedElectricity = 0;
            AvailableElectricity = 0;
            CurrentDay = 0;
        }

        public void AddProduction(Production production)
        {
            if (production == null)
                throw new ArgumentException("Виробництво не може бути null.");

            productions.Add(production);
        }

        public bool RemoveProduction(Production production)
        {
            if (production == null)
                throw new ArgumentException("Виробництво не може бути null.");

            return productions.Remove(production);
        }

        internal void RestoreState(int currentDay, double generatedElectricity, double availableElectricity)
        {
            CurrentDay = currentDay < 0 ? 0 : currentDay;
            GeneratedElectricity = Math.Round(generatedElectricity, 4);
            AvailableElectricity = Math.Round(availableElectricity, 4);
        }

        public List<string> RunDay()
        {
            CurrentDay++;
            double electricity = 0;
            List<string> logs = new List<string>();

            foreach (var producer in productions.Where(p => p.IsEnergyProducer))
            {
                producer.Produce(Warehouse, ref electricity, out string message);
                logs.Add($"[День {CurrentDay}] {message}");
            }

            GeneratedElectricity = Math.Round(electricity, 4);

            foreach (var consumer in productions.Where(p => !p.IsEnergyProducer))
            {
                consumer.Produce(Warehouse, ref electricity, out string message);
                logs.Add($"[День {CurrentDay}] {message}");
            }

            AvailableElectricity = Math.Round(electricity, 4);
            return logs;
        }

        public List<string> RunDays(int days)
        {
            if (days <= 0)
                throw new ArgumentException("Кількість днів має бути більшою за 0.");

            List<string> allLogs = new List<string>();
            for (int i = 0; i < days; i++)
            {
                allLogs.AddRange(RunDay());
            }

            return allLogs;
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
