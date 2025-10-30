# 📑 Approval Workflow System (IT 03-1)

นี่คือโปรเจกต์ระบบอนุมัติเอกสาร (Workflow System) ที่พัฒนาด้วยสถาปัตยกรรมแบบ **Monorepo** โดยใช้ **ASP.NET Core Web API** เป็น Backend และ **Angular V18** เป็น Frontend

ระบบนี้ถูกออกแบบตามความต้องการของเอกสาร (IT 03-1, IT 03-2, IT-03-3) โดยเน้น **Clean Architecture (Service/Repository Pattern)** และ UI ที่เป็น **Modern Angular Material** พร้อมรองรับการใช้งานแบบ **Responsive** และ **Bulk Actions**

## 🏗️ Architecture Stack

| Component | Technology | Version / Pattern |
| :--- | :--- | :--- |
| **Backend API** | ASP.NET Core | .NET 8 LTS, Repository Pattern, Bulk Endpoints |
| **Database** | PostgreSQL | EF Core Npgsql Provider |
| **Frontend UI** | Angular | V18, Angular Material, Responsive Design |

## 💡 System Features

1.  **การแสดงรายการ (IT 03-1):** แสดงตารางเอกสารพร้อมสถานะ (รออนุมัติ, อนุมัติ, ไม่อนุมัติ)
2.  **การควบคุมสิทธิ์:** รายการที่ **ไม่ได้อยู่ในสถานะ 'รออนุมัติ'** จะไม่สามารถเลือกหรือดำเนินการซ้ำได้
3.  **Bulk Actions:** ผู้ใช้สามารถเลือกเอกสารหลายรายการผ่าน Checkbox และดำเนินการอนุมัติ/ไม่อนุมัติพร้อมกันได้
4.  **Workflow Modals (IT 03-2 / IT-03-3):** การดำเนินการใด ๆ จะต้องเปิด Modal เพื่อกรอก **เหตุผล** ก่อนอัปเดตสถานะ

---

## ⚙️ Setup and Installation

### Prerequisites

ตรวจสอบว่าเครื่องของคุณมีเครื่องมือต่อไปนี้:

* **.NET SDK** (v8.0 หรือใหม่กว่า)
* **Node.js** (LTS version) และ **npm**
* **Angular CLI** (`npm install -g @angular/cli`)
* **PostgreSQL Server** (รันอยู่บน `localhost:5432`)
* **dotnet ef tool** (`dotnet tool update --global dotnet-ef`)

### A. Backend Setup (`ApprovalSystem.API`)

#### 1. Database Configuration

1.  **Create Database:** ตรวจสอบว่าคุณได้สร้างฐานข้อมูลชื่อ **`ApprovalDB_PG`** ไว้ใน PostgreSQL Server แล้ว
2.  **Update Connection String:** แก้ไขไฟล์ `ApprovalSystem.API/appsettings.json` ด้วยรหัสผ่าน PostgreSQL ของคุณ:

    ```json
    "ConnectionStrings": {
      "PgConnection": "Host=localhost;Database=ApprovalDB_PG;Username=postgres;Password=YOUR_POSTGRES_PASSWORD"
    }
    ```

#### 2. Run Migrations and Seed Data

นำทางไปยังโฟลเดอร์ `ApprovalSystem.API` และใช้ EF Core CLI:

```bash
cd ApprovalSystem.API

# อัปเดตฐานข้อมูล (สร้างตาราง)
dotnet ef database update

# รัน API (จะเรียก DbInitializer เพื่อใส่ Mockup Data เข้าฐานข้อมูลอัตโนมัติ)
dotnet run