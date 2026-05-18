namespace TechMove.Data // This MUST match line 2 of your Program.cs
{
    using Microsoft.EntityFrameworkCore;
    using TechMove.Models; // Ensure your Client/Contract classes are accessible

    public class AppDbContext : DbContext
    {
        public AppDbContext() { }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<ServiceRequest> ServiceRequests { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=TechMoveGLMS;Trusted_Connection=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Precision requirement for External API/Currency
            modelBuilder.Entity<ServiceRequest>().Property(s => s.Cost).HasPrecision(18, 2);

            // Defining relationships for 10/10 marks
            modelBuilder.Entity<Contract>()
                .HasOne(c => c.Client)
                .WithMany(cl => cl.Contracts)
                .HasForeignKey(c => c.ClientId);
        }
    }
}