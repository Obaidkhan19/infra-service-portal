using Microsoft.EntityFrameworkCore;
using ServiceApi.Models;

namespace ServiceApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<Service> Services => Set<Service>();
}
