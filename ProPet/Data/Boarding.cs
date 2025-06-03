using System.ComponentModel.DataAnnotations;

namespace ProPet.Data
{
    public class Boarding
    {
        public int Id { get; set; } // รหัสการฝากเลี้ยง
        public int PetId { get; set; } // รหัสสัตว์เลี้ยง
        public Pet Pet { get; set; } // ความสัมพันธ์กับสัตว์เลี้ยง

        public DateTime StartDate { get; set; } // วันที่เริ่มฝากเลี้ยง
        public DateTime EndDate { get; set; } // วันที่สิ้นสุดการฝากเลี้ยง
        public decimal DailyRate { get; set; } // ค่าบริการฝากเลี้ยงต่อวัน
        public decimal TotalCost { get; set; } // ค่าบริการรวมสำหรับระยะเวลาฝากเลี้ยง
        [Required]
        public string Status { get; set; } = "รอการยืนยัน";
        public int? CaretakerId { get; set; }
        public Caretaker? Caretaker { get; set; }
    
    }

}
