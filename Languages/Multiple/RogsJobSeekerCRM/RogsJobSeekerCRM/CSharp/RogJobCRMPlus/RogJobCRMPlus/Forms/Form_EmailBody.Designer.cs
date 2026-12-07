namespace RogJobCRMPlus.Forms
{
    partial class frmEmailBody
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEmailBody));
            this.PANTitle = new System.Windows.Forms.Panel();
            this.BTNClose = new System.Windows.Forms.Button();
            this.LBLTitle = new System.Windows.Forms.Label();
            this.LBLStatus = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.BTNNew = new System.Windows.Forms.Button();
            this.CMBEMBID = new System.Windows.Forms.ComboBox();
            this.CMBEMB_Type = new System.Windows.Forms.ComboBox();
            this.LBLEMB_Type = new System.Windows.Forms.Label();
            this.TXTEMB_Text = new System.Windows.Forms.TextBox();
            this.LBLEMB_Text = new System.Windows.Forms.Label();
            this.BTNDelete = new System.Windows.Forms.Button();
            this.BTNSave = new System.Windows.Forms.Button();
            this.BTNUndo = new System.Windows.Forms.Button();
            this.PANTitle.SuspendLayout();
            this.SuspendLayout();
            // 
            // PANTitle
            // 
            this.PANTitle.Controls.Add(this.BTNClose);
            this.PANTitle.Controls.Add(this.LBLTitle);
            this.PANTitle.Location = new System.Drawing.Point(2, 3);
            this.PANTitle.Name = "PANTitle";
            this.PANTitle.Size = new System.Drawing.Size(744, 34);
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
            this.BTNClose.Location = new System.Drawing.Point(719, 6);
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
            this.LBLStatus.Location = new System.Drawing.Point(601, 49);
            this.LBLStatus.Name = "LBLStatus";
            this.LBLStatus.Size = new System.Drawing.Size(0, 17);
            this.LBLStatus.TabIndex = 121;
            this.LBLStatus.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(516, 49);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(102, 17);
            this.label2.TabIndex = 120;
            this.label2.Text = "Record Status:";
            this.label2.Visible = false;
            // 
            // BTNNew
            // 
            this.BTNNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNNew.Location = new System.Drawing.Point(409, 50);
            this.BTNNew.Name = "BTNNew";
            this.BTNNew.Size = new System.Drawing.Size(50, 20);
            this.BTNNew.TabIndex = 1;
            this.BTNNew.Text = "New";
            this.BTNNew.UseVisualStyleBackColor = true;
            this.BTNNew.Click += new System.EventHandler(this.BTNNew_Click);
            // 
            // CMBEMBID
            // 
            this.CMBEMBID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CMBEMBID.FormattingEnabled = true;
            this.CMBEMBID.Location = new System.Drawing.Point(533, 72);
            this.CMBEMBID.Name = "CMBEMBID";
            this.CMBEMBID.Size = new System.Drawing.Size(57, 24);
            this.CMBEMBID.TabIndex = 0;
            this.CMBEMBID.TabStop = false;
            this.CMBEMBID.Visible = false;
            this.CMBEMBID.SelectedValueChanged += new System.EventHandler(this.CMBEVTID_SelectedValueChanged);
            this.CMBEMBID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CMBEVTID_KeyDown);
            // 
            // CMBEMB_Type
            // 
            this.CMBEMB_Type.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CMBEMB_Type.FormattingEnabled = true;
            this.CMBEMB_Type.Location = new System.Drawing.Point(125, 49);
            this.CMBEMB_Type.Name = "CMBEMB_Type";
            this.CMBEMB_Type.Size = new System.Drawing.Size(272, 24);
            this.CMBEMB_Type.Sorted = true;
            this.CMBEMB_Type.TabIndex = 0;
            this.CMBEMB_Type.Tag = "1";
            this.CMBEMB_Type.SelectedValueChanged += new System.EventHandler(this.CMBEMB_Type_SelectedValueChanged);
            this.CMBEMB_Type.Leave += new System.EventHandler(this.CMBEMB_Type_Leave);
            // 
            // LBLEMB_Type
            // 
            this.LBLEMB_Type.AutoSize = true;
            this.LBLEMB_Type.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLEMB_Type.Location = new System.Drawing.Point(10, 52);
            this.LBLEMB_Type.Name = "LBLEMB_Type";
            this.LBLEMB_Type.Size = new System.Drawing.Size(46, 17);
            this.LBLEMB_Type.TabIndex = 123;
            this.LBLEMB_Type.Text = "label3";
            // 
            // TXTEMB_Text
            // 
            this.TXTEMB_Text.AcceptsReturn = true;
            this.TXTEMB_Text.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTEMB_Text.Location = new System.Drawing.Point(12, 102);
            this.TXTEMB_Text.Multiline = true;
            this.TXTEMB_Text.Name = "TXTEMB_Text";
            this.TXTEMB_Text.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.TXTEMB_Text.Size = new System.Drawing.Size(720, 153);
            this.TXTEMB_Text.TabIndex = 2;
            this.TXTEMB_Text.Tag = "1";
            // 
            // LBLEMB_Text
            // 
            this.LBLEMB_Text.AutoSize = true;
            this.LBLEMB_Text.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLEMB_Text.Location = new System.Drawing.Point(10, 79);
            this.LBLEMB_Text.Name = "LBLEMB_Text";
            this.LBLEMB_Text.Size = new System.Drawing.Size(46, 17);
            this.LBLEMB_Text.TabIndex = 133;
            this.LBLEMB_Text.Text = "label3";
            // 
            // BTNDelete
            // 
            this.BTNDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNDelete.Location = new System.Drawing.Point(374, 272);
            this.BTNDelete.Name = "BTNDelete";
            this.BTNDelete.Size = new System.Drawing.Size(85, 34);
            this.BTNDelete.TabIndex = 5;
            this.BTNDelete.Text = "Delete";
            this.BTNDelete.UseVisualStyleBackColor = true;
            this.BTNDelete.Click += new System.EventHandler(this.BTNDelete_Click);
            // 
            // BTNSave
            // 
            this.BTNSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNSave.Location = new System.Drawing.Point(20, 272);
            this.BTNSave.Name = "BTNSave";
            this.BTNSave.Size = new System.Drawing.Size(85, 34);
            this.BTNSave.TabIndex = 3;
            this.BTNSave.Text = "Save";
            this.BTNSave.UseVisualStyleBackColor = true;
            this.BTNSave.Click += new System.EventHandler(this.BTNSave_Click);
            // 
            // BTNUndo
            // 
            this.BTNUndo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNUndo.Location = new System.Drawing.Point(234, 272);
            this.BTNUndo.Name = "BTNUndo";
            this.BTNUndo.Size = new System.Drawing.Size(85, 34);
            this.BTNUndo.TabIndex = 4;
            this.BTNUndo.Text = "Undo";
            this.BTNUndo.UseVisualStyleBackColor = true;
            this.BTNUndo.Click += new System.EventHandler(this.BTNUndo_Click);
            // 
            // frmEmailBody
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(746, 314);
            this.Controls.Add(this.BTNDelete);
            this.Controls.Add(this.BTNSave);
            this.Controls.Add(this.BTNUndo);
            this.Controls.Add(this.TXTEMB_Text);
            this.Controls.Add(this.LBLEMB_Text);
            this.Controls.Add(this.CMBEMB_Type);
            this.Controls.Add(this.LBLEMB_Type);
            this.Controls.Add(this.LBLStatus);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.BTNNew);
            this.Controls.Add(this.CMBEMBID);
            this.Controls.Add(this.PANTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmEmailBody";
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
        private System.Windows.Forms.ComboBox CMBEMBID;
        private System.Windows.Forms.ComboBox CMBEMB_Type;
        private System.Windows.Forms.Label LBLEMB_Type;
        private System.Windows.Forms.TextBox TXTEMB_Text;
        private System.Windows.Forms.Label LBLEMB_Text;
        private System.Windows.Forms.Button BTNDelete;
        private System.Windows.Forms.Button BTNSave;
        private System.Windows.Forms.Button BTNUndo;
        private System.Windows.Forms.Button BTNClose;
    }
}