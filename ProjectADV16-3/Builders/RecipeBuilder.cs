using System;
using System.Collections.Generic;
using System.Text;
using ProjectADV16_3.Entities;

namespace ProjectADV16_3.Builders
{
    public class RecipeBuilder
    {
        private Recipe? recipe = null;

        public RecipeBuilder Create(string name, int duration)
        {
            recipe = new Recipe(name, duration);
            return this;
        }

        public RecipeBuilder AddRequiredResources(ResourceType type, double amount)
        {
            if (recipe == null)
                throw new InvalidOperationException("Спочатку потрібно викликати метод Create().");

            if (amount <= 0)
                throw new ArgumentException("Кількість вхідного ресурсу має бути більшою за 0.");

            if (!recipe.RequiredResourcesList.ContainsKey(type))
                recipe.RequiredResourcesList.Add(type, amount);

            return this;
        }

        public RecipeBuilder AddReceivedResources(ResourceType type, double amount)
        {
            if (recipe == null)
                throw new InvalidOperationException("Спочатку потрібно викликати метод Create().");

            if (amount <= 0)
                throw new ArgumentException("Кількість вихідного ресурсу має бути більшою за 0.");

            if (!recipe.ReceivedResourcesList.ContainsKey(type))
                recipe.ReceivedResourcesList.Add(type, amount);

            return this;
        }

        public Recipe GetResult()
        {
            if (recipe == null)
                throw new InvalidOperationException("Спочатку потрібно викликати метод Create().");

            Recipe result = recipe;
            recipe = null;
            return result;
        }
    }
}