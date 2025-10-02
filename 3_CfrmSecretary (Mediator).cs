using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MP08b__Meetings_with_forms_
{
    public partial class CfrmSecretary : Form, IMediator
    {
        public CfrmSecretary()
        {
            InitializeComponent();
        } //Constructor

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }  //btnClose_Click

        #region Implement IMediator
        private List<CfrmStaffMember> lstStaff = new List<CfrmStaffMember>();

        public void Add(CfrmStaffMember staff)
        {
            lstStaff.Add(staff);
        } //Add

        public void HandleMessage(CfrmStaffMember sender, string msg)
        {
            foreach (CfrmStaffMember staff in lstStaff)
                if (staff != sender)
                    staff.GetMessage(sender, msg);
                    //staff.GetMessage(msg); //If the sender must stay anonymous
        } //HandleMessage

        #endregion Implement IMediator

        //Message initiated ny mediator to all omponents
        private void btnSend_Click(object sender, EventArgs e)
        {
            foreach (CfrmStaffMember staff in lstStaff)
                staff.GetMessage(txtMessageOut.Text);
        }
    } //class CfrmClient
} //namespace
