using System.Windows.Forms;

namespace SupportTickets.DesktopClient
{
    partial class TicketCreateForm
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtSubject;
        private TextBox txtDescription;
        private ComboBox cmbPriority;
        private Button btnSubmit;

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
            txtSubject = new TextBox();
            txtDescription = new TextBox();
            cmbPriority = new ComboBox();
            btnSubmit = new Button();
            SuspendLayout();

            // txtSubject
            txtSubject.Location = new System.Drawing.Point(20, 20);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new System.Drawing.Size(350, 23);
            txtSubject.TabIndex = 0;
            txtSubject.PlaceholderText = "Subject";

            // txtDescription
            txtDescription.Location = new System.Drawing.Point(20, 60);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new System.Drawing.Size(350, 120);
            txtDescription.TabIndex = 1;

            // cmbPriority
            cmbPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPriority.Location = new System.Drawing.Point(20, 190);
            cmbPriority.Name = "cmbPriority";
            cmbPriority.Size = new System.Drawing.Size(150, 23);
            cmbPriority.TabIndex = 2;

            // btnSubmit
            btnSubmit.Location = new System.Drawing.Point(20, 230);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new System.Drawing.Size(75, 23);
            btnSubmit.TabIndex = 3;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;

            // TicketCreateForm
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(400, 280);
            Controls.Add(txtSubject);
            Controls.Add(txtDescription);
            Controls.Add(cmbPriority);
            Controls.Add(btnSubmit);
            Name = "TicketCreateForm";
            Text = "Create Ticket";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}