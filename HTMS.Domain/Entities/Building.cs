namespace HTMS.Domain.Entities;

public class Building
{
    public Guid Id { get; init; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Address { get; set; }
    public string Area { get; set; }
    public string BuildingClass { get; set; }
}