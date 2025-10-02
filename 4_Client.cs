using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MP08b__Meetings_with_forms_
{
    internal static class Client
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //Normal VS generated code
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            //Reference to mediator
            IMediator secretary = new CfrmSecretary();

            //Just for the sake of the display
            int top = 200;
            //int Lt = (1920 - frmSecretary.Width) / 2,
            //    Rt = Lt + frmSecretary.Width;
            int Lt = (1920 - 250) / 2,
                Rt = Lt + 250;

            //References to components
            new CfrmStaffMember("John", Lt - 300, top, secretary); //Staff name, x-position of form, y-position of form, mediator
            new CfrmStaffMember("Mike", Lt - 300, top + 240, secretary);
            new CfrmStaffMember("Susan", Lt - 300, top + 480, secretary);
            new CfrmStaffMember("Betty", Rt + 10, top, secretary);
            new CfrmStaffMember("Philip", Rt + 10, top + 240, secretary);
            new CfrmStaffMember("Ian", Rt + 10, top + 480, secretary);

            //Normal VS generated code to start the application
            Application.Run((CfrmSecretary)secretary);
        } //Main
    } //class Client
}
