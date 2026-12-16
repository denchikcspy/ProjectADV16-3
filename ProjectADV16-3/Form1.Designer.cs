namespace ProjectADV16_3
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpControl;
        private System.Windows.Forms.Label lblConcern;
        private System.Windows.Forms.ComboBox cmbConcerns;
        private System.Windows.Forms.TextBox txtNewConcernName;
        private System.Windows.Forms.Button btnAddConcern;
        private System.Windows.Forms.Button btnDeleteConcern;
        private System.Windows.Forms.Button btnRefreshDb;
        private System.Windows.Forms.Label lblDay;
        private System.Windows.Forms.Label lblElectricity;
        private System.Windows.Forms.Button btnNextDay;
        private System.Windows.Forms.Label lblDaysCount;
        private System.Windows.Forms.NumericUpDown numDays;
        private System.Windows.Forms.Button btnRunDays;
        private System.Windows.Forms.Button btnToggleTimer;
        private System.Windows.Forms.Label lblWarehouseValue;

        private System.Windows.Forms.GroupBox grpProductions;
        private System.Windows.Forms.DataGridView dgvProductions;
        private System.Windows.Forms.ComboBox cmbProductionType;
        private System.Windows.Forms.TextBox txtProductionName;
        private System.Windows.Forms.NumericUpDown numProductionEfficiency;
        private System.Windows.Forms.Button btnAddProduction;
        private System.Windows.Forms.Label lblEditEff;
        private System.Windows.Forms.NumericUpDown numEditEfficiency;
        private System.Windows.Forms.Button btnUpdateEfficiency;
        private System.Windows.Forms.ComboBox cmbActiveRecipe;
        private System.Windows.Forms.Button btnSetRecipe;
        private System.Windows.Forms.Button btnRemoveProduction;

        private System.Windows.Forms.GroupBox grpWarehouse;
        private System.Windows.Forms.DataGridView dgvWarehouse;
        private System.Windows.Forms.ComboBox cmbResourceType;
        private System.Windows.Forms.NumericUpDown numResourceAmount;
        private System.Windows.Forms.Button btnAddResource;
        private System.Windows.Forms.Button btnTakeResource;

        private System.Windows.Forms.GroupBox grpLog;
        private System.Windows.Forms.ListBox lstLog;
        private System.Windows.Forms.Button btnClearLog;

        private System.Windows.Forms.Timer simulationTimer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            grpControl = new GroupBox();
            lblConcern = new Label();
            cmbConcerns = new ComboBox();
            txtNewConcernName = new TextBox();
            btnAddConcern = new Button();
            lblElectricity = new Label();
            lblDay = new Label();
            btnDeleteConcern = new Button();
            btnRefreshDb = new Button();
            btnNextDay = new Button();
            lblDaysCount = new Label();
            numDays = new NumericUpDown();
            btnRunDays = new Button();
            btnToggleTimer = new Button();
            lblWarehouseValue = new Label();
            grpProductions = new GroupBox();
            dgvProductions = new DataGridView();
            cmbProductionType = new ComboBox();
            txtProductionName = new TextBox();
            numProductionEfficiency = new NumericUpDown();
            btnRemoveProduction = new Button();
            btnAddProduction = new Button();
            lblEditEff = new Label();
            numEditEfficiency = new NumericUpDown();
            btnUpdateEfficiency = new Button();
            cmbActiveRecipe = new ComboBox();
            btnSetRecipe = new Button();
            grpWarehouse = new GroupBox();
            dgvWarehouse = new DataGridView();
            cmbResourceType = new ComboBox();
            numResourceAmount = new NumericUpDown();
            btnAddResource = new Button();
            btnTakeResource = new Button();
            grpLog = new GroupBox();
            lstLog = new ListBox();
            btnClearLog = new Button();
            simulationTimer = new System.Windows.Forms.Timer(components);
            grpControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDays).BeginInit();
            grpProductions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductions).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numProductionEfficiency).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numEditEfficiency).BeginInit();
            grpWarehouse.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvWarehouse).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numResourceAmount).BeginInit();
            grpLog.SuspendLayout();
            SuspendLayout();
            // 
            // grpControl
            // 
            grpControl.Controls.Add(lblConcern);
            grpControl.Controls.Add(cmbConcerns);
            grpControl.Controls.Add(txtNewConcernName);
            grpControl.Controls.Add(btnAddConcern);
            grpControl.Controls.Add(lblElectricity);
            grpControl.Controls.Add(lblDay);
            grpControl.Controls.Add(btnDeleteConcern);
            grpControl.Controls.Add(btnRefreshDb);
            grpControl.Controls.Add(btnNextDay);
            grpControl.Controls.Add(lblDaysCount);
            grpControl.Controls.Add(numDays);
            grpControl.Controls.Add(btnRunDays);
            grpControl.Controls.Add(btnToggleTimer);
            grpControl.Controls.Add(lblWarehouseValue);
            grpControl.Font = new Font("Comic Sans MS", 9F, FontStyle.Italic, GraphicsUnit.Point, 204);
            grpControl.Location = new Point(21, 12);
            grpControl.Name = "grpControl";
            grpControl.Size = new Size(1095, 97);
            grpControl.TabIndex = 0;
            grpControl.TabStop = false;
            grpControl.Text = "Концерн та симуляція";
            grpControl.Enter += grpControl_Enter;
            // 
            // lblConcern
            // 
            lblConcern.AutoSize = true;
            lblConcern.Location = new Point(6, 25);
            lblConcern.Name = "lblConcern";
            lblConcern.Size = new Size(90, 26);
            lblConcern.TabIndex = 0;
            lblConcern.Text = "Концерн:";
            // 
            // cmbConcerns
            // 
            cmbConcerns.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbConcerns.Location = new Point(92, 22);
            cmbConcerns.Name = "cmbConcerns";
            cmbConcerns.Size = new Size(175, 34);
            cmbConcerns.TabIndex = 1;
            cmbConcerns.SelectedIndexChanged += cmbConcerns_SelectedIndexChanged;
            // 
            // txtNewConcernName
            // 
            txtNewConcernName.Location = new Point(273, 25);
            txtNewConcernName.Name = "txtNewConcernName";
            txtNewConcernName.PlaceholderText = "Назва нового концерну";
            txtNewConcernName.Size = new Size(165, 33);
            txtNewConcernName.TabIndex = 2;
            // 
            // btnAddConcern
            // 
            btnAddConcern.Location = new Point(448, 22);
            btnAddConcern.Name = "btnAddConcern";
            btnAddConcern.Size = new Size(112, 37);
            btnAddConcern.TabIndex = 3;
            btnAddConcern.Text = "Створити";
            btnAddConcern.Click += btnAddConcern_Click;
            // 
            // lblElectricity
            // 
            lblElectricity.AutoSize = true;
            lblElectricity.BackColor = Color.Transparent;
            lblElectricity.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblElectricity.Location = new Point(960, 25);
            lblElectricity.Name = "lblElectricity";
            lblElectricity.Size = new Size(169, 25);
            lblElectricity.TabIndex = 7;
            lblElectricity.Text = "| Електрика: 0 / 0";
            lblElectricity.Click += lblElectricity_Click;
            // 
            // lblDay
            // 
            lblDay.AutoSize = true;
            lblDay.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDay.Location = new Point(859, 25);
            lblDay.Name = "lblDay";
            lblDay.Size = new Size(92, 25);
            lblDay.TabIndex = 6;
            lblDay.Text = "День: 0 |";
            lblDay.Click += lblDay_Click;
            // 
            // btnDeleteConcern
            // 
            btnDeleteConcern.Location = new Point(566, 22);
            btnDeleteConcern.Name = "btnDeleteConcern";
            btnDeleteConcern.Size = new Size(112, 34);
            btnDeleteConcern.TabIndex = 4;
            btnDeleteConcern.Text = "Видалити";
            btnDeleteConcern.Click += btnDeleteConcern_Click;
            // 
            // btnRefreshDb
            // 
            btnRefreshDb.Location = new Point(684, 21);
            btnRefreshDb.Name = "btnRefreshDb";
            btnRefreshDb.Size = new Size(157, 36);
            btnRefreshDb.TabIndex = 5;
            btnRefreshDb.Text = "Оновити з БД";
            btnRefreshDb.Click += btnRefreshDb_Click;
            // 
            // btnNextDay
            // 
            btnNextDay.Location = new Point(12, 56);
            btnNextDay.Name = "btnNextDay";
            btnNextDay.Size = new Size(98, 33);
            btnNextDay.TabIndex = 8;
            btnNextDay.Text = "+1 день";
            btnNextDay.Click += btnNextDay_Click;
            // 
            // lblDaysCount
            // 
            lblDaysCount.AutoSize = true;
            lblDaysCount.Location = new Point(116, 61);
            lblDaysCount.Name = "lblDaysCount";
            lblDaysCount.Size = new Size(55, 26);
            lblDaysCount.TabIndex = 9;
            lblDaysCount.Text = "Днів:";
            // 
            // numDays
            // 
            numDays.Location = new Point(177, 59);
            numDays.Maximum = new decimal(new int[] { 3650, 0, 0, 0 });
            numDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numDays.Name = "numDays";
            numDays.Size = new Size(70, 33);
            numDays.TabIndex = 10;
            numDays.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // btnRunDays
            // 
            btnRunDays.Location = new Point(260, 61);
            btnRunDays.Name = "btnRunDays";
            btnRunDays.Size = new Size(121, 39);
            btnRunDays.TabIndex = 11;
            btnRunDays.Text = "Промотати";
            btnRunDays.Click += btnRunDays_Click;
            // 
            // btnToggleTimer
            // 
            btnToggleTimer.Location = new Point(417, 62);
            btnToggleTimer.Name = "btnToggleTimer";
            btnToggleTimer.Size = new Size(97, 35);
            btnToggleTimer.TabIndex = 12;
            btnToggleTimer.Text = "Старт";
            btnToggleTimer.Click += btnToggleTimer_Click;
            // 
            // lblWarehouseValue
            // 
            lblWarehouseValue.AutoSize = true;
            lblWarehouseValue.Font = new Font("Comic Sans MS", 10F, FontStyle.Italic, GraphicsUnit.Point, 204);
            lblWarehouseValue.Location = new Point(531, 63);
            lblWarehouseValue.Name = "lblWarehouseValue";
            lblWarehouseValue.Size = new Size(252, 29);
            lblWarehouseValue.TabIndex = 13;
            lblWarehouseValue.Text = "Вартість складу: 0.00 грн";
            // 
            // grpProductions
            // 
            grpProductions.Controls.Add(dgvProductions);
            grpProductions.Controls.Add(cmbProductionType);
            grpProductions.Controls.Add(txtProductionName);
            grpProductions.Controls.Add(numProductionEfficiency);
            grpProductions.Controls.Add(btnRemoveProduction);
            grpProductions.Controls.Add(btnAddProduction);
            grpProductions.Controls.Add(lblEditEff);
            grpProductions.Controls.Add(numEditEfficiency);
            grpProductions.Controls.Add(btnUpdateEfficiency);
            grpProductions.Controls.Add(cmbActiveRecipe);
            grpProductions.Controls.Add(btnSetRecipe);
            grpProductions.Font = new Font("Comic Sans MS", 9F, FontStyle.Italic);
            grpProductions.Location = new Point(12, 115);
            grpProductions.Name = "grpProductions";
            grpProductions.Size = new Size(635, 345);
            grpProductions.TabIndex = 1;
            grpProductions.TabStop = false;
            grpProductions.Text = "Виробництва";
            // 
            // dgvProductions
            // 
            dgvProductions.ColumnHeadersHeight = 34;
            dgvProductions.Location = new Point(12, 22);
            dgvProductions.Name = "dgvProductions";
            dgvProductions.RowHeadersWidth = 62;
            dgvProductions.Size = new Size(586, 240);
            dgvProductions.TabIndex = 0;
            dgvProductions.SelectionChanged += dgvProductions_SelectionChanged;
            // 
            // cmbProductionType
            // 
            cmbProductionType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProductionType.Location = new Point(12, 272);
            cmbProductionType.Name = "cmbProductionType";
            cmbProductionType.Size = new Size(175, 34);
            cmbProductionType.TabIndex = 1;
            // 
            // txtProductionName
            // 
            txtProductionName.Location = new Point(195, 272);
            txtProductionName.Name = "txtProductionName";
            txtProductionName.PlaceholderText = "Назва (необов'язково)";
            txtProductionName.Size = new Size(170, 33);
            txtProductionName.TabIndex = 2;
            // 
            // numProductionEfficiency
            // 
            numProductionEfficiency.Location = new Point(373, 272);
            numProductionEfficiency.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            numProductionEfficiency.Name = "numProductionEfficiency";
            numProductionEfficiency.Size = new Size(65, 33);
            numProductionEfficiency.TabIndex = 3;
            numProductionEfficiency.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // btnRemoveProduction
            // 
            btnRemoveProduction.Location = new Point(517, 309);
            btnRemoveProduction.Name = "btnRemoveProduction";
            btnRemoveProduction.Size = new Size(106, 36);
            btnRemoveProduction.TabIndex = 10;
            btnRemoveProduction.Text = "Видалити";
            btnRemoveProduction.TextAlign = ContentAlignment.TopCenter;
            btnRemoveProduction.Click += btnRemoveProduction_Click;
            // 
            // btnAddProduction
            // 
            btnAddProduction.Location = new Point(446, 270);
            btnAddProduction.Name = "btnAddProduction";
            btnAddProduction.Size = new Size(164, 35);
            btnAddProduction.TabIndex = 4;
            btnAddProduction.Text = "Додати виробництво";
            btnAddProduction.TextAlign = ContentAlignment.TopCenter;
            btnAddProduction.Click += btnAddProduction_Click;
            // 
            // lblEditEff
            // 
            lblEditEff.AutoSize = true;
            lblEditEff.Location = new Point(-4, 312);
            lblEditEff.Name = "lblEditEff";
            lblEditEff.Size = new Size(85, 26);
            lblEditEff.TabIndex = 5;
            lblEditEff.Text = "Ефект %";
            lblEditEff.Click += lblEditEff_Click;
            // 
            // numEditEfficiency
            // 
            numEditEfficiency.Location = new Point(82, 309);
            numEditEfficiency.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            numEditEfficiency.Name = "numEditEfficiency";
            numEditEfficiency.Size = new Size(65, 33);
            numEditEfficiency.TabIndex = 6;
            numEditEfficiency.Value = new decimal(new int[] { 100, 0, 0, 0 });
            numEditEfficiency.ValueChanged += numEditEfficiency_ValueChanged;
            // 
            // btnUpdateEfficiency
            // 
            btnUpdateEfficiency.Location = new Point(152, 310);
            btnUpdateEfficiency.Name = "btnUpdateEfficiency";
            btnUpdateEfficiency.Size = new Size(94, 35);
            btnUpdateEfficiency.TabIndex = 7;
            btnUpdateEfficiency.Text = "Змінити";
            btnUpdateEfficiency.Click += btnUpdateEfficiency_Click;
            // 
            // cmbActiveRecipe
            // 
            cmbActiveRecipe.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbActiveRecipe.Location = new Point(245, 310);
            cmbActiveRecipe.Name = "cmbActiveRecipe";
            cmbActiveRecipe.Size = new Size(180, 34);
            cmbActiveRecipe.TabIndex = 8;
            // 
            // btnSetRecipe
            // 
            btnSetRecipe.Location = new Point(431, 310);
            btnSetRecipe.Name = "btnSetRecipe";
            btnSetRecipe.Size = new Size(80, 32);
            btnSetRecipe.TabIndex = 9;
            btnSetRecipe.Text = "Рецепт";
            btnSetRecipe.TextAlign = ContentAlignment.TopCenter;
            btnSetRecipe.Click += btnSetRecipe_Click;
            // 
            // grpWarehouse
            // 
            grpWarehouse.Controls.Add(dgvWarehouse);
            grpWarehouse.Controls.Add(cmbResourceType);
            grpWarehouse.Controls.Add(numResourceAmount);
            grpWarehouse.Controls.Add(btnAddResource);
            grpWarehouse.Controls.Add(btnTakeResource);
            grpWarehouse.Font = new Font("Comic Sans MS", 9F, FontStyle.Italic);
            grpWarehouse.Location = new Point(670, 117);
            grpWarehouse.Name = "grpWarehouse";
            grpWarehouse.Size = new Size(492, 345);
            grpWarehouse.TabIndex = 2;
            grpWarehouse.TabStop = false;
            grpWarehouse.Text = "Склад";
            grpWarehouse.Enter += grpWarehouse_Enter;
            // 
            // dgvWarehouse
            // 
            dgvWarehouse.ColumnHeadersHeight = 34;
            dgvWarehouse.Location = new Point(0, 30);
            dgvWarehouse.Name = "dgvWarehouse";
            dgvWarehouse.RowHeadersWidth = 62;
            dgvWarehouse.Size = new Size(467, 275);
            dgvWarehouse.TabIndex = 0;
            dgvWarehouse.CellContentClick += dgvWarehouse_CellContentClick;
            // 
            // cmbResourceType
            // 
            cmbResourceType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbResourceType.Location = new Point(35, 310);
            cmbResourceType.Name = "cmbResourceType";
            cmbResourceType.Size = new Size(130, 34);
            cmbResourceType.TabIndex = 1;
            cmbResourceType.SelectedIndexChanged += cmbResourceType_SelectedIndexChanged;
            // 
            // numResourceAmount
            // 
            numResourceAmount.Location = new Point(171, 309);
            numResourceAmount.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numResourceAmount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numResourceAmount.Name = "numResourceAmount";
            numResourceAmount.Size = new Size(72, 33);
            numResourceAmount.TabIndex = 2;
            numResourceAmount.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // btnAddResource
            // 
            btnAddResource.Location = new Point(249, 306);
            btnAddResource.Name = "btnAddResource";
            btnAddResource.Size = new Size(90, 40);
            btnAddResource.TabIndex = 3;
            btnAddResource.Text = "Додати";
            btnAddResource.TextAlign = ContentAlignment.TopCenter;
            btnAddResource.Click += btnAddResource_Click;
            // 
            // btnTakeResource
            // 
            btnTakeResource.Location = new Point(345, 309);
            btnTakeResource.Name = "btnTakeResource";
            btnTakeResource.Size = new Size(92, 35);
            btnTakeResource.TabIndex = 4;
            btnTakeResource.Text = "Списати";
            btnTakeResource.TextAlign = ContentAlignment.TopCenter;
            btnTakeResource.Click += btnTakeResource_Click;
            // 
            // grpLog
            // 
            grpLog.Controls.Add(lstLog);
            grpLog.Controls.Add(btnClearLog);
            grpLog.Font = new Font("Comic Sans MS", 9F, FontStyle.Italic);
            grpLog.Location = new Point(12, 468);
            grpLog.Name = "grpLog";
            grpLog.Size = new Size(1085, 191);
            grpLog.TabIndex = 3;
            grpLog.TabStop = false;
            grpLog.Text = "Журнал подій";
            // 
            // lstLog
            // 
            lstLog.Font = new Font("Comic Sans MS", 9F, FontStyle.Italic, GraphicsUnit.Point, 204);
            lstLog.HorizontalScrollbar = true;
            lstLog.Location = new Point(9, 30);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(929, 108);
            lstLog.TabIndex = 0;
            // 
            // btnClearLog
            // 
            btnClearLog.Font = new Font("Comic Sans MS", 9F, FontStyle.Italic);
            btnClearLog.Location = new Point(963, 42);
            btnClearLog.Name = "btnClearLog";
            btnClearLog.Size = new Size(116, 78);
            btnClearLog.TabIndex = 1;
            btnClearLog.Text = "Очистити";
            btnClearLog.Click += btnClearLog_Click;
            // 
            // simulationTimer
            // 
            simulationTimer.Interval = 700;
            simulationTimer.Tick += simulationTimer_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1174, 698);
            Controls.Add(grpControl);
            Controls.Add(grpProductions);
            Controls.Add(grpWarehouse);
            Controls.Add(grpLog);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Управління виробничим концерном";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            grpControl.ResumeLayout(false);
            grpControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDays).EndInit();
            grpProductions.ResumeLayout(false);
            grpProductions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductions).EndInit();
            ((System.ComponentModel.ISupportInitialize)numProductionEfficiency).EndInit();
            ((System.ComponentModel.ISupportInitialize)numEditEfficiency).EndInit();
            grpWarehouse.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvWarehouse).EndInit();
            ((System.ComponentModel.ISupportInitialize)numResourceAmount).EndInit();
            grpLog.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponents()
        {
            components = new System.ComponentModel.Container();
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Text = "Form1";
        }

        #endregion
    }
}

