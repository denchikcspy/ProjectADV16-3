using ProjectADV16_3.Builders;
using ProjectADV16_3.Entities;

namespace ProjectADV16_3.Productions.Mines
{
    public class IronMine : Mine
    {
        public override string ProductionType => "Залізна шахта";

        public IronMine(string name = "Залізна шахта", double efficiency = 100.0)
            : base(name, efficiency)
        {
            InitializeRecipes();
        }

        public IronMine(int id, string name, double efficiency = 100.0)
            : base(id, name, efficiency)
        {
            InitializeRecipes();
        }

        private void InitializeRecipes()
        {
            AddRecipe(
                new RecipeBuilder()
                    .Create(6, "Видобуток залізної руди", 1)
                    .AddRequiredResources(ResourceType.Electricity, 5)
                    .AddReceivedResources(ResourceType.IronOre, 10)
                    .GetResult());

            AddRecipe(
                new RecipeBuilder()
                    .Create(7, "Інтенсивний видобуток руди", 2)
                    .AddRequiredResources(ResourceType.Electricity, 8)
                    .AddReceivedResources(ResourceType.IronOre, 22)
                    .GetResult());
        }
    }
}
