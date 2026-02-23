using Microsoft.EntityFrameworkCore;

namespace mvc4.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
}