using System;
using System.Collections.Generic;
using MySqlConnector;
using ProjectADV16_3.Entities;

namespace ProjectADV16_3.Data
{
    public class ResourceRepository
    {
        private readonly string connectionString;

        public ResourceRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        private int GetResourceTypeId(MySqlConnection connection, ResourceType type)
        {
            using (MySqlCommand command = new MySqlCommand(
                "SELECT id FROM ResourceType WHERE type = @type;",
                connection))
            {
                command.Parameters.AddWithValue("@type", type.ToString());
                object? result = command.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                    throw new InvalidOperationException("Тип ресурсу не знайдено в таблиці ResourceType: " + type);

                return Convert.ToInt32(result);
            }
        }

        public void SaveOrUpdate(int warehouseId, ResourceType type, double count)
        {
            if (type == ResourceType.Electricity)
                return;

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                int resourceTypeId = GetResourceTypeId(connection, type);
                decimal price = Resource.GetDefaultPrice(type);

                using (MySqlCommand command = new MySqlCommand(
                    @"INSERT INTO Resource (warehouse_id, resource_type_id, price, count)
                      VALUES (@warehouseId, @resourceTypeId, @price, @count)
                      ON DUPLICATE KEY UPDATE price = @price, count = @count;",
                    connection))
                {
                    command.Parameters.AddWithValue("@warehouseId", warehouseId);
                    command.Parameters.AddWithValue("@resourceTypeId", resourceTypeId);
                    command.Parameters.AddWithValue("@price", price);
                    command.Parameters.AddWithValue("@count", count);
                    command.ExecuteNonQuery();
                }
            }
        }

        public Dictionary<ResourceType, double> GetByWarehouseId(int warehouseId)
        {
            Dictionary<ResourceType, double> resources = new Dictionary<ResourceType, double>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(
                    @"SELECT rt.type, r.count
                      FROM Resource r
                      INNER JOIN ResourceType rt ON r.resource_type_id = rt.id
                      WHERE r.warehouse_id = @warehouseId;",
                    connection))
                {
                    command.Parameters.AddWithValue("@warehouseId", warehouseId);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string typeText = reader.GetString("type");
                            double count = reader.GetDouble("count");

                            if (Enum.TryParse<ResourceType>(typeText, true, out ResourceType parsed) &&
                                parsed != ResourceType.Electricity)
                            {
                                resources[parsed] = count;
                            }
                        }
                    }
                }
            }

            return resources;
        }
    }
}
