# UrDU Yoshlar Ittifoqi — Volontyorlar Platformasi

Urganch davlat universiteti (UrDU) talabalari va Yoshlar Ittifoqi boshlang'ich tashkiloti uchun yaratilgan alohida **Foydalanuvchi portali** va **Admin boshqaruv paneli**.

## Ishga tushirish

Qo'shimcha dasturlar (Node.js, Python va h.k.) o'rnatish shart emas! Windows bilan tayyor ishlaydi:

1. `start.bat` faylini ikki marta bosing (yoki terminaldan ishga tushiring).
2. Brauzerda ikkita alohida portal ochiladi:
   - **Foydalanuvchi (Talaba) portali:** `http://localhost:8080`
   - **Admin boshqaruv paneli:** `http://localhost:8081`

## Demo hisoblar

- **Admin:** `admin@urdu.uz` / `Admin2026!`
- **Talaba:** `talaba@urdu.uz` / `Talaba2026!`

## Tuzilishi

- `server/` — C# HTTP/1.1 REST API va JSON ma'lumotlar bazasi (`UrduYoshlarServer.exe`, `data/*.json`)
- `client/` — Talabalar uchun alohida veb-portal (`http://localhost:8080`)
- `admin/` — Administratorlar uchun alohida boshqaruv paneli (`http://localhost:8081`)
