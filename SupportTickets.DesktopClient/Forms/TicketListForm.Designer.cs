using System.Windows.Forms;

namespace SupportTickets.DesktopClient
{
    partial class TicketListForm
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgvTickets;
        private Button btnRefresh;
        private Button btnCreate;
        private Button btnViewDetails;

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
            dgvTickets = new DataGridView();
            btnRefresh = new Button();
            btnCreate = new Button();
            btnViewDetails = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTickets).BeginInit();
            SuspendLayout();

            // dgvTickets
            dgvTickets.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTickets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTickets.Location = new System.Drawing.Point(12, 12);
            dgvTickets.Name = "dgvTickets";
            dgvTickets.RowTemplate.Height = 25;
            dgvTickets.Size = new System.Drawing.Size(760, 380);
            dgvTickets.TabIndex = 0;

            // btnRefresh
            btnRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRefresh.Location = new System.Drawing.Point(12, 405);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new System.Drawing.Size(75, 23);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;

            // btnCreate
            btnCreate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCreate.Location = new System.Drawing.Point(93, 405);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new System.Drawing.Size(95, 23);
            btnCreate.TabIndex = 2;
            btnCreate.Text = "Create Ticket";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;

            // btnViewDetails
            btnViewDetails.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnViewDetails.Location = new System.Drawing.Point(194, 405);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new System.Drawing.Size(95, 23);
            btnViewDetails.TabIndex = 3;
            btnViewDetails.Text = "View Details";
            btnViewDetails.UseVisualStyleBackColor = true;
            btnViewDetails.Click += btnViewDetails_Click;

            // TicketListForm
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(784, 441);
            Controls.Add(dgvTickets);
            Controls.Add(btnRefresh);
            Controls.Add(btnCreate);
            Controls.Add(btnViewDetails);
            Name = "TicketListForm";
            Text = "Tickets";
            Load += TicketListForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTickets).EndInit();
            ResumeLayout(false);
        }
    }
}