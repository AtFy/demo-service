using Infrastructure.MariaDB.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.MariaDB;

public partial class NewBumpContext : DbContext
{
    public NewBumpContext()
    {
    }

    public NewBumpContext(DbContextOptions<NewBumpContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Chat> Chats { get; set; }

    public virtual DbSet<RunningTemplate> RunningTemplates { get; set; }

    public virtual DbSet<State> States { get; set; }

    public virtual DbSet<Template> Templates { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Chat>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("chat");

            entity.HasIndex(e => e.NextActionTime, "chat_next_action_time_index");

            entity.HasIndex(e => e.State, "chat_state_id_fk");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("id");
            entity.Property(e => e.NextActionId).HasColumnName("next_action_id");
            entity.Property(e => e.NextActionTime)
                .HasColumnType("datetime")
                .HasColumnName("next_action_time");
            entity.Property(e => e.State)
                .HasColumnType("int(11)")
                .HasColumnName("state");

            entity.HasOne(d => d.StateNavigation).WithMany(p => p.Chats)
                .HasForeignKey(d => d.State)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("chat_state_id_fk");
        });

        modelBuilder.Entity<RunningTemplate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("running_template");

            entity.HasIndex(e => e.ChatId, "running_template_chat_id_fk");

            entity.HasIndex(e => e.TemplateId, "running_template_template_id_fk");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Body).HasColumnName("body");
            entity.Property(e => e.ChatId)
                .HasMaxLength(50)
                .HasColumnName("chat_id");
            entity.Property(e => e.TemplateId)
                .HasColumnType("int(11)")
                .HasColumnName("template_id");

            entity.HasOne(d => d.Chat).WithMany(p => p.RunningTemplates)
                .HasForeignKey(d => d.ChatId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("running_template_chat_id_fk");

            entity.HasOne(d => d.Template).WithMany(p => p.RunningTemplates)
                .HasForeignKey(d => d.TemplateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("running_template_template_id_fk");
        });

        modelBuilder.Entity<State>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("state");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Template>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("template");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Body).HasColumnName("body");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}