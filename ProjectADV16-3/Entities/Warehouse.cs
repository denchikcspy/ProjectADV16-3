using System;
using System.Collections.Generic;

namespace ProjectADV16_3.Entities
{
    public class Warehouse : Entity
    {
        private readonly Dictionary<ResourceType, double> resources;

        public IReadOnlyDictionary<ResourceType, double> ResourceList => resources;

        public Warehouse(string name = "Головний склад")
            : base(name)
        {
            resources = new Dictionary<ResourceType, double>();
        }

        public Warehouse(int id, string name = "Головний склад")
            : base(id, name)
        {
            resources = new Dictionary<ResourceType, double>();
        }

        public bool HasResource(ResourceType resourceType, double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Кількість для перевірки має бути більшою за 0.");

            if (resourceType == ResourceType.Electricity)
                return false;

            return resources.ContainsKey(resourceType) && resources[resourceType] >= amount;
        }

        public double GetResourceAmount(ResourceType resourceType)
        {
            if (resourceType == ResourceType.Electricity)
                return 0;

            return resources.ContainsKey(resourceType) ? resources[resourceType] : 0;
        }

        public decimal GetTotalValue()
        {
            decimal total = 0m;
            foreach (var item in resources)
            {
                total += (decimal)item.Value * Resource.GetDefaultPrice(item.Key);
            }

            return Math.Round(total, 2);
        }

        public void AddResource(ResourceType resourceType, double amount)
        {
            ValidateStorageResource(resourceType);

            if (amount <= 0)
                throw new ArgumentException("Кількість ресурсу для додавання має бути більшою за 0.");

            if (resources.ContainsKey(resourceType))
                resources[resourceType] = Math.Round(resources[resourceType] + amount, 4);
            else
                resources[resourceType] = Math.Round(amount, 4);
        }

        public void TakeResource(ResourceType resourceType, double amount)
        {
            ValidateStorageResource(resourceType);

            if (amount <= 0)
                throw new ArgumentException("Кількість ресурсу для списання має бути більшою за 0.");

            if (!HasResource(resourceType, amount))
            {
                double current = GetResourceAmount(resourceType);
                throw new InvalidOperationException(
                    $"Недостатньо ресурсу '{Resource.GetDisplayName(resourceType)}'. Потрібно: {amount:0.##}, на складі: {current:0.##}.");
            }

            resources[resourceType] = Math.Round(resources[resourceType] - amount, 4);
        }

        internal void RestoreResource(ResourceType resourceType, double amount)
        {
            ValidateStorageResource(resourceType);

            if (amount < 0)
                throw new ArgumentException("Кількість ресурсу з БД не може бути від'ємною.");

            resources[resourceType] = Math.Round(amount, 4);
        }

        private static void ValidateStorageResource(ResourceType resourceType)
        {
            if (resourceType == ResourceType.Electricity)
                throw new InvalidOperationException("Електроенергія не зберігається на складі.");
        }
    }
}
