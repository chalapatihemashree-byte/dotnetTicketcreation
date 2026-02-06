using System;
using System.Windows.Forms;
using SupportTickets.DesktopClient.Services;

namespace SupportTickets.DesktopClient
{
    public partial class TicketCreateForm : Form
    {
        private readonly TicketApiClient _apiClient;

        public TicketCreateForm(TicketApiClient apiClient)
        {
            _apiClient = apiClient;
            InitializeComponent();

            cmbPriority.Items.AddRange(new[] { "Low", "Medium", "High" });
            cmbPriority.SelectedIndex = 0;
        }

        private async void btnSubmit_Click(object sender, EventArgs e)
        {
            var subject = txtSubject.Text.Trim();
            var description = txtDescription.Text.Trim();
            var priority = cmbPriority.SelectedItem?.ToString() ?? "Low";

            if (string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(description))
            {
                MessageBox.Show("Subject and Description are required.");
                return;
            }

            try
            {
                var req = new TicketApiClient.CreateTicketRequest(subject, description, priority);
                var ok = await _apiClient.CreateTicketAsync(req);
                if (!ok)
                {
                    MessageBox.Show("Failed to create ticket.");
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating ticket: {ex.Message}");
            }
        }
    }
}