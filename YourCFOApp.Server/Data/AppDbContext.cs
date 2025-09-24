using Microsoft.EntityFrameworkCore;
using YourCFOApp.Shared.Models;

namespace YourCFOApp.Server.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Team> Teams { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Todo> Todos { get; set; }
    public DbSet<YourCFOApp.Shared.Models.Task> Tasks { get; set; }
    public DbSet<TimeEntry> TimeEntries { get; set; }
    public DbSet<DailyReport> DailyReports { get; set; }
    public DbSet<Favorite> Favorites { get; set; }
    public DbSet<HiddenTodo> HiddenTodos { get; set; }
    public DbSet<YourCFOApp.Shared.Models.HiddenTask> HiddenTasks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure entity relationships and constraints
        
        // Team configurations
        modelBuilder.Entity<Team>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).IsRequired();
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // User configurations  
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Username).IsRequired();
            entity.Property(e => e.Password).IsRequired();
            entity.Property(e => e.FullName).IsRequired();
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasOne(e => e.Team)
                  .WithMany(t => t.Users)
                  .HasForeignKey(e => e.TeamId);
        });

        // Department configurations
        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).IsRequired();
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // Employee configurations
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).IsRequired();
            entity.Property(e => e.PhoneNumber).IsRequired();
            entity.Property(e => e.Department).IsRequired();
            entity.HasIndex(e => e.PhoneNumber).IsUnique();
            entity.HasOne(e => e.Manager)
                  .WithMany(m => m.Subordinates)
                  .HasForeignKey(e => e.ManagerId);
        });

        // Todo configurations
        modelBuilder.Entity<Todo>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).IsRequired();
            entity.Property(e => e.Department).IsRequired();
            entity.Property(e => e.Group).IsRequired();
            entity.HasOne(e => e.Employee)
                  .WithMany()
                  .HasForeignKey(e => e.EmployeeId);
        });

        // Task configurations
        modelBuilder.Entity<YourCFOApp.Shared.Models.Task>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Title).IsRequired();
            entity.Property(e => e.EmployeeId).IsRequired();
            entity.HasOne(e => e.Employee)
                  .WithMany(emp => emp.Tasks)
                  .HasForeignKey(e => e.EmployeeId);
            entity.HasOne(e => e.Todo)
                  .WithMany(t => t.Tasks)
                  .HasForeignKey(e => e.TodoId);
        });

        // TimeEntry configurations
        modelBuilder.Entity<TimeEntry>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.EmployeeId).IsRequired();
            entity.Property(e => e.Date).IsRequired();
            entity.Property(e => e.Hours).IsRequired();
            entity.HasOne(e => e.Employee)
                  .WithMany(emp => emp.TimeEntries)
                  .HasForeignKey(e => e.EmployeeId);
            entity.HasOne(e => e.Task)
                  .WithMany(t => t.TimeEntries)
                  .HasForeignKey(e => e.TaskId);
            entity.HasOne(e => e.Todo)
                  .WithMany(t => t.TimeEntries)
                  .HasForeignKey(e => e.TodoId);
        });

        // DailyReport configurations
        modelBuilder.Entity<DailyReport>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.EmployeeId).IsRequired();
            entity.HasOne(e => e.Employee)
                  .WithMany(emp => emp.DailyReports)
                  .HasForeignKey(e => e.EmployeeId);
        });

        // Favorite configurations
        modelBuilder.Entity<Favorite>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.HasIndex(e => new { e.EmployeeId, e.TaskId }).IsUnique();
            entity.HasOne(e => e.Employee)
                  .WithMany(emp => emp.Favorites)
                  .HasForeignKey(e => e.EmployeeId);
            entity.HasOne(e => e.Task)
                  .WithMany(t => t.Favorites)
                  .HasForeignKey(e => e.TaskId);
        });

        // HiddenTodo configurations
        modelBuilder.Entity<HiddenTodo>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.HasIndex(e => new { e.EmployeeId, e.TodoId }).IsUnique();
            entity.HasOne(e => e.Employee)
                  .WithMany(emp => emp.HiddenTodos)
                  .HasForeignKey(e => e.EmployeeId);
            entity.HasOne(e => e.Todo)
                  .WithMany(t => t.HiddenTodos)
                  .HasForeignKey(e => e.TodoId);
        });

        // HiddenTask configurations
        modelBuilder.Entity<YourCFOApp.Shared.Models.HiddenTask>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.HasIndex(e => new { e.EmployeeId, e.TaskId }).IsUnique();
            entity.HasOne(e => e.Employee)
                  .WithMany(emp => emp.HiddenTasks)
                  .HasForeignKey(e => e.EmployeeId);
            entity.HasOne(e => e.Task)
                  .WithMany(t => t.HiddenTasks)
                  .HasForeignKey(e => e.TaskId);
        });
    }
}