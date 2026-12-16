using ProjectADV16_3.Builders;
using ProjectADV16_3.Entities;

namespace ProjectADV16_3.Productions.Mines
{
    public class CoalMine : Mine
    {
        public override string ProductionType => "Вугільна шахта";

        public CoalMine(string name = "Вугільна шахта", double efficiency = 100.0)
            : base(name, efficiency)
        {
            InitializeRecipes();
        }

        public CoalMine(int id, string name, double efficiency = 100.0)
            : base(id, name, efficiency)
        {
            InitializeRecipes();
        }

        private void InitializeRecipes()
        {
            AddRecipe(
                new RecipeBuilder()
                    .Create(4, "Видобуток вугілля", 1)
                    .AddRequiredResources(ResourceType.Electricity, 3)
                    .AddReceivedResources(ResourceType.Coal, 10)
                    .GetResult());

            AddRecipe(
                new RecipeBuilder()
                    .Create(5, "Глибокий видобуток вугілля", 2)
                    .AddRequiredResources(ResourceType.Electricity, 5)
                    .AddReceivedResources(ResourceType.Coal, 22)
                    .GetResult());
        }
    }
}
