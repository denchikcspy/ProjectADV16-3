using System;
using System.Collections.Generic;
using MySqlConnector;
using ProjectADV16_3.Productions;
using ProjectADV16_3.Productions.Factories;
using ProjectADV16_3.Productions.Mines;

namespace ProjectADV16_3.Data
{
    public class ProductionRepository
    {
        private readonly string connectionString;

        public ProductionRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        private Production CreateObject(MySqlDataReader reader)
        {
            int id = reader.GetInt32("id");
            string name = reader.GetString("name");
            string type = reader.GetString("production_type");
            double efficiency = reader.GetDouble("efficiency");
            int daysPassed = reader.GetInt32("days_passed");

            int activeRecipeOrdinal = reader.GetOrdinal("active_recipe_id");
            int? activeRecipeId = null;
            if (!reader.IsDBNull(activeRecipeOrdinal))
                activeRecipeId = reader.GetInt32(activeRecipeOrdinal);

            Production production;
            switch (type)
            {
                case "PowerPlant":
                    production = new PowerPlant(id, name, efficiency);
                    break;
                case "CoalMine":
                    production = new CoalMine(id, name, efficiency);
                    break;
                case "IronMine":
                    production = new IronMine(id, name, efficiency);
                    break;
                case "OilWell":
                    production = new OilWell(id, name, efficiency);
                    break;
                case "SteelPlant":
                    production = new SteelPlant(id, name, efficiency);
                    break;
                case "OilRefinery":
                    production = new OilRefinery(id, name, efficiency);
                    break;
                case "ApplianceFactory":
                    production = new ApplianceFactory(id, name, efficiency);
                    break;
                default:
                    throw new InvalidOperationException("Невідомий тип виробництва у БД: " + type);
            }

            production.RestoreActiveRecipe(activeRecipeId);
            production.RestoreProgress(daysPassed);
            return production;
        }

        public int Create(int concernId, Production production)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(
                    @"INSERT INTO Production (name, production_type, efficiency, active_recipe_id, days_passed, concern_id)
                      VALUES (@name, @type, @efficiency, @recipeId, @daysPassed, @concernId);
                      SELECT LAST_INSERT_ID();",
                    connection))
                {
                    command.Parameters.AddWithValue("@name", production.Name);
                    command.Parameters.AddWithValue("@type", production.GetType().Name);
                    command.Parameters.AddWithValue("@efficiency", production.Efficiency);

                    if (production.ActiveRecipe != null)
                        command.Parameters.AddWithValue("@recipeId", production.ActiveRecipe.Id);
                    else
                        command.Parameters.AddWithValue("@recipeId", DBNull.Value);

                    command.Parameters.AddWithValue("@daysPassed", production.DaysPassed);
                    command.Parameters.AddWithValue("@concernId", concernId);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        public List<Production> GetByConcernId(int concernId)
        {
            List<Production> productions = new List<Production>();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(
                    @"SELECT id, name, production_type, efficiency, active_recipe_id, days_passed
                      FROM Production
                      WHERE concern_id = @concernId
                      ORDER BY id;",
                    connection))
                {
                    command.Parameters.AddWithValue("@concernId", concernId);

                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            productions.Add(CreateObject(reader));
                        }
                    }
                }
            }

            return productions;
        }

        public void Update(Production production)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(
                    @"UPDATE Production
                      SET name = @name,
                          efficiency = @efficiency,
                          active_recipe_id = @recipeId,
                          days_passed = @daysPassed
                      WHERE id = @id;",
                    connection))
                {
                    command.Parameters.AddWithValue("@name", production.Name);
                    command.Parameters.AddWithValue("@efficiency", production.Efficiency);

                    if (production.ActiveRecipe != null)
                        command.Parameters.AddWithValue("@recipeId", production.ActiveRecipe.Id);
                    else
                        command.Parameters.AddWithValue("@recipeId", DBNull.Value);

                    command.Parameters.AddWithValue("@daysPassed", production.DaysPassed);
                    command.Parameters.AddWithValue("@id", production.Id);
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
                    "DELETE FROM Production WHERE id = @id;",
                    connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
