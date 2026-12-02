using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectADV16_3.Entities
{
    public class Recipe
    {
        private static int autoInc = 1;

        public int Id { get; set; }
        public string Name { get; set; }
        public Dictionary<ResourceType, double> RequiredResourcesList { get; set; }
        public Dictionary<ResourceType, double> ReceivedResourcesList { get; set; }
        public int Duration { get; set; }

        public Recipe(string name, int duration)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Назва рецепту не може бути порожньою.");

            if (duration <= 0)
                throw new ArgumentException("Тривалість рецепту має бути більшою за 0.");

            Id = autoInc++;
            Name = name;
            Duration = duration;
            RequiredResourcesList = new Dictionary<ResourceType, double>();
            ReceivedResourcesList = new Dictionary<ResourceType, double>();
        }
    }
}