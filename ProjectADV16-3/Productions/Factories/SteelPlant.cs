using ProjectADV16_3.Builders;
using ProjectADV16_3.Entities;

namespace ProjectADV16_3.Productions.Factories
{
    public class SteelPlant : Factory
    {
        public override string ProductionType => "Сталеливарний завод";

        public SteelPlant(string name = "Сталеливарний завод", double efficiency = 100.0)
            : base(name, efficiency)
        {
            InitializeRecipes();
        }

        public SteelPlant(int id, string name, double efficiency = 100.0)
            : base(id, name, efficiency)
        {
            InitializeRecipes();
        }

        private void InitializeRecipes()
        {
            AddRecipe(
                new RecipeBuilder()
                    .Create(8, "Виплавка металів з руди", 2)
                    .AddRequiredResources(ResourceType.IronOre, 10)
                    .AddRequiredResources(ResourceType.Electricity, 10)
                    .AddReceivedResources(ResourceType.Iron, 8)
                    .AddReceivedResources(ResourceType.Copper, 1)
                    .AddReceivedResources(ResourceType.Lead, 1)
                    .GetResult());
        }
    }
}
