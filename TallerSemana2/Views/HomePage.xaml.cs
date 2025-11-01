using TallerSemana2.Models;
using TallerSemana2.Services;

namespace TallerSemana2.Views;

public partial class HomePage : ContentPage
{
    private readonly AttendanceService _svc;
    private readonly AuthService _auth;

    public HomePage(AttendanceService svc, AuthService auth)
    {
        InitializeComponent();
        _svc = svc;
        _auth = auth;
        UserLabel.Text = $"Usuario: {_auth.CurrentUser()}";
        LoadToday();
    }

    private void LoadToday()
    {
        ListViewRecords.ItemsSource = _svc.GetByDay(DateTime.Now);
    }

    // Resto del código igual (TryGetLatLonAsync, AddRecordAsync, etc.)
}
