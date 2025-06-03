namespace ProPet.Data
{
    public class Medication
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public ICollection<Treatment> Treatments { get; set; }
    }
}
