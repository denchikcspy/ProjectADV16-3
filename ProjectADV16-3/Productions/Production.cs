using System;
using System.Collections.Generic;
using System.Linq;
using ProjectADV16_3.Entities;

namespace ProjectADV16_3.Productions
{
    public abstract class Production : Entity, IProduce
    {
        private readonly List<Recipe> recipes;

        public abstract string ProductionType { get; }
        public virtual bool IsEnergyProducer => false;

        public double Efficiency { get; private set; }
        public IReadOnlyList<Recipe> RecipeList => recipes;
        public Recipe? ActiveRecipe { get; private set; }
        public int DaysPassed { get; private set; }
        public string LastStatus { get; protected set; }

        protected Production(string name, double efficiency = 100.0)
            : base(name)
        {
            ValidateEfficiency(efficiency);
            Efficiency = efficiency;
            recipes = new List<Recipe>();
            ActiveRecipe = null;
            DaysPassed = 0;
            LastStatus = "Очікування";
        }

        protected Production(int id, string name, double efficiency = 100.0)
            : base(id, name)
        {
            ValidateEfficiency(efficiency);
            Efficiency = efficiency;
            recipes = new List<Recipe>();
            ActiveRecipe = null;
            DaysPassed = 0;
            LastStatus = "Очікування";
        }

        public void SetEfficiency(double value)
        {
            ValidateEfficiency(value);
            Efficiency = value;
        }

        public void AddRecipe(Recipe recipe)
        {
            if (recipe == null)
                throw new ArgumentException("Рецепт не може бути null.");

            if (recipes.Contains(recipe))
                throw new InvalidOperationException($"Рецепт '{recipe.Name}' вже додано до '{Name}'.");

            recipes.Add(recipe);

            if (ActiveRecipe == null)
                ActiveRecipe = recipe;
        }

        public void SetActiveRecipe(Recipe recipe)
        {
            if (recipe == null)
                throw new ArgumentException("Рецепт не може бути null.");

            if (!recipes.Contains(recipe))
                throw new InvalidOperationException($"Рецепт '{recipe.Name}' не належить виробництву '{Name}'.");

            if (ActiveRecipe != recipe)
            {
                ActiveRecipe = recipe;
                DaysPassed = 0;
            }
        }

        internal void RestoreProgress(int daysPassed)
        {
            if (daysPassed < 0)
                throw new ArgumentException("Кількість днів не може бути від'ємною.");

            DaysPassed = daysPassed;
        }

        internal void RestoreActiveRecipe(int? recipeId)
        {
            if (!recipeId.HasValue)
                return;

            Recipe? found = recipes.FirstOrDefault(r => r.Id == recipeId.Value);
            if (found != null)
                ActiveRecipe = found;
        }

        public virtual bool Produce(Warehouse warehouse, ref double availableElectricity, out string statusMessage)
        {
            if (warehouse == null)
                throw new ArgumentException("Склад не може бути null.");

            if (ActiveRecipe == null)
            {
                LastStatus = "Немає активного рецепту";
                statusMessage = $"{Name}: {LastStatus}.";
                return false;
            }

            if (Efficiency == 0)
            {
                LastStatus = "Зупинено (0%)";
                statusMessage = $"{Name}: {LastStatus}.";
                return false;
            }

            if (DaysPassed < ActiveRecipe.Duration)
                DaysPassed++;

            if (DaysPassed < ActiveRecipe.Duration)
            {
                LastStatus = $"Цикл ({DaysPassed}/{ActiveRecipe.Duration})";
                statusMessage = $"{Name}: {LastStatus}.";
                return true;
            }

            foreach (var required in ActiveRecipe.RequiredResourcesList)
            {
                if (required.Key == ResourceType.Electricity)
                {
                    if (availableElectricity < required.Value)
                    {
                        LastStatus = $"Простій: мало {Resource.GetDisplayName(ResourceType.Electricity)} ({availableElectricity:0.##}/{required.Value:0.##})";
                        statusMessage = $"{Name}: {LastStatus}.";
                        return false;
                    }
                }
                else if (!warehouse.HasResource(required.Key, required.Value))
                {
                    double current = warehouse.GetResourceAmount(required.Key);
                    LastStatus = $"Простій: мало {Resource.GetDisplayName(required.Key)} ({current:0.##}/{required.Value:0.##})";
                    statusMessage = $"{Name}: {LastStatus}.";
                    return false;
                }
            }

            foreach (var required in ActiveRecipe.RequiredResourcesList)
            {
                if (required.Key == ResourceType.Electricity)
                    availableElectricity = Math.Round(availableElectricity - required.Value, 4);
                else
                    warehouse.TakeResource(required.Key, required.Value);
            }

            double multiplier = Efficiency / 100.0;
            foreach (var received in ActiveRecipe.ReceivedResourcesList)
            {
                double producedAmount = Math.Round(received.Value * multiplier, 4);
                if (producedAmount <= 0)
                    continue;

                if (received.Key == ResourceType.Electricity)
                    availableElectricity = Math.Round(availableElectricity + producedAmount, 4);
                else
                    warehouse.AddResource(received.Key, producedAmount);
            }

            DaysPassed = 0;
            LastStatus = "Працює";
            statusMessage = $"{Name}: виконано '{ActiveRecipe.Name}'.";
            return true;
        }

        private static void ValidateEfficiency(double value)
        {
            if (value < 0)
                throw new ArgumentException("Ефективність не може бути від'ємною.");
        }
    }
}
