using System;

namespace ProjectADV16_3.Entities
{
    public enum ResourceType
    {
        Electricity,
        Coal,
        IronOre,
        Iron,
        Copper,
        Lead,
        Oil,
        Fuel,
        Plastic,
        Kettle
    }

    public class Resource : Entity
    {
        public decimal Price { get; private set; }
        public ResourceType Type { get; }

        public Resource(string name, decimal price, ResourceType type)
            : base(name)
        {
            ValidatePrice(price);
            Price = price;
            Type = type;
        }

        public Resource(int id, string name, decimal price, ResourceType type)
            : base(id, name)
        {
            ValidatePrice(price);
            Price = price;
            Type = type;
        }

        public void ChangePrice(decimal newPrice)
        {
            ValidatePrice(newPrice);
            Price = newPrice;
        }

        public static string GetDisplayName(ResourceType type)
        {
            switch (type)
            {
                case ResourceType.Electricity: return "Електроенергія";
                case ResourceType.Coal: return "Вугілля";
                case ResourceType.IronOre: return "Залізна руда";
                case ResourceType.Iron: return "Залізо";
                case ResourceType.Copper: return "Мідь";
                case ResourceType.Lead: return "Свинець";
                case ResourceType.Oil: return "Нафта";
                case ResourceType.Fuel: return "Паливо";
                case ResourceType.Plastic: return "Пластик";
                case ResourceType.Kettle: return "Чайник";
                default: return type.ToString();
            }
        }

        public static decimal GetDefaultPrice(ResourceType type)
        {
            switch (type)
            {
                case ResourceType.Electricity: return 2.00m;
                case ResourceType.Coal: return 15.00m;
                case ResourceType.IronOre: return 20.00m;
                case ResourceType.Iron: return 45.00m;
                case ResourceType.Copper: return 60.00m;
                case ResourceType.Lead: return 35.00m;
                case ResourceType.Oil: return 30.00m;
                case ResourceType.Fuel: return 55.00m;
                case ResourceType.Plastic: return 40.00m;
                case ResourceType.Kettle: return 350.00m;
                default: return 0m;
            }
        }

        private static void ValidatePrice(decimal price)
        {
            if (price < 0)
                throw new ArgumentException("Ціна ресурсу не може бути від'ємною.");
        }
    }
}
