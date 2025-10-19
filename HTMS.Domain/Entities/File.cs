namespace HTMS.Domain.Entities;

public class File
{
    public Guid Id { get; init; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Url { get; set; }
}