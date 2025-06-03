
using ProPet.Data;

public class Treatment
{
    public int Id { get; set; }
    public int PetId { get; set; }
    public int VeterinarianId { get; set; }
    public DateTime TreatmentDate { get; set; } = DateTime.Now;
    public string Diagnosis { get; set; } = string.Empty;
    public string Prescription { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public decimal TreatmentCost { get; set; }  // เพิ่มค่ารักษา

    public Pet? Pet { get; set; }
    public Veterinarian? Veterinarian { get; set; }
}

