namespace Diplom.Forms
{
    partial class BookingsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvBookings;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.GroupBox grpEdit;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnCancelBooking;

        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.ComboBox cmbRoomId;
        private System.Windows.Forms.Label lblCheckIn;
        private System.Windows.Forms.DateTimePicker dtpCheckIn;
        private System.Windows.Forms.Label lblCheckOut;
        private System.Windows.Forms.DateTimePicker dtpCheckOut;
        private System.Windows.Forms.Label lblGuestCount;
        private System.Windows.Forms.NumericUpDown numGuestCount;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtCustomerPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtCustomerEmail;
        private System.Windows.Forms.Label lblSource;
        private System.Windows.Forms.ComboBox cmbBookingSource;
        private System.Windows.Forms.Label lblStatusBooking;
        private System.Windows.Forms.ComboBox cmbBookingStatus;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Button btnExport;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvBookings = new System.Windows.Forms.DataGridView();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.grpEdit = new System.Windows.Forms.GroupBox();
            this.lblRoom = new System.Windows.Forms.Label();
            this.cmbRoomId = new System.Windows.Forms.ComboBox();
            this.lblCheckIn = new System.Windows.Forms.Label();
            this.dtpCheckIn = new System.Windows.Forms.DateTimePicker();
            this.lblCheckOut = new System.Windows.Forms.Label();
            this.dtpCheckOut = new System.Windows.Forms.DateTimePicker();
            this.lblGuestCount = new System.Windows.Forms.Label();
            this.numGuestCount = new System.Windows.Forms.NumericUpDown();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtCustomerPhone = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtCustomerEmail = new System.Windows.Forms.TextBox();
            this.lblSource = new System.Windows.Forms.Label();
            this.cmbBookingSource = new System.Windows.Forms.ComboBox();
            this.lblStatusBooking = new System.Windows.Forms.Label();
            this.cmbBookingStatus = new System.Windows.Forms.ComboBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnCancelBooking = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).BeginInit();
            this.grpEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGuestCount)).BeginInit();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();

            // dgvBookings
            this.dgvBookings.AllowUserToAddRows = false;
            this.dgvBookings.AllowUserToDeleteRows = false;
            this.dgvBookings.BackgroundColor = System.Drawing.Color.FromArgb(255, 248, 225);
            this.dgvBookings.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvBookings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBookings.Location = new System.Drawing.Point(20, 65);
            this.dgvBookings.ReadOnly = true;
            this.dgvBookings.RowHeadersVisible = false;
            this.dgvBookings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBookings.Size = new System.Drawing.Size(786, 350);

            // btnAdd
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(210, 180, 140);
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Location = new System.Drawing.Point(820, 65);
            this.btnAdd.Size = new System.Drawing.Size(110, 35);
            this.btnAdd.Text = "➕ Добавить";
            this.btnAdd.Click += new System.EventHandler(this.BtnAdd_Click);

            // btnEdit
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(210, 180, 140);
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Location = new System.Drawing.Point(820, 106);
            this.btnEdit.Size = new System.Drawing.Size(110, 35);
            this.btnEdit.Text = "✏ Редактировать";
            this.btnEdit.Click += new System.EventHandler(this.BtnEdit_Click);

            // btnDelete
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(210, 180, 140);
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Location = new System.Drawing.Point(820, 147);
            this.btnDelete.Size = new System.Drawing.Size(110, 35);
            this.btnDelete.Text = "🗑 Удалить";
            this.btnDelete.Click += new System.EventHandler(this.BtnDelete_Click);

            // btnCancelBooking
            this.btnCancelBooking.BackColor = System.Drawing.Color.FromArgb(210, 180, 140);
            this.btnCancelBooking.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelBooking.Location = new System.Drawing.Point(820, 188);
            this.btnCancelBooking.Size = new System.Drawing.Size(110, 35);
            this.btnCancelBooking.Text = "❌ Отменить";
            this.btnCancelBooking.Click += new System.EventHandler(this.BtnCancelBooking_Click);

            // grpEdit
            this.grpEdit.BackColor = System.Drawing.Color.FromArgb(255, 248, 225);
            this.grpEdit.Controls.Add(this.lblRoom);
            this.grpEdit.Controls.Add(this.cmbRoomId);
            this.grpEdit.Controls.Add(this.lblCheckIn);
            this.grpEdit.Controls.Add(this.dtpCheckIn);
            this.grpEdit.Controls.Add(this.lblCheckOut);
            this.grpEdit.Controls.Add(this.dtpCheckOut);
            this.grpEdit.Controls.Add(this.lblGuestCount);
            this.grpEdit.Controls.Add(this.numGuestCount);
            this.grpEdit.Controls.Add(this.lblPhone);
            this.grpEdit.Controls.Add(this.txtCustomerPhone);
            this.grpEdit.Controls.Add(this.lblEmail);
            this.grpEdit.Controls.Add(this.txtCustomerEmail);
            this.grpEdit.Controls.Add(this.lblSource);
            this.grpEdit.Controls.Add(this.cmbBookingSource);
            this.grpEdit.Controls.Add(this.lblStatusBooking);
            this.grpEdit.Controls.Add(this.cmbBookingStatus);
            this.grpEdit.Controls.Add(this.lblNotes);
            this.grpEdit.Controls.Add(this.txtNotes);
            this.grpEdit.Controls.Add(this.btnSave);
            this.grpEdit.Controls.Add(this.btnCancel);
            this.grpEdit.Enabled = false;
            this.grpEdit.Location = new System.Drawing.Point(20, 430);
            this.grpEdit.Size = new System.Drawing.Size(910, 200);

            // lblRoom
            this.lblRoom.AutoSize = true;
            this.lblRoom.Location = new System.Drawing.Point(15, 28);
            this.lblRoom.Text = "Номер:";

            // cmbRoomId
            this.cmbRoomId.BackColor = System.Drawing.Color.FromArgb(255, 248, 225);
            this.cmbRoomId.DisplayMember = "RoomNumber";
            this.cmbRoomId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRoomId.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbRoomId.Location = new System.Drawing.Point(100, 25);
            this.cmbRoomId.Size = new System.Drawing.Size(120, 23);
            this.cmbRoomId.ValueMember = "RoomId";

            // lblCheckIn
            this.lblCheckIn.AutoSize = true;
            this.lblCheckIn.Location = new System.Drawing.Point(240, 28);
            this.lblCheckIn.Text = "Дата заезда:";

            // dtpCheckIn
            this.dtpCheckIn.Location = new System.Drawing.Point(330, 25);
            this.dtpCheckIn.Size = new System.Drawing.Size(130, 23);

            // lblCheckOut
            this.lblCheckOut.AutoSize = true;
            this.lblCheckOut.Location = new System.Drawing.Point(480, 28);
            this.lblCheckOut.Text = "Дата выезда:";

            // dtpCheckOut
            this.dtpCheckOut.Location = new System.Drawing.Point(575, 25);
            this.dtpCheckOut.Size = new System.Drawing.Size(130, 23);

            // lblGuestCount
            this.lblGuestCount.AutoSize = true;
            this.lblGuestCount.Location = new System.Drawing.Point(720, 28);
            this.lblGuestCount.Text = "Кол-во гостей:";

            // numGuestCount
            this.numGuestCount.Location = new System.Drawing.Point(810, 25);
            this.numGuestCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numGuestCount.Size = new System.Drawing.Size(50, 23);
            this.numGuestCount.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // lblPhone
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(15, 65);
            this.lblPhone.Text = "Телефон:";

            // txtCustomerPhone
            this.txtCustomerPhone.BackColor = System.Drawing.Color.FromArgb(255, 248, 225);
            this.txtCustomerPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCustomerPhone.Location = new System.Drawing.Point(100, 62);
            this.txtCustomerPhone.Size = new System.Drawing.Size(160, 23);

            // lblEmail
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(280, 65);
            this.lblEmail.Text = "Email:";

            // txtCustomerEmail
            this.txtCustomerEmail.BackColor = System.Drawing.Color.FromArgb(255, 248, 225);
            this.txtCustomerEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCustomerEmail.Location = new System.Drawing.Point(330, 62);
            this.txtCustomerEmail.Size = new System.Drawing.Size(160, 23);

            // lblSource
            this.lblSource.AutoSize = true;
            this.lblSource.Location = new System.Drawing.Point(510, 65);
            this.lblSource.Text = "Источник:";

            // cmbBookingSource
            this.cmbBookingSource.BackColor = System.Drawing.Color.FromArgb(255, 248, 225);
            this.cmbBookingSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBookingSource.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbBookingSource.Items.AddRange(new object[] { "Яндекс.Путешествия", "Туту.ру", "Прямой звонок", "Сайт отеля", "Booking.com", "Другое" });
            this.cmbBookingSource.Location = new System.Drawing.Point(585, 62);
            this.cmbBookingSource.Size = new System.Drawing.Size(140, 23);

            // lblStatusBooking
            this.lblStatusBooking.AutoSize = true;
            this.lblStatusBooking.Location = new System.Drawing.Point(740, 65);
            this.lblStatusBooking.Text = "Статус:";

            // cmbBookingStatus
            this.cmbBookingStatus.BackColor = System.Drawing.Color.FromArgb(255, 248, 225);
            this.cmbBookingStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBookingStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbBookingStatus.Items.AddRange(new object[] { "подтверждено", "отменено", "завершено", "не заехал" });
            this.cmbBookingStatus.Location = new System.Drawing.Point(795, 62);
            this.cmbBookingStatus.Size = new System.Drawing.Size(88, 23);

            // lblNotes
            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(15, 105);
            this.lblNotes.Text = "Примечание:";

            // txtNotes
            this.txtNotes.BackColor = System.Drawing.Color.FromArgb(255, 248, 225);
            this.txtNotes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNotes.Location = new System.Drawing.Point(100, 102);
            this.txtNotes.Multiline = true;
            this.txtNotes.Size = new System.Drawing.Size(600, 50);

            // btnSave
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(210, 180, 140);
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Location = new System.Drawing.Point(243, 165);
            this.btnSave.Size = new System.Drawing.Size(97, 30);
            this.btnSave.Text = "💾 Сохранить";
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);

            // btnExport
            this.btnExport = new System.Windows.Forms.Button();
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(210, 180, 140);
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Location = new System.Drawing.Point(820, 229);
            this.btnExport.Size = new System.Drawing.Size(110, 35);
            this.btnExport.Text = "📤 Экспорт";
            this.btnExport.Click += new System.EventHandler(this.BtnExport_Click);

            // btnCancel
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(210, 180, 140);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Location = new System.Drawing.Point(350, 165);
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.Text = "❌ Отмена";
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(20, 645);
            this.lblStatus.Text = "Всего бронирований: 0";

            // btnClose
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(210, 180, 140);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Location = new System.Drawing.Point(820, 640);
            this.btnClose.Size = new System.Drawing.Size(100, 30);
            this.btnClose.Text = "Закрыть";
            this.btnClose.Click += new System.EventHandler(this.BtnClose_Click);

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(210, 180, 140);
            this.pnlHeader.Controls.Add(this.lblFormTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(950, 50);

            // lblFormTitle
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(62, 44, 28);
            this.lblFormTitle.Location = new System.Drawing.Point(20, 12);
            this.lblFormTitle.Text = "Управление бронированиями";

            // BookingsForm
            this.BackColor = System.Drawing.Color.FromArgb(253, 245, 230);
            this.ClientSize = new System.Drawing.Size(950, 690);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.grpEdit);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.btnCancelBooking);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dgvBookings);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Управление бронированиями";
            this.Load += new System.EventHandler(this.BookingsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).EndInit();
            this.grpEdit.ResumeLayout(false);
            this.grpEdit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGuestCount)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}