namespace RogJobCRMPlus.Forms
{
    partial class frmEmailAddresses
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEmailAddresses));
            this.PANTitle = new System.Windows.Forms.Panel();
            this.BTNClose = new System.Windows.Forms.Button();
            this.LBLTitle = new System.Windows.Forms.Label();
            this.LBLStatus = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.BTNNew = new System.Windows.Forms.Button();
            this.CMBEMH_Type = new System.Windows.Forms.ComboBox();
            this.LBLEMH_Type = new System.Windows.Forms.Label();
            this.BTNDelete = new System.Windows.Forms.Button();
            this.BTNSave = new System.Windows.Forms.Button();
            this.BTNUndo = new System.Windows.Forms.Button();
            this.labe1 = new System.Windows.Forms.Label();
            this.LVEmailAddresses = new System.Windows.Forms.ListView();
            this.COLName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.COLEmailAddress = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.COLID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.BTNAdd = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.TXTName = new System.Windows.Forms.TextBox();
            this.TXTAddress = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.BTNClear = new System.Windows.Forms.Button();
            this.PANTitle.SuspendLayout();
            this.SuspendLayout();
            // 
            // PANTitle
            // 
            this.PANTitle.Controls.Add(this.BTNClose);
            this.PANTitle.Controls.Add(this.LBLTitle);
            this.PANTitle.Location = new System.Drawing.Point(1, 3);
            this.PANTitle.Name = "PANTitle";
            this.PANTitle.Size = new System.Drawing.Size(777, 34);
            this.PANTitle.TabIndex = 79;
            this.PANTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PANTitle_MouseDown);
            this.PANTitle.MouseMove += new System.Windows.Forms.MouseEventHandler(this.PANTitle_MouseMove);
            this.PANTitle.MouseUp += new System.Windows.Forms.MouseEventHandler(this.PANTitle_MouseUp);
            // 
            // BTNClose
            // 
            this.BTNClose.FlatAppearance.BorderSize = 0;
            this.BTNClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BTNClose.Image = ((System.Drawing.Image)(resources.GetObject("BTNClose.Image")));
            this.BTNClose.Location = new System.Drawing.Point(750, 6);
            this.BTNClose.Name = "BTNClose";
            this.BTNClose.Size = new System.Drawing.Size(22, 22);
            this.BTNClose.TabIndex = 81;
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
            // LBLStatus
            // 
            this.LBLStatus.AutoSize = true;
            this.LBLStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLStatus.Location = new System.Drawing.Point(461, 53);
            this.LBLStatus.Name = "LBLStatus";
            this.LBLStatus.Size = new System.Drawing.Size(0, 17);
            this.LBLStatus.TabIndex = 121;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(518, 53);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(102, 17);
            this.label2.TabIndex = 120;
            this.label2.Text = "Record Status:";
            this.label2.Visible = false;
            // 
            // BTNNew
            // 
            this.BTNNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNNew.Location = new System.Drawing.Point(428, 51);
            this.BTNNew.Name = "BTNNew";
            this.BTNNew.Size = new System.Drawing.Size(50, 20);
            this.BTNNew.TabIndex = 1;
            this.BTNNew.Text = "New";
            this.BTNNew.UseVisualStyleBackColor = true;
            this.BTNNew.Click += new System.EventHandler(this.BTNNew_Click);
            // 
            // CMBEMH_Type
            // 
            this.CMBEMH_Type.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CMBEMH_Type.FormattingEnabled = true;
            this.CMBEMH_Type.Location = new System.Drawing.Point(127, 50);
            this.CMBEMH_Type.Name = "CMBEMH_Type";
            this.CMBEMH_Type.Size = new System.Drawing.Size(272, 24);
            this.CMBEMH_Type.Sorted = true;
            this.CMBEMH_Type.TabIndex = 3;
            this.CMBEMH_Type.Tag = "1";
            this.CMBEMH_Type.SelectedValueChanged += new System.EventHandler(this.CMBEMH_Type_SelectedValueChanged);
            this.CMBEMH_Type.Leave += new System.EventHandler(this.CMBEMH_Type_Leave);
            // 
            // LBLEMH_Type
            // 
            this.LBLEMH_Type.AutoSize = true;
            this.LBLEMH_Type.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLEMH_Type.Location = new System.Drawing.Point(13, 53);
            this.LBLEMH_Type.Name = "LBLEMH_Type";
            this.LBLEMH_Type.Size = new System.Drawing.Size(46, 17);
            this.LBLEMH_Type.TabIndex = 123;
            this.LBLEMH_Type.Text = "label3";
            // 
            // BTNDelete
            // 
            this.BTNDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNDelete.Location = new System.Drawing.Point(369, 461);
            this.BTNDelete.Name = "BTNDelete";
            this.BTNDelete.Size = new System.Drawing.Size(85, 34);
            this.BTNDelete.TabIndex = 12;
            this.BTNDelete.Text = "Delete";
            this.BTNDelete.UseVisualStyleBackColor = true;
            this.BTNDelete.Click += new System.EventHandler(this.BTNDelete_Click);
            // 
            // BTNSave
            // 
            this.BTNSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNSave.Location = new System.Drawing.Point(15, 461);
            this.BTNSave.Name = "BTNSave";
            this.BTNSave.Size = new System.Drawing.Size(85, 34);
            this.BTNSave.TabIndex = 10;
            this.BTNSave.Text = "Save";
            this.BTNSave.UseVisualStyleBackColor = true;
            this.BTNSave.Click += new System.EventHandler(this.BTNSave_Click);
            // 
            // BTNUndo
            // 
            this.BTNUndo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNUndo.Location = new System.Drawing.Point(229, 461);
            this.BTNUndo.Name = "BTNUndo";
            this.BTNUndo.Size = new System.Drawing.Size(85, 34);
            this.BTNUndo.TabIndex = 11;
            this.BTNUndo.Text = "Undo";
            this.BTNUndo.UseVisualStyleBackColor = true;
            this.BTNUndo.Click += new System.EventHandler(this.BTNUndo_Click);
            // 
            // labe1
            // 
            this.labe1.AutoSize = true;
            this.labe1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labe1.Location = new System.Drawing.Point(12, 95);
            this.labe1.Name = "labe1";
            this.labe1.Size = new System.Drawing.Size(117, 17);
            this.labe1.TabIndex = 139;
            this.labe1.Tag = "1";
            this.labe1.Text = "Email Addresses:";
            // 
            // LVEmailAddresses
            // 
            this.LVEmailAddresses.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.COLName,
            this.COLEmailAddress,
            this.COLID});
            this.LVEmailAddresses.FullRowSelect = true;
            this.LVEmailAddresses.HideSelection = false;
            this.LVEmailAddresses.Location = new System.Drawing.Point(14, 125);
            this.LVEmailAddresses.Name = "LVEmailAddresses";
            this.LVEmailAddresses.Size = new System.Drawing.Size(750, 283);
            this.LVEmailAddresses.TabIndex = 5;
            this.LVEmailAddresses.UseCompatibleStateImageBehavior = false;
            this.LVEmailAddresses.View = System.Windows.Forms.View.Details;
            this.LVEmailAddresses.KeyDown += new System.Windows.Forms.KeyEventHandler(this.LVEmailAddresses_KeyDown);
            // 
            // COLName
            // 
            this.COLName.Text = "Name";
            this.COLName.Width = 300;
            // 
            // COLEmailAddress
            // 
            this.COLEmailAddress.Text = "Email Address";
            this.COLEmailAddress.Width = 420;
            // 
            // COLID
            // 
            this.COLID.Width = 0;
            // 
            // BTNAdd
            // 
            this.BTNAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNAdd.Location = new System.Drawing.Point(619, 413);
            this.BTNAdd.Name = "BTNAdd";
            this.BTNAdd.Size = new System.Drawing.Size(54, 22);
            this.BTNAdd.TabIndex = 8;
            this.BTNAdd.Text = "Add";
            this.BTNAdd.UseVisualStyleBackColor = true;
            this.BTNAdd.Click += new System.EventHandler(this.BTNAdd_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(13, 419);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 17);
            this.label1.TabIndex = 142;
            this.label1.Tag = "1";
            this.label1.Text = "Name:";
            // 
            // TXTName
            // 
            this.TXTName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTName.Location = new System.Drawing.Point(68, 414);
            this.TXTName.Name = "TXTName";
            this.TXTName.Size = new System.Drawing.Size(198, 23);
            this.TXTName.TabIndex = 6;
            // 
            // TXTAddress
            // 
            this.TXTAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTAddress.Location = new System.Drawing.Point(342, 414);
            this.TXTAddress.Name = "TXTAddress";
            this.TXTAddress.Size = new System.Drawing.Size(271, 23);
            this.TXTAddress.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(272, 417);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 17);
            this.label3.TabIndex = 144;
            this.label3.Tag = "1";
            this.label3.Text = "Address:";
            // 
            // BTNClear
            // 
            this.BTNClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNClear.Location = new System.Drawing.Point(679, 413);
            this.BTNClear.Name = "BTNClear";
            this.BTNClear.Size = new System.Drawing.Size(54, 22);
            this.BTNClear.TabIndex = 9;
            this.BTNClear.Text = "Clear";
            this.BTNClear.UseVisualStyleBackColor = true;
            this.BTNClear.Click += new System.EventHandler(this.BTNClear_Click);
            // 
            // frmEmailAddresses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(778, 504);
            this.Controls.Add(this.BTNClear);
            this.Controls.Add(this.TXTAddress);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.TXTName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BTNAdd);
            this.Controls.Add(this.LVEmailAddresses);
            this.Controls.Add(this.labe1);
            this.Controls.Add(this.BTNDelete);
            this.Controls.Add(this.BTNSave);
            this.Controls.Add(this.BTNUndo);
            this.Controls.Add(this.CMBEMH_Type);
            this.Controls.Add(this.LBLEMH_Type);
            this.Controls.Add(this.LBLStatus);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.BTNNew);
            this.Controls.Add(this.PANTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmEmailAddresses";
            this.Text = "Email Body Manager";
            this.Load += new System.EventHandler(this.frmEvents_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.frmEvents_Paint);
            this.PANTitle.ResumeLayout(false);
            this.PANTitle.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel PANTitle;
        private System.Windows.Forms.Label LBLTitle;
        private System.Windows.Forms.Label LBLStatus;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button BTNNew;
        private System.Windows.Forms.ComboBox CMBEMH_Type;
        private System.Windows.Forms.Label LBLEMH_Type;
        private System.Windows.Forms.Button BTNDelete;
        private System.Windows.Forms.Button BTNSave;
        private System.Windows.Forms.Button BTNUndo;
        private System.Windows.Forms.Button BTNClose;
        private System.Windows.Forms.Label labe1;
        private System.Windows.Forms.ListView LVEmailAddresses;
        private System.Windows.Forms.ColumnHeader COLName;
        private System.Windows.Forms.ColumnHeader COLEmailAddress;
        private System.Windows.Forms.Button BTNAdd;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TXTName;
        private System.Windows.Forms.TextBox TXTAddress;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button BTNClear;
        private System.Windows.Forms.ColumnHeader COLID;
    }
}