using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ProjectADV16_3.Data;
using ProjectADV16_3.Entities;
using ProjectADV16_3.Productions;
using ProjectADV16_3.Productions.Factories;
using ProjectADV16_3.Productions.Mines;

namespace ProjectADV16_3
{
    public partial class Form1 : Form
    {
        private const int MaxLogEntries = 500;

        private readonly ConcernStorage storage;
        private readonly List<Concern> concerns;
        private readonly List<ResourceType> storageResourceTypes;
        private Concern? currentConcern;
        private bool isRefreshingUi;
        private bool hasUnsavedSimulationChanges;

        public Form1()
        {
            InitializeComponent();

            storage = new ConcernStorage();
            concerns = new List<Concern>();
            storageResourceTypes = new List<ResourceType>();

            ConfigureGrids();
            PopulateSelectors();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            LoadFromDatabase();
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            StopTimerIfRunning();
            SavePendingSimulationState();
        }

        private void ConfigureGrids()
        {
            ConfigureGridDefaults(dgvProductions);
            dgvProductions.Columns.Add("colName", "Назва");
            dgvProductions.Columns.Add("colType", "Тип");
            dgvProductions.Columns.Add("colEfficiency", "Ефект.%");
            dgvProductions.Columns.Add("colRecipe", "Активний рецепт");
            dgvProductions.Columns.Add("colProgress", "Цикл");
            dgvProductions.Columns.Add("colStatus", "Статус");

            ConfigureGridDefaults(dgvWarehouse);
            dgvWarehouse.Columns.Add("colResource", "Ресурс");
            dgvWarehouse.Columns.Add("colAmount", "Кількість");
            dgvWarehouse.Columns.Add("colPrice", "Ціна");
            dgvWarehouse.Columns.Add("colTotal", "Сума");
        }

