namespace pets_system
{
    public class Veterinarian
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        // Propiedad de navegación para la relación muchos a muchos con Specialty
        public ICollection<VeterinarianSpecialty> VeterinarianSpecialties { get; set; }

        // Propiedad de navegación para la relación uno a muchos con Appointment
        public ICollection<Appointment> Appointments { get; set; }
    }
}
