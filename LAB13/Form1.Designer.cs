namespace LAB13
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.Label lblAllCustomers;
        private System.Windows.Forms.Label lblSubscribers;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Label lblLog;

        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.TextBox txtLog;

        private System.Windows.Forms.ListBox lstAllCustomers;
        private System.Windows.Forms.ListBox lstSubscribers;

        private System.Windows.Forms.Button btnAddCustomer;
        private System.Windows.Forms.Button btnSubscribe;
        private System.Windows.Forms.Button btnUnsubscribe;
        private System.Windows.Forms.Button btnSendMessage;
        private System.Windows.Forms.Button btnClearLog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.lblAllCustomers = new System.Windows.Forms.Label();
            this.lblSubscribers = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();
            this.lblLog = new System.Windows.Forms.Label();

            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.txtMessage = new System.Windows.Forms.TextBox();
            this.txtLog = new System.Windows.Forms.TextBox();

            this.lstAllCustomers = new System.Windows.Forms.ListBox();
            this.lstSubscribers = new System.Windows.Forms.ListBox();

            this.btnAddCustomer = new System.Windows.Forms.Button();
            this.btnSubscribe = new System.Windows.Forms.Button();
            this.btnUnsubscribe = new System.Windows.Forms.Button();
            this.btnSendMessage = new System.Windows.Forms.Button();
            this.btnClearLog = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(250, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(404, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Рекламна розсилка магазину техніки";

            // lblCustomerName
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Location = new System.Drawing.Point(30, 80);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(70, 13);
            this.lblCustomerName.TabIndex = 1;
            this.lblCustomerName.Text = "Ім'я клієнта:";

            // txtCustomerName
            this.txtCustomerName.Location = new System.Drawing.Point(30, 105);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(220, 20);
            this.txtCustomerName.TabIndex = 2;

            // btnAddCustomer
            this.btnAddCustomer.Location = new System.Drawing.Point(270, 102);
            this.btnAddCustomer.Name = "btnAddCustomer";
            this.btnAddCustomer.Size = new System.Drawing.Size(150, 30);
            this.btnAddCustomer.TabIndex = 3;
            this.btnAddCustomer.Text = "Додати клієнта";
            this.btnAddCustomer.UseVisualStyleBackColor = true;
            this.btnAddCustomer.Click += new System.EventHandler(this.BtnAddCustomer_Click);

            // lblAllCustomers
            this.lblAllCustomers.AutoSize = true;
            this.lblAllCustomers.Location = new System.Drawing.Point(30, 160);
            this.lblAllCustomers.Name = "lblAllCustomers";
            this.lblAllCustomers.Size = new System.Drawing.Size(61, 13);
            this.lblAllCustomers.TabIndex = 4;
            this.lblAllCustomers.Text = "Усі клієнти:";

            // lstAllCustomers
            this.lstAllCustomers.FormattingEnabled = true;
            this.lstAllCustomers.Location = new System.Drawing.Point(30, 185);
            this.lstAllCustomers.Name = "lstAllCustomers";
            this.lstAllCustomers.Size = new System.Drawing.Size(260, 160);
            this.lstAllCustomers.TabIndex = 5;

            // btnSubscribe
            this.btnSubscribe.Location = new System.Drawing.Point(340, 205);
            this.btnSubscribe.Name = "btnSubscribe";
            this.btnSubscribe.Size = new System.Drawing.Size(160, 40);
            this.btnSubscribe.TabIndex = 6;
            this.btnSubscribe.Text = "Підписати →";
            this.btnSubscribe.UseVisualStyleBackColor = true;
            this.btnSubscribe.Click += new System.EventHandler(this.BtnSubscribe_Click);

            // btnUnsubscribe
            this.btnUnsubscribe.Location = new System.Drawing.Point(340, 265);
            this.btnUnsubscribe.Name = "btnUnsubscribe";
            this.btnUnsubscribe.Size = new System.Drawing.Size(160, 40);
            this.btnUnsubscribe.TabIndex = 7;
            this.btnUnsubscribe.Text = "← Відписати";
            this.btnUnsubscribe.UseVisualStyleBackColor = true;
            this.btnUnsubscribe.Click += new System.EventHandler(this.BtnUnsubscribe_Click);

            // lblSubscribers
            this.lblSubscribers.AutoSize = true;
            this.lblSubscribers.Location = new System.Drawing.Point(560, 160);
            this.lblSubscribers.Name = "lblSubscribers";
            this.lblSubscribers.Size = new System.Drawing.Size(113, 13);
            this.lblSubscribers.TabIndex = 8;
            this.lblSubscribers.Text = "Підписники розсилки:";

            // lstSubscribers
            this.lstSubscribers.FormattingEnabled = true;
            this.lstSubscribers.Location = new System.Drawing.Point(560, 185);
            this.lstSubscribers.Name = "lstSubscribers";
            this.lstSubscribers.Size = new System.Drawing.Size(280, 160);
            this.lstSubscribers.TabIndex = 9;

            // lblMessage
            this.lblMessage.AutoSize = true;
            this.lblMessage.Location = new System.Drawing.Point(30, 370);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(131, 13);
            this.lblMessage.TabIndex = 10;
            this.lblMessage.Text = "Рекламне повідомлення:";

            // txtMessage
            this.txtMessage.Location = new System.Drawing.Point(30, 395);
            this.txtMessage.Name = "txtMessage";
            this.txtMessage.Size = new System.Drawing.Size(520, 20);
            this.txtMessage.TabIndex = 11;

            // btnSendMessage
            this.btnSendMessage.Location = new System.Drawing.Point(580, 392);
            this.btnSendMessage.Name = "btnSendMessage";
            this.btnSendMessage.Size = new System.Drawing.Size(180, 30);
            this.btnSendMessage.TabIndex = 12;
            this.btnSendMessage.Text = "Надіслати рекламу";
            this.btnSendMessage.UseVisualStyleBackColor = true;
            this.btnSendMessage.Click += new System.EventHandler(this.BtnSendMessage_Click);

            // lblLog
            this.lblLog.AutoSize = true;
            this.lblLog.Location = new System.Drawing.Point(30, 445);
            this.lblLog.Name = "lblLog";
            this.lblLog.Size = new System.Drawing.Size(94, 13);
            this.lblLog.TabIndex = 13;
            this.lblLog.Text = "Журнал розсилки:";

            // txtLog
            this.txtLog.Location = new System.Drawing.Point(30, 470);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(730, 120);
            this.txtLog.TabIndex = 14;

            // btnClearLog
            this.btnClearLog.Location = new System.Drawing.Point(775, 470);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(90, 30);
            this.btnClearLog.TabIndex = 15;
            this.btnClearLog.Text = "Очистити";
            this.btnClearLog.UseVisualStyleBackColor = true;
            this.btnClearLog.Click += new System.EventHandler(this.BtnClearLog_Click);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 620);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblCustomerName);
            this.Controls.Add(this.txtCustomerName);
            this.Controls.Add(this.btnAddCustomer);
            this.Controls.Add(this.lblAllCustomers);
            this.Controls.Add(this.lstAllCustomers);
            this.Controls.Add(this.btnSubscribe);
            this.Controls.Add(this.btnUnsubscribe);
            this.Controls.Add(this.lblSubscribers);
            this.Controls.Add(this.lstSubscribers);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.txtMessage);
            this.Controls.Add(this.btnSendMessage);
            this.Controls.Add(this.lblLog);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.btnClearLog);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Імітація рекламної розсилки магазину техніки";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}