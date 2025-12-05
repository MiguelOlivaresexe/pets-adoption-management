using Microsoft.EntityFrameworkCore;

namespace pets_system
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Owner> Owners { get; set; }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<Veterinarian> Veterinarians { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<MedicalHistory> MedicalHistories { get; set; }
        public DbSet<Species> Species { get; set; }
        public DbSet<Breed> Breeds { get; set; }
        public DbSet<Specialty> Specialties { get; set; }
        public DbSet<VeterinarianSpecialty> VeterinarianSpecialties { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de la clave primaria compuesta para VeterinarianSpecialty
            modelBuilder.Entity<VeterinarianSpecialty>()
                .HasKey(vs => new { vs.VeterinarianId, vs.SpecialtyId });

            // Configuración de la relación muchos a muchos entre Veterinarian y Specialty
            modelBuilder.Entity<VeterinarianSpecialty>()
                .HasOne(vs => vs.Veterinarian)
                .WithMany(v => v.VeterinarianSpecialties)
                .HasForeignKey(vs => vs.VeterinarianId);

            modelBuilder.Entity<VeterinarianSpecialty>()
                .HasOne(vs => vs.Specialty)
                .WithMany(s => s.VeterinarianSpecialties)
                .HasForeignKey(vs => vs.SpecialtyId);

            // Configuración de la relación uno a muchos entre Owner y Pet
            modelBuilder.Entity<Pet>()
                .HasOne(p => p.Owner)
                .WithMany(o => o.Pets)
                .HasForeignKey(p => p.OwnerId);

            // Configuración de la relación uno a muchos entre Species y Pet
            modelBuilder.Entity<Pet>()
                .HasOne(p => p.Species)
                .WithMany(s => s.Pets)
                .HasForeignKey(p => p.SpeciesId);

            // Configuración de la relación uno a muchos entre Breed y Pet
            modelBuilder.Entity<Pet>()
                .HasOne(p => p.Breed)
                .WithMany(b => b.Pets)
                .HasForeignKey(p => p.BreedId);

            // Configuración de la relación uno a muchos entre Species y Breed
            modelBuilder.Entity<Breed>()
                .HasOne(b => b.Species)
                .WithMany(s => s.Breeds)
                .HasForeignKey(b => b.SpeciesId);

            // Configuración de la relación uno a muchos entre Pet y Appointment
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Pet)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PetId);

            // Configuración de la relación uno a muchos entre Veterinarian y Appointment
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Veterinarian)
                .WithMany(v => v.Appointments)
                .HasForeignKey(a => a.VeterinarianId);

            // Configuración de la relación uno a muchos entre Service y Appointment
            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Service)
                .WithMany(s => s.Appointments)
                .HasForeignKey(a => a.ServiceId);

            // Configuración de la relación uno a muchos entre Pet y MedicalHistory
            modelBuilder.Entity<MedicalHistory>()
                .HasOne(mh => mh.Pet)
                .WithMany(p => p.MedicalHistories)
                .HasForeignKey(mh => mh.PetId);
        }
    }
}
