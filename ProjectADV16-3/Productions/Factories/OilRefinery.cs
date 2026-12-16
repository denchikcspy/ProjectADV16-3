using ProjectADV16_3.Builders;
using ProjectADV16_3.Entities;

namespace ProjectADV16_3.Productions.Factories
{
    public class OilRefinery : Factory
    {
        public override string ProductionType => "Нафтопереробний завод";

        public OilRefinery(string name = "Нафтопереробний завод", double efficiency = 100.0)
            : base(name, efficiency)
        {
            InitializeRecipes();
        }

        public OilRefinery(int id, string name, double efficiency = 100.0)
            : base(id, name, efficiency)
        {
            InitializeRecipes();
        }

        private void InitializeRecipes()
        {
            AddRecipe(
                new RecipeBuilder()
                    .Create(9, "Переробка нафти", 2)
                    .AddRequiredResources(ResourceType.Oil, 12)
                    .AddRequiredResources(ResourceType.Electricity, 10)
                    .AddReceivedResources(ResourceType.Fuel, 8)
                    .AddReceivedResources(ResourceType.Plastic, 2)
                    .GetResult());
        }
    }
}
