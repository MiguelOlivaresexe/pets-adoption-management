using System;

namespace pets_system
{
    public class MedicalHistory
    {
        public int Id { get; set; }
        public int PetId { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public string Diagnosis { get; set; }
        public string Treatment { get; set; }

        // Propiedad de navegación
        public Pet Pet { get; set; }
    }
}
