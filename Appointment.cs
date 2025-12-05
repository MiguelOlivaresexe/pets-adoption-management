using System;

namespace pets_system
{
    public class Appointment
    {
        public int Id { get; set; }
        public int PetId { get; set; }
        public int VeterinarianId { get; set; }
        public int ServiceId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Notes { get; set; }

        // Propiedades de navegación
        public Pet Pet { get; set; }
        public Veterinarian Veterinarian { get; set; }
        public Service Service { get; set; }
    }
}
