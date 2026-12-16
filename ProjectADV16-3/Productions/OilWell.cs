using ProjectADV16_3.Builders;
using ProjectADV16_3.Entities;

namespace ProjectADV16_3.Productions
{
    public class OilWell : Production
    {
        public override string ProductionType => "Нафтова свердловина";

        public OilWell(string name = "Нафтова свердловина", double efficiency = 100.0)
            : base(name, efficiency)
        {
            InitializeRecipes();
        }

        public OilWell(int id, string name, double efficiency = 100.0)
            : base(id, name, efficiency)
        {
            InitializeRecipes();
        }

        private void InitializeRecipes()
        {
            AddRecipe(
                new RecipeBuilder()
                    .Create(3, "Видобуток нафти", 1)
                    .AddRequiredResources(ResourceType.Electricity, 3)
                    .AddReceivedResources(ResourceType.Oil, 5)
                    .GetResult());
        }
    }
}
