using System;
using ProjectADV16_3.Entities;

namespace ProjectADV16_3.Builders
{
    public class RecipeBuilder
    {
        private Recipe? recipe;

        public RecipeBuilder Create(string name, int duration)
        {
            recipe = new Recipe(name, duration);
            return this;
        }

        public RecipeBuilder Create(int id, string name, int duration)
        {
            recipe = new Recipe(id, name, duration);
            return this;
        }

        public RecipeBuilder AddRequiredResources(ResourceType type, double amount)
        {
            EnsureCreated();
            recipe!.AddRequiredResource(type, amount);
            return this;
        }

        public RecipeBuilder AddReceivedResources(ResourceType type, double amount)
        {
            EnsureCreated();
            recipe!.AddReceivedResource(type, amount);
            return this;
        }

        public Recipe GetResult()
        {
            EnsureCreated();
            Recipe result = recipe!;
            recipe = null;
            return result;
        }

        private void EnsureCreated()
        {
            if (recipe == null)
                throw new InvalidOperationException("Спочатку потрібно викликати метод Create().");
        }
    }
}
