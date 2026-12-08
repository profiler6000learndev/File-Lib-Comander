using Microsoft.EntityFrameworkCore;

namespace FileLibComander.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
}
