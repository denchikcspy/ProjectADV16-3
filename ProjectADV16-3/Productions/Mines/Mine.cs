namespace ProjectADV16_3.Productions.Mines
{
    public abstract class Mine : Production
    {
        protected Mine(string name, double efficiency = 100.0)
            : base(name, efficiency)
        {
        }

        protected Mine(int id, string name, double efficiency = 100.0)
            : base(id, name, efficiency)
        {
        }
    }
}
