using TallerSemana2.Services;
using TallerSemana2.Views;

namespace TallerSemana2.Views;

public partial class LoginPage : ContentPage
{
    private readonly AuthService _auth;
    private readonly AttendanceService _attendance;   // <— NUEVO

    public LoginPage(AuthService auth, AttendanceService attendance) // <— CAMBIADO
    {
        InitializeComponent();
        _auth = auth;
        _attendance = attendance;                     // <— NUEVO
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (!_auth.IsRegistered())
            DisplayAlert("Info", "Aún no hay usuarios. Regístrate primero.", "OK");
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        var u = UserEntry.Text?.Trim() ?? "";
        var p = PassEntry.Text ?? "";
        if (string.IsNullOrWhiteSpace(u) || string.IsNullOrWhiteSpace(p))
        {
            await DisplayAlert("Error", "Usuario y contraseña requeridos.", "OK");
            return;
        }

        if (_auth.Login(u, p))
        {
            // Pasa ambos servicios a HomePage
            await Navigation.PushAsync(new HomePage(_attendance, _auth));
        }
        else
        {
            await DisplayAlert("Error", "Credenciales inválidas.", "OK");
        }
    }

    private async void OnGoRegisterClicked(object sender, EventArgs e)
    {
        // Pasa AuthService a RegisterPage
        await Navigation.PushAsync(new RegisterPage(_auth));
    }
}
