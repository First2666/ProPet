    namespace ProPet.Data
{
    public class FoodExpense
    {
        public int Id { get; set; } // รหัสรายการค่าอาหาร
        public int BoardingId { get; set; } // รหัสการฝากเลี้ยง
        public Boarding Boarding { get; set; } // ความสัมพันธ์กับการฝากเลี้ยง

        public string FoodDescription { get; set; } // รายละเอียดอาหาร
        public decimal Cost { get; set; } // ค่าราคาอาหาร
        public DateTime Date { get; set; } // วันที่ที่จ่ายค่าอาหาร
    }

}
