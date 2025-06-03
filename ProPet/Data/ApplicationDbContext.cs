using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ProPet.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        //base.OnConfiguring(optionsBuilder);
        //optionsBuilder.UseSqlServer("Server=LAPTOP-HAPT6HNM;Database=PetBlazor9;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True");
        base.OnConfiguring(optionsBuilder); optionsBuilder.UseSqlServer("Server=10.103.0.17,1433;Database=ProPet;Trusted_Connection=false;MultipleActiveResultSets=true;TrustServerCertificate=True; User Id=student; \r\nPassword=Pass@sql;Encrypt=false;");
    }

    public DbSet<Owner> Owners { get; set; } // ชุดข้อมูลของเจ้าของสัตว์เลี้ยง
    public DbSet<Pet> Pets { get; set; } // ชุดข้อมูลของสัตว์เลี้ยง
    public DbSet<Veterinarian> Veterinarians { get; set; } // ชุดข้อมูลของสัตวแพทย์
    public DbSet<Appointment> Appointments { get; set; } // ชุดข้อมูลของการนัดหมาย
    public DbSet<Treatment> Treatments { get; set; } // ชุดข้อมูลของการรักษา ประวัติการักษา
    public DbSet<MedicationExpense> MedicationExpenses { get; set; } // ชุดข้อมูลของยารักษา
    public DbSet<Medication> Medications { get; set; } // ชุดข้อมูลของยา
    public DbSet<Boarding> Boardings { get; set; } // ชุดข้อมูลของการฝากเลี้ยง
    public DbSet<FoodExpense> FoodExpenses { get; set; } // ชุดข้อมูลของค่าใช้จ่ายอาหาร
    public DbSet<PetHealthCheckup> PetHealthCheckups { get; set; } // ชุดข้อมูลของประวัติการฉีดวัคซีน
    public object Veterinarian { get; internal set; }
    public DbSet<Department> Departments { get; set; } 
    public DbSet<Service> Services { get; set; }
    public DbSet<Caretaker> Caretakers { get; set; }
    


}

