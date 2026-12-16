using System;

namespace ProjectADV16_3.Entities
{
    public abstract class Entity
    {
        public int Id { get; private set; }
        public string Name { get; private set; }

        protected Entity(string name)
        {
            ValidateName(name);
            Id = 0;
            Name = name.Trim();
        }

        protected Entity(int id, string name)
        {
            if (id <= 0)
                throw new ArgumentException("Id з БД має бути більшим за 0.");

            ValidateName(name);
            Id = id;
            Name = name.Trim();
        }

        internal void SetId(int id)
        {
            if (Id != 0)
                throw new InvalidOperationException("Id вже встановлено і не може бути змінений.");

            if (id <= 0)
                throw new ArgumentException("Id має бути більшим за 0.");

            Id = id;
        }

        public void Rename(string newName)
        {
            ValidateName(newName);
            Name = newName.Trim();
        }

        private static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Назва не може бути порожньою.");
        }
    }
}
