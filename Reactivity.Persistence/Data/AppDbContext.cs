using Microsoft.EntityFrameworkCore;
using Reactivity.Domain.Entities;

namespace Reactivity.Persistence.Data;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public required DbSet<Activity> Activities { get; set; }
}
