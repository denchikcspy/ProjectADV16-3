using System;
using MySqlConnector;
using ProjectADV16_3.Entities;

namespace ProjectADV16_3.Data
{
    public class WarehouseRepository
    {
        private readonly string connectionString;

        public WarehouseRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        private Warehouse CreateObject(MySqlDataReader reader)
        {
            int id = reader.GetInt32("id");
            string name = reader.GetString("name");
            return new Warehouse(id, name);
        }

        public int Create(Warehouse warehouse)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(
                    "INSERT INTO Warehouse (name) VALUES (@name); SELECT LAST_INSERT_ID();",
                    connection))
                {
                    command.Parameters.AddWithValue("@name", warehouse.Name);
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        public Warehouse? GetById(int id)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(
                    "SELECT id, name FROM Warehouse WHERE id = @id;",
                    connection))
                {
                    command.Parameters.AddWithValue("@id", id);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                            return CreateObject(reader);
                    }
                }
            }

            return null;
        }

        public void Delete(int id)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(
                    "DELETE FROM Warehouse WHERE id = @id;",
                    connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
