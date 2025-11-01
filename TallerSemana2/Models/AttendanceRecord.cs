namespace TallerSemana2.Models;

public class AttendanceRecord
{
    public DateTime Timestamp { get; set; }
    public string Tipo { get; set; } = ""; 
    public string? LatLong { get; set; }   
    public string DiaKey => Timestamp.ToString("yyyy-MM-dd");
}
