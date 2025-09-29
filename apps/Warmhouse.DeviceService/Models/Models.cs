namespace Warmhouse.DeviceService.Models;

public class Device
{
    public int id { get; set; }
    public string? name { get; set; }
    public string? type { get; set; }
    public string? location { get; set; }
    public int? value { get; set; }
    public string? unit { get; set; }
    public string? status { get; set; }
    public string? last_updated { get; set; }
    public string? created_at { get; set; }
}