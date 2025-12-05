namespace pets_system
{
    public class Service
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }

        // Propiedad de navegación para la relación uno a muchos con Appointment
        public ICollection<Appointment> Appointments { get; set; }
    }
}
