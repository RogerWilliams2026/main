using MailKit;
using Microsoft.Data.SqlClient;
using Microsoft.Data.SqlTypes;
using MimeKit;
using RogJobCRMPlus.Modules;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;

/*
  Created 03/11/2025 By Roger Williams

  sends email to every address in the agencies text file using email body text from emailbody text file
  attaches any file(s) in the attachment folder
  creates log file of every email not sent


*/


namespace RogJobCRMPlus.Forms
{
    public partial class frmEmail : Form
    {
        const string CNST_STR_PATH_MAIN = @"C:\RogEmailer\";
        const string CNST_STR_PATH_ERRORLOG = @"ErrorLog\";
        const string CNST_STR_PATH_SENTLOG = @"SentLog\";
        const string CNST_STR_FILE_ERRORLOG = "SendErrorLog_";
        const string CNST_STR_FILE_SENTLOG = "SendLog_";

        string strEmailBody = string.Empty;
        //for manual mouse move of form
        bool blnDragging = false;
        Point pntLastLocation;

        Pen penTemp;
        string CNST_STR_FIRSTCONTROL = "CMBEMH_Type";

        //data table vars
        SqlConnection SQLConn;
        SqlCommand SQLCmd = new SqlCommand();

        public frmEmail()
        {
            InitializeComponent();
        }


        //************custom subs/funcs********

        //private void LoadTextFiles()
        //{
        //    /*
        //      Created 04/11/2025 By Roger Williams

        //       loads email addresses and text body text files

        //       email address file is in format:

        //       name:<agency name>
        //       addr:<email address>

        //       so read each line and strip from : to get details

        //    */

        //    StreamReader strmRead;
        //    ListViewItem LVITemp = null;
        //    string strTemp = string.Empty;

        //    //read email body text
        //    strmRead = new StreamReader(this.LBLEmailBody.Text);
        //    strEmailBody = strmRead.ReadToEnd();
        //    strmRead.Close();

        //    //read agencies file
        //    strmRead = new StreamReader(this.LBLEMailAddresses.Text);

        //    while (!strmRead.EndOfStream)
        //    {
        //        LVITemp = new ListViewItem();
        //        strTemp = strmRead.ReadLine();
        //        //strip name:
        //        strTemp = strTemp.Substring(5, strTemp.Length - 5);
        //        LVITemp.Text = strTemp;

        //        strTemp = strmRead.ReadLine();
        //        //strip addr:
        //        strTemp = strTemp.Substring(5, strTemp.Length - 5);
        //        LVITemp.SubItems.Add(strTemp);
        //        //                LVITemp.ToolTipText = "Double Click To Send Email";
        //        this.LVEmailAddresses.Items.Add(LVITemp);
        //    }

        //    strmRead.Close();
        //    strmRead.Dispose();
        //}


        private void SelectCV()
        {
            /*
              Created 04/11/2025 By Roger Williams

              shows select file dialog so user can select CV to use

            */

            OpenFileDialog OFDSelect = new OpenFileDialog();

            OFDSelect.Title = "Select CV To Email";
            OFDSelect.InitialDirectory = CNST_STR_PATH_MAIN;
            OFDSelect.DefaultExt = "txt";
            OFDSelect.Filter = "Text Files (*.txt)|*.txt|Word Documents|*.docx|PDF Documents|*.pdf|All Files (*.*)|*.*";
            OFDSelect.FilterIndex = 1;

            if (OFDSelect.ShowDialog() == DialogResult.OK)
            {
                this.LBLCV.Text = OFDSelect.FileName;
            }
        }

        private void ResetForm(string strKeep, bool blnEnable)
        {
            /*
              Created 25/02/2025 By Roger Williams

             Resets form 
             Enables/Disables form
             Undoes dataset changes

             VARS

             strKeep     - control to leave
             blnEnable   - enable or disable form

            */

            //reset form
            Modules.clsView.ResetForm(this, strKeep);
            Modules.clsView.EnableDisableForm(this, CNST_STR_FIRSTCONTROL, blnEnable);
            //populate comboboxes
            Modules.clsView.PopulateComboBoxes(this.CMBEMH_Type, Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_HEADER, "EMH_Type", "", "", "", "", true, false);
            Modules.clsView.PopulateComboBoxes(this.CMBEMB_Type, Modules.clsTables.CNST_STR_TABLE_CRM_EMAILBODY, "EMB_Type", "", "", "", "", true, false);
        }

