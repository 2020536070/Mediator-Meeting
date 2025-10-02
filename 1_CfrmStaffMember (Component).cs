using System;
using System.Linq;
using System.Windows.Forms;

namespace MP08b__Meetings_with_forms_
{
    //Delegate
    //public delegate void delMessageReceived(object sender, string msg);

    public partial class CfrmStaffMember : Form
    {
        //Attributes
        private IMediator mediator;

        public CfrmStaffMember(string name, int lt, int tp, IMediator mediator)
        {
            InitializeComponent();

            //Add this staff member to the mediator
            this.mediator = mediator;
            mediator.Add(this);

            //Show form
            Text = name;
            Show();
            Left = lt;
            Top = tp;
        } //Constructor

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        } //btnClose_Click

        private void btnSend_Click(object sender, EventArgs e)
        {
            int n = txtMessageOut.Lines.Count();
            if (n > 0)
                mediator.HandleMessage(this, txtMessageOut.Lines[n - 1]);
        } //btnSend_Click

        //Handle messages
        //- If the sender is known
        public void GetMessage(CfrmStaffMember sender, string msg)
        {
            lstbxMessagesReceived.Items.Add(sender.Text + ": " + msg);
        } //GetMessage

        //- If the sender is anonymous
        public void GetMessage(string msg)
        {           
            lstbxMessagesReceived.Items.Add(msg); 
        } //GetMessage
    } //class CfrmStaffMember

} //namespace
