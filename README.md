# UrDU Yoshlar Ittifoqi — Volontyorlar platformasi

Urganch davlat universiteti volontyorlari uchun talaba portali va admin boshqaruv paneli. Loyiha tuzilishi va ma’lumot oqimi [arxitektura hujjatida](docs/ARCHITECTURE.md) keltirilgan.

## Joriy holat

Ubuntu moslashtirish va deploy oldidan bajariladigan ishlar [kuzatuv ro‘yxatida](UBUNTU_DEPLOY_CHECKLIST.md) yuritiladi. Xavfsizlik va ma’lumotlar yaxlitligi bo‘yicha ochiq bandlar sabab joriy holat production uchun tayyor emas.

Production systemd va nginx shablonlari [deploy ko‘rsatmasida](deploy/README.md) keltirilgan.

## Ubuntu’da ishga tushirish

Ubuntu x86-64, .NET 10 SDK va DejaVu shriftlari kerak. Lokal demo uchun loyiha ildizida:

```sh
sudo apt install fonts-dejavu-core
URDU_ENV=development sh server/run-server.sh
```

SDK NuGet paketlarini birinchi ishga tushirishda tiklaydi. Yuzni aniqlash modeli `server/haarcascade_frontalface_default.xml` faylida saqlanadi; u bo‘lmasa server ishga tushmaydi. Lokal rejimda `server/data/` va `server/uploads/` server foydalanuvchisi uchun yoziladigan bo‘lishi kerak. Server faqat loopback’da tinglaydi; tashqi kirish va HTTPS uchun reverse proxy konfiguratsiyasi alohida bajariladi.

## Windows’da ishga tushirish

Windows PowerShell va Windows Runtime yuz aniqlash imkoniyati mavjud Windows kompyuterida loyiha ildizidagi `start.bat` faylini ishga tushiring. U portlarni `8080` va `8081` qilib belgilaydi:

- Talaba portali: <http://localhost:8080>
- Admin paneli: <http://localhost:8081>

Demo hisoblar: `admin@urdu.uz` / `Admin2026!` va `talaba@urdu.uz` / `Talaba2026!`. Bu hisoblar faqat lokal demo uchun; production’da ishlatish mumkin emas.

## Muhit sozlamalari

`server/run-server.ps1` va `server/run-server.sh` ixtiyoriy `CLIENT_PORT` va `ADMIN_PORT` muhit o‘zgaruvchilarini qo‘llaydi; standart qiymatlar mos ravishda `8080` va `8081`. Masalan, Windows PowerShell’da:

```powershell
$env:CLIENT_PORT = '8080'
$env:ADMIN_PORT = '8081'
.\server\run-server.ps1
```

Portlarni parametr bilan ham berish mumkin: `.\server\run-server.ps1 -ClientPort 8080 -AdminPort 8081`. Parametrlar muhit o‘zgaruvchilaridan ustun. `start.bat` portlarni parametr orqali belgilagani uchun muhit o‘zgaruvchilari unga ta’sir qilmaydi.

Sertifikat QR kodi PUBLIC_CLIENT_URL manziliga olib boradi. Lokal sinovda bu o‘zgaruvchi berilmasa server localhost va talaba portidan foydalanadi. Telefon orqali sinash uchun telefondan ochiladigan manzil va serverga yo‘naltirilgan tarmoq proksi kerak, chunki server loopback interfeysini tinglaydi. Production muhitida uni haqiqiy HTTPS domeniga sozlang. QR ichida sertifikat kodi bo‘ladi.

Admin va talaba portallari turli originlarda, jumladan standartdan boshqa portlarda bo‘lsa, server jarayonida `PUBLIC_CLIENT_URL`ni talaba portalining to‘liq `https://...` manziliga qo‘ying. U berilmasa, admin paneli joriy originni, `8081` portida esa shu hostning `8080` portini ishlatadi.