        private void LoadRecord()
        {
            /*
             
              Modified 23/11/2026 By Roger Williams

              added LBLID to hold emailheader EMH_ID so lines can be updated when emailed

              Modified 04/11/2026 By Roger Williams

              form cant be bound as one to many
              loads lines into listview and dictionary for checkforchanges

             
              Created 05/03/2026 By Roger Williams

              - Populates the form
              - Enables the form
              - Binds the form to table fields

              Why?

              If data is changed elsewhere searching through a disconnected dataset for data could find the user
              editing a record someone else has deleted!

              This approach of load ONE record into the dataset means each loads reads current data
             
            */
            SqlDataReader SQLResults = null;
            ListViewItem LVIItem = null;
            long lngEMH_ID = 0;

            try
            {
                this.LVEmailAddresses.Items.Clear();
                //get data
                //SQLCmd.CommandText = "SELECT " + Modules.clsTables.GetPrimaryField(Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_HEADER) + " FROM " +
                //                     Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_HEADER +
                //                     " WHERE " + Modules.clsTables.GetSecondaryField(Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_HEADER) + " = '" + this.CMBEMH_Type.Text + "';";
                SQLCmd.CommandText = "SELECT * FROM " +
                                     Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_HEADER +
                                     " WHERE " + Modules.clsTables.GetSecondaryField(Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_HEADER) + " = '" + this.CMBEMH_Type.Text + "';";
                SQLResults = SQLCmd.ExecuteReader();

                //enable form
                Modules.clsView.EnableDisableForm(this, CNST_STR_FIRSTCONTROL, true);

                //check if no record
                if (clsData.CheckForRecords(Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_HEADER) == false)
                {
                    MessageBox.Show("No Records Found!", "No Matching Record", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                //check if email body records
                if (clsData.CheckForRecords(Modules.clsTables.CNST_STR_TABLE_CRM_EMAILBODY) == false)
                {
                    MessageBox.Show("No Email Body Records Found!\nPlease Create One Before Using This Screen!", "No Matching Record", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (SQLResults.Read())
                {
                    //clear last search results
                    this.LVSent.Items.Clear();
                    //clear last error results
                    this.LVErrors.Items.Clear();
                    //load lines!
                    lngEMH_ID = SQLResults.GetInt32(0);
                    //store EMH_ID in LBLID so can update lines with last sent date
                    this.LBLID.Text = lngEMH_ID.ToString();
                    this.TXTEMH_LastSent.Text = SQLResults.GetValue(2).ToString();
                    SQLResults.Close();

                    //get data
                    SQLCmd.CommandText = "SELECT * FROM " + Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_LINES +
                                         " WHERE " + Modules.clsTables.GetPrimaryField(Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_HEADER) + " = " + lngEMH_ID +
                                         " ORDER BY EML_Name;";
                    SQLResults = SQLCmd.ExecuteReader();

                    while (SQLResults.Read())
                    {
                        //add to listview
                        LVIItem = this.LVEmailAddresses.Items.Add(SQLResults.GetString(1));
                        LVIItem.SubItems.Add(SQLResults.GetString(2));
                        LVIItem.SubItems.Add(SQLResults.GetValue(3).ToString());
                        LVIItem.SubItems.Add(SQLResults.GetValue(4).ToString());
                    }

                    SQLResults.Close();
                }

              
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Data:\n\n" + ex.Message, "load Failed!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void Init()
        {
            /*
              Created 03/03/2026 By Roger Williams

              populates comboboxes with data (if any)
              sets form label captions and form title 
              sets keydown event for readonly comboboxes
              creates pen for line drawing

            */

            Modules.clsView.SetFormCaptions(this, Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_HEADER);
            Modules.clsView.SetFormDataEntryMax(this, Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_HEADER);
            penTemp = new Pen(Color.White);
            ResetForm(CNST_STR_FIRSTCONTROL, false);
            //set form movement limits
            this.Move += Modules.clsView.FormLocationChanged;
            //configure global SQL connection
            SQLConn = new SqlConnection(Modules.clsData.CNST_STR_ODBC);
            SQLConn.Open();
            SQLCmd.Connection = SQLConn;
        }
        //************end custom subs/funcs********




        //*************funcs and form events************


        private void BTNSend_Click(object sender, EventArgs e)
        {
            /*
             
              Modified 21/11/2026 By Roger Williams

              now updates new field EMH_LastSent with last date sent


              Imported from RogEmailSender 04/11/2026 By Roger Williams

              now uses database for email body and addresses

              put in counter to if more than 10 records waits 10 minutes for every 10

            
              Created 03/11/2025 By Roger Williams

              sends email(S) plus any attachments
            
              then waits 3 minutes after sending first 8 due to Yahoo issue

            */

            string mSMTPClient;
            int mSMTPServerPort;
            MimeMessage email;
            MimeKit.BodyBuilder Content;
            MailKit.Net.Smtp.SmtpClient smtp;
            ListViewItem LVIError = null;
            ListViewItem LVISent = null;
            //   int intNumEmails = this.LVEmailAddresses.Items.Count;
            int intNum = 0;

            //if no email type selected just exit
            if (this.CMBEMH_Type.Text == string.Empty)
            {
                return;
            }

            //first see if email body and email addresses have been selected
            //if (this.LBLCV.Text == string.Empty || this.CMBEMB_Type.Text == string.Empty)
            if (this.LVEmailAddresses.Items.Count == 0 || this.CMBEMB_Type.Text == string.Empty)
            {
                MessageBox.Show("Please Select Email Body Text and Email Addresses Files Before Sending Emails", "Missing Files", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.LVErrors.Items.Clear();
            this.LVSent.Items.Clear();
            //set progress bar maximum
            this.STAPRGSending.Maximum = LVEmailAddresses.Items.Count;
            this.STAPRGSending.Value = 0;

            foreach (ListViewItem LVITemp in this.LVEmailAddresses.Items)
            {
                email = new MimeMessage();

                try
                {
                    mSMTPClient = "smtp.mail.yahoo.com";
                    mSMTPServerPort = 465;

                    Content = new MimeKit.BodyBuilder();
                    Content.TextBody = strEmailBody;

                    //get attachments
                    if (this.LBLCV.Text.Length > 0)
                    {
                        Content.Attachments.Add(this.LBLCV.Text);
                    }

                    email.From.Add(MailboxAddress.Parse("roger_email2@yahoo.co.uk"));
                    email.To.Add(MailboxAddress.Parse(LVITemp.SubItems[1].Text));

                    if (this.TXTEmailSubject.Text != String.Empty)
                    {
                        email.Subject = this.TXTEmailSubject.Text;
                    }
                    else
                    {
                        email.Subject = "Looking For A New Role!";
                    }

                    email.Body = Content.ToMessageBody();

                    smtp = new MailKit.Net.Smtp.SmtpClient();
                    smtp.Connect(mSMTPClient, mSMTPServerPort, MailKit.Security.SecureSocketOptions.SslOnConnect);
                    //password is set by Yahoo in security part of preferences allows programs to send emails
                    smtp.Authenticate("roger_email2@yahoo.co.uk", "yhhiysxryzmdnkng");
                    this.STAPRGSending.Value++;

                    //add to sent listview
                    LVISent = this.LVSent.Items.Add(LVITemp.Text);
                    LVISent.SubItems.Add(email.To[0].ToString());
                    //   Thread.Sleep(180000);
                    Thread.Sleep(60000);
                    intNum++;

                    //update line with last sent date
                    SQLCmd = new SqlCommand("UPDATE " + Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_LINES +
                                         " SET EML_LastSent = '" + DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss") + "'" +
                                         " WHERE EMH_ID = " + this.LBLID.Text + " AND EML_EmailAddress = '" + LVITemp.SubItems[1].Text + "';", SQLConn);
                    SQLCmd.ExecuteNonQuery();

                    if (intNum == 11)
                    {
                        //reset intNum
                        intNum = 0;
                        //wait 10 minutes
                        Thread.Sleep(180000);
                        Thread.Sleep(180000);
                        Thread.Sleep(180000);
                        Thread.Sleep(60000);
                    }
                }
                catch (Exception ex)
                {
                    //add to error listview
                    LVIError = new ListViewItem();
                    LVIError.Text = LVITemp.Text;
                    LVIError.SubItems.Add(LVITemp.SubItems[1].Text);
                    LVIError.SubItems.Add(ex.Message);
                    this.LVErrors.Items.Add(LVIError);
                }
            }

            this.STAPRGSending.Value = 0;
            //update CRM_EmailAddresses_Header with last sent date
            SQLCmd = new SqlCommand("UPDATE " + Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_HEADER +
                                 " SET EMH_LastSent = '" + DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss") + "'" +
                                 " WHERE EMH_Type = '" + this.CMBEMH_Type.Text + "';", SQLConn);
            SQLCmd.ExecuteNonQuery();

            MessageBox.Show("Finished Processing Emails");
        }

        private void BTNCV_Click(object sender, EventArgs e)
        {
            SelectCV();
        }

        private void frmEmail_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawLine(penTemp, 0, 550, this.Width, 550);
        }

        private void CMBEMH_Type_SelectedValueChanged(object sender, EventArgs e)
        {
            /*

               Created 04/11/2026 By Roger Williams

               loads record

            */

            LoadRecord();
        }

        private void frmEmail_Load(object sender, EventArgs e)
        {
            Init();
        }

        private void BTNClose_Paint(object sender, PaintEventArgs e)
        {
       
        }

        private void CMBEMB_Type_SelectedValueChanged(object sender, EventArgs e)
        {
            /*

               Created 04/11/2026 By Roger Williams

               loads email body record into strEmailBody

            */
            SqlDataReader SQLResults = null;

            //get email body text
            SQLCmd.CommandText = "SELECT EMB_Text FROM " +
                                 Modules.clsTables.CNST_STR_TABLE_CRM_EMAILBODY +
                                 " WHERE " + Modules.clsTables.GetSecondaryField(Modules.clsTables.CNST_STR_TABLE_CRM_EMAILBODY) + " = '" + this.CMBEMB_Type.Text + "';";
            SQLResults = SQLCmd.ExecuteReader();

            if (SQLResults.Read())
            {
                strEmailBody = SQLResults.GetString(0);
                SQLResults.Close();
            }
        }

        private void BTNView_Click(object sender, EventArgs e)
        {
            Form frmTemp = null;
            Button BTNCloseView = null;
            TextBox TXTBody = null;

            void BTNCloseView_Click(object sender2, EventArgs e2)
            {
                frmTemp.Close();
                frmTemp.Dispose();
            }

            //safe guard incase user tries to open the form while it is still open!
            if (frmTemp == null)
            {

                if (this.CMBEMB_Type.Text != string.Empty)
                {
                    //show form with text in
                    frmTemp = new Form();
                    frmTemp.Text = "Email Body Text";
                    frmTemp.Height = 590;
                    frmTemp.Width = 600;
                    frmTemp.MaximizeBox = false;
                    frmTemp.MinimizeBox = false;
                    frmTemp.TopMost = true;
                    frmTemp.FormBorderStyle = FormBorderStyle.FixedSingle;
                    frmTemp.StartPosition = FormStartPosition.CenterParent;
                    //create form controls
                    TXTBody = new TextBox();
                    TXTBody.Font = new Font(TXTBody.Font.FontFamily, 10, FontStyle.Regular);
                    TXTBody.Text = strEmailBody;
                    TXTBody.AcceptsReturn = true;
                    TXTBody.Height = 500;
                    TXTBody.Width = 565;
                    TXTBody.Left = 10;
                    TXTBody.Top = 10;
                    TXTBody.Multiline = true;
                    TXTBody.DeselectAll();
                    TXTBody.Enabled = false;
                    TXTBody.Parent = frmTemp;

                    BTNCloseView = new Button();
                    BTNCloseView.Font = new Font(BTNCloseView.Font.FontFamily, 10, FontStyle.Regular);
                    BTNCloseView.Top = 520;
                    BTNCloseView.Left = 250;
                    BTNCloseView.Text = "Close";
                    BTNCloseView.Click += BTNCloseView_Click;
                    BTNCloseView.Parent = frmTemp;
                    BTNCloseView.Focus();

                    frmTemp.CancelButton = BTNCloseView;
                    frmTemp.ShowDialog();
                }
            }
        }

        private void LVEmailAddresses_KeyDown(object sender, KeyEventArgs e)
        {
            //delete listview item
            if ((e.KeyCode == Keys.Delete) || (e.KeyCode == Keys.Back))
            {
                if (this.LVEmailAddresses.SelectedItems.Count > 0)
                { 
                    this.LVEmailAddresses.Items.Remove(this.LVEmailAddresses.SelectedItems[0]);
                }
            }
        }

        private void BTNClose_Click(object sender, EventArgs e)
        {
            SQLConn.Close();
            Modules.clsView.RemoveFromOpenForms(this.LBLTitle.Text);
            this.Close();
        }
    }
}