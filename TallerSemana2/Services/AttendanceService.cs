using Microsoft.Maui.Storage;
using System.Text.Json;
using TallerSemana2.Models;

namespace TallerSemana2.Services;

public class AttendanceService
{
    private const string StoreKey = "attendance_store_v1";

    private List<AttendanceRecord> LoadAll()
    {
        var json = Preferences.Get(StoreKey, "");
        return string.IsNullOrWhiteSpace(json)
            ? new List<AttendanceRecord>()
            : JsonSerializer.Deserialize<List<AttendanceRecord>>(json) ?? new();
    }

    private void SaveAll(List<AttendanceRecord> items)
    {
        var json = JsonSerializer.Serialize(items);
        Preferences.Set(StoreKey, json);
    }

    public void Add(AttendanceRecord record)
    {
        var data = LoadAll();
        data.Add(record);
        SaveAll(data);
    }

    public List<AttendanceRecord> GetByDay(DateTime day)
    {
        var key = day.ToString("yyyy-MM-dd");
        return LoadAll().Where(r => r.DiaKey == key)
                        .OrderBy(r => r.Timestamp)
                        .ToList();
    }
}
