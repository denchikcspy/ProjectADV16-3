using System;
using System.Collections.Generic;
using System.Text;
using ProjectADV16_3.Builders;
using ProjectADV16_3.Entities;

namespace ProjectADV16_3.Productions
{
    public class OilWell : Production
    {
        public OilWell(string name = "Нафтова свердловина", double efficiency = 100.0)
            : base(name, efficiency)
        {
            this.AddRecipe(
                new RecipeBuilder()
                    .Create("Видобуток нафти", 1)
                    .AddRequiredResources(ResourceType.Electricity, 3)
                    .AddReceivedResources(ResourceType.Oil, 5)
                    .GetResult());
        }

        public override void Produce(Warehouse warehouse, ref double availableElectricity)
        {
            ExecuteActiveRecipe(warehouse, ref availableElectricity);
        }
    }
}