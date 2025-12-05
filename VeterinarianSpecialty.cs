namespace pets_system
{
    public class VeterinarianSpecialty
    {
        public int VeterinarianId { get; set; }
        public Veterinarian Veterinarian { get; set; }

        public int SpecialtyId { get; set; }
        public Specialty Specialty { get; set; }
    }
}
