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
}
