using Microsoft.EntityFrameworkCore;
using RevanApiTask.Entities;
using System.Collections.Generic;

namespace RevanApiTask.Db;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Item> Items { get; set; }

    public DbSet<Order> Orders { get; set; }
}