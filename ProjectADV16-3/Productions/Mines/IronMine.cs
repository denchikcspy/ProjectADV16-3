using System;
using System.Collections.Generic;
using System.Text;
using ProjectADV16_3.Builders;
using ProjectADV16_3.Entities;

namespace ProjectADV16_3.Productions.Mines
{
    public class IronMine : Mine
    {
        public IronMine(string name = "Залізна шахта", double efficiency = 100.0)
            : base(name, efficiency)
        {
            this.AddRecipe(
                new RecipeBuilder()
                    .Create("Видобуток залізної руди", 1)
                    .AddRequiredResources(ResourceType.Electricity, 5)
                    .AddReceivedResources(ResourceType.IronOre, 10)
                    .GetResult());
        }

        public override void Produce(Warehouse warehouse, ref double availableElectricity)
        {
            ExecuteActiveRecipe(warehouse, ref availableElectricity);
        }
    }
}