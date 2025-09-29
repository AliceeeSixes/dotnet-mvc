using System;
using Microsoft.EntityFrameworkCore;

namespace dotnet_mvc.Models;

public class MvcDbContext : DbContext
{
    public DbSet<Company> Companies { get; set; }

    public DbSet<Employee> Employees { get; set; }

    public MvcDbContext(DbContextOptions<MvcDbContext> options) : base(options)
    {

    }

    // Seeding
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Company>().HasData(
            new Company() { Id = 1, Name = "Soundcloud", Website = "https://soundcloud.com/", ImagePath = "/uploads/SoundCloud-Logo.png" },
            new Company() { Id = 2, Name = "Discord", Website = "https://discord.com/", ImagePath = "/uploads/discord.png" },
            new Company() { Id = 3, Name = "Netmatters", Website = "https://www.netmatters.co.uk/", ImagePath = "/uploads/netmatters_logo.png" }
        );

        base.OnModelCreating(modelBuilder);
    }
}
