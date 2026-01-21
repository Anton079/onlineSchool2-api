using Microsoft.EntityFrameworkCore;
using online_school.Books.Models;
using online_school.Courses.Models;
using online_school.Enrolments.Models;
using online_school.StudentIdCards.Models;
using online_school.Students.Models;

namespace online_school.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Enrolment> Enrolments { get; set; }
        public DbSet<StudetIdCard> StudentIdCards { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Students
            modelBuilder.Entity<Student>(entity =>
            {
                entity.ToTable("students");
                entity.HasKey(s => s.Id);

                entity.Property(s => s.Id).HasColumnName("id");
                entity.Property(s => s.firstName).HasColumnName("firstName").HasMaxLength(50);
                entity.Property(s => s.lastName).HasColumnName("lastName").HasMaxLength(50);
                entity.Property(s => s.Email).HasColumnName("email").HasMaxLength(100);
                entity.Property(s => s.Password).HasColumnName("password").HasMaxLength(255);
                entity.Property(s => s.Age).HasColumnName("age");
                entity.Property(s => s.CreatedAt).HasColumnName("createdAt");
            });

            // Courses
            modelBuilder.Entity<Course>(entity =>
            {
                entity.ToTable("courses");
                entity.HasKey(c => c.Id);

                entity.Property(c => c.Id).HasColumnName("id");
                entity.Property(c => c.Name).HasColumnName("name").HasMaxLength(150);
                entity.Property(c => c.Department).HasColumnName("department").HasMaxLength(150);
            });

            // Books
            modelBuilder.Entity<Book>(entity =>
            {
                entity.ToTable("books");
                entity.HasKey(b => b.Id);

                entity.Property(b => b.Id).HasColumnName("id");

                entity.Property(b => b.StudentId).HasColumnName("studentId");

                entity.Property(b => b.BookName).HasColumnName("bookName").HasMaxLength(200);
                entity.Property(b => b.CreatedAt).HasColumnName("createdAt");

                entity.HasOne<Student>()
                      .WithMany()
                      .HasForeignKey(b => b.StudentId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // StudentIdCards 
            modelBuilder.Entity<StudetIdCard>(entity =>
            {
                entity.ToTable("studentIdCards");
                entity.HasKey(sc => sc.Id);

                entity.Property(sc => sc.Id).HasColumnName("id");

                entity.Property(sc => sc.StundetId).HasColumnName("studentId");

                entity.Property(sc => sc.CardNumber).HasColumnName("cardNumber").HasMaxLength(50);

                entity.HasOne<Student>()
                      .WithOne()
                      .HasForeignKey<StudetIdCard>(x => x.StundetId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Enrolments Student <-> Course
            modelBuilder.Entity<Enrolment>(entity =>
            {
                entity.ToTable("enrolments");

                entity.HasKey(e => new { e.StudentId, e.CourseId });

                entity.Property(e => e.StudentId).HasColumnName("studentId");
                entity.Property(e => e.CourseId).HasColumnName("courseId");
                entity.Property(e => e.CreatedAt).HasColumnName("createdAt");

                entity.HasOne<Student>()
                      .WithMany()
                      .HasForeignKey(e => e.StudentId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<Course>()
                      .WithMany()
                      .HasForeignKey(e => e.CourseId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
