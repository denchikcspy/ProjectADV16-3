using ProjectADV16_3.Builders;
using ProjectADV16_3.Entities;

namespace ProjectADV16_3.Productions.Factories
{
    public class ApplianceFactory : Factory
    {
        public override string ProductionType => "Завод побутової техніки";

        public ApplianceFactory(string name = "Завод побутової техніки", double efficiency = 100.0)
            : base(name, efficiency)
        {
            InitializeRecipes();
        }

        public ApplianceFactory(int id, string name, double efficiency = 100.0)
            : base(id, name, efficiency)
        {
            InitializeRecipes();
        }

        private void InitializeRecipes()
        {
            AddRecipe(
                new RecipeBuilder()
                    .Create(10, "Виробництво чайників", 3)
                    .AddRequiredResources(ResourceType.Electricity, 5)
                    .AddRequiredResources(ResourceType.Iron, 2)
                    .AddRequiredResources(ResourceType.Copper, 1)
                    .AddRequiredResources(ResourceType.Plastic, 3)
                    .AddReceivedResources(ResourceType.Kettle, 1)
                    .GetResult());
        }
    }
}
