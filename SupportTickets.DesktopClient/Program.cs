using System;
using System.Windows.Forms;
using SupportTickets.DesktopClient.Models;
using SupportTickets.DesktopClient.Services;

namespace SupportTickets.DesktopClient
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // This MUST match your running API base URL
            var apiBaseUrl = "https://localhost:7059/";
            var apiClient = new TicketApiClient(apiBaseUrl);

            using var loginForm = new LoginForm(apiClient);
            if (loginForm.ShowDialog() == DialogResult.OK && loginForm.Session != null)
            {
                apiClient.SetSession(loginForm.Session);
                Application.Run(new TicketListForm(apiClient, loginForm.Session));
            }
        }
    }
}