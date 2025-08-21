using UM_Consultation_App_MAUI.Views.FacultyView;
using UM_Consultation_App_MAUI.Views.StudentView;
using UM_Consultation_App_MAUI.Views.Common;

namespace UM_Consultation_App_MAUI
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            //For students routings
            Routing.RegisterRoute("LogIn", typeof(LoginPage));
            Routing.RegisterRoute("HomePage", typeof(HomePage));
            Routing.RegisterRoute("CreateAccountPage", typeof(Views.CreateAccountPage));
        }
    }
}


