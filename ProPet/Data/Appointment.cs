using ProPet.Data;
using System.ComponentModel.DataAnnotations;

public class Appointment
{
    public int Id { get; set; }
    [Required]
    public DateTime AppointmentDate { get; set; } = DateTime.Today;
    [Required]
    public string TimeSlot { get; set; }
    public string Reason { get; set; }
    [Required]
    public string Status { get; set; } = "รอการยืนยัน";
    [Required]
    public int PetId { get; set; }
    public Pet Pet { get; set; }
    [Required]
    public int VeterinarianId { get; set; }
    public Veterinarian Veterinarian { get; set; }
}

