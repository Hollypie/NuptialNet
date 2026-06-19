using Microsoft.EntityFrameworkCore;
using NuptialNet.Models;

namespace NuptialNet.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Ceremony> Ceremonies => Set<Ceremony>();
}