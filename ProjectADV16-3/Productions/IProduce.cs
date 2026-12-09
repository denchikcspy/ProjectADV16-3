using ProjectADV16_3.Entities;

namespace ProjectADV16_3.Productions
{
    public interface IProduce
    {
        void Produce(Warehouse warehouse, ref double availableElectricity);

        string bar();
    }
}
