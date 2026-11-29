using System;
using System.Linq;
using System.Windows.Forms;
using Diplom.Models;
using Diplom.Services;

namespace Diplom.Forms
{
    public partial class BookingsForm : Form
    {
        private DatabaseService _db;
        private bool _isEditing = false;
        private int _currentEditId = -1;

        public BookingsForm()
        {
            InitializeComponent();
            _db = new DatabaseService();
            LoadData();
        }

        private void LoadData()
        {
            LoadRoomsCombo();
            dgvBookings.DataSource = null;
            dgvBookings.DataSource = DataStore.Bookings.Select(b => new
            {
                b.BookingId,
                Номер = GetRoomNumber(b.RoomId),
                Категория = GetRoomCategory(b.RoomId),
                b.GuestCount,
                Заезд = b.CheckInDate.ToShortDateString(),
                Выезд = b.CheckOutDate.ToShortDateString(),
                Цена = b.TotalPrice,
                Источник = b.BookingSource,
                Статус = b.Status,
                Телефон = b.CustomerPhone,
                Email = b.CustomerEmail
            }).ToList();

            dgvBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            lblStatus.Text = $"Всего бронирований: {DataStore.Bookings.Count}";
        }

        private void LoadRoomsCombo()
        {
            cmbRoomId.DataSource = null;
            cmbRoomId.DisplayMember = "RoomNumber";
            cmbRoomId.ValueMember = "RoomId";
            cmbRoomId.DataSource = DataStore.Rooms.ToList();
        }

        private string GetRoomNumber(int roomId)
        {
            return DataStore.Rooms.FirstOrDefault(r => r.RoomId == roomId)?.RoomNumber ?? "—";
        }

        private string GetRoomCategory(int roomId)
        {
            return DataStore.Rooms.FirstOrDefault(r => r.RoomId == roomId)?.Category ?? "—";
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (DataStore.Rooms.Count == 0)
            {
                MessageBox.Show("Сначала добавьте номера в справочник", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ClearFields();
            _isEditing = false;
            _currentEditId = -1;
            SetEditMode(true);
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvBookings.CurrentRow == null)
            {
                MessageBox.Show("Выберите бронирование для редактирования", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedBooking = GetSelectedBooking();
            if (selectedBooking == null) return;

            cmbRoomId.SelectedValue = selectedBooking.RoomId;
            dtpCheckIn.Value = selectedBooking.CheckInDate;
            dtpCheckOut.Value = selectedBooking.CheckOutDate;
            numGuestCount.Value = selectedBooking.GuestCount;
            txtCustomerPhone.Text = selectedBooking.CustomerPhone;
            txtCustomerEmail.Text = selectedBooking.CustomerEmail;
            cmbBookingSource.SelectedItem = selectedBooking.BookingSource;
            cmbBookingStatus.SelectedItem = selectedBooking.Status;
            txtNotes.Text = selectedBooking.Notes;

            _isEditing = true;
            _currentEditId = selectedBooking.BookingId;
            SetEditMode(true);
        }
    }
}