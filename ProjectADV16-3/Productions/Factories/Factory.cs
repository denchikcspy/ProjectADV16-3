namespace ProjectADV16_3.Productions.Factories
{
    public abstract class Factory : Production
    {
        protected Factory(string name, double efficiency = 100.0)
            : base(name, efficiency)
        {
        }

        protected Factory(int id, string name, double efficiency = 100.0)
            : base(id, name, efficiency)
        {
        }
    }
}
