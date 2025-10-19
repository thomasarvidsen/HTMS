namespace HTMS.Domain.Entities;

public class FADevice
{
    public Guid Id { get; init; }
    public string Serial { get; set; }
    public string FAType { get; set; }
    public string IPAddress { get; set; }
    public string PhoneNumber { get; set; }
}