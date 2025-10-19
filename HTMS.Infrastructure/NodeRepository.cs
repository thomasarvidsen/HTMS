using HTMS.Application.Repository;
using HTMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace HTMS.Infrastructure;

public class NodeRepository(
    ApplicationDbContext applicationDbContext,
    IConfiguration configuration) : IRepository<Node>
{
    public async Task<Node> GetRootNodeAsync()
    {
        var rootNodeId = configuration["RootId"] ?? throw new Exception("Root Id is configured");
        
        var root = await applicationDbContext.Nodes.FirstOrDefaultAsync(node => node.Id == Guid.Parse(rootNodeId));
        return root ?? throw new Exception("Root node is missing");
    }

    public async Task<IEnumerable<Node>> GetChildrenAsync(Guid id)
    {
        return await applicationDbContext.Nodes.Where(node => node.ParentId == id && node.ValidTo == null).ToListAsync();
    }

    public async Task CreateAsync(Node node)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentOutOfRangeException.ThrowIfEqual(node.ReferenceId, Guid.Empty);
        
        if (node.ParentId == null)
        {
            var rootNodeId = configuration["RootId"] ?? throw new Exception("Root Id is configured");
            node.ParentId = Guid.Parse(rootNodeId);
        }
        
        node.ValidFrom = DateTime.UtcNow;
        await applicationDbContext.Nodes.AddAsync(node);
        await applicationDbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        await applicationDbContext.Nodes.Where(node => node.Id == id).ExecuteDeleteAsync();
    }

    public async Task UpdateAsync(Guid id, Node newNode)
    {
        ArgumentNullException.ThrowIfNull(newNode);
        ArgumentOutOfRangeException.ThrowIfEqual(newNode.ReferenceId, Guid.Empty);
        
        var existingNode = await applicationDbContext.Nodes.FirstOrDefaultAsync(node => node.Id == id);
        
        if(existingNode == null) 
            throw new ArgumentException("No node with id exists");
        
        var timeStamp = DateTime.UtcNow;

        existingNode.ValidTo = timeStamp;
        newNode.ValidFrom = timeStamp;
        newNode.ValidTo = null;
        
        await applicationDbContext.Nodes.AddAsync(newNode);
        await applicationDbContext.SaveChangesAsync();
    }
}