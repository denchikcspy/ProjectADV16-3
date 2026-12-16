using System;
using System.Collections.Generic;

namespace ProjectADV16_3.Entities
{
    public class Recipe : Entity
    {
        private readonly Dictionary<ResourceType, double> requiredResources;
        private readonly Dictionary<ResourceType, double> receivedResources;

        public IReadOnlyDictionary<ResourceType, double> RequiredResourcesList => requiredResources;
        public IReadOnlyDictionary<ResourceType, double> ReceivedResourcesList => receivedResources;
        public int Duration { get; }

        public Recipe(string name, int duration)
            : base(name)
        {
            ValidateDuration(duration);
            Duration = duration;
            requiredResources = new Dictionary<ResourceType, double>();
            receivedResources = new Dictionary<ResourceType, double>();
        }

        public Recipe(int id, string name, int duration)
            : base(id, name)
        {
            ValidateDuration(duration);
            Duration = duration;
            requiredResources = new Dictionary<ResourceType, double>();
            receivedResources = new Dictionary<ResourceType, double>();
        }

        internal void AddRequiredResource(ResourceType type, double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Кількість вхідного ресурсу має бути більшою за 0.");

            if (requiredResources.ContainsKey(type))
                throw new InvalidOperationException($"Ресурс {Resource.GetDisplayName(type)} вже є у вхідних ресурсах рецепту.");

            requiredResources.Add(type, amount);
        }

        internal void AddReceivedResource(ResourceType type, double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Кількість вихідного ресурсу має бути більшою за 0.");

            if (receivedResources.ContainsKey(type))
                throw new InvalidOperationException($"Ресурс {Resource.GetDisplayName(type)} вже є у вихідних ресурсах рецепту.");

            receivedResources.Add(type, amount);
        }

        public override string ToString()
        {
            return $"{Name} ({Duration} дн.)";
        }

        private static void ValidateDuration(int duration)
        {
            if (duration <= 0)
                throw new ArgumentException("Тривалість рецепту має бути більшою за 0.");
        }
    }
}
