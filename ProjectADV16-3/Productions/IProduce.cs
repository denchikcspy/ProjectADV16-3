using ProjectADV16_3.Entities;

namespace ProjectADV16_3.Productions
{
    public interface IProduce
    {
        bool Produce(Warehouse warehouse, ref double availableElectricity, out string statusMessage);
    }
}
