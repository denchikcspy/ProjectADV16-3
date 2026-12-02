using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectADV16_3.Entities
{
    public class Warehouse
    {
        private static int autoInc = 1;

        public int Id { get; set; }
        public Dictionary<ResourceType, double> ResourceList { get; set; }

        public Warehouse()
        {
            Id = autoInc++;
            ResourceList = new Dictionary<ResourceType, double>();
        }

        public bool HasResource(ResourceType resourceType, double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Кількість для перевірки має бути більшою за 0.");

            return ResourceList.ContainsKey(resourceType) && ResourceList[resourceType] >= amount;
        }

        public double GetResourceAmount(ResourceType resourceType)
        {
            return ResourceList.ContainsKey(resourceType) ? ResourceList[resourceType] : 0;
        }

        public void AddResource(ResourceType resourceType, double amount)
        {
            if (resourceType == ResourceType.Electricity)
                throw new InvalidOperationException("Електроенергію не можна зберігати на складі.");

            if (amount <= 0)
                throw new ArgumentException("Кількість ресурсу для додавання має бути більшою за 0.");

            if (ResourceList.ContainsKey(resourceType))
                ResourceList[resourceType] += amount;
            else
                ResourceList[resourceType] = amount;
        }

        public void TakeResource(ResourceType resourceType, double amount)
        {
            if (resourceType == ResourceType.Electricity)
                throw new InvalidOperationException("Електроенергія не зберігається на складі.");

            if (amount <= 0)
                throw new ArgumentException("Кількість ресурсу для списання має бути більшою за 0.");

            if (!HasResource(resourceType, amount))
            {
                double current = GetResourceAmount(resourceType);
                throw new InvalidOperationException(
                    $"Недостатньо ресурсу {resourceType} на складі. Потрібно: {amount}, в наявності: {current}.");
            }

            ResourceList[resourceType] -= amount;
        }
    }
}