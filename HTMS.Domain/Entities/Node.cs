using HTMS.Domain.Models;

namespace HTMS.Domain.Entities;

public class Node
{
    public Guid Id { get; init; }
    public Guid? ParentId { get; set; }
    public NodeType NodeType { get; set; }
    public Guid ReferenceId { get; set; }
    public string? Icon { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
}