using System;
using System.Collections.Generic;
using System.Text;
using ProjectADV16_3.Builders;
using ProjectADV16_3.Entities;

namespace ProjectADV16_3.Productions
{
    public class PowerPlant : Production, IProduce
    {
        public PowerPlant(string name = "Електростанція", double efficiency = 100.0)
            : base(name, efficiency)
        {
            this.AddRecipe(
                new RecipeBuilder()
                    .Create("Генерація електроенергії", 1)
                    .AddRequiredResources(ResourceType.Coal, 1)
                    .AddReceivedResources(ResourceType.Electricity, 10)
                    .GetResult());
        }

        public override void Produce(Warehouse warehouse, ref double availableElectricity)
        {
            ExecuteActiveRecipe(warehouse, ref availableElectricity);
        }

        public void foo(IProduce obj)
        {
        }

        public string bar()
        {
            return "bar";
        }
    }
}