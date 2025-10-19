namespace HTMS.Domain.Entities;

public class Meter
{
    public Guid Id { get; init; }
    public string Serial { get; set; }
    public string MeterType { get; set; }
}