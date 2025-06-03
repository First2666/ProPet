namespace ProPet.Data
{
    public class Veterinarian
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public int DepartmentId { get; set; } 
        public Department Department { get; set; }  // navigation property
    }

}
