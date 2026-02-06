using System.Windows.Forms;

namespace SupportTickets.DesktopClient
{
    partial class TicketDetailsForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTicketNumber;
        private Label lblSubject;
        private TextBox txtDescription;
        private Label lblPriority;
        private Label lblStatus;
        private Label lblCreatedDate;
        private Label lblAssignedTo;

        private ListBox lstComments;
        private ListBox lstHistory;

        private Panel pnlAdmin;
        private ComboBox cmbStatus;
        private TextBox txtStatusNote;
        private Button btnChangeStatus;

        private TextBox txtNewComment;
        private CheckBox chkInternal;
        private Button btnAddComment;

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
            lblTicketNumber = new Label();
            lblSubject = new Label();
            txtDescription = new TextBox();
            lblPriority = new Label();
            lblStatus = new Label();
            lblCreatedDate = new Label();
            lblAssignedTo = new Label();
            lstComments = new ListBox();
            lstHistory = new ListBox();
            pnlAdmin = new Panel();
            cmbStatus = new ComboBox();
            txtStatusNote = new TextBox();
            btnChangeStatus = new Button();
            txtNewComment = new TextBox();
            chkInternal = new CheckBox();
            btnAddComment = new Button();
            pnlAdmin.SuspendLayout();
            SuspendLayout();

            // lblTicketNumber
            lblTicketNumber.AutoSize = true;
            lblTicketNumber.Location = new System.Drawing.Point(20, 20);
            lblTicketNumber.Name = "lblTicketNumber";
            lblTicketNumber.Size = new System.Drawing.Size(83, 15);
            lblTicketNumber.TabIndex = 0;
            lblTicketNumber.Text = "TicketNumber";

            // lblSubject
            lblSubject.AutoSize = true;
            lblSubject.Location = new System.Drawing.Point(20, 45);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new System.Drawing.Size(47, 15);
            lblSubject.TabIndex = 1;
            lblSubject.Text = "Subject";

            // txtDescription
            txtDescription.Location = new System.Drawing.Point(20, 70);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ReadOnly = true;
            txtDescription.Size = new System.Drawing.Size(400, 100);
            txtDescription.TabIndex = 2;

            // lblPriority
            lblPriority.AutoSize = true;
            lblPriority.Location = new System.Drawing.Point(20, 180);
            lblPriority.Name = "lblPriority";
            lblPriority.Size = new System.Drawing.Size(46, 15);
            lblPriority.TabIndex = 3;
            lblPriority.Text = "Priority";

            // lblStatus
            lblStatus.AutoSize = true;
            lblStatus.Location = new System.Drawing.Point(20, 205);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(39, 15);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Status";

            // lblCreatedDate
            lblCreatedDate.AutoSize = true;
            lblCreatedDate.Location = new System.Drawing.Point(20, 230);
            lblCreatedDate.Name = "lblCreatedDate";
            lblCreatedDate.Size = new System.Drawing.Size(76, 15);
            lblCreatedDate.TabIndex = 5;
            lblCreatedDate.Text = "CreatedDate";

            // lblAssignedTo
            lblAssignedTo.AutoSize = true;
            lblAssignedTo.Location = new System.Drawing.Point(20, 255);
            lblAssignedTo.Name = "lblAssignedTo";
            lblAssignedTo.Size = new System.Drawing.Size(70, 15);
            lblAssignedTo.TabIndex = 6;
            lblAssignedTo.Text = "AssignedTo";

            // lstComments
            lstComments.Location = new System.Drawing.Point(20, 280);
            lstComments.Name = "lstComments";
            lstComments.Size = new System.Drawing.Size(400, 94);
            lstComments.TabIndex = 7;

            // lstHistory
            lstHistory.Location = new System.Drawing.Point(20, 380);
            lstHistory.Name = "lstHistory";
            lstHistory.Size = new System.Drawing.Size(400, 94);
            lstHistory.TabIndex = 8;

            // pnlAdmin
            pnlAdmin.Controls.Add(cmbStatus);
            pnlAdmin.Controls.Add(txtStatusNote);
            pnlAdmin.Controls.Add(btnChangeStatus);
            pnlAdmin.Location = new System.Drawing.Point(440, 20);
            pnlAdmin.Name = "pnlAdmin";
            pnlAdmin.Size = new System.Drawing.Size(320, 150);
            pnlAdmin.TabIndex = 9;

            // cmbStatus
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Location = new System.Drawing.Point(10, 10);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new System.Drawing.Size(200, 23);
            cmbStatus.TabIndex = 0;

            // txtStatusNote
            txtStatusNote.Location = new System.Drawing.Point(10, 45);
            txtStatusNote.Multiline = true;
            txtStatusNote.Name = "txtStatusNote";
            txtStatusNote.Size = new System.Drawing.Size(200, 60);
            txtStatusNote.TabIndex = 1;

            // btnChangeStatus
            btnChangeStatus.Location = new System.Drawing.Point(10, 115);
            btnChangeStatus.Name = "btnChangeStatus";
            btnChangeStatus.Size = new System.Drawing.Size(100, 23);
            btnChangeStatus.TabIndex = 2;
            btnChangeStatus.Text = "Change Status";
            btnChangeStatus.UseVisualStyleBackColor = true;
            btnChangeStatus.Click += btnChangeStatus_Click;

            // txtNewComment
            txtNewComment.Location = new System.Drawing.Point(440, 190);
            txtNewComment.Multiline = true;
            txtNewComment.Name = "txtNewComment";
            txtNewComment.Size = new System.Drawing.Size(320, 80);
            txtNewComment.TabIndex = 10;

            // chkInternal
            chkInternal.AutoSize = true;
            chkInternal.Location = new System.Drawing.Point(440, 280);
            chkInternal.Name = "chkInternal";
            chkInternal.Size = new System.Drawing.Size(66, 19);
            chkInternal.TabIndex = 11;
            chkInternal.Text = "Internal";
            chkInternal.UseVisualStyleBackColor = true;

            // btnAddComment
            btnAddComment.Location = new System.Drawing.Point(440, 305);
            btnAddComment.Name = "btnAddComment";
            btnAddComment.Size = new System.Drawing.Size(110, 23);
            btnAddComment.TabIndex = 12;
            btnAddComment.Text = "Add Comment";
            btnAddComment.UseVisualStyleBackColor = true;
            btnAddComment.Click += btnAddComment_Click;

            // TicketDetailsForm
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(784, 491);
            Controls.Add(lblTicketNumber);
            Controls.Add(lblSubject);
            Controls.Add(txtDescription);
            Controls.Add(lblPriority);
            Controls.Add(lblStatus);
            Controls.Add(lblCreatedDate);
            Controls.Add(lblAssignedTo);
            Controls.Add(lstComments);
            Controls.Add(lstHistory);
            Controls.Add(pnlAdmin);
            Controls.Add(txtNewComment);
            Controls.Add(chkInternal);
            Controls.Add(btnAddComment);
            Name = "TicketDetailsForm";
            Text = "Ticket Details";
            Load += TicketDetailsForm_Load;
            pnlAdmin.ResumeLayout(false);
            pnlAdmin.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}