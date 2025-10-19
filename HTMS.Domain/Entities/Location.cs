namespace HTMS.Domain.Entities;

public class Location
{
    public Guid Id { get; init; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Address { get; set; }
    public string Coordinates { get; set; }
}