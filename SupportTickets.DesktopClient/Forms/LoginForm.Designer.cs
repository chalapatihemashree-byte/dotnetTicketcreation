using System.Windows.Forms;

namespace SupportTickets.DesktopClient
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            SuspendLayout();

            // txtUsername
            txtUsername.Location = new System.Drawing.Point(20, 20);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new System.Drawing.Size(220, 23);
            txtUsername.TabIndex = 0;
            txtUsername.PlaceholderText = "Username";

            // txtPassword
            txtPassword.Location = new System.Drawing.Point(20, 60);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new System.Drawing.Size(220, 23);
            txtPassword.TabIndex = 1;
            txtPassword.PlaceholderText = "Password";

            // btnLogin
            btnLogin.Location = new System.Drawing.Point(20, 100);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new System.Drawing.Size(75, 23);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;

            // LoginForm
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(270, 150);
            Controls.Add(txtUsername);
            Controls.Add(txtPassword);
            Controls.Add(btnLogin);
            Name = "LoginForm";
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}