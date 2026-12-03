using ComputerServiceExerciseOff.Models;
using Microsoft.EntityFrameworkCore;

namespace ComputerServiceExerciseOff.Data;

public class TechServiceDbContext : DbContext
{
    public DbSet<RepairOrder> RepairOrders { get; set; } = null!;
    public DbSet<RepairTask> RepairTasks { get; set; } = null!;
    public DbSet<Customer> Customers { get; set; } = null!;
    public DbSet<Device> Devices { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            string? connectionString = Environment.GetEnvironmentVariable("TECHSERVICE_CONNECTION");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                string connectionFile = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                    ".techservice", "connection-string");
                connectionString = File.ReadAllText(connectionFile).Trim();
            }

            optionsBuilder.UseSqlServer(connectionString);
        }
    }
}