        private static void ConfigureGridDefaults(DataGridView grid)
        {
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void PopulateSelectors()
        {
            cmbProductionType.Items.Clear();
            cmbProductionType.Items.Add("Електростанція");
            cmbProductionType.Items.Add("Вугільна шахта");
            cmbProductionType.Items.Add("Залізна шахта");
            cmbProductionType.Items.Add("Нафтова свердловина");
            cmbProductionType.Items.Add("Сталеливарний завод");
            cmbProductionType.Items.Add("Нафтопереробний завод");
            cmbProductionType.Items.Add("Завод побутової техніки");
            cmbProductionType.SelectedIndex = 0;

            cmbResourceType.Items.Clear();
            storageResourceTypes.Clear();

            foreach (ResourceType resourceType in Enum.GetValues<ResourceType>())
            {
                if (resourceType == ResourceType.Electricity)
                    continue;

                storageResourceTypes.Add(resourceType);
                cmbResourceType.Items.Add(Resource.GetDisplayName(resourceType));
            }

            if (cmbResourceType.Items.Count > 0)
                cmbResourceType.SelectedIndex = 0;
        }

        private Production CreateProduction(string selectedType, string name, double efficiency)
        {
            switch (selectedType)
            {
                case "Електростанція":
                    return new PowerPlant(name, efficiency);
                case "Вугільна шахта":
                    return new CoalMine(name, efficiency);
                case "Залізна шахта":
                    return new IronMine(name, efficiency);
                case "Нафтова свердловина":
                    return new OilWell(name, efficiency);
                case "Сталеливарний завод":
                    return new SteelPlant(name, efficiency);
                case "Нафтопереробний завод":
                    return new OilRefinery(name, efficiency);
                case "Завод побутової техніки":
                    return new ApplianceFactory(name, efficiency);
                default:
                    throw new ArgumentException("Невідомий тип виробництва: " + selectedType);
            }
        }

        private bool LoadFromDatabase()
        {
            try
            {
                StopTimerIfRunning();
                storage.TestConnection();

                List<Concern> loaded = storage.LoadAllConcerns();
                concerns.Clear();
                concerns.AddRange(loaded);

                if (concerns.Count == 0)
                {
                    Concern starter = BuildStarterConcern();
                    storage.CreateConcern(starter);
                    concerns.Add(starter);
                    AppendLogs(new List<string> { "База порожня — створено стартовий концерн у БД." });
                }

                currentConcern = concerns.Count > 0 ? concerns[0] : null;
                hasUnsavedSimulationChanges = false;

                RefreshConcernSelector();
                RefreshUi();
                return true;
            }
            catch (Exception ex)
            {
                concerns.Clear();
                currentConcern = null;
                RefreshConcernSelector();
                RefreshUi();
                ShowError("Помилка підключення до MySQL (перевір MAMP і базу concern_db):\n" + ex.Message);
                return false;
            }
        }

        private Concern BuildStarterConcern()
        {
            Warehouse warehouse = new Warehouse("Головний склад");
            warehouse.AddResource(ResourceType.Coal, 10);

            Concern starter = new Concern("Основний концерн", warehouse);
            starter.AddProduction(new PowerPlant("ТЕС #1"));
            starter.AddProduction(new PowerPlant("ТЕС #2"));
            starter.AddProduction(new CoalMine("Вугільна шахта #1"));
            starter.AddProduction(new IronMine("Залізна шахта #1"));
            starter.AddProduction(new OilWell("Свердловина #1"));
            return starter;
        }

        private void RefreshConcernSelector()
        {
            isRefreshingUi = true;
            cmbConcerns.Items.Clear();

            foreach (Concern concern in concerns)
            {
                cmbConcerns.Items.Add(concern);
            }

            if (currentConcern != null)
                cmbConcerns.SelectedItem = currentConcern;
            else
                cmbConcerns.SelectedIndex = -1;

            isRefreshingUi = false;
        }

        private void RefreshUi()
        {
            Production? selectedProduction = GetSelectedProduction();
            bool hasConcern = currentConcern != null;

            btnDeleteConcern.Enabled = hasConcern;
            btnNextDay.Enabled = hasConcern;
            numDays.Enabled = hasConcern;
            btnRunDays.Enabled = hasConcern;
            btnToggleTimer.Enabled = hasConcern;
            cmbProductionType.Enabled = hasConcern;
            txtProductionName.Enabled = hasConcern;
            numProductionEfficiency.Enabled = hasConcern;
            btnAddProduction.Enabled = hasConcern;
            cmbResourceType.Enabled = hasConcern;
            numResourceAmount.Enabled = hasConcern;
            btnAddResource.Enabled = hasConcern;
            btnTakeResource.Enabled = hasConcern;

            isRefreshingUi = true;
            dgvProductions.Rows.Clear();
            dgvWarehouse.Rows.Clear();

            if (currentConcern == null)
            {
                lblDay.Text = "День: 0";
                lblElectricity.Text = "Електрика: 0 / 0";
                lblWarehouseValue.Text = "Вартість складу: 0.00 грн";
                isRefreshingUi = false;
                UpdateSelectedProductionControls();
                return;
            }

            lblDay.Text = $"День: {currentConcern.CurrentDay}";
            lblElectricity.Text = $"Електрика: {currentConcern.AvailableElectricity:0.##} / {currentConcern.GeneratedElectricity:0.##}";
            lblWarehouseValue.Text = $"Вартість складу: {currentConcern.Warehouse.GetTotalValue():0.00} грн";

            foreach (Production production in currentConcern.ProductionList)
            {
                string recipeName = production.ActiveRecipe != null ? production.ActiveRecipe.Name : "Немає";
                string progress = production.ActiveRecipe != null
                    ? $"{production.DaysPassed}/{production.ActiveRecipe.Duration}"
                    : "-";

                int rowIndex = dgvProductions.Rows.Add(
                    production.Name,
                    production.ProductionType,
                    $"{production.Efficiency:0.##}%",
                    recipeName,
                    progress,
                    production.LastStatus);

                dgvProductions.Rows[rowIndex].Tag = production;

                if (production == selectedProduction)
                    dgvProductions.Rows[rowIndex].Selected = true;
            }

            foreach (var item in currentConcern.Warehouse.ResourceList.OrderBy(r => r.Key))
            {
                decimal price = Resource.GetDefaultPrice(item.Key);
                decimal sum = Math.Round((decimal)item.Value * price, 2);

                dgvWarehouse.Rows.Add(
                    Resource.GetDisplayName(item.Key),
                    item.Value.ToString("0.##"),
                    price.ToString("0.00"),
                    sum.ToString("0.00"));
            }

            isRefreshingUi = false;
            UpdateSelectedProductionControls();
        }

        private Production? GetSelectedProduction()
        {
            if (dgvProductions.SelectedRows.Count == 0)
                return null;

            return dgvProductions.SelectedRows[0].Tag as Production;
        }

        private void UpdateSelectedProductionControls()
        {
            Production? selected = GetSelectedProduction();
            bool hasSelection = selected != null;

            numEditEfficiency.Enabled = hasSelection;
            btnUpdateEfficiency.Enabled = hasSelection;
            cmbActiveRecipe.Enabled = hasSelection;
            btnSetRecipe.Enabled = hasSelection;
            btnRemoveProduction.Enabled = hasSelection;

            cmbActiveRecipe.Items.Clear();

            if (selected == null)
                return;

            decimal effValue = (decimal)selected.Efficiency;
            if (effValue > numEditEfficiency.Maximum)
                effValue = numEditEfficiency.Maximum;
            if (effValue < numEditEfficiency.Minimum)
                effValue = numEditEfficiency.Minimum;

            numEditEfficiency.Value = effValue;

            foreach (Recipe recipe in selected.RecipeList)
            {
                cmbActiveRecipe.Items.Add(recipe);
            }

            if (selected.ActiveRecipe != null)
                cmbActiveRecipe.SelectedItem = selected.ActiveRecipe;
        }

        private void AppendLogs(List<string> messages)
        {
            if (messages.Count == 0)
                return;

            lstLog.BeginUpdate();

            int startIndex = 0;
            if (messages.Count > MaxLogEntries)
            {
                lstLog.Items.Clear();
                startIndex = messages.Count - MaxLogEntries;
            }
            else
            {
                int totalAfterAdd = lstLog.Items.Count + messages.Count;
                int toRemove = totalAfterAdd - MaxLogEntries;
                for (int i = 0; i < toRemove && lstLog.Items.Count > 0; i++)
                {
                    lstLog.Items.RemoveAt(0);
                }
            }

            for (int i = startIndex; i < messages.Count; i++)
            {
                lstLog.Items.Add(messages[i]);
            }

            if (lstLog.Items.Count > 0)
                lstLog.TopIndex = lstLog.Items.Count - 1;

            lstLog.EndUpdate();
        }

        private void StopTimerIfRunning()
        {
            if (simulationTimer.Enabled)
            {
                simulationTimer.Stop();
                btnToggleTimer.Text = "Старт";
            }
        }

        private void SavePendingSimulationState()
        {
            if (!hasUnsavedSimulationChanges || currentConcern == null || currentConcern.Id <= 0)
                return;

            try
            {
                storage.SaveSimulationState(currentConcern);
                hasUnsavedSimulationChanges = false;
            }
            catch (Exception ex)
            {
                ShowError("Не вдалося зберегти стан симуляції в БД: " + ex.Message);
            }
        }

        private void ShowError(string message)
        {
            StopTimerIfRunning();
            MessageBox.Show(message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void cmbConcerns_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (isRefreshingUi)
                return;

            try
            {
                StopTimerIfRunning();
                SavePendingSimulationState();

                if (cmbConcerns.SelectedItem is Concern selected)
                {
                    currentConcern = selected;
                    RefreshUi();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnAddConcern_Click(object? sender, EventArgs e)
        {
            try
            {
                StopTimerIfRunning();
                SavePendingSimulationState();

                string name = txtNewConcernName.Text.Trim();
                Concern newConcern = new Concern(name, new Warehouse());
                storage.CreateConcern(newConcern);

                concerns.Add(newConcern);
                currentConcern = newConcern;
                txtNewConcernName.Clear();

                RefreshConcernSelector();
                RefreshUi();
                AppendLogs(new List<string> { $"Створено концерн '{newConcern.Name}' (ID: {newConcern.Id})." });
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnDeleteConcern_Click(object? sender, EventArgs e)
        {
            if (currentConcern == null)
                return;

            DialogResult confirm = MessageBox.Show(
                $"Видалити концерн '{currentConcern.Name}' разом з усіма виробництвами та складом?",
                "Підтвердження",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                StopTimerIfRunning();
                Concern toDelete = currentConcern;
                storage.DeleteConcern(toDelete);

                concerns.Remove(toDelete);
                currentConcern = concerns.Count > 0 ? concerns[0] : null;
                hasUnsavedSimulationChanges = false;

                RefreshConcernSelector();
                RefreshUi();
                AppendLogs(new List<string> { $"Видалено концерн '{toDelete.Name}'." });
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnRefreshDb_Click(object? sender, EventArgs e)
        {
            StopTimerIfRunning();
            SavePendingSimulationState();

            if (LoadFromDatabase())
                AppendLogs(new List<string> { "Дані оновлено з бази даних." });
        }

        private void btnNextDay_Click(object? sender, EventArgs e)
        {
            if (currentConcern == null)
                return;

            try
            {
                List<string> logs = currentConcern.RunDay();
                hasUnsavedSimulationChanges = true;
                AppendLogs(logs);
                RefreshUi();

                storage.SaveSimulationState(currentConcern);
                hasUnsavedSimulationChanges = false;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnRunDays_Click(object? sender, EventArgs e)
        {
            if (currentConcern == null)
                return;

            try
            {
                int days = (int)numDays.Value;
                List<string> logs = currentConcern.RunDays(days);
                hasUnsavedSimulationChanges = true;
                AppendLogs(logs);
                RefreshUi();

                storage.SaveSimulationState(currentConcern);
                hasUnsavedSimulationChanges = false;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnToggleTimer_Click(object? sender, EventArgs e)
        {
            if (currentConcern == null)
                return;

            if (simulationTimer.Enabled)
            {
                StopTimerIfRunning();
                SavePendingSimulationState();
            }
            else
            {
                simulationTimer.Start();
                btnToggleTimer.Text = "Пауза";
            }
        }

        private void simulationTimer_Tick(object? sender, EventArgs e)
        {
            if (currentConcern == null)
                return;

            try
            {
                List<string> logs = currentConcern.RunDay();
                hasUnsavedSimulationChanges = true;

                AppendLogs(logs);
                RefreshUi();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void dgvProductions_SelectionChanged(object? sender, EventArgs e)
        {
            if (isRefreshingUi)
                return;

            UpdateSelectedProductionControls();
        }

        private void btnAddProduction_Click(object? sender, EventArgs e)
        {
            if (currentConcern == null || cmbProductionType.SelectedItem is not string selectedType)
                return;

            try
            {
                string name = string.IsNullOrWhiteSpace(txtProductionName.Text)
                    ? selectedType
                    : txtProductionName.Text.Trim();

                double efficiency = (double)numProductionEfficiency.Value;
                Production production = CreateProduction(selectedType, name, efficiency);

                storage.AddProduction(currentConcern.Id, production);
                currentConcern.AddProduction(production);

                txtProductionName.Clear();
                RefreshUi();
                AppendLogs(new List<string> { $"Додано виробництво '{production.Name}' ({production.ProductionType})." });
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnUpdateEfficiency_Click(object? sender, EventArgs e)
        {
            Production? selected = GetSelectedProduction();
            if (selected == null)
                return;

            double oldEfficiency = selected.Efficiency;

            try
            {
                selected.SetEfficiency((double)numEditEfficiency.Value);
                storage.UpdateProduction(selected);

                RefreshUi();
                AppendLogs(new List<string> { $"Змінено ефективність '{selected.Name}' на {selected.Efficiency:0.##}%." });
            }
            catch (Exception ex)
            {
                selected.SetEfficiency(oldEfficiency);
                ShowError(ex.Message);
            }
        }

        private void btnSetRecipe_Click(object? sender, EventArgs e)
        {
            Production? selected = GetSelectedProduction();
            if (selected == null || cmbActiveRecipe.SelectedItem is not Recipe recipe)
                return;

            Recipe? oldRecipe = selected.ActiveRecipe;
            int oldDaysPassed = selected.DaysPassed;

            try
            {
                selected.SetActiveRecipe(recipe);
                storage.UpdateProduction(selected);

                RefreshUi();
                AppendLogs(new List<string> { $"Для '{selected.Name}' встановлено рецепт '{recipe.Name}'." });
            }
            catch (Exception ex)
            {
                if (oldRecipe != null)
                {
                    selected.SetActiveRecipe(oldRecipe);
                    selected.RestoreProgress(oldDaysPassed);
                }

                ShowError(ex.Message);
            }
        }

        private void btnRemoveProduction_Click(object? sender, EventArgs e)
        {
            Production? selected = GetSelectedProduction();
            if (currentConcern == null || selected == null)
                return;

            try
            {
                storage.DeleteProduction(selected.Id);
                currentConcern.RemoveProduction(selected);

                RefreshUi();
                AppendLogs(new List<string> { $"Видалено виробництво '{selected.Name}'." });
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnAddResource_Click(object? sender, EventArgs e)
        {
            if (currentConcern == null || cmbResourceType.SelectedIndex < 0)
                return;

            ResourceType type = storageResourceTypes[cmbResourceType.SelectedIndex];
            double oldAmount = currentConcern.Warehouse.GetResourceAmount(type);
            bool resourceChanged = false;

            try
            {
                double amount = (double)numResourceAmount.Value;
                currentConcern.Warehouse.AddResource(type, amount);
                resourceChanged = true;

                double newTotal = currentConcern.Warehouse.GetResourceAmount(type);
                storage.SaveResource(currentConcern.Warehouse.Id, type, newTotal);

                RefreshUi();
                AppendLogs(new List<string> { $"Склад: +{amount:0.##} {Resource.GetDisplayName(type)}." });
            }
            catch (Exception ex)
            {
                if (resourceChanged)
                    currentConcern.Warehouse.RestoreResource(type, oldAmount);

                ShowError(ex.Message);
            }
        }

        private void btnTakeResource_Click(object? sender, EventArgs e)
        {
            if (currentConcern == null || cmbResourceType.SelectedIndex < 0)
                return;

            ResourceType type = storageResourceTypes[cmbResourceType.SelectedIndex];
            double oldAmount = currentConcern.Warehouse.GetResourceAmount(type);
            bool resourceChanged = false;

            try
            {
                double amount = (double)numResourceAmount.Value;
                currentConcern.Warehouse.TakeResource(type, amount);
                resourceChanged = true;

                double newTotal = currentConcern.Warehouse.GetResourceAmount(type);
                storage.SaveResource(currentConcern.Warehouse.Id, type, newTotal);

                RefreshUi();
                AppendLogs(new List<string> { $"Склад: -{amount:0.##} {Resource.GetDisplayName(type)}." });
            }
            catch (Exception ex)
            {
                if (resourceChanged)
                    currentConcern.Warehouse.RestoreResource(type, oldAmount);

                ShowError(ex.Message);
            }
        }

        private void btnClearLog_Click(object? sender, EventArgs e)
        {
            lstLog.Items.Clear();
        }

        private void grpControl_Enter(object sender, EventArgs e)
        {

        }

        private void grpWarehouse_Enter(object sender, EventArgs e)
        {

        }

        private void dgvWarehouse_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void numEditEfficiency_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lblEditEff_Click(object sender, EventArgs e)
        {

        }

        private void lblDay_Click(object sender, EventArgs e)
        {

        }

        private void cmbResourceType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblElectricity_Click(object sender, EventArgs e)
        {

        }
    }
}