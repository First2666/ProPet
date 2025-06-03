using System.ComponentModel.DataAnnotations;

public class Caretaker
{
    public int Id { get; set; }

    [Required]
    public string FullName { get; set; }

    [Required]
    [Phone]
    public string PhoneNumber { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    // คุณสามารถเพิ่มความสัมพันธ์กับ Boarding หรืออื่น ๆ ได้หากต้องการ
}
