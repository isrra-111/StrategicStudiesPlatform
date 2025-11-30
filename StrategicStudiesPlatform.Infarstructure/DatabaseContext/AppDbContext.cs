using Microsoft.EntityFrameworkCore;
using StrategicStudiesPlatform.Domain.Entities;

namespace StrategicStudiesPlatform.Infarstructure.DatabaseContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Contributor> Contributors { get; set; }
        public DbSet<Research> Researches { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<Analysis> Analyses { get; set; }
        public DbSet<Translation> Translations { get; set; }
        public DbSet<Summary> Summaries { get; set; }
        public DbSet<ContactUs> ContactUs { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>()
                .HasMany(c => c.Researches)
                .WithOne(r => r.Category)
                .HasForeignKey(r => r.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Category>()
                .HasMany(c => c.Reports)
                .WithOne(r => r.Category)
                .HasForeignKey(r => r.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Category>()
                .HasMany(c => c.Analyses)
                .WithOne(a => a.Category)
                .HasForeignKey(a => a.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Category>()
                .HasMany(c => c.Translations)
                .WithOne(t => t.Category)
                .HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Category>()
                .HasMany(c => c.Summaries)
                .WithOne(s => s.Category)
                .HasForeignKey(s => s.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);


            // Contributor relations (make consistent)
            modelBuilder.Entity<Contributor>()
                .HasMany(c => c.Researches)
                .WithOne(r => r.Contributor)
                .HasForeignKey(r => r.ContributorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Contributor>()
                .HasMany(c => c.Reports)
                .WithOne(r => r.Contributor)
                .HasForeignKey(r => r.ContributorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Contributor>()
                .HasMany(c => c.Analyses)
                .WithOne(a => a.Contributor)
                .HasForeignKey(a => a.ContributorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Contributor>()
                .HasMany(c => c.Translations)
                .WithOne(t => t.Contributor)
                .HasForeignKey(t => t.ContributorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Contributor>()
                .HasMany(c => c.Summaries)
                .WithOne(s => s.Contributor)
                .HasForeignKey(s => s.ContributorId)
                .OnDelete(DeleteBehavior.Restrict);



            // Property configuration examples
            modelBuilder.Entity<Category>().Property(c => c.Name).HasMaxLength(200).IsRequired();

            modelBuilder.Entity<Contributor>().Property(c => c.Name).HasMaxLength(200).IsRequired();
            modelBuilder.Entity<Contributor>().Property(c => c.AvatarUrl).HasMaxLength(1000);

            modelBuilder.Entity<Research>().Property(r => r.Title).HasMaxLength(500).IsRequired();
            modelBuilder.Entity<Research>().Property(r => r.Content).HasColumnType("nvarchar(max)").IsRequired();
            modelBuilder.Entity<Research>().Property(r => r.Summary).HasMaxLength(2000);

            // Similar configurations can be added for other entities (Reports, Analysis, etc.)
            base.OnModelCreating(modelBuilder);
        }
    }
}
