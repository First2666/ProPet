namespace ProPet.Data
{
    public class MedicationExpense
    {
        public int Id { get; set; } // รหัสรายการค่ายา
        public int BoardingId { get; set; } // รหัสการฝากเลี้ยง
        public Boarding Boarding { get; set; } // ความสัมพันธ์กับการฝากเลี้ยง

        public string MedicationName { get; set; } // ชื่อยาหรือบริการ
        public decimal Cost { get; set; } // ค่ายาที่จ่าย
        public DateTime Date { get; set; } // วันที่จ่ายค่ายา
    }

}
