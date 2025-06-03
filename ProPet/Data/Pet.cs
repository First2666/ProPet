namespace ProPet.Data
{
    public class Pet
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Species { get; set; }
        public string Breed { get; set; }
        public string Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public int OwnerId { get; set; }
        public Owner Owner { get; set; }
        public float Weight { get; set; }  // เพิ่มน้ำหนัก (กิโลกรัม)

        public ICollection<Appointment> Appointments { get; set; }

    }
}
