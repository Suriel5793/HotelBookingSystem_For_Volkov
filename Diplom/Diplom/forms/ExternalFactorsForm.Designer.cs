namespace Diplom.Forms
{
    partial class ExternalFactorsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvFactors;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.GroupBox grpEdit;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblValue;
        private System.Windows.Forms.TextBox txtValue;
        private System.Windows.Forms.Label lblImpact;
        private System.Windows.Forms.NumericUpDown numImpact;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Panel pnlContent;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvFactors = new System.Windows.Forms.DataGridView();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.grpEdit = new System.Windows.Forms.GroupBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblValue = new System.Windows.Forms.Label();
            this.txtValue = new System.Windows.Forms.TextBox();
            this.lblImpact = new System.Windows.Forms.Label();
            this.numImpact = new System.Windows.Forms.NumericUpDown();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();

            ((System.ComponentModel.ISupportInitialize)(this.dgvFactors)).BeginInit();
            this.grpEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numImpact)).BeginInit();
            this.pnlHeader.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(210, 180, 140);
            this.pnlHeader.Controls.Add(this.lblFormTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(832, 50);

            // lblFormTitle
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(62, 44, 28);
            this.lblFormTitle.Location = new System.Drawing.Point(20, 12);
            this.lblFormTitle.Text = "Управление внешними факторами";

            // pnlContent
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(253, 245, 230);
            this.pnlContent.Controls.Add(this.dgvFactors);
            this.pnlContent.Controls.Add(this.btnAdd);
            this.pnlContent.Controls.Add(this.btnEdit);
            this.pnlContent.Controls.Add(this.btnDelete);
            this.pnlContent.Controls.Add(this.grpEdit);
            this.pnlContent.Controls.Add(this.lblStatus);
            this.pnlContent.Controls.Add(this.btnClose);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 50);
            this.pnlContent.Size = new System.Drawing.Size(832, 578);

            // dgvFactors
            this.dgvFactors.AllowUserToAddRows = false;
            this.dgvFactors.AllowUserToDeleteRows = false;
            this.dgvFactors.BackgroundColor = System.Drawing.Color.FromArgb(255, 248, 225);
            this.dgvFactors.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvFactors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFactors.Location = new System.Drawing.Point(20, 20);
            this.dgvFactors.ReadOnly = true;
            this.dgvFactors.RowHeadersVisible = false;
            this.dgvFactors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFactors.Size = new System.Drawing.Size(650, 350);

            // btnAdd
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(210, 180, 140);
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Location = new System.Drawing.Point(690, 20);
            this.btnAdd.Size = new System.Drawing.Size(110, 35);
            this.btnAdd.Text = "➕ Добавить";
            this.btnAdd.Click += new System.EventHandler(this.BtnAdd_Click);

            // btnEdit
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(210, 180, 140);
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Location = new System.Drawing.Point(690, 65);
            this.btnEdit.Size = new System.Drawing.Size(110, 35);
            this.btnEdit.Text = "✏ Редактировать";
            this.btnEdit.Click += new System.EventHandler(this.BtnEdit_Click);

            // btnDelete
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(210, 180, 140);
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Location = new System.Drawing.Point(690, 110);
            this.btnDelete.Size = new System.Drawing.Size(110, 35);
            this.btnDelete.Text = "🗑 Удалить";
            this.btnDelete.Click += new System.EventHandler(this.BtnDelete_Click);

            // grpEdit
            this.grpEdit.BackColor = System.Drawing.Color.FromArgb(255, 248, 225);
            this.grpEdit.Controls.Add(this.lblType);
            this.grpEdit.Controls.Add(this.cmbType);
            this.grpEdit.Controls.Add(this.lblDate);
            this.grpEdit.Controls.Add(this.dtpDate);
            this.grpEdit.Controls.Add(this.lblValue);
            this.grpEdit.Controls.Add(this.txtValue);
            this.grpEdit.Controls.Add(this.lblImpact);
            this.grpEdit.Controls.Add(this.numImpact);
            this.grpEdit.Controls.Add(this.lblDescription);
            this.grpEdit.Controls.Add(this.txtDescription);
            this.grpEdit.Controls.Add(this.btnSave);
            this.grpEdit.Controls.Add(this.btnCancel);
            this.grpEdit.Enabled = false;
            this.grpEdit.Location = new System.Drawing.Point(20, 390);
            this.grpEdit.Size = new System.Drawing.Size(780, 180);
            this.grpEdit.Text = "Редактирование фактора";

            // lblType
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(15, 30);
            this.lblType.Text = "Тип:";

            // cmbType
            this.cmbType.BackColor = System.Drawing.Color.FromArgb(255, 248, 225);
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbType.Items.AddRange(new object[] { "Городское событие", "Погода", "Курс валют", "Цены конкурентов", "Праздник", "Другое" });
            this.cmbType.Location = new System.Drawing.Point(100, 27);
            this.cmbType.Size = new System.Drawing.Size(160, 23);

            // lblDate
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(280, 30);
            this.lblDate.Text = "Дата:";

            // dtpDate
            this.dtpDate.Location = new System.Drawing.Point(325, 27);
            this.dtpDate.Size = new System.Drawing.Size(140, 23);

            // lblValue
            this.lblValue.AutoSize = true;
            this.lblValue.Location = new System.Drawing.Point(490, 30);
            this.lblValue.Text = "Значение:";

            // txtValue
            this.txtValue.BackColor = System.Drawing.Color.FromArgb(255, 248, 225);
            this.txtValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtValue.Location = new System.Drawing.Point(560, 27);
            this.txtValue.Size = new System.Drawing.Size(200, 23);

            // lblImpact
            this.lblImpact.AutoSize = true;
            this.lblImpact.Location = new System.Drawing.Point(8, 70);
            this.lblImpact.Text = "Коэффициент влияния:";

            // numImpact
            this.numImpact.BackColor = System.Drawing.Color.FromArgb(255, 248, 225);
            this.numImpact.DecimalPlaces = 3;
            this.numImpact.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            this.numImpact.Location = new System.Drawing.Point(150, 67);
            this.numImpact.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.numImpact.Size = new System.Drawing.Size(100, 23);
            this.numImpact.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // lblDescription
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(280, 70);
            this.lblDescription.Text = "Описание:";

            // txtDescription
            this.txtDescription.BackColor = System.Drawing.Color.FromArgb(255, 248, 225);
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDescription.Location = new System.Drawing.Point(350, 67);
            this.txtDescription.Multiline = true;
            this.txtDescription.Size = new System.Drawing.Size(410, 50);

            // btnSave
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(210, 180, 140);
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Location = new System.Drawing.Point(150, 135);
            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.Text = "💾 Сохранить";
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);

            // btnCancel
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(210, 180, 140);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Location = new System.Drawing.Point(260, 135);
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.Text = "❌ Отмена";
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(20, 385);
            this.lblStatus.Text = "Всего факторов: 0";

            // btnClose
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(210, 180, 140);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Location = new System.Drawing.Point(690, 349);
            this.btnClose.Size = new System.Drawing.Size(100, 35);
            this.btnClose.Text = "Закрыть";
            this.btnClose.Click += new System.EventHandler(this.BtnClose_Click);

            // ExternalFactorsForm
            this.BackColor = System.Drawing.Color.FromArgb(253, 245, 230);
            this.ClientSize = new System.Drawing.Size(832, 628);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Внешние факторы";

            ((System.ComponentModel.ISupportInitialize)(this.dgvFactors)).EndInit();
            this.grpEdit.ResumeLayout(false);
            this.grpEdit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numImpact)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}