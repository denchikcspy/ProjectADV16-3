using System;
using System.Collections.Generic;
using System.Text;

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

    public class Resource
    {
        private static int autoInc = 1;

        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public ResourceType Type { get; set; }

        public Resource(string name, decimal price, ResourceType type)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Назва ресурсу не може бути порожньою.");

            if (price < 0)
                throw new ArgumentException("Ціна ресурсу не може бути від'ємною.");

            Id = autoInc++;
            Name = name;
            Price = price;
            Type = type;
        }
    }
}