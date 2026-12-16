# Loyiha arxitekturasi

## Joriy tuzilma

```text
Brauzer (talaba) -- HTTP :8080 --\
                                  C# TCP/HTTP server -- JSON fayllar
Brauzer (admin)  -- HTTP :8081 --/                   -- yuklangan rasmlar
```

- `client/`: talaba portali, HTML/CSS va JavaScript.
- `admin/`: boshqaruv paneli, HTML/CSS va JavaScript.
- `server/Program.cs`: HTTP server, statik fayllar va API marshrutlari.
- `server/ModelsAndDb.cs`: JSON saqlash, parollar va tokenlar.
- `server/SeedData.cs`: boshlang‘ich demo ma’lumotlari.
- `server/CertificateRenderer.cs`: sertifikat rasmini tayyorlash.
- `server/run-server.ps1`: Windows’da serverni ishga tushirish va yuzni tekshirish.
- `server/data/` va `server/uploads/`: joriy ma’lumotlar va yuklamalar; zaxiralash talab etiladi.

Ikkala portal ham o‘z manzilidagi `/api/` marshrutlariga murojaat qiladi. Server IPv4/IPv6 loopback manzillarini tinglaydi; autentifikatsiya Bearer token orqali amalga oshiriladi. Tadbirlar, arizalar, sertifikatlar va market o‘zaro shu API va JSON to‘plamlari orqali bog‘langan.

## Muhit va cheklovlar

Windows PowerShell ishga tushirish yo‘li Windows Runtime yuz tekshiruvidan foydalanadi. .NET 10 yo‘li Ubuntu va Windows uchun OpenCV yuz tekshiruvini, System.Text.Json va SkiaSharp sertifikat rendererini ishlatadi. Ubuntu’da lokal sinov uchun `URDU_ENV=development sh server/run-server.sh` ishlatiladi. Production’da `URDU_RUNTIME_DIR` tashqi papkasidagi `data/` va `uploads/` ishlatiladi. JWT kaliti `JWT_SECRET` orqali beriladi. Yozuvlar javobdan oldin bitta jurnalga saqlanadi. Uzilishdan keyin server jurnalni qayta qo‘llaydi. Server ma’lumotlarni bitta mashinadagi JSON fayllarida saqlaydi; JSON fayllari tashqi ma’lumotlar bazasi emas.

Ubuntu mosligi, himoya va ma’lumotlar yaxlitligi bo‘yicha reja [asosiy kuzatuv ro‘yxatida](../UBUNTU_DEPLOY_CHECKLIST.md). Runtime papkalari `.gitignore`da ko‘rsatilgan, lekin avval Git’ga kiritilgan fayllar ushbu qoida bilan indeks yoki tarixdan avtomatik olib tashlanmaydi.
