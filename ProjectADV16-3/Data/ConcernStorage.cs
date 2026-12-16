using System;
using System.Collections.Generic;
using MySqlConnector;
using ProjectADV16_3.Entities;
using ProjectADV16_3.Productions;

namespace ProjectADV16_3.Data
{
    public class ConcernStorage
    {
        private const string DefaultConnectionString =
            "Server=localhost;Port=3307;Database=concern_db;Uid=root;Pwd=root;CharSet=utf8mb4;AllowPublicKeyRetrieval=True;";

        private readonly string connectionString;
        private readonly WarehouseRepository warehouseRepo;
        private readonly ConcernRepository concernRepo;
        private readonly ProductionRepository productionRepo;
        private readonly ResourceRepository resourceRepo;

        public ConcernStorage()
            : this(DefaultConnectionString)
        {
        }

        public ConcernStorage(string connectionString)
        {
            this.connectionString = connectionString;
            warehouseRepo = new WarehouseRepository(connectionString);
            concernRepo = new ConcernRepository(connectionString);
            productionRepo = new ProductionRepository(connectionString);
            resourceRepo = new ResourceRepository(connectionString);
        }

        public void TestConnection()
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
            }
        }

        public List<Concern> LoadAllConcerns()
        {
            List<Concern> concerns = concernRepo.GetAll();

            foreach (Concern concern in concerns)
            {
                List<Production> productions = productionRepo.GetByConcernId(concern.Id);
                foreach (Production production in productions)
                {
                    concern.AddProduction(production);
                }

                Dictionary<ResourceType, double> resources = resourceRepo.GetByWarehouseId(concern.Warehouse.Id);
                foreach (var item in resources)
                {
                    concern.Warehouse.RestoreResource(item.Key, item.Value);
                }
            }

            return concerns;
        }

        public void CreateConcern(Concern concern)
        {
            if (concern == null)
                throw new ArgumentException("Концерн не може бути null.");

            if (concern.Id != 0)
                throw new InvalidOperationException("Концерн вже збережений у БД.");

            int warehouseId = warehouseRepo.Create(concern.Warehouse);
            int concernId = 0;
            List<int> productionIds = new List<int>();

            try
            {
                concernId = concernRepo.Create(concern, warehouseId);

                foreach (Production production in concern.ProductionList)
                {
                    int productionId = productionRepo.Create(concernId, production);
                    productionIds.Add(productionId);
                }

                foreach (var item in concern.Warehouse.ResourceList)
                {
                    resourceRepo.SaveOrUpdate(warehouseId, item.Key, item.Value);
                }
            }
            catch
            {
                if (concernId > 0)
                    concernRepo.Delete(concernId);

                warehouseRepo.Delete(warehouseId);
                throw;
            }

            concern.Warehouse.SetId(warehouseId);
            concern.SetId(concernId);

            for (int i = 0; i < concern.ProductionList.Count; i++)
            {
                concern.ProductionList[i].SetId(productionIds[i]);
            }
        }

        public void DeleteConcern(Concern concern)
        {
            if (concern == null || concern.Id <= 0)
                throw new ArgumentException("Некоректний концерн для видалення.");

            concernRepo.Delete(concern.Id);
            warehouseRepo.Delete(concern.Warehouse.Id);
        }

        public void AddProduction(int concernId, Production production)
        {
            if (concernId <= 0)
                throw new ArgumentException("Концерн ще не збережений у БД.");

            if (production == null)
                throw new ArgumentException("Виробництво не може бути null.");

            if (production.Id != 0)
                throw new InvalidOperationException("Виробництво вже збережене у БД.");

            int productionId = productionRepo.Create(concernId, production);
            production.SetId(productionId);
        }

        public void UpdateProduction(Production production)
        {
            if (production == null || production.Id <= 0)
                throw new ArgumentException("Виробництво ще не збережене у БД.");

            productionRepo.Update(production);
        }

        public void DeleteProduction(int productionId)
        {
            if (productionId <= 0)
                throw new ArgumentException("Некоректний Id виробництва.");

            productionRepo.Delete(productionId);
        }

        public void SaveResource(int warehouseId, ResourceType type, double amount)
        {
            if (warehouseId <= 0)
                throw new ArgumentException("Склад ще не збережений у БД.");

            resourceRepo.SaveOrUpdate(warehouseId, type, amount);
        }

        public void SaveSimulationState(Concern concern)
        {
            if (concern == null || concern.Id <= 0)
                throw new ArgumentException("Концерн ще не збережений у БД.");

            concernRepo.UpdateState(concern);

            foreach (Production production in concern.ProductionList)
            {
                if (production.Id == 0)
                {
                    int productionId = productionRepo.Create(concern.Id, production);
                    production.SetId(productionId);
                }
                else
                {
                    productionRepo.Update(production);
                }
            }

            foreach (var item in concern.Warehouse.ResourceList)
            {
                resourceRepo.SaveOrUpdate(concern.Warehouse.Id, item.Key, item.Value);
            }
        }
    }
}
