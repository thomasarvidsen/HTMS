using HTMS.Domain.Entities;
using HTMS.Domain.Models;
using Microsoft.EntityFrameworkCore;
using File = HTMS.Domain.Entities.File;

namespace HTMS.Infrastructure;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext
{
    public DbSet<Node> Nodes { get; set; }
    public DbSet<Location> Locations { get; set; }
    public DbSet<Building> Buildings { get; set; }
    public DbSet<Meter> Meters { get; set; }
    public DbSet<FADevice> FADevices { get; set; }
    public DbSet<File> Files { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(Node).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseInMemoryDatabase("HTMS");
        options.UseSeeding((context, _) =>
            {
                var rootId = Guid.Parse("359ac166-4531-49c9-8138-2672ac015659");
                var aarhusNodeId = Guid.Parse("1cf222d7-6099-4abc-a83d-07d4559ea678");

                context.Set<Node>().AddRange(
                    new Node
                    {
                        Id = rootId,
                        NodeType = NodeType.Root,
                        ReferenceId = rootId,
                        ValidFrom = DateTime.Now,
                    },
                    new Node
                    {
                        Id = aarhusNodeId,
                        NodeType = NodeType.Location,
                        ParentId = rootId,
                        ReferenceId = Guid.Parse("9a0884b1-4b9d-4f0f-8266-65e7fe35da60"),
                        ValidFrom = DateTime.Now
                    },
                    new Node
                    {
                        Id = Guid.Parse("3bc35df2-9a1c-46f7-bfa4-39b3d89dbcc0"),
                        NodeType = NodeType.Location,
                        ParentId = rootId,
                        ReferenceId = Guid.Parse("9a0884b1-4b9d-4f0f-8266-65e7fe35da60"),
                        ValidFrom = DateTime.Now
                    },
                    new Node
                    {
                        Id = Guid.Parse("268c36e8-91db-4701-9084-477227405c5f"),
                        NodeType = NodeType.Building,
                        ParentId = aarhusNodeId,
                        ReferenceId = Guid.Parse("c9b75313-f47a-408a-a0bf-56236d12a8ab"),
                        ValidFrom = DateTime.Now
                    }
                );

                context.Set<Location>().AddRange(
                    new Location
                    {
                        Id = Guid.Parse("9a0884b1-4b9d-4f0f-8266-65e7fe35da60"),
                        Name = "Aarhus",
                        Address = "Åboulevarnden 62, 8000 Aarhus C",
                        Coordinates = "",
                        Description = "Aarhus smilets by"
                    },
                    new Location
                    {
                        Id = Guid.Parse("c9b75313-f47a-408a-a0bf-56236d12a8ab"),
                        Name = "København",
                        Address = "Børsgade 2, 1215 København K",
                        Coordinates = "",
                        Description = "Vores hovedstad"
                    }
                );

                context.Set<Building>().AddRange(new Building
                {
                    Id = Guid.Parse("9537b285-5dbc-4814-aadb-81b0d464e34e"),
                    Name = "Bygning A",
                    Address = "Åboulevarnden 61, 8000 Aarhus C",
                    Description = "En bygning ved Aarhus Å",
                    Area = "8000 Aarhus C",
                    BuildingClass = "Residential"
                });

                context.SaveChanges();
            })
            .UseAsyncSeeding(async (context, _, cancellationToken) =>
            {
                var rootId = Guid.Parse("359ac166-4531-49c9-8138-2672ac015659");
                var aarhusNodeId = Guid.Parse("1cf222d7-6099-4abc-a83d-07d4559ea678");

                await context.Set<Node>().AddRangeAsync(
                    new Node
                    {
                        Id = rootId,
                        NodeType = NodeType.Root,
                        ReferenceId = rootId,
                        ValidFrom = DateTime.Now,
                    },
                    new Node
                    {
                        Id = Guid.Parse("1cf222d7-6099-4abc-a83d-07d4559ea678"),
                        NodeType = NodeType.Location,
                        ParentId = rootId,
                        ReferenceId = Guid.Parse("9a0884b1-4b9d-4f0f-8266-65e7fe35da60"),
                        ValidFrom = DateTime.Now
                    },
                    new Node
                    {
                        Id = Guid.Parse("3bc35df2-9a1c-46f7-bfa4-39b3d89dbcc0"),
                        NodeType = NodeType.Location,
                        ParentId = rootId,
                        ReferenceId = Guid.Parse("c9b75313-f47a-408a-a0bf-56236d12a8ab"),
                        ValidFrom = DateTime.Now
                    },
                    new Node
                    {
                        Id = Guid.Parse("268c36e8-91db-4701-9084-477227405c5f"),
                        NodeType = NodeType.Building,
                        ParentId = aarhusNodeId,
                        ReferenceId = Guid.Parse("c9b75313-f47a-408a-a0bf-56236d12a8ab"),
                        ValidFrom = DateTime.Now
                    }
                );

                await context.Set<Location>().AddRangeAsync(
                    new Location
                    {
                        Id = Guid.Parse("9a0884b1-4b9d-4f0f-8266-65e7fe35da60"),
                        Name = "Aarhus",
                        Address = "Åboulevarnden 62, 8000 Aarhus C",
                        Coordinates = "",
                        Description = "Aarhus smilets by"
                    },
                    new Location
                    {
                        Id = Guid.Parse("c9b75313-f47a-408a-a0bf-56236d12a8ab"),
                        Name = "København",
                        Address = "Børsgade 2, 1215 København K",
                        Coordinates = "",
                        Description = "Vores hovedstad"
                    }
                );
                
                await context.Set<Building>().AddRangeAsync(new Building
                {
                    Id = Guid.Parse("9537b285-5dbc-4814-aadb-81b0d464e34e"),
                    Name = "Bygning A",
                    Address = "Åboulevarnden 61, 8000 Aarhus C",
                    Description = "En bygning ved Aarhus Å",
                    Area = "8000 Aarhus C",
                    BuildingClass = "Residential"
                });

                await context.SaveChangesAsync(cancellationToken);
            });
    }
}