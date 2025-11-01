using TallerSemana2.Services;

namespace TallerSemana2.Views;

public partial class RegisterPage : ContentPage
{
    private readonly AuthService _auth;

    public RegisterPage(AuthService auth)
    {
        InitializeComponent();
        _auth = auth;
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        var u = UserEntry.Text?.Trim() ?? "";
        var p1 = PassEntry.Text ?? "";
        var p2 = Pass2Entry.Text ?? "";

        if (string.IsNullOrWhiteSpace(u) || string.IsNullOrWhiteSpace(p1))
        {
            await DisplayAlert("Error", "Completa usuario y contraseña.", "OK");
            return;
        }
        if (p1 != p2)
        {
            await DisplayAlert("Error", "Las contraseñas no coinciden.", "OK");
            return;
        }

        _auth.Register(u, p1);
        await DisplayAlert("Éxito", "Usuario creado. Inicia sesión.", "OK");
        await Navigation.PopAsync();
    }
}
