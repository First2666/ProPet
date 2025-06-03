using System.ComponentModel.DataAnnotations;

namespace ProPet.Data
{
    public class Department
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Please enter department name")]
        [StringLength(100, ErrorMessage = "Department name too long")]
        public string Name { get; set; }  // ชื่อแผนก เช่น "ศัลยกรรม" "ทันตกรรม" "โรคทั่วไป"

    }
}
