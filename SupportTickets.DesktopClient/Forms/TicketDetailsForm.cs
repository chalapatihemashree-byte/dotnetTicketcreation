using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using SupportTickets.DesktopClient.Models;
using SupportTickets.DesktopClient.Services;

namespace SupportTickets.DesktopClient
{
    public partial class TicketDetailsForm : Form
    {
        private readonly TicketApiClient _apiClient;
        private readonly CurrentSession _session;
        private TicketApiClient.TicketDetailDto _ticket;

        public TicketDetailsForm(TicketApiClient apiClient, CurrentSession session, TicketApiClient.TicketDetailDto ticket)
        {
            _apiClient = apiClient;
            _session = session;
            _ticket = ticket;

            InitializeComponent();
        }

        private void TicketDetailsForm_Load(object sender, EventArgs e)
        {
            BindTicket();
            SetupAdminControls();
        }

        private void BindTicket()
        {
            lblTicketNumber.Text = _ticket.TicketNumber;
            lblSubject.Text = _ticket.Subject;
            txtDescription.Text = _ticket.Description;
            lblPriority.Text = _ticket.Priority;
            lblStatus.Text = _ticket.Status;
            lblCreatedDate.Text = _ticket.CreatedDateUtc.ToString("g");
            lblAssignedTo.Text = _ticket.AssignedTo ?? "-";

            lstComments.Items.Clear();
            foreach (var c in _ticket.Comments)
            {
                lstComments.Items.Add(
                    $"{c.CommentedAtUtc:g} - {c.CommentedBy}{(c.IsInternal ? " [internal]" : "")}: {c.CommentText}");
            }

            lstHistory.Items.Clear();
            foreach (var h in _ticket.History)
            {
                lstHistory.Items.Add(
                    $"{h.UpdatedAtUtc:g} - {h.ChangedBy}: {h.FromStatus} -> {h.ToStatus} ({h.Note})");
            }
        }

        private void SetupAdminControls()
        {
            pnlAdmin.Visible = _session.IsAdmin;

            if (_session.IsAdmin)
            {
                cmbStatus.Items.Clear();
                cmbStatus.Items.AddRange(new[] { "Open", "In Progress", "Closed" });
                cmbStatus.SelectedItem = _ticket.Status;

                // TODO: populate cmbAssignTo from API (admin users).
                // For first pass, you can disable assign or hardcode a list.
            }
        }

        private async void btnAddComment_Click(object sender, EventArgs e)
        {
            var text = txtNewComment.Text.Trim();
            var isInternal = chkInternal.Checked;

            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show("Comment text is required.");
                return;
            }

            try
            {
                var ok = await _apiClient.AddCommentAsync(_ticket.Id, text, isInternal);
                if (!ok)
                {
                    MessageBox.Show("Failed to add comment.");
                    return;
                }

                txtNewComment.Clear();
                chkInternal.Checked = false;

                var details = await _apiClient.GetTicketDetailsAsync(_ticket.Id);
                if (details != null)
                {
                    _ticket = details;
                    BindTicket();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding comment: {ex.Message}");
            }
        }

        private async void btnChangeStatus_Click(object sender, EventArgs e)
        {
            if (!_session.IsAdmin)
            {
                MessageBox.Show("Only admin can change status.");
                return;
            }

            var newStatus = cmbStatus.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(newStatus))
            {
                MessageBox.Show("Select a status.");
                return;
            }

            try
            {
                var ok = await _apiClient.UpdateStatusAsync(_ticket.Id, newStatus, txtStatusNote.Text.Trim());
                if (!ok)
                {
                    MessageBox.Show("Failed to update status.");
                    return;
                }

                var details = await _apiClient.GetTicketDetailsAsync(_ticket.Id);
                if (details != null)
                {
                    _ticket = details;
                    BindTicket();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating status: {ex.Message}");
            }
        }

        // Similar handler for btnAssign_Click once you have admins list.
    }
}