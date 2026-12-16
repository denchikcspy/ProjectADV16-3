using System;
using System.Collections.Generic;
using MySqlConnector;
using ProjectADV16_3.Entities;

namespace ProjectADV16_3.Data
{
    public class ConcernRepository
    {
        private readonly string connectionString;

        public ConcernRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        private Concern CreateObject(MySqlDataReader reader)
        {
            int warehouseId = reader.GetInt32("warehouse_id");
            string warehouseName = reader.GetString("warehouse_name");
            Warehouse warehouse = new Warehouse(warehouseId, warehouseName);

            int concernId = reader.GetInt32("concern_id");
            string concernName = reader.GetString("concern_name");
            Concern concern = new Concern(concernId, concernName, warehouse);

            concern.RestoreState(
                reader.GetInt32("current_day"),
                reader.GetDouble("generated_electricity"),
                reader.GetDouble("available_electricity"));

            return concern;
        }

        public int Create(Concern concern, int warehouseId)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(
                    @"INSERT INTO Concern (name, available_electricity, generated_electricity, current_day, warehouse_id)
                      VALUES (@name, @available, @generated, @day, @warehouseId);
                      SELECT LAST_INSERT_ID();",
                    connection))
                {
                    command.Parameters.AddWithValue("@name", concern.Name);
                    command.Parameters.AddWithValue("@available", concern.AvailableElectricity);
                    command.Parameters.AddWithValue("@generated", concern.GeneratedElectricity);
                    command.Parameters.AddWithValue("@day", concern.CurrentDay);
                    command.Parameters.AddWithValue("@warehouseId", warehouseId);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        public List<Concern> GetAll()
        {
            List<Concern> concerns = new List<Concern>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(
                    @"SELECT c.id AS concern_id,
                             c.name AS concern_name,
                             c.available_electricity,
                             c.generated_electricity,
                             c.current_day,
                             w.id AS warehouse_id,
                             w.name AS warehouse_name
                      FROM Concern c
                      INNER JOIN Warehouse w ON c.warehouse_id = w.id
                      ORDER BY c.id;",
                    connection))
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        concerns.Add(CreateObject(reader));
                    }
                }
            }

            return concerns;
        }

        public void UpdateState(Concern concern)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(
                    @"UPDATE Concern
                      SET name = @name,
                          available_electricity = @available,
                          generated_electricity = @generated,
                          current_day = @day
                      WHERE id = @id;",
                    connection))
                {
                    command.Parameters.AddWithValue("@name", concern.Name);
                    command.Parameters.AddWithValue("@available", concern.AvailableElectricity);
                    command.Parameters.AddWithValue("@generated", concern.GeneratedElectricity);
                    command.Parameters.AddWithValue("@day", concern.CurrentDay);
                    command.Parameters.AddWithValue("@id", concern.Id);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(
                    "DELETE FROM Concern WHERE id = @id;",
                    connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
