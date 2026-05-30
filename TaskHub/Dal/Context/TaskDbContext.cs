using Dal.Entities;
using Microsoft.EntityFrameworkCore;

namespace Dal.Context;

/// <summary>
/// Контекст базы данных задач
/// </summary>
public sealed class TaskDbContext : DbContext
{
    public TaskDbContext(DbContextOptions<TaskDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Задачи
    /// </summary>
    public DbSet<TaskEntity> Tasks => Set<TaskEntity>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Таблица users управляется UserDbContext, здесь она нужна только для настройки внешнего ключа
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users", t => t.ExcludeFromMigrations());

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .HasColumnName("name")
                .HasMaxLength(200);

            entity.Property(x => x.LastActivityUtc)
                .HasColumnName("last_activity_utc")
                .IsRequired();
        });

        modelBuilder.Entity<TaskEntity>(entity =>
        {
            entity.ToTable("tasks");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Title)
                .HasColumnName("title")
                .HasMaxLength(500);

            entity.Property(x => x.CreatedByUserId)
                .HasColumnName("created_by_user_id")
                .IsRequired();

            entity.Property(x => x.CreatedUtc)
                .HasColumnName("created_utc")
                .IsRequired();

            // Связь один ко многим: один пользователь — много задач.
            // Внешний ключ created_by_user_id ссылается на таблицу users.
            entity.HasOne(x => x.CreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(x => x.CreatedByUserId);
        });

        base.OnModelCreating(modelBuilder);
    }
}
