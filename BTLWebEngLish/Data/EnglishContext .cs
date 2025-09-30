using BTLWebEngLish.Model;
using Microsoft.EntityFrameworkCore;

namespace BTLWebEngLish.Data;

public class EnglishContext : DbContext
{
    public EnglishContext(DbContextOptions<EnglishContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Exercise> Exercises { get; set; }
    public DbSet<Material> Materials { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<Option> Options { get; set; }
    public DbSet<Submission> Submissions { get; set; }
    public DbSet<Answer> Answers { get; set; }
    public DbSet<LearningPlan> LearningPlans { get; set; }
    public DbSet<Badge> Badges { get; set; }
    public DbSet<UserBadge> UserBadges { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ===== Answer Config =====
        modelBuilder.Entity<Answer>()
            .HasOne(a => a.Submission)
            .WithMany(s => s.Answers)
            .HasForeignKey(a => a.SubmissionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Answer>()
            .HasOne(a => a.Question)
            .WithMany(q => q.Answers)
            .HasForeignKey(a => a.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Answer>()
            .HasOne(a => a.Option)
            .WithMany()
            .HasForeignKey(a => a.OptionId)
            .OnDelete(DeleteBehavior.SetNull);

        // ===== Submission Config =====
        modelBuilder.Entity<Submission>()
            .Property(s => s.Score)
            .HasPrecision(18, 2); // fix decimal warning

        modelBuilder.Entity<Submission>()
            .HasOne(s => s.User)
            .WithMany(u => u.Submissions)
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Submission>()
            .HasOne(s => s.Exercise)
            .WithMany(e => e.Submissions)
            .HasForeignKey(s => s.ExerciseId)
            .OnDelete(DeleteBehavior.Cascade);

        // ===== UserBadge Config =====
        modelBuilder.Entity<UserBadge>()
            .HasOne(ub => ub.User)
            .WithMany(u => u.UserBadges)
            .HasForeignKey(ub => ub.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UserBadge>()
            .HasOne(ub => ub.Badge)
            .WithMany()
            .HasForeignKey(ub => ub.BadgeId)
            .OnDelete(DeleteBehavior.Cascade);

        // ===== LearningPlan Config =====
        modelBuilder.Entity<LearningPlan>()
            .HasOne(lp => lp.User)
            .WithMany(u => u.LearningPlans)
            .HasForeignKey(lp => lp.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<LearningPlan>()
            .HasOne(lp => lp.Exercise)
            .WithMany(e => e.LearningPlans)
            .HasForeignKey(lp => lp.ExerciseId)
            .OnDelete(DeleteBehavior.Cascade);

        // ===== Material Config =====
        modelBuilder.Entity<Material>()
            .HasOne(m => m.Exercise)
            .WithMany(e => e.Materials)
            .HasForeignKey(m => m.ExerciseId)
            .OnDelete(DeleteBehavior.Cascade);

        // ===== Question Config =====
        modelBuilder.Entity<Question>()
            .HasOne(q => q.Exercise)
            .WithMany(e => e.Questions)
            .HasForeignKey(q => q.ExerciseId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Question>()
            .HasOne(q => q.Material)
            .WithMany()
            .HasForeignKey(q => q.MaterialId)
            .OnDelete(DeleteBehavior.NoAction);

        // ===== Option Config =====
        modelBuilder.Entity<Option>()
            .HasOne(o => o.Question)
            .WithMany(q => q.Options)
            .HasForeignKey(o => o.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);
    }


}
