using System;
using System.Windows.Forms;
using SupportTickets.DesktopClient.Models;
using SupportTickets.DesktopClient.Services;

namespace SupportTickets.DesktopClient
{
    public partial class LoginForm : Form
    {
        private readonly TicketApiClient _apiClient;

        public CurrentSession? Session { get; private set; }

        // This constructor is used at runtime, NOT by the designer
        public LoginForm(TicketApiClient apiClient)
        {
            _apiClient = apiClient;
            InitializeComponent();
        }

        // Parameterless constructor ONLY for the designer (optional but can help)
        public LoginForm()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            btnLogin.Enabled = false;
            try
            {
                var username = txtUsername.Text.Trim();
                var password = txtPassword.Text;

                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Username and password are required.");
                    return;
                }

                if (_apiClient == null)
                {
                    MessageBox.Show("API client is not initialized.");
                    return;
                }

                var session = await _apiClient.LoginAsync(username, password);
                if (session == null)
                {
                    MessageBox.Show("Invalid username or password.");
                    return;
                }

                Session = session;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login failed: {ex.Message}");
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }
    }
}