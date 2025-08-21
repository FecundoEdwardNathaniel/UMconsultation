using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Constultation.Services.IServices;
using Consultation.Domain;
using System.Diagnostics;
using UM_Consultation_App_MAUI.APIServices;
using UM_Consultation_App_MAUI.Views.StudentView;



namespace UM_Consultation_App_MAUI.ViewModels
{

    public partial class LogInViewModel : ObservableObject

    {
        //note : ang observable property para mo automatily update ang mga data sa UI
        //note : so kung butangan nato ug observable property ang pangalan means gina update nato ni siya everytime naa tay gina pindut or buhat
        [ObservableProperty]
        private string usersemail;
        [ObservableProperty]
        private string userspassword;
        [ObservableProperty]
        private string usertype;

        private readonly ILogInServices _logInServices;
        private static Users studentUsers { get; set; } = new Users();
        private static Users facultyUsers { get; set; } = new Users();
        public string userUmId { get; set; }
        public LogInViewModel(ILogInServices logInServices)
        {
            _logInServices = logInServices;


        }
        public LogInViewModel()
        {
            userUmId = studentUsers.UMID;
        }

        public Command GoToCreateAccountCommand { get; }

       

        //note : kaning relay command para ni siya sa function sa LogIn button
        [RelayCommand]
        public async Task ClickLogIn()
        {
            studentUsers = await _logInServices.LogIn(Usersemail, Userspassword, "Student");
            facultyUsers = await _logInServices.LogIn(Usersemail, Userspassword, "Faculty");

            if (studentUsers != null)
            {
                App.Current.MainPage.DisplayAlert("Message", "Student has Logged In", "OK");
                // kanang await shell.curent.goToAsync("HomePage") kay para mo redirect siya sa HomePage, ang return; kay for test lang
                // await Shell.Current.GoToAsync("HomePage");
                return;
            }
            else if (facultyUsers != null)
            {
                App.Current.MainPage.DisplayAlert("Message", "Faculty has Logged In", "OK");
                // await Shell.Current.GoToAsync("FacultyHomePage");
                return;
            }
            else
            {
                App.Current.MainPage.DisplayAlert("Error Message", "Invalid email or password", "OK");
                return;
            }


        }
    }
}
