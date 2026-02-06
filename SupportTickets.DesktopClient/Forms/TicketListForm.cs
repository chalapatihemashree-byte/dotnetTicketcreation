using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using SupportTickets.DesktopClient.Models;
using SupportTickets.DesktopClient.Services;

namespace SupportTickets.DesktopClient
{
    public partial class TicketListForm : Form
    {
        private readonly TicketApiClient _apiClient;
        private readonly CurrentSession _session;

        public TicketListForm(TicketApiClient apiClient, CurrentSession session)
        {
            _apiClient = apiClient;
            _session = session;
            _apiClient.SetSession(session);

            InitializeComponent();
            Text = $"Tickets - {_session.Username} ({(_session.IsAdmin ? "Admin" : "User")})";

            dgvTickets.AutoGenerateColumns = false;
            dgvTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTickets.MultiSelect = false;

            // add columns in designer or code-behind (Id hidden, TicketNumber, Subject, Priority, Status, CreatedDate, AssignedTo)
        }

        private async void TicketListForm_Load(object sender, EventArgs e)
        {
            await LoadTicketsAsync();
        }

        private async Task LoadTicketsAsync()
        {
            try
            {
                dgvTickets.DataSource = null;
                var list = await _apiClient.GetTicketsAsync();
                dgvTickets.DataSource = list;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load tickets: {ex.Message}");
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadTicketsAsync();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            using var createForm = new TicketCreateForm(_apiClient);
            if (createForm.ShowDialog() == DialogResult.OK)
            {
                _ = LoadTicketsAsync();
            }
        }

        private async void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (dgvTickets.CurrentRow?.DataBoundItem is not TicketApiClient.TicketListItemDto item)
            {
                MessageBox.Show("Please select a ticket.");
                return;
            }

            var details = await _apiClient.GetTicketDetailsAsync(item.Id);
            if (details == null)
            {
                MessageBox.Show("Failed to load ticket details.");
                return;
            }

            using var detailsForm = new TicketDetailsForm(_apiClient, _session, details);
            detailsForm.ShowDialog();
            await LoadTicketsAsync();
        }
    }
}