[.env.example](.env.example) qo‘llanadigan o‘zgaruvchilar namunasi; dastur `.env` faylini avtomatik o‘qimaydi. Ubuntu’da standart rejim `production`, Windows’da `development`. Lokal rejim har ishga tushganda yangi vaqtinchalik JWT kaliti yaratadi. Eski JSON kaliti ishlatilmaydi.

## Ma’lumotlar va Git

`server/data/` va `server/uploads/` Git kuzatuvidan chiqarilgan. **Boshqa checkoutlarda yangilashdan oldin zaxira oling.** Git pull avval kuzatilgan fayllarni o‘sha checkoutdan olib tashlashi mumkin. Mahalliy `origin/main` tarixidagi `6912a2e` commitida JWT kaliti, parol xeshlari, foydalanuvchi yozuvlari va yuklamalar qolgan. Eski kalitni oshkor bo‘lgan deb hisoblang. Repozitoriy, klon va zaxiralarga kirishni cheklang, ta’sirlangan haqiqiy hisoblar parollarini almashtirishni tashkil qiling. Tarixni tozalash barcha nusxalar egalari bilan alohida kelishiladi.

## Ubuntu’da zaxira va tiklash

Python 3.11+ kerak. Serverni to‘xtating. Buyruqlarni servis foydalanuvchisi nomidan, faqat u yoza oladigan mavjud ota papkalarda bajaring. Manba ichida `data/` va `uploads/` bo‘lishi kerak. Birinchi ko‘chirishda eski serverning shu ikki papkasini xavfsiz kanal orqali olib keling. Quyidagi misolda ular `server/` ichida.

```bash
umask 077
python3 server/snapshot.py backup server /var/backups/urdu/initial
python3 server/snapshot.py restore /var/backups/urdu/initial /var/lib/urdu
```

Skript 11 ta JSON to‘plami va yuklamalarni tekshiradi. SHA-256 ro‘yxati buzilishni aniqlashga yordam beradi. Zaxirani shifrlangan, kirishi cheklangan alohida joyda saqlang. Faqat ishonchli nusxani tiklang. Yakuniy papka yangi bo‘lishi shart. `.transaction.json` qolgan bo‘lsa, uni o‘chirmang. Serverni avval o‘sha konfiguratsiyada qayta ishga tushirib, jurnal tiklanganidan keyin to‘xtating. Tiklash ishlamasa, asl papkani saqlab, oldingi tekshirilgan nusxaga qayting.

## Bo‘sh production bazasini yaratish

Birinchi deployda bo‘sh runtime katalogi va birinchi administratorni yarating. Buyruq faqat bo‘sh `data/` katalogida ishlaydi va demo hisob yoki demo tadbirlarni qo‘shmaydi. Kataloglarni servis foydalanuvchisi o‘qib yoza oladigan qilib yarating.

```bash
umask 077
mkdir -p /var/lib/urdu/data /var/lib/urdu/uploads
export URDU_ENV=production URDU_RUNTIME_DIR=/var/lib/urdu
read -rsp 'JWT_SECRET (openssl rand -base64 32) ' JWT_SECRET && echo
export JWT_SECRET
read -r -p 'Administrator ismi: ' URDU_ADMIN_NAME
read -r -p 'Administrator email: ' URDU_ADMIN_EMAIL
read -rsp 'Administrator paroli (kamida 16 belgi): ' URDU_ADMIN_PASSWORD && echo
export URDU_ADMIN_NAME URDU_ADMIN_EMAIL URDU_ADMIN_PASSWORD
dotnet run --project server/UrduYoshlarServer.csproj -- --init-production
unset URDU_ADMIN_NAME URDU_ADMIN_EMAIL URDU_ADMIN_PASSWORD
```

JWT kalitini xavfsiz servis sozlamasida saqlang. Admin parolini doimiy servis muhitiga qo‘shmang. Mavjud bazani buyruq qayta yozmaydi. Uzilishdan keyin `.transaction.json` qolsa, uni o‘chirmang. Serverni shu runtime bilan qayta ishga tushirish jurnalni tiklaydi. Tiklash xatosida fayllarni saqlang va zaxiradan tiklang.

## Production uchun birinchi ko‘chirish

1. Ilova tashqarisidagi tiklangan nusxadan foydalaning. Bo‘sh yoki to‘liq bo‘lmagan production bazasi avtomatik demo bilan to‘ldirilmaydi.
2. Bir marta `openssl rand -base64 32` bilan yangi kalit yarating. Uni Git va runtime zaxirasidan tashqarida, servisga beriladigan maxfiy sozlamada saqlang. Quyidagi Bash sessiyasiga ham ayni kalitni kiriting. Maxfiy qiymatlarni buyruq satriga yozmang.
3. Loyiha ildizida migratsiyani server to‘xtagan holda bajaring. Demo admin uchun mustaqil, tasodifiy, kamida 16 belgili parol tanlang.

```bash
export URDU_ENV=production URDU_RUNTIME_DIR=/var/lib/urdu
read -rsp 'JWT_SECRET ' JWT_SECRET && echo
export JWT_SECRET
read -rsp 'Yangi demo admin paroli ' URDU_ADMIN_PASSWORD && echo
URDU_ADMIN_PASSWORD="$URDU_ADMIN_PASSWORD" dotnet run --project server/UrduYoshlarServer.csproj -- --prepare-production
unset URDU_ADMIN_PASSWORD
```

Migratsiya nusxadagi eski JWT kalitini olib tashlaydi. Standart parolli `usr_admin_1` administratorining parolini almashtiradi. Boshqa standart parolli yozuvlar saqlanadi, parol xeshi bo‘shatiladi va kirish bloklanadi. Boshqa parollar o‘zgarmaydi. Hisoblar va rollarni jonli muhitga o‘tishdan oldin tekshiring.

Migratsiya muvaffaqiyatli tugagach `sh server/run-server.sh` bilan ishga tushiring. Servisga `URDU_ENV`, `URDU_RUNTIME_DIR` va `JWT_SECRET` bering. Kalitni almashtirish uchun yangi qiymatni maxfiy sozlamaga yozib serverni qayta ishga tushiring. Barcha avvalgi sessiyalar bekor bo‘ladi.

Keyingi zaxiralar uchun serverni to‘xtatib, yangi nom ishlating.

```bash
python3 server/snapshot.py backup /var/lib/urdu /var/backups/urdu/checkpoint
python3 server/snapshot.py restore /var/backups/urdu/checkpoint /var/lib/urdu-restored
```

Tiklangan nusxani ulash uchun servisda `URDU_RUNTIME_DIR=/var/lib/urdu-restored` belgilang. Serverni ishga tushirib `/api/health`, login, reyting va yuklangan rasmni tekshiring. Xatoda servisni to‘xtatib oldingi papka manziliga qayting. Bir baza uchun bitta server jarayoni ishlating.

## Tekshirish

Node.js o‘rnatilgan bo‘lsa, frontend JavaScript sintaksisini tekshirish mumkin:

```sh
node --check client/app.js
node --check admin/app.js
node tests/client_url.test.js
```

GitHub Actions frontend va Ubuntu smoke tekshiruvlarini bajaradi. Smoke testni mahalliy ishga tushirish uchun `python3 tests/ubuntu_smoke.py /rasm/manzili.jpg` buyrug‘iga sinov uchun ruxsatli yuz rasmini bering; test vaqtinchalik nusxadan foydalanadi. Bu barcha xavfsizlik va biznes jarayonlari testlari o‘rnini bosmaydi.

Cross-origin brauzer so‘rovlari uchun `CORS_ALLOWED_ORIGINS` qiymatini vergul bilan ajratilgan portal originlariga qo‘ying. Bir originli so‘rovlar bu sozlamani talab qilmaydi. Login va xabarlar bir IP uchun daqiqasiga 20, yuz tekshiruvi 30 ta bilan cheklanadi. Reverse proxy orqali server barcha so‘rovlarni proxy IP manzilidan ko‘radi va limit foydalanuvchilar o‘rtasida umumiy bo‘ladi. Per-IP himoya uchun proxyda haqiqiy mijoz IP manzili asosida qo‘shimcha limit sozlang.
