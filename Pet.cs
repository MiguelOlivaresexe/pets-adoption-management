namespace pets_system
{
    public class Pet
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int OwnerId { get; set; } // Clave foránea para Owner
        public Owner Owner { get; set; } // Propiedad de navegación
        public int SpeciesId { get; set; } // Clave foránea para Species
        public Species Species { get; set; } // Propiedad de navegación
        public int BreedId { get; set; } // Clave foránea para Breed
        public Breed Breed { get; set; } // Propiedad de navegación
        public DateOnly DateOfBirth { get; set; }

        // Propiedad de navegación para la relación uno a muchos con Appointment
        public ICollection<Appointment> Appointments { get; set; }

        // Propiedad de navegación para la relación uno a muchos con MedicalHistory
        public ICollection<MedicalHistory> MedicalHistories { get; set; }
    }
}