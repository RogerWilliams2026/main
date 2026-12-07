using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Microsoft.Data.SqlTypes;
using RogJobCRMPlus.Modules;

/*
   Created 03/11/2026 By Roger Williams

   Modified copy of frmEvents!
   
   Allows user to create name/email records for use in bulk emailing

*/
namespace RogJobCRMPlus.Forms
{
    public partial class frmEmailAddresses : Form
    {

        //find form parameter is find to use
        bool blnNew = false;

        //for manual mouse move of form
        bool blnDragging = false;
        Point pntLastLocation;

        Pen penTemp;
        string CNST_STR_FIRSTCONTROL = "CMBEMH_Type";

        //data table vars
        SqlConnection SQLConn;
        SqlCommand SQLCmd = new SqlCommand();

        long lngEMH_ID = 0;
        Dictionary<string,string> DICTEmail = new Dictionary<string, string>();


        public frmEmailAddresses()
        {
            InitializeComponent();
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

            DICTEmail.Clear();
            //reset form
            Modules.clsView.ResetForm(this, strKeep);
            Modules.clsView.EnableDisableForm(this, CNST_STR_FIRSTCONTROL, blnEnable);
            //populate comboboxes
            Modules.clsView.PopulateComboBoxes(this.CMBEMH_Type, Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_HEADER, "EMH_Type", "", "", "", "", true,false);
        }


