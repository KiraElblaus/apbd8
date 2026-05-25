namespace APBD_TASK_7.Data;
using APBD_TASK_7.Models;
using Microsoft.EntityFrameworkCore;
public class UniversityTasksDbContext : DbContext
    {
        public UniversityTasksDbContext(DbContextOptions<UniversityTasksDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<Submission> Submissions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>(e =>
            {
                e.HasKey(s => s.StudentId);
                e.Property(s => s.IndexNumber).IsRequired().HasMaxLength(20);
                e.Property(s => s.FirstName).IsRequired().HasMaxLength(80);
                e.Property(s => s.LastName).IsRequired().HasMaxLength(80);
                e.Property(s => s.Email).IsRequired().HasMaxLength(160);
                e.HasIndex(s => s.IndexNumber).IsUnique();
                e.HasIndex(s => s.Email).IsUnique();
            });

            modelBuilder.Entity<Course>(e =>
            {
                e.HasKey(c => c.CourseId);
                e.Property(c => c.Code).IsRequired().HasMaxLength(20);
                e.Property(c => c.Name).IsRequired().HasMaxLength(160);
                e.HasIndex(c => c.Code).IsUnique();
            });

            modelBuilder.Entity<Enrollment>(e =>
            {
                e.HasKey(en => en.EnrollmentId);
                e.HasIndex(en => new { en.StudentId, en.CourseId }).IsUnique();
                e.Property(en => en.Status).IsRequired().HasMaxLength(30);
                e.HasOne(en => en.Student).WithMany(s => s.Enrollments).HasForeignKey(en => en.StudentId);
                e.HasOne(en => en.Course).WithMany(c => c.Enrollments).HasForeignKey(en => en.CourseId);
            });

            modelBuilder.Entity<Assignment>(e =>
            {
                e.HasKey(a => a.AssignmentId);
                e.Property(a => a.Title).IsRequired().HasMaxLength(160);
                e.Property(a => a.Description).HasMaxLength(1000);
                e.HasOne(a => a.Course).WithMany(c => c.Assignments).HasForeignKey(a => a.CourseId);
            });

            modelBuilder.Entity<Submission>(e =>
            {
                e.HasKey(s => s.SubmissionId);
                e.HasIndex(s => new { s.AssignmentId, s.StudentId }).IsUnique();
                e.Property(s => s.RepositoryUrl).IsRequired().HasMaxLength(300);
                e.Property(s => s.Status).IsRequired().HasMaxLength(30);
                e.Property(s => s.Feedback).HasMaxLength(1000);
                e.HasOne(s => s.Assignment).WithMany(a => a.Submissions).HasForeignKey(s => s.AssignmentId);
                e.HasOne(s => s.Student).WithMany(st => st.Submissions).HasForeignKey(s => s.StudentId);
            });
        }
    }