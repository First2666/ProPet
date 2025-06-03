using ProPet.Data;
using System.ComponentModel.DataAnnotations;

public class PetHealthCheckup
{
    public int Id { get; set; }

    [Required]
    public int PetId { get; set; }
    public Pet Pet { get; set; }

    [Required]
    public DateTime CheckupDate { get; set; }

    public float? Weight { get; set; } // น้ำหนัก (kg)
    public float? Height { get; set; } // ความสูง (cm)

    [MaxLength(500)]
    public string Notes { get; set; } // หมายเหตุเพิ่มเติม
    public ICollection<Veterinarian> Veterinarians { get; set; }

}
