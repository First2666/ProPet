# 🐾 ProPet - Pet Clinic Management System

ระบบเว็บแอปพลิเคชันแบบ **Full-Stack** สำหรับบริหารจัดการคลินิกสัตว์เลี้ยง พัฒนาด้วย **ASP.NET Core 9 (Blazor)**, **Entity Framework Core**, และ **SQL Server** โดยวางโครงสร้างโค้ดตามหลัก **Repository Pattern & Service Layer** เพื่อความยืดหยุ่นและง่ายต่อการดูแลรักษา

## ✨ ฟีเจอร์หลัก (Key Features)

- **ระบบจัดการข้อมูลสัตว์เลี้ยงและเจ้าของ (Pets & Owners):** บันทึกข้อมูลสัตว์เลี้ยง ประวัติส่วนตัว รายละเอียดเจ้าของ และประวัติการตรวจสุขภาพ (`PetHealthCheckup`)
- **ระบบนัดหมายและการรักษา (Appointments & Treatments):** จัดการตารางนัดหมาย ประวัติการนัดหมาย บันทึกการรักษา ยา และค่าใช้จ่าย (`Medication`, `MedicationExpense`, `FoodExpense`)
- **ระบบรับฝากเลี้ยงสัตว์ (Boarding Management):** บันทึกการฝากเลี้ยง ติดตามสถานะ และดูประวัติการรับฝากเลี้ยง
- **ระบบจัดการบุคลากรและแผนก (Staff & Departments):** จัดการข้อมูลสัตวแพทย์ (`Veterinarian`), ผู้ดูแลสัตว์ (`Caretaker`), แผนก (`Department`), และบริการของคลินิก (`Service`)
- **ระบบสมาชิกและความปลอดภัย (Authentication):** รองรับการสมัครสมาชิก เข้าสู่ระบบ และการจัดการบัญชีผู้ใช้ด้วย **ASP.NET Core Identity**
- **ระบบชำระเงิน (Payment):** รองรับการเชื่อมต่อการชำระเงินผ่าน **Stripe** (`PaymentService`)

## 🛠️ เทคโนโลยีที่ใช้ (Tech Stack)

- **Framework:** C# / .NET 9.0 (ASP.NET Core Blazor Web App)
- **Database & ORM:** SQL Server, Entity Framework Core 9.0
- **Authentication:** ASP.NET Core Identity
- **Payment Gateway:** Stripe.net
- **Architecture:** Repository Pattern (`IRepository` / `Repository`) & Service Layer

## 📁 โครงสร้างโปรเจกต์ (Project Structure)

```text
ProPet/
├── Components/
│   ├── Account/          # หน้าจัดการบัญชีผู้ใช้ (Login, Register, Identity)
│   ├── Layout/           # MainLayout, NavBar, NavMenu
│   └── Pages/
│       ├── Appointment-Page/   # จัดการนัดหมายและประวัติ
│       ├── Boarding-Page/      # จัดการรับฝากเลี้ยง
│       ├── Caretaker-Page/     # จัดการผู้ดูแลสัตว์
│       ├── Department-Page/    # จัดการแผนก
│       ├── Owner-Page/         # จัดการเจ้าของสัตว์เลี้ยง
│       ├── Pet-Page/           # จัดการข้อมูลและรายละเอียดสัตว์เลี้ยง
│       ├── Treatment-Page/     # บันทึกการรักษา
│       └── Veterinarian-Page/  # จัดการสัตวแพทย์
├── Data/                 # Entity Models และ ApplicationDbContext
├── Repository/           # Repository Pattern และ Interfaces (IRepository)
├── Services/             # Business Logic (PaymentService)
└── Migrations/           # EF Core Database Migrations
```

## 🚀 วิธีติดตั้งและรันโปรเจกต์ (Getting Started)

1. **โคลนโปรเจกต์**
   ```bash
   git clone https://github.com/First2666/ProPet.git
   cd ProPet/ProPet
   ```
2. **ตั้งค่า Connection String** ในไฟล์ `appsettings.json` ให้ตรงกับ SQL Server ของคุณ
3. **อัปเดตฐานข้อมูลด้วย EF Core Migrations**
   ```bash
   dotnet ef database update
   ```
4. **รันแอปพลิเคชัน**
   ```bash
   dotnet run
   ```

## 👤 ผู้พัฒนา (Author)
- **Supharoek Totanakan** — [GitHub: @First2666](https://github.com/First2666)