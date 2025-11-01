using TallerSemana2.Services;
using TallerSemana2.Views;

namespace TallerSemana2;

public partial class App : Application
{
    public App(AuthService auth, AttendanceService attendance)
    {
        InitializeComponent();

        // Pantalla principal (login) con servicios inyectados
        MainPage = new NavigationPage(new LoginPage(auth, attendance));
    }
}
