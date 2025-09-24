using Microsoft.EntityFrameworkCore;
using YourCFOApp.Shared.Models;

namespace YourCFOApp.Server.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // DbSets for all entities
    public DbSet<Team> Teams { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Todo> Todos { get; set; }
    public DbSet<WorkTask> Tasks { get; set; }
    public DbSet<TimeEntry> TimeEntries { get; set; }
    public DbSet<DailyReport> DailyReports { get; set; }
    public DbSet<Favorite> Favorites { get; set; }
    public DbSet<HiddenTodo> HiddenTodos { get; set; }
    public DbSet<HiddenTask> HiddenTasks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure table names to match existing PostgreSQL schema
        modelBuilder.Entity<Team>().ToTable("teams");
        modelBuilder.Entity<User>().ToTable("users");
        modelBuilder.Entity<Department>().ToTable("departments");
        modelBuilder.Entity<Employee>().ToTable("employees");
        modelBuilder.Entity<Todo>().ToTable("todos");
        modelBuilder.Entity<WorkTask>().ToTable("tasks");
        modelBuilder.Entity<TimeEntry>().ToTable("time_entries");
        modelBuilder.Entity<DailyReport>().ToTable("daily_reports");
        modelBuilder.Entity<Favorite>().ToTable("favorites");
        modelBuilder.Entity<HiddenTodo>().ToTable("hidden_todos");
        modelBuilder.Entity<HiddenTask>().ToTable("hidden_tasks");

        // Configure column names to match PostgreSQL naming convention
        ConfigureTeam(modelBuilder);
        ConfigureUser(modelBuilder);
        ConfigureDepartment(modelBuilder);
        ConfigureEmployee(modelBuilder);
        ConfigureTodo(modelBuilder);
        ConfigureWorkTask(modelBuilder);
        ConfigureTimeEntry(modelBuilder);
        ConfigureDailyReport(modelBuilder);
        ConfigureFavorite(modelBuilder);
        ConfigureHiddenTodo(modelBuilder);
        ConfigureHiddenTask(modelBuilder);

        // Configure relationships and constraints
        ConfigureRelationships(modelBuilder);
    }

    private void ConfigureTeam(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Team>();
        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.Name).HasColumnName("name");
        entity.Property(e => e.Description).HasColumnName("description");
        entity.Property(e => e.Color).HasColumnName("color");
        entity.Property(e => e.CreatedAt).HasColumnName("created_at");
        
        entity.HasIndex(e => e.Name).IsUnique();
    }

    private void ConfigureUser(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<User>();
        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.Username).HasColumnName("username");
        entity.Property(e => e.Email).HasColumnName("email");
        entity.Property(e => e.Password).HasColumnName("password");
        entity.Property(e => e.FullName).HasColumnName("full_name");
        entity.Property(e => e.Role).HasColumnName("role");
        entity.Property(e => e.TeamId).HasColumnName("team_id");
        entity.Property(e => e.IsActive).HasColumnName("is_active");
        entity.Property(e => e.ProfilePhoto).HasColumnName("profile_photo");
        entity.Property(e => e.Designation).HasColumnName("designation");
        entity.Property(e => e.OnboardingCompleted).HasColumnName("onboarding_completed");
        entity.Property(e => e.CreatedAt).HasColumnName("created_at");
        entity.Property(e => e.LastLoginAt).HasColumnName("last_login_at");
        
        entity.HasIndex(e => e.Username).IsUnique();
    }

    private void ConfigureDepartment(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Department>();
        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.Name).HasColumnName("name");
        entity.Property(e => e.Description).HasColumnName("description");
        entity.Property(e => e.Active).HasColumnName("active");
        entity.Property(e => e.CreatedAt).HasColumnName("created_at");
        
        entity.HasIndex(e => e.Name).IsUnique();
    }

    private void ConfigureEmployee(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Employee>();
        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.Name).HasColumnName("name");
        entity.Property(e => e.PhoneNumber).HasColumnName("phone_number");
        entity.Property(e => e.Department).HasColumnName("department");
        entity.Property(e => e.IsActive).HasColumnName("is_active");
        entity.Property(e => e.TelegramChatId).HasColumnName("telegram_chat_id");
        entity.Property(e => e.TelegramUsername).HasColumnName("telegram_username");
        entity.Property(e => e.ProfilePhoto).HasColumnName("profile_photo");
        entity.Property(e => e.MobileNumber).HasColumnName("mobile_number");
        entity.Property(e => e.OutlookEmail).HasColumnName("outlook_email");
        entity.Property(e => e.WhatsappNumber).HasColumnName("whatsapp_number");
        entity.Property(e => e.Designation).HasColumnName("designation");
        entity.Property(e => e.ManagerId).HasColumnName("manager_id");
        entity.Property(e => e.OnboardingCompleted).HasColumnName("onboarding_completed");
        entity.Property(e => e.CreatedAt).HasColumnName("created_at");
        
        entity.HasIndex(e => e.PhoneNumber).IsUnique();
    }

    private void ConfigureTodo(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Todo>();
        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.Name).HasColumnName("name");
        entity.Property(e => e.Department).HasColumnName("department");
        entity.Property(e => e.Group).HasColumnName("group");
        entity.Property(e => e.Subgroup).HasColumnName("subgroup");
        entity.Property(e => e.Description).HasColumnName("description");
        entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
        entity.Property(e => e.EstimatedHours).HasColumnName("estimated_hours");
        entity.Property(e => e.Active).HasColumnName("active");
        entity.Property(e => e.CreatedAt).HasColumnName("created_at");
    }

    private void ConfigureWorkTask(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<WorkTask>();
        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
        entity.Property(e => e.TodoId).HasColumnName("todo_id");
        entity.Property(e => e.Title).HasColumnName("title");
        entity.Property(e => e.Description).HasColumnName("description");
        entity.Property(e => e.TaskGroup).HasColumnName("task_group");
        entity.Property(e => e.SubGroup).HasColumnName("sub_group");
        entity.Property(e => e.SubSubGroup).HasColumnName("sub_sub_group");
        entity.Property(e => e.Status).HasColumnName("status");
        entity.Property(e => e.EstimatedHours).HasColumnName("estimated_hours");
        entity.Property(e => e.ActualHours).HasColumnName("actual_hours");
        entity.Property(e => e.DueDate).HasColumnName("due_date");
        entity.Property(e => e.Priority).HasColumnName("priority");
        entity.Property(e => e.CreatedAt).HasColumnName("created_at");
        entity.Property(e => e.CompletedAt).HasColumnName("completed_at");
    }

    private void ConfigureTimeEntry(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<TimeEntry>();
        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
        entity.Property(e => e.TaskId).HasColumnName("task_id");
        entity.Property(e => e.TodoId).HasColumnName("todo_id");
        entity.Property(e => e.Date).HasColumnName("date");
        entity.Property(e => e.Hours).HasColumnName("hours").HasColumnType("decimal(5,2)");
        entity.Property(e => e.Description).HasColumnName("description");
        entity.Property(e => e.CreatedAt).HasColumnName("created_at");
    }

    private void ConfigureDailyReport(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<DailyReport>();
        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
        entity.Property(e => e.Date).HasColumnName("date");
        entity.Property(e => e.TotalHours).HasColumnName("total_hours");
        entity.Property(e => e.TasksCompleted).HasColumnName("tasks_completed");
        entity.Property(e => e.AdditionalActivities).HasColumnName("additional_activities");
        entity.Property(e => e.CreatedAt).HasColumnName("created_at");
    }

    private void ConfigureFavorite(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Favorite>();
        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
        entity.Property(e => e.TaskId).HasColumnName("task_id");
        entity.Property(e => e.CreatedAt).HasColumnName("created_at");
        
        entity.HasIndex(e => new { e.EmployeeId, e.TaskId }).IsUnique();
    }

    private void ConfigureHiddenTodo(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<HiddenTodo>();
        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
        entity.Property(e => e.TodoId).HasColumnName("todo_id");
        entity.Property(e => e.CreatedAt).HasColumnName("created_at");
        
        entity.HasIndex(e => new { e.EmployeeId, e.TodoId }).IsUnique();
    }

    private void ConfigureHiddenTask(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<HiddenTask>();
        entity.Property(e => e.Id).HasColumnName("id");
        entity.Property(e => e.EmployeeId).HasColumnName("employee_id");
        entity.Property(e => e.TaskId).HasColumnName("task_id");
        entity.Property(e => e.CreatedAt).HasColumnName("created_at");
        
        entity.HasIndex(e => new { e.EmployeeId, e.TaskId }).IsUnique();
    }

    private void ConfigureRelationships(ModelBuilder modelBuilder)
    {
        // Employee self-referencing relationship (Manager -> Subordinates)
        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Manager)
            .WithMany(e => e.Subordinates)
            .HasForeignKey(e => e.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Todo -> Employee (optional)
        modelBuilder.Entity<Todo>()
            .HasOne(t => t.Employee)
            .WithMany()
            .HasForeignKey(t => t.EmployeeId)
            .OnDelete(DeleteBehavior.SetNull);

        // WorkTask -> Employee (required)
        modelBuilder.Entity<WorkTask>()
            .HasOne(t => t.Employee)
            .WithMany(e => e.Tasks)
            .HasForeignKey(t => t.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        // WorkTask -> Todo (optional)
        modelBuilder.Entity<WorkTask>()
            .HasOne(t => t.Todo)
            .WithMany(td => td.Tasks)
            .HasForeignKey(t => t.TodoId)
            .OnDelete(DeleteBehavior.SetNull);

        // TimeEntry -> Employee (required)
        modelBuilder.Entity<TimeEntry>()
            .HasOne(te => te.Employee)
            .WithMany(e => e.TimeEntries)
            .HasForeignKey(te => te.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        // TimeEntry -> WorkTask (optional)
        modelBuilder.Entity<TimeEntry>()
            .HasOne(te => te.Task)
            .WithMany(t => t.TimeEntries)
            .HasForeignKey(te => te.TaskId)
            .OnDelete(DeleteBehavior.SetNull);

        // TimeEntry -> Todo (optional)
        modelBuilder.Entity<TimeEntry>()
            .HasOne(te => te.Todo)
            .WithMany(td => td.TimeEntries)
            .HasForeignKey(te => te.TodoId)
            .OnDelete(DeleteBehavior.SetNull);

        // DailyReport -> Employee (required)
        modelBuilder.Entity<DailyReport>()
            .HasOne(dr => dr.Employee)
            .WithMany(e => e.DailyReports)
            .HasForeignKey(dr => dr.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        // Favorite -> Employee (required)
        modelBuilder.Entity<Favorite>()
            .HasOne(f => f.Employee)
            .WithMany(e => e.Favorites)
            .HasForeignKey(f => f.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        // Favorite -> WorkTask (required)
        modelBuilder.Entity<Favorite>()
            .HasOne(f => f.Task)
            .WithMany(t => t.Favorites)
            .HasForeignKey(f => f.TaskId)
            .OnDelete(DeleteBehavior.Cascade);

        // HiddenTodo -> Employee (required)
        modelBuilder.Entity<HiddenTodo>()
            .HasOne(ht => ht.Employee)
            .WithMany(e => e.HiddenTodos)
            .HasForeignKey(ht => ht.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        // HiddenTodo -> Todo (required)
        modelBuilder.Entity<HiddenTodo>()
            .HasOne(ht => ht.Todo)
            .WithMany(t => t.HiddenTodos)
            .HasForeignKey(ht => ht.TodoId)
            .OnDelete(DeleteBehavior.Cascade);

        // HiddenTask -> Employee (required)
        modelBuilder.Entity<HiddenTask>()
            .HasOne(ht => ht.Employee)
            .WithMany(e => e.HiddenTasks)
            .HasForeignKey(ht => ht.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        // HiddenTask -> WorkTask (required)
        modelBuilder.Entity<HiddenTask>()
            .HasOne(ht => ht.Task)
            .WithMany(t => t.HiddenTasks)
            .HasForeignKey(ht => ht.TaskId)
            .OnDelete(DeleteBehavior.Cascade);

        // User -> Team (optional)
        modelBuilder.Entity<User>()
            .HasOne(u => u.Team)
            .WithMany(t => t.Users)
            .HasForeignKey(u => u.TeamId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}