namespace pets_system
{
    public class Breed
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int SpeciesId { get; set; }

        // Propiedad de navegación
        public Species Species { get; set; }

        // Propiedad de navegación para la relación uno a muchos con Pet
        public ICollection<Pet> Pets { get; set; }
    }
}
