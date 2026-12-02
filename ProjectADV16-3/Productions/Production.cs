using System;
using System.Collections.Generic;
using System.Text;
using ProjectADV16_3.Entities;

namespace ProjectADV16_3.Productions
{
    public abstract class Production
    {
        private static int nextId = 1;
        private double efficiency;

        public int Id { get; set; }
        public string Name { get; set; }

        public double Efficiency
        {
            get => this.efficiency;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Ефективність не може бути від'ємною.");

                this.efficiency = value;
            }
        }

        public List<Recipe> RecipeList { get; set; }
        public Recipe? ActiveRecipe { get; set; }

        protected Production(string name, double efficiency = 100.0)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Назва виробництва не може бути порожньою.");

            Id = nextId++;
            Name = name;
            Efficiency = efficiency;
            RecipeList = new List<Recipe>();
            ActiveRecipe = null;
        }

        public void AddRecipe(Recipe recipe)
        {
            if (recipe == null)
                throw new ArgumentException("Рецепт не може бути null.");

            if (RecipeList.Contains(recipe))
                throw new InvalidOperationException($"Рецепт '{recipe.Name}' вже додано до виробництва '{Name}'.");

            RecipeList.Add(recipe);

            if (ActiveRecipe == null)
                ActiveRecipe = recipe;
        }

        public void SetActiveRecipe(Recipe recipe)
        {
            if (recipe == null)
                throw new ArgumentException("Рецепт не може бути null.");

            if (!RecipeList.Contains(recipe))
                throw new InvalidOperationException($"Рецепт '{recipe.Name}' не належить виробництву '{Name}'.");

            ActiveRecipe = recipe;
        }

        public abstract void Produce(Warehouse warehouse, ref double availableElectricity);

        protected void ExecuteActiveRecipe(Warehouse warehouse, ref double availableElectricity)
        {
            if (warehouse == null)
                throw new ArgumentException("Склад не може бути null.");

            if (ActiveRecipe == null)
                throw new InvalidOperationException($"У виробництва '{Name}' не вибрано активний рецепт.");

           
            foreach (var required in ActiveRecipe.RequiredResourcesList)
            {
                if (required.Key == ResourceType.Electricity)
                {
                    if (availableElectricity < required.Value)
                        throw new InvalidOperationException(
                            $"Виробництво '{Name}': недостатньо електроенергії. Потрібно: {required.Value}, доступно: {availableElectricity}.");
                }
                else if (!warehouse.HasResource(required.Key, required.Value))
                {
                    double current = warehouse.GetResourceAmount(required.Key);
                    throw new InvalidOperationException(
                        $"Виробництво '{Name}': недостатньо ресурсу {required.Key}. Потрібно: {required.Value}, на складі: {current}.");
                }
            }

            
            foreach (var required in ActiveRecipe.RequiredResourcesList)
            {
                if (required.Key == ResourceType.Electricity)
                    availableElectricity -= required.Value;
                else
                    warehouse.TakeResource(required.Key, required.Value);
            }

            
            double multiplier = Efficiency / 100.0;
            foreach (var received in ActiveRecipe.ReceivedResourcesList)
            {
                double producedAmount = received.Value * multiplier;

                if (producedAmount <= 0)
                    continue;

                if (received.Key == ResourceType.Electricity)
                    availableElectricity += producedAmount;
                else
                    warehouse.AddResource(received.Key, producedAmount);
            }
        }
    }
}