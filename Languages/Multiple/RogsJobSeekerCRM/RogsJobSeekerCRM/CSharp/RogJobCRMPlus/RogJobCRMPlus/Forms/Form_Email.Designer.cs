namespace RogJobCRMPlus.Forms
{
    partial class frmEmail
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEmail));
            this.BTNSend = new System.Windows.Forms.Button();
            this.LVEmailAddresses = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.LVErrors = new System.Windows.Forms.ListView();
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.STAStatus = new System.Windows.Forms.StatusStrip();
            this.STAPRGSending = new System.Windows.Forms.ToolStripProgressBar();
            this.LVSent = new System.Windows.Forms.ListView();
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label3 = new System.Windows.Forms.Label();
            this.LBLCV = new System.Windows.Forms.Label();
            this.LBLEmailBody = new System.Windows.Forms.Label();
            this.LBLEMailAddresses = new System.Windows.Forms.Label();
            this.BTNCV = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.TXTEmailSubject = new System.Windows.Forms.TextBox();
            this.CMBEMH_Type = new System.Windows.Forms.ComboBox();
            this.LBLEMH_Type = new System.Windows.Forms.Label();
            this.PANTitle = new System.Windows.Forms.Panel();
            this.BTNClose = new System.Windows.Forms.Button();
            this.LBLTitle = new System.Windows.Forms.Label();
            this.CMBEMB_Type = new System.Windows.Forms.ComboBox();
            this.LBLEMB_Type = new System.Windows.Forms.Label();
            this.BTNView = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.LBLID = new System.Windows.Forms.Label();
            this.TXTEMH_LastSent = new System.Windows.Forms.TextBox();
            this.STAStatus.SuspendLayout();
            this.PANTitle.SuspendLayout();
            this.SuspendLayout();
            // 
            // BTNSend
            // 
            this.BTNSend.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNSend.Location = new System.Drawing.Point(12, 559);
            this.BTNSend.Name = "BTNSend";
            this.BTNSend.Size = new System.Drawing.Size(105, 36);
            this.BTNSend.TabIndex = 4;
            this.BTNSend.Text = "Send EMail";
            this.BTNSend.UseVisualStyleBackColor = true;
            this.BTNSend.Click += new System.EventHandler(this.BTNSend_Click);
            // 
            // LVEmailAddresses
            // 
            this.LVEmailAddresses.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader8});
            this.LVEmailAddresses.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LVEmailAddresses.HideSelection = false;
            this.LVEmailAddresses.Location = new System.Drawing.Point(12, 191);
            this.LVEmailAddresses.Name = "LVEmailAddresses";
            this.LVEmailAddresses.ShowItemToolTips = true;
            this.LVEmailAddresses.Size = new System.Drawing.Size(530, 175);
            this.LVEmailAddresses.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.LVEmailAddresses.TabIndex = 2;
            this.LVEmailAddresses.TabStop = false;
            this.LVEmailAddresses.UseCompatibleStateImageBehavior = false;
            this.LVEmailAddresses.View = System.Windows.Forms.View.Details;
            this.LVEmailAddresses.KeyDown += new System.Windows.Forms.KeyEventHandler(this.LVEmailAddresses_KeyDown);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Name";
            this.columnHeader1.Width = 200;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Email";
            this.columnHeader2.Width = 220;
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "Last Emailed";
            this.columnHeader8.Width = 140;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(13, 173);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(184, 17);
            this.label1.TabIndex = 3;
            this.label1.Text = "Email Address File Contents";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(14, 378);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(128, 17);
            this.label2.TabIndex = 4;
            this.label2.Text = "Could Not Be Sent:";
            // 
            // LVErrors
            // 
            this.LVErrors.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader5,
            this.columnHeader6,
            this.columnHeader7});
            this.LVErrors.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LVErrors.HideSelection = false;
            this.LVErrors.Location = new System.Drawing.Point(12, 396);
            this.LVErrors.Name = "LVErrors";
            this.LVErrors.Size = new System.Drawing.Size(775, 143);
            this.LVErrors.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.LVErrors.TabIndex = 5;
            this.LVErrors.TabStop = false;
            this.LVErrors.UseCompatibleStateImageBehavior = false;
            this.LVErrors.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Name";
            this.columnHeader5.Width = 200;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "Email";
            this.columnHeader6.Width = 200;
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "Error";
            this.columnHeader7.Width = 340;
            // 
            // STAStatus
            // 
            this.STAStatus.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.STAPRGSending});
            this.STAStatus.Location = new System.Drawing.Point(0, 601);
            this.STAStatus.Name = "STAStatus";
            this.STAStatus.Size = new System.Drawing.Size(1113, 22);
            this.STAStatus.SizingGrip = false;
            this.STAStatus.TabIndex = 6;
            this.STAStatus.Text = "statusStrip1";
            // 
            // STAPRGSending
            // 
            this.STAPRGSending.Name = "STAPRGSending";
            this.STAPRGSending.Size = new System.Drawing.Size(100, 16);
            // 
            // LVSent
            // 
            this.LVSent.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader3,
            this.columnHeader4});
            this.LVSent.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LVSent.HideSelection = false;
            this.LVSent.Location = new System.Drawing.Point(561, 191);
            this.LVSent.Name = "LVSent";
            this.LVSent.Size = new System.Drawing.Size(530, 175);
            this.LVSent.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.LVSent.TabIndex = 7;
            this.LVSent.TabStop = false;
            this.LVSent.UseCompatibleStateImageBehavior = false;
            this.LVSent.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Name";
            this.columnHeader3.Width = 200;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Email";
            this.columnHeader4.Width = 220;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(563, 173);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(82, 17);
            this.label3.TabIndex = 9;
            this.label3.Text = "Sent Emails";
            // 
            // LBLCV
            // 
            this.LBLCV.AutoSize = true;
            this.LBLCV.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLCV.Location = new System.Drawing.Point(292, 130);
            this.LBLCV.Name = "LBLCV";
            this.LBLCV.Size = new System.Drawing.Size(0, 17);
            this.LBLCV.TabIndex = 10;
            // 
            // LBLEmailBody
            // 
            this.LBLEmailBody.AutoSize = true;
            this.LBLEmailBody.Location = new System.Drawing.Point(176, 122);
            this.LBLEmailBody.Name = "LBLEmailBody";
            this.LBLEmailBody.Size = new System.Drawing.Size(0, 13);
            this.LBLEmailBody.TabIndex = 11;
            // 
            // LBLEMailAddresses
            // 
            this.LBLEMailAddresses.AutoSize = true;
            this.LBLEMailAddresses.Location = new System.Drawing.Point(176, 150);
            this.LBLEMailAddresses.Name = "LBLEMailAddresses";
            this.LBLEMailAddresses.Size = new System.Drawing.Size(0, 13);
            this.LBLEMailAddresses.TabIndex = 12;
            // 
            // BTNCV
            // 
            this.BTNCV.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNCV.Location = new System.Drawing.Point(132, 125);
            this.BTNCV.Name = "BTNCV";
            this.BTNCV.Size = new System.Drawing.Size(154, 24);
            this.BTNCV.TabIndex = 3;
            this.BTNCV.Tag = "cv";
            this.BTNCV.Text = "Select CV To Email";
            this.BTNCV.UseVisualStyleBackColor = true;
            this.BTNCV.Click += new System.EventHandler(this.BTNCV_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(18, 97);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 17);
            this.label4.TabIndex = 16;
            this.label4.Text = "Email Subject:";
            // 
            // TXTEmailSubject
            // 
            this.TXTEmailSubject.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTEmailSubject.Location = new System.Drawing.Point(132, 94);
            this.TXTEmailSubject.Name = "TXTEmailSubject";
            this.TXTEmailSubject.Size = new System.Drawing.Size(410, 23);
            this.TXTEmailSubject.TabIndex = 2;
            this.TXTEmailSubject.Text = "Looking For A New Role!";
            // 
            // CMBEMH_Type
            // 
            this.CMBEMH_Type.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CMBEMH_Type.FormattingEnabled = true;
            this.CMBEMH_Type.Location = new System.Drawing.Point(132, 31);
            this.CMBEMH_Type.Name = "CMBEMH_Type";
            this.CMBEMH_Type.Size = new System.Drawing.Size(272, 24);
            this.CMBEMH_Type.Sorted = true;
            this.CMBEMH_Type.TabIndex = 0;
            this.CMBEMH_Type.Tag = "1";
            this.CMBEMH_Type.SelectedValueChanged += new System.EventHandler(this.CMBEMH_Type_SelectedValueChanged);
            // 
            // LBLEMH_Type
            // 
            this.LBLEMH_Type.AutoSize = true;
            this.LBLEMH_Type.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLEMH_Type.Location = new System.Drawing.Point(18, 34);
            this.LBLEMH_Type.Name = "LBLEMH_Type";
            this.LBLEMH_Type.Size = new System.Drawing.Size(46, 17);
            this.LBLEMH_Type.TabIndex = 125;
            this.LBLEMH_Type.Text = "label3";
            // 
            // PANTitle
            // 
            this.PANTitle.Controls.Add(this.BTNClose);
            this.PANTitle.Controls.Add(this.LBLTitle);
            this.PANTitle.Location = new System.Drawing.Point(0, -7);
            this.PANTitle.Name = "PANTitle";
            this.PANTitle.Size = new System.Drawing.Size(1113, 34);
            this.PANTitle.TabIndex = 126;
            // 
            // BTNClose
            // 
            this.BTNClose.FlatAppearance.BorderSize = 0;
            this.BTNClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTNClose.Image = ((System.Drawing.Image)(resources.GetObject("BTNClose.Image")));
            this.BTNClose.Location = new System.Drawing.Point(1088, 8);
            this.BTNClose.Name = "BTNClose";
            this.BTNClose.Size = new System.Drawing.Size(22, 22);
            this.BTNClose.TabIndex = 82;
            this.BTNClose.UseVisualStyleBackColor = true;
            this.BTNClose.Click += new System.EventHandler(this.BTNClose_Click);
            // 
            // LBLTitle
            // 
            this.LBLTitle.AutoSize = true;
            this.LBLTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLTitle.ForeColor = System.Drawing.Color.White;
            this.LBLTitle.Location = new System.Drawing.Point(9, 8);
            this.LBLTitle.Name = "LBLTitle";
            this.LBLTitle.Size = new System.Drawing.Size(0, 17);
            this.LBLTitle.TabIndex = 0;
            // 
            // CMBEMB_Type
            // 
            this.CMBEMB_Type.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CMBEMB_Type.FormattingEnabled = true;
            this.CMBEMB_Type.Location = new System.Drawing.Point(132, 61);
            this.CMBEMB_Type.Name = "CMBEMB_Type";
            this.CMBEMB_Type.Size = new System.Drawing.Size(272, 24);
            this.CMBEMB_Type.Sorted = true;
            this.CMBEMB_Type.TabIndex = 1;
            this.CMBEMB_Type.Tag = "1";
            this.CMBEMB_Type.SelectedValueChanged += new System.EventHandler(this.CMBEMB_Type_SelectedValueChanged);
            // 
            // LBLEMB_Type
            // 
            this.LBLEMB_Type.AutoSize = true;
            this.LBLEMB_Type.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLEMB_Type.Location = new System.Drawing.Point(18, 64);
            this.LBLEMB_Type.Name = "LBLEMB_Type";
            this.LBLEMB_Type.Size = new System.Drawing.Size(46, 17);
            this.LBLEMB_Type.TabIndex = 128;
            this.LBLEMB_Type.Text = "label3";
            // 
            // BTNView
            // 
            this.BTNView.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNView.Location = new System.Drawing.Point(420, 61);
            this.BTNView.Name = "BTNView";
            this.BTNView.Size = new System.Drawing.Size(59, 24);
            this.BTNView.TabIndex = 129;
            this.BTNView.Tag = "cv";
            this.BTNView.Text = "View";
            this.BTNView.UseVisualStyleBackColor = true;
            this.BTNView.Click += new System.EventHandler(this.BTNView_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(424, 34);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(127, 17);
            this.label5.TabIndex = 131;
            this.label5.Text = "Date Last Emailed:";
            // 
            // LBLID
            // 
            this.LBLID.AutoSize = true;
            this.LBLID.Location = new System.Drawing.Point(842, 70);
            this.LBLID.Name = "LBLID";
            this.LBLID.Size = new System.Drawing.Size(0, 13);
            this.LBLID.TabIndex = 132;
            this.LBLID.Visible = false;
            // 
            // TXTEMH_LastSent
            // 
            this.TXTEMH_LastSent.Location = new System.Drawing.Point(555, 32);
            this.TXTEMH_LastSent.Name = "TXTEMH_LastSent";
            this.TXTEMH_LastSent.Size = new System.Drawing.Size(116, 20);
            this.TXTEMH_LastSent.TabIndex = 133;
            this.TXTEMH_LastSent.TabStop = false;
            // 
            // frmEmail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1113, 623);
            this.Controls.Add(this.TXTEMH_LastSent);
            this.Controls.Add(this.LBLID);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.BTNView);
            this.Controls.Add(this.CMBEMB_Type);
            this.Controls.Add(this.LBLEMB_Type);
            this.Controls.Add(this.PANTitle);
            this.Controls.Add(this.CMBEMH_Type);
            this.Controls.Add(this.LBLEMH_Type);
            this.Controls.Add(this.TXTEmailSubject);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.BTNCV);
            this.Controls.Add(this.LBLEMailAddresses);
            this.Controls.Add(this.LBLEmailBody);
            this.Controls.Add(this.LBLCV);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.LVSent);
            this.Controls.Add(this.STAStatus);
            this.Controls.Add(this.LVErrors);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.LVEmailAddresses);
            this.Controls.Add(this.BTNSend);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.Name = "frmEmail";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rogs Email Sender";
            this.Load += new System.EventHandler(this.frmEmail_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.frmEmail_Paint);
            this.STAStatus.ResumeLayout(false);
            this.STAStatus.PerformLayout();
            this.PANTitle.ResumeLayout(false);
            this.PANTitle.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BTNSend;
        private System.Windows.Forms.ListView LVEmailAddresses;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListView LVErrors;
        private System.Windows.Forms.StatusStrip STAStatus;
        private System.Windows.Forms.ToolStripProgressBar STAPRGSending;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.ListView LVSent;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label LBLCV;
        private System.Windows.Forms.Label LBLEmailBody;
        private System.Windows.Forms.Label LBLEMailAddresses;
        private System.Windows.Forms.Button BTNCV;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox TXTEmailSubject;
        private System.Windows.Forms.ComboBox CMBEMH_Type;
        private System.Windows.Forms.Label LBLEMH_Type;
        private System.Windows.Forms.Panel PANTitle;
        private System.Windows.Forms.Label LBLTitle;
        private System.Windows.Forms.ComboBox CMBEMB_Type;
        private System.Windows.Forms.Label LBLEMB_Type;
        private System.Windows.Forms.Button BTNView;
        private System.Windows.Forms.Button BTNClose;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label LBLID;
        private System.Windows.Forms.ColumnHeader columnHeader8;
        private System.Windows.Forms.TextBox TXTEMH_LastSent;
    }
}