        private void LoadRecord()
        {
            /*
             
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

            try
            {
                this.LVEmailAddresses.Items.Clear();
                //get data
                SQLCmd.CommandType = CommandType.Text;
                SQLCmd.CommandText = "SELECT " + Modules.clsTables.GetPrimaryField(Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_HEADER) + " FROM " + 
                                     Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_HEADER + 
                                     " WHERE " + Modules.clsTables.GetSecondaryField(Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_HEADER) + " = '" + this.CMBEMH_Type.Text + "';";
                SQLResults = SQLCmd.ExecuteReader();

                //enable form
                Modules.clsView.EnableDisableForm(this, CNST_STR_FIRSTCONTROL, true);

                //check if new record
                if (clsData.CheckForRecords(Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_HEADER)  == false)
                {
                    if (MessageBox.Show("No Records Found Create New Record?", "No Matching Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        this.BTNNew_Click(this, new EventArgs());
                    }
                }
                
                if (SQLResults.Read())
                {
                    //load lines!
                    lngEMH_ID = SQLResults.GetInt32(0);
                    SQLResults.Close();

                    //get data
                    SQLCmd.CommandText = "SELECT * FROM " + Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_LINES +
                                         " WHERE " + Modules.clsTables.GetPrimaryField(Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_HEADER) + " = " + lngEMH_ID + 
                                         " ORDER BY EML_Name;";
                    SQLResults = SQLCmd.ExecuteReader();
                    DICTEmail.Clear();

                    while (SQLResults.Read())
                    {
                        //add to listview
                        LVIItem = this.LVEmailAddresses.Items.Add(SQLResults.GetString(1));
                        LVIItem.SubItems.Add(SQLResults.GetString(2));
                        LVIItem.SubItems.Add(SQLResults.GetValue(3).ToString());
                        //add to dictionary
                        DICTEmail[LVIItem.Text] = LVIItem.SubItems[1].Text;
                    }

                    SQLResults.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Data:\n\n" + ex.Message, "load Failed!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
   

        private void DeleteRecord()
        {
            /*
              Created 04/11/2026 By Roger Williams

              - Deletes current record using a transaction
                - deletes from CRM_EmailAddresses_Header <- SQL Server uses relationship to delete lines records
                            
              - Clears form 

              Note: SQL Server handles deleting the lines

            */

            SqlTransaction SQLTransaction = null;

            if (clsData.CheckForRecords(Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_HEADER) == false)
            {
                return;
            }

            if (lngEMH_ID == 0)
            {
                return;
            }

            try
            {
                SQLTransaction = SQLConn.BeginTransaction();
                SQLCmd.Transaction = SQLTransaction;
                SQLCmd.Parameters.Clear();
                //delete header
                SQLCmd.CommandText = "DELETE FROM " + Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_HEADER + " WHERE " + Modules.clsTables.GetPrimaryField(Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_HEADER) + " = " + lngEMH_ID + ";";
                SQLCmd.ExecuteNonQuery();

                //save changes
                SQLTransaction.Commit();
                //reset form
                ResetForm("", false);
                MessageBox.Show("Record Deleted!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                SQLTransaction.Rollback();
                MessageBox.Show("Error Deleting Data\n\n" + ex.Message, "Delete Failed!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveRecord()
        {
            /*
              Created 04/11/2026 By Roger Williams

              - saves current record using a transaction
              - Clears form 

              - writes to:
                 CRM_EmailAddresses_Header
                 CRM_EmailAddresses_Lines

            */

            string strError = string.Empty;
            SqlTransaction SQLTransaction = null;
            string strTemp;


            string GetNamesAndAddresses()
            {

                string strData = string.Empty;

                foreach (ListViewItem LVIItem in this.LVEmailAddresses.Items)
                {
                    strData += LVIItem.Text + "," + LVIItem.SubItems[1].Text + ",";
                }


                //trim trailing ,
                strData = strData.Substring(0, strData.Length - 1);
                return strData;
            }

            //*****end private funcs***


            if (this.LVEmailAddresses.Items.Count == 0)
            {
                MessageBox.Show("No Email Addresses To Save!", "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Modules.clsView.ValidateRequiredFields(this))
            {
                try
                {
                    SQLTransaction = SQLConn.BeginTransaction();
                    SQLCmd.Transaction = SQLTransaction;
                    //clear any existing parameters
                    SQLCmd.Parameters.Clear();

                    if (blnNew)
                    {
                        //use stored rpocedure to save data 
                        SQLCmd.CommandText = "SP_SaveNamesAndAddresses";
                        SQLCmd.CommandType = CommandType.StoredProcedure;
                        SQLCmd.Parameters.Add("@EMH_Type", SqlDbType.VarChar, 20).Value = this.CMBEMH_Type.Text;
                        SQLCmd.Parameters.Add("@Addresses", SqlDbType.Text).Value = GetNamesAndAddresses();
                        SQLCmd.Parameters.Add("@EMH_ID", SqlDbType.Int).Direction = ParameterDirection.Output;
                        SQLCmd.ExecuteNonQuery();

                        if (Convert.ToInt32(SQLCmd.Parameters["@EMH_ID"].Value) != 0)
                        {
                            //store new EMH_ID in public var in case user now edits this new record!
                            lngEMH_ID = Convert.ToInt64(SQLCmd.Parameters["@EMH_ID"].Value);
                        }
                        else
                        {
                            //show error to user
                            clsData.dicSQLErrors.TryGetValue(Convert.ToInt32(SQLCmd.Parameters["@ErrorCustom"].Value), out strTemp);
                            strTemp = SQLCmd.Parameters["@ErrorCustom"].Value.ToString() + "\n\n" + strTemp;
                            MessageBox.Show("Error: \n\n" + strTemp);
                        }
                    }
                    else
                    {
                        //for edit delete lines then insert from listview!

                        //delete lines
                        SQLCmd.CommandText = "DELETE FROM " + Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_LINES + " WHERE EMH_ID = " + lngEMH_ID + ";";
                        SQLCmd.ExecuteNonQuery();

                        //save lines
                        foreach (ListViewItem LVIItem in this.LVEmailAddresses.Items)
                        {
                            SQLCmd.CommandText = "INSERT INTO " + Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_LINES +
                                                 " (" + Modules.clsTables.GetSecondaryField(Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_LINES) + ", " +
                                                 Modules.clsTables.GetTertiaryField(Modules.clsTables.CNST_STR_TABLE_CRM_EMAILADDRESSES_LINES) + ", EMH_ID) " +
                                                 "VALUES ('" + LVIItem.Text + "','" + LVIItem.SubItems[1].Text + "'," + lngEMH_ID + ");";
                            SQLCmd.ExecuteNonQuery();
                        }
                    }

                    //save changes
                    SQLTransaction.Commit();
                    SQLTransaction.Dispose();
                    //clear SQLCmd parameters
                    SQLCmd.Parameters.Clear();

                    ResetForm("", false);
                    blnNew = false;
                    MessageBox.Show("Record Saved!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    SQLTransaction.Rollback();
                    MessageBox.Show("Record Not Saved:\n" + ex.Message, "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //****end data***

        private bool CheckForChanges()
        {
            /*
              
              Modified 04/11/2026 By Roger Williams

              uses dictionary to check if listview has been changed
              returns true if changes made   

            
              Modified 18/06/2025 By Roger Williams
            
              Now uses lstmediacur/old to check for media changes


              Created 19/02/2025 By Roger Williams

              Checks datasets and compares values to controls to see if any changes


            */

            int intChangesMade = 0;

            foreach (ListViewItem LVITemp in this.LVEmailAddresses.Items)
            {
                //if not in dictionary is new!
                if (DICTEmail.ContainsKey(LVITemp.Text) == false)
                    intChangesMade++;
            }

            //check if number of items in listview matches dictionary incase user DELETED an item
            if (this.LVEmailAddresses.Items.Count != DICTEmail.Count)
            {
                intChangesMade++;
            }

            return intChangesMade != 0;
        }

        private bool AddNewEmailAddress()
        {
            /*

                 Created 04/11/2026 By Roger Williams

                 adds values to list view
                 makes sure value to add is unique!

                 returns true if added

            */

            ListViewItem LVIItem = null;
            
            foreach (ListViewItem LVITemp in this.LVEmailAddresses.Items)
            {
                if (LVITemp.Text == this.TXTName.Text)
                {
                    MessageBox.Show("Name Already Exists!", "Duplicate Name Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return false;
                }
            }

            //add new item
            LVIItem = this.LVEmailAddresses.Items.Add(this.TXTName.Text);
            LVIItem.SubItems.Add(this.TXTAddress.Text);
            LVIItem.SubItems.Add(lngEMH_ID.ToString());
            return true;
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





        //*****form events etc***
        private void BTNClose_Click(object sender, EventArgs e)
        {
            SQLConn.Close();
            Modules.clsView.RemoveFromOpenForms(this.LBLTitle.Text);
            this.Close();
        }

        private void PANTitle_MouseDown(object sender, MouseEventArgs e)
        {
            blnDragging = true;
            pntLastLocation = e.Location;
        }

        private void PANTitle_MouseMove(object sender, MouseEventArgs e)
        {
            if (blnDragging)
            {
                this.Location = new Point(
                (this.Location.X - pntLastLocation.X) + e.X,
                (this.Location.Y - pntLastLocation.Y) + e.Y);

                this.Update();
            }
        }

        private void PANTitle_MouseUp(object sender, MouseEventArgs e)
        {
            blnDragging = false;
        }


        private void CMBEVTID_KeyDown(object sender, KeyEventArgs e)
        {
            //lock combobox
            e.SuppressKeyPress=true;
        }

        private void frmEvents_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawLine(penTemp, 0, 458, this.Width, 458);
        }

        private void frmEvents_Load(object sender, EventArgs e)
        {
            Init();
        }

        private void BTNNew_Click(object sender, EventArgs e)
        {
            /*
                Created 06/03/2025 By Roger Williams


            */

            ResetForm("", true);
            blnNew = true;
        }

        private void BTNSave_Click(object sender, EventArgs e)
        {
            SaveRecord();
        }

        private void CMBEVTID_SelectedValueChanged(object sender, EventArgs e)
        {
            LoadRecord();
        }

        private void BTNUndo_Click(object sender, EventArgs e)
        {
            if (blnNew || CheckForChanges())
            {
                if (MessageBox.Show("Lose Changes?", "Changes Made", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2) == DialogResult.No)
                {
                    SaveRecord();
                }
                else
                {
                    if (!blnNew)
                    {
                        LoadRecord();
                    }
                    else
                    {
                        ResetForm("", false);
                    }
                }
            }
        }

        private void BTNDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Delete Record?", "Erase Data", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DeleteRecord();
            }
        }

        private void BTNClear_Click(object sender, EventArgs e)
        {
            this.TXTAddress.Text = string.Empty;
            this.TXTName.Text = string.Empty;
        }

        private void CMBEMH_Type_SelectedValueChanged(object sender, EventArgs e)
        {
            /*

               Created 04/11/2026 By Roger Williams

               loads record

            */

            LoadRecord();
        }

        private void BTNAdd_Click(object sender, EventArgs e)
        {
            /*

                 Created 04/11/2026 By Roger Williams

                 adds values to list view

              */

           if (AddNewEmailAddress())
            {
                //clear controls
                this.BTNClear_Click(sender, e);
            }

        }

        private void LVEmailAddresses_KeyDown(object sender, KeyEventArgs e)
        {
            //delete listview item
            if ((e.KeyCode == Keys.Delete) || (e.KeyCode == Keys.Back))
            {
                this.LVEmailAddresses.Items.Remove(this.LVEmailAddresses.SelectedItems[0]);
            }
        }

        private void CMBEMH_Type_Leave(object sender, EventArgs e)
        {
            /*
                 Created 05/11/2026 By Roger Williams

                 check if value already exists IF new record

             */

            if (blnNew)
            {
                if (this.CMBEMH_Type.Items.Contains(this.CMBEMH_Type.Text))
                {
                    MessageBox.Show("Type Already Exists In list!", "Duplicate Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.CMBEMH_Type.Text = string.Empty;
                }

            }
        }

        //****end class
    }
}
