using System;
using System.Collections.Generic;
using System.Text;
using ProjectADV16_3.Builders;
using ProjectADV16_3.Entities;

namespace ProjectADV16_3.Productions.Mines
{
    public class CoalMine : Mine
    {
        public CoalMine(string name = "Вугільна шахта", double efficiency = 100.0)
            : base(name, efficiency)
        {
            this.AddRecipe(
                new RecipeBuilder()
                    .Create("Видобуток вугілля", 1)
                    .AddRequiredResources(ResourceType.Electricity, 3)
                    .AddReceivedResources(ResourceType.Coal, 10)
                    .GetResult());
        }

        public override void Produce(Warehouse warehouse, ref double availableElectricity)
        {
            ExecuteActiveRecipe(warehouse, ref availableElectricity);
        }
    }
}