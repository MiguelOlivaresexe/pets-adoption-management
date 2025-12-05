namespace pets_system
{
    public class Specialty
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Propiedad de navegación para la relación muchos a muchos con Veterinarian
        public ICollection<VeterinarianSpecialty> VeterinarianSpecialties { get; set; }
    }
}
