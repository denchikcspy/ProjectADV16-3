using ProjectADV16_3.Builders;
using ProjectADV16_3.Entities;

namespace ProjectADV16_3.Productions
{
    public class PowerPlant : Production
    {
        public override string ProductionType => "Електростанція";
        public override bool IsEnergyProducer => true;

        public PowerPlant(string name = "Електростанція", double efficiency = 100.0)
            : base(name, efficiency)
        {
            InitializeRecipes();
        }

        public PowerPlant(int id, string name, double efficiency = 100.0)
            : base(id, name, efficiency)
        {
            InitializeRecipes();
        }

        private void InitializeRecipes()
        {
            AddRecipe(
                new RecipeBuilder()
                    .Create(1, "Генерація на вугіллі", 1)
                    .AddRequiredResources(ResourceType.Coal, 1)
                    .AddReceivedResources(ResourceType.Electricity, 10)
                    .GetResult());

            AddRecipe(
                new RecipeBuilder()
                    .Create(2, "Генерація на паливі", 1)
                    .AddRequiredResources(ResourceType.Fuel, 1)
                    .AddReceivedResources(ResourceType.Electricity, 15)
                    .GetResult());
        }
    }
}
