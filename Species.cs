namespace pets_system
{
    public class Species
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Propiedad de navegación para la relación uno a muchos con Pet
        public ICollection<Pet> Pets { get; set; }

        // Propiedad de navegación para la relación uno a muchos con Breed
        public ICollection<Breed> Breeds { get; set; }
    }
}
