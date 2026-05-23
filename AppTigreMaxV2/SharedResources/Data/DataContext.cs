using Microsoft.EntityFrameworkCore;
using SharedResources.Models;
using System.Reflection.Emit;

namespace SharedResources.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        public DbSet<UserModel> Users { get; set; }
        public DbSet<DepartmentModel> Departments { get; set; }
        public DbSet<SubjectModel> Subjects { get; set; }
        public DbSet<TutorSubjectModel> TutorSubjects { get; set; }
        public DbSet<PlaceModel> Places { get; set; }
        public DbSet<TutoringModel> Tutorings { get; set; }
        public DbSet<MessageModel> Messages { get; set; }
        public DbSet<FeedbackModel> Feedbacks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(150);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.Phone).HasMaxLength(20);
                entity.Property(e => e.ProfilePhotoPath).HasMaxLength(500);
            });

            modelBuilder.Entity<DepartmentModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.HasMany(e => e.Subjects)
                      .WithOne(s => s.Department)
                      .HasForeignKey(s => s.DepartmentId);
            });

            modelBuilder.Entity<SubjectModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<TutorSubjectModel>(entity =>
            {
                entity.HasKey(e => new { e.UserId, e.SubjectId });
                entity.HasOne(e => e.User)
                      .WithMany(u => u.TutorSubjects)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Subject)
                      .WithMany(s => s.TutorSubjects)
                      .HasForeignKey(e => e.SubjectId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PlaceModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<TutoringModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Student)
                      .WithMany(u => u.TutoringAsStudent)
                      .HasForeignKey(e => e.StudentId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.Tutor)
                      .WithMany(u => u.TutoringSessions)
                      .HasForeignKey(e => e.TutorId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.Subject).WithMany().HasForeignKey(e => e.SubjectId);
                entity.HasOne(e => e.Place).WithMany().HasForeignKey(e => e.PlaceId);
                entity.Property(e => e.Status).HasConversion<int>();
            });

            modelBuilder.Entity<MessageModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Tutoring)
                      .WithMany(t => t.Messages)
                      .HasForeignKey(e => e.TutoringId);
                entity.HasOne(e => e.Sender)
                      .WithMany()
                      .HasForeignKey(e => e.SenderId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.Property(e => e.Content).IsRequired().HasMaxLength(2000);
            });

            modelBuilder.Entity<FeedbackModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Tutoring)
                      .WithOne(t => t.Feedback)
                      .HasForeignKey<FeedbackModel>(e => e.TutoringId);
            });

            // al final de OnModelCreating, antes de base.OnModelCreating(modelBuilder):

            modelBuilder.Entity<DepartmentModel>().HasData(
                new DepartmentModel { Id = 1, Name = "Ingenierías" },
                new DepartmentModel { Id = 2, Name = "Ciencias Sociales" },
                new DepartmentModel { Id = 3, Name = "Arte y Humanidades" },
                new DepartmentModel { Id = 4, Name = "Negocios" },
                new DepartmentModel { Id = 5, Name = "Comercio y Derecho" }
            );

            modelBuilder.Entity<SubjectModel>().HasData(
                // Ingenierías
                new SubjectModel { Id = 1, Name = "Álgebra Universitaria", DepartmentId = 1 },
                new SubjectModel { Id = 2, Name = "Programación Básica", DepartmentId = 1 },
                new SubjectModel { Id = 3, Name = "Matemáticas I", DepartmentId = 1 },
                new SubjectModel { Id = 4, Name = "Bases de Datos", DepartmentId = 1 },
                new SubjectModel { Id = 5, Name = "Cálculo Diferencial", DepartmentId = 1 },
                new SubjectModel { Id = 6, Name = "Física I", DepartmentId = 1 },
                // Ciencias Sociales
                new SubjectModel { Id = 7, Name = "Sociología General", DepartmentId = 2 },
                new SubjectModel { Id = 8, Name = "Psicología Educativa", DepartmentId = 2 },
                new SubjectModel { Id = 9, Name = "Historia de México", DepartmentId = 2 },
                // Arte y Humanidades
                new SubjectModel { Id = 10, Name = "Filosofía", DepartmentId = 3 },
                new SubjectModel { Id = 11, Name = "Literatura", DepartmentId = 3 },
                new SubjectModel { Id = 12, Name = "Dibujo Técnico", DepartmentId = 3 },
                // Negocios
                new SubjectModel { Id = 13, Name = "Contabilidad I", DepartmentId = 4 },
                new SubjectModel { Id = 14, Name = "Administración", DepartmentId = 4 },
                new SubjectModel { Id = 15, Name = "Economía", DepartmentId = 4 },
                // Comercio y Derecho
                new SubjectModel { Id = 16, Name = "Derecho Civil", DepartmentId = 5 },
                new SubjectModel { Id = 17, Name = "Derecho Mercantil", DepartmentId = 5 }
            );

            modelBuilder.Entity<PlaceModel>().HasData(
                new PlaceModel { Id = 1, Name = "Biblioteca" },
                new PlaceModel { Id = 2, Name = "Sala HW" },
                new PlaceModel { Id = 3, Name = "C 404" },
                new PlaceModel { Id = 4, Name = "Sala de Cómputo" },
                new PlaceModel { Id = 5, Name = "Cafetería" }
            );

            base.OnModelCreating(modelBuilder);
        }
    }
}