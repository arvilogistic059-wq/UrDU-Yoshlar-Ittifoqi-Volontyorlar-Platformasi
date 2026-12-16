# Ubuntu deploy uchun tuzatishlar ro‘yxati

## Ish chegarasi va tartibi

- Maqsad: mavjud platformadagi quyida qayd etilgan kamchiliklarni tuzatish va uni Ubuntu serverga tayyorlash. **Yangi mahsulot funksiyalari qo‘shilmaydi.**
- Ushbu fayl bajariladigan ishlar uchun asosiy ro‘yxat. Undan tashqaridagi yangi ishlar faqat foydalanuvchi bilan kelishilgach qo‘shiladi. Tuzatish uchun bevosita zarur bo‘lgan moslashtirish va testlar tegishli band doirasiga kiradi.
- Band faqat tuzatish va unga tegishli tekshiruv muvaffaqiyatli tugagach `[x]` qilinadi. To‘siq yoki qisman bajarilgan ish `[ ]` qoladi va izohda yoziladi.
- Mavjud ma’lumotlar va foydalanuvchining saqlanmagan o‘zgarishlari saqlanadi. Ishlab chiqarish ma’lumotlarini o‘chirish yoki Git tarixini o‘zgartirish alohida ko‘rib chiqiladi.
- Holat: quyidagi topilmalar statik tahlil natijasi. Ubuntu’da ishga tushirish va barcha ssenariylar hali tekshirilmagan; ro‘yxat barcha ehtimoliy xatolar topilganiga kafolat emas.

## 1. Ubuntu mosligi — kritik

- [x] **U01 — Linux build va ishga tushirish.** Windows PowerShell/WinRT va `System.Web` bog‘liqliklarini Ubuntu’da ishlaydigan build, runtime va JSON ishloviga moslashtirish. JSON tuzilmasi va mavjud ma’lumotlar mosligini tekshirish. Manba: `server/run-server.ps1`, `server/ModelsAndDb.cs`.
- [x] **U02 — Yuzni aniqlash.** Windows yuz detektorini Ubuntu’da ishlaydigan yechim bilan almashtirish; ro‘yxatdan o‘tish va profil rasmi tekshiruvini saqlash. Tekshiruvni jimgina chetlab o‘tmaslik. Manba: `server/run-server.ps1`, `server/Program.cs:41`.
- [x] **U03 — Sertifikat rasmi.** `System.Drawing`ga bog‘liq rendererni Ubuntu’da ishlaydigan yechimga moslashtirish; sertifikatni ko‘rish, yuklab olish va chop etishni tekshirish. Manba: `server/CertificateRenderer.cs`.
- [x] **U04 — Portal manzili.** Admin panelidagi `localhost:8080` havolasini real domen/proxy sozlamasiga moslashtirish va ikkala portal orasidagi havolani tekshirish. Manba: `admin/app.js:1231`.

## 2. Ma’lumotlar va maxfiylik — kritik

- [x] **D01 — Qayta boshlang‘ich ma’lumot bilan yozib yuborish.** `users` yoki `settings` yo‘qolsa mavjud to‘plamlar demo ma’lumotlar bilan qayta yozilmasligini ta’minlash; xatoni aniq ko‘rsatish va mavjud bazani saqlash. Manba: `server/ModelsAndDb.cs:290`.
- [x] **D02 — Ishonchli yozish.** Faylni saqlashdagi o‘chirish/ko‘chirish oralig‘ida yo‘qotish xavfini va bir nechta to‘plamga tegadigan operatsiyalarning uzilishdagi nomuvofiqligini bartaraf etish; tiklashni sinash. Manba: `server/ModelsAndDb.cs:233`, `server/ModelsAndDb.cs:260`.
- [x] **D03 — Ochiq API’dagi shaxsiy ma’lumotlar.** Bootstrap va reytingda faqat ommaga zarur maydonlarni qaytarish; email, telefon, talaba ID va boshqa shaxsiy ma’lumotlar chiqmasligini tekshirish. Manba: `server/Program.cs:419`, `server/Program.cs:498`, `server/Program.cs:575`.
- [x] **D04 — Kalit va demo hisoblar.** Production uchun alohida JWT kalitini xavfsiz boshqarish va mavjud kalitni almashtirish; demo parollar/hesoblarni production’da xavfsiz holatga keltirish. Kalit rotatsiyasi mavjud sessiyalarni bekor qilishini hisobga olish. Manba: `server/data/settings.json`, `server/SeedData.cs`, `README.md`.
- [x] **D05 — Git va production ma’lumotlari.** Maxfiy sozlamalar, real foydalanuvchi ma’lumotlari va yuklamalarni repozitoriydan ajratish; oldingi Git tarixidagi ma’lumotlar ta’sirini baholash. Mavjud ma’lumotlarni yo‘qotmaslik. Manba: `server/data/`, `server/uploads/`.
- [x] **D06 — Zaxira va tiklash.** Ma’lumotlar hamda yuklamalarning zaxirasini olish va qayta tiklash tartibini tayyorlash; nusxadan tiklashni sinash.

## 3. Server va kirish xavfsizligi

- [x] **S01 — So‘rov chegaralari.** So‘rov tanasi hajmi, bir vaqtdagi ishlov va tegishli vaqt chegaralarini qo‘yish; katta va sekin so‘rovlarni tekshirish. Manba: `server/Program.cs:302`.
- [x] **S02 — Urinishlar va CORS.** Login, anonim xabar va yuz tekshirish so‘rovlarini oqilona cheklash; CORS’ni haqiqiy portal originlariga moslashtirish. Manba: `server/Program.cs:346`.
- [x] **S03 — Statik fayl yo‘llari.** Katalog chegarasini, platformaga mos yo‘l taqqoslashini va symlink holatlarini xavfsiz tekshirish; traversal ssenariylarini sinash. Manba: `server/Program.cs:376`.
- [x] **S04 — Rasm va yuz nazorati.** Rasm tekshiruvini foydalanuvchi yuborgan `requireFace` qiymatiga ishonmasdan serverda majburiy qilish; profil `avatarUrl`ini tekshirish va faylning haqiqiy formatini validatsiya qilish. Adminning yangilik/market rasmlari mavjud imkoniyati saqlansin. Manba: `server/Program.cs:920`, `server/Program.cs:959`.
- [x] **S05 — Rollar.** Rolni o‘zgartirish huquqini va ruxsat etilgan qiymatlarni tekshirish; oddiy admin, superadmin va talaba chegaralarini sinash. Manba: `server/Program.cs:1611`.
- [x] **S06 — CSV eksport.** Barcha maydonlarni to‘g‘ri escape qilish va spreadsheet formula sifatida bajarilishi mumkin bo‘lgan qiymatlardan himoyalash; eksportni ochib tekshirish. Manba: `server/Program.cs:1554`.

## 4. Mavjud funksiyalardagi xatolar

- [x] **F01 — Tadbir maydonlari.** Soat, coin, sig‘im va holatni serverda validatsiya qilish; salbiy va noto‘g‘ri qiymatlarni tekshirish. Manba: `server/Program.cs:1370`, `server/Program.cs:1432`.
- [x] **F02 — Mukofotni takrorlamaslik.** Ariza yakunlanganda soat, coin va sertifikat bir marta berilishini, jumladan nol soat va holat o‘zgarishlarida tekshirish. Manba: `server/Program.cs:1272`, `server/Program.cs:1495`.
- [x] **F03 — Buyurtma holatlari va qaytarish.** Qaytarilgan buyurtmani qayta topshirish yoki topshirilgan buyurtmani noto‘g‘ri qaytarish holatlarini to‘xtatish; balans va ombor birgalikda to‘g‘ri yangilanishini tekshirish. Manba: `server/Program.cs:1959`.
- [x] **F04 — Takroriy buyurtma kodi.** Bekor qilingan buyurtmalar sabab kod qayta ishlatilmasligini ta’minlash; ketma-ket yaratish/bekor qilish bilan sinash. Manba: `server/Program.cs:1097`, `server/Program.cs:1131`.
- [x] **F05 — Sertifikat QR kodi.** Dekorativ matritsani haqiqiy skanerlanadigan tekshirish QR kodiga almashtirish; mavjud kod orqali tekshirishni ham saqlash va QR’ni skaner bilan tekshirish. Manba: `client/app.js:136`, `server/CertificateRenderer.cs:205`.

## 5. Ubuntu deploy va yakuniy tekshiruv

- [ ] **P01 — Ishga tushirish konfiguratsiyasi.** HTTPS reverse proxy, ikkala portal routing’i, systemd, cheklangan servis foydalanuvchisi va yoziladigan `data`/`uploads` kataloglarini sozlash va hujjatlashtirish. Serverning loopback tinglashini hisobga olish. Manba: `server/Program.cs:155`.
- [ ] **P02 — Ishlash nazorati.** Zarur loglar, servisning qayta ishga tushishi va mavjudlik nazoratini sozlash va tekshirish.
- [ ] **T01 — Kirish va rollar.** Ubuntu’da ro‘yxatdan o‘tish, yuz tekshiruvi, login, bloklangan hisob va rollar ruxsatlarini sinash.
- [ ] **T02 — Tadbir va sertifikat.** Ariza, joylar soni, tasdiqlash, yakunlash, mukofot, sertifikat yaratish, ko‘rish, yuklash va tekshirishni boshidan oxirigacha sinash.
- [ ] **T03 — Market.** Xarid, qoldiq, coin, bekor qilish, rad etish, qaytarish va holat o‘tishlarini sinash.
- [ ] **T04 — Boshqa mavjud imkoniyatlar.** Yangilik, resurs, xabar, profil, rasmlar, CSV, admin boshqaruvi va har ikki portalni tekshirish.
- [ ] **T05 — Chidamlilik.** Restart, to‘liq bo‘lmagan ma’lumotlar, uzilishdan keyingi tiklash, backup/restore va mavjud bazadan migratsiyani tekshirish.
- [ ] **T06 — Yakuniy tasdiq.** Tegishli avtomatlashtirilgan va Ubuntu integratsion testlari natijalarini qayd etish; ochiq to‘siqlar qolsa deployga tayyor deb belgilamaslik.

## Holat va izohlar

- 2026-12-16: U01–U04 bajarildi. Ubuntu 24.04 / .NET 10 konteynerida launcher, mavjud JSON mosligi, portallar, URL sozlamasi, yuzli/yuzsiz rasm, ro‘yxatdan o‘tish, profil rasmi, login, model mavjud bo‘lmagandagi xato va sertifikat PNG tekshirildi. Chrome’da PNG bir sahifali A4 gorizontal PDF sifatida chiqarildi; Windows’dagi eski kompilyatsiya ham tekshirildi.
- Sertifikatning yangi rendererida shrift va ayrim bezaklar Windows’dagi eski variantdan farq qilishi mumkin. F05 bo‘yicha QR SVG va PNG mustaqil skaner bilan tekshirildi.
- Tekshiruvlar vaqtinchalik nusxada bajarildi. Ular qolgan xavfsizlik, ma’lumotlar yaxlitligi va production deploy bandlari bajarilganini anglatmaydi.
- D01–D03 bajarildi. Ubuntu 24.04 va .NET 10 sinovlarida qisman bazani saqlash, ikkinchi yozuvchini bloklash, yozuvni bekor qilish, ikkinchi faylda uzilgan tranzaksiyani tiklash va buzilgan jurnalni rad etish tekshirildi. Bootstrap va reyting maydonlari hamda shaxsiy profil alohida tekshirildi.
- D04–D05 bajarildi. Production sinov nusxasida eski kalit va demo parollar bilan ishga tushish rad etildi. Migratsiyadan keyin admin va oddiy hisob bilan kirish ishladi. Kalit yangilangach eski token 401 qaytardi. 17 fayl Git indeksidan chiqarildi, diskdagi SHA-256 qiymatlari o‘zgarmadi. Eski commit `6912a2e` mahalliy `origin/main` tarixida qoladi. Git tarixi qayta yozilmadi.
- D06 bajarildi. Ubuntu’da amaldagi fayllarning vaqtinchalik nusxasi zaxiradan farqsiz tiklandi. Sun’iy ma’lumotlar bilan tiklangan server, band baza, symlink, buzilgan nusxa va mavjud manzil ustiga yozishni rad etish sinaldi. [README](README.md) zaxira, migratsiya va kalitni almashtirish tartibini beradi.
- S01–S06 Ubuntu 24.04 konteynerida so‘rov chegaralari, CORS, urinishlar, traversal, symlink, rasm, rollar va CSV bo‘yicha sinovdan o‘tdi. Windows legacy kompilyatsiyasi ham o‘tdi.
- Reverse proxy ortida server cheklovi proxy IP bo‘yicha umumiy bo‘ladi. Har bir mijoz uchun cheklovni proxyda sozlash kerak. CORS_ALLOWED_ORIGINS orqali ruxsat etilgan originlarni belgilang.
- Jonli serverga deploy yoki asl ma’lumotlar migratsiyasi bajarilmadi.

- F05: QRCoder orqali SVG va A4 PNG ichidagi QR bir xil sozlanadigan tekshirish manzilini qaytaradi. Ubuntu’da zbar bilan ikkala ko‘rinish skanerlashdan o‘tdi. Brauzer ko‘rinishi avtomatlashtirilgan DOM sinovi bilan tekshirildi, ushbu chatda interaktiv brauzer mavjud emas edi.

- F02: Nol soatli mukofot, qayta yakunlash va sertifikatning bir marta berilishi lokal sinovda tasdiqlandi. Foydalanuvchi production’da mock baza ishlatilmasligini bildirdi. Oldindan holati o‘zgartirilgan tarixiy yozuvlar migratsiyasi bu tasdiqqa kirmaydi.

- Lokal Ubuntu 24.04 konteynerida publish, ikkala HTTPS proxy yo‘nalishi, nginx -t, systemd unit sintaksisi, bloklangan hisob, rollar, tadbir arizasi va mukofot, market, yangilik, resurs, xabar, CSV, sertifikat va QR tekshirildi. D02 va D06 sinovlarida jurnal tiklash va backup/restore tekshirildi.
- Haqiqiy Ubuntu hostida systemd restart/journal, tashqi monitoring, domen, TLS sertifikat, servis foydalanuvchisi va yozish huquqlari hali tekshirilmagan. Yangi production bazasini yaratish va birinchi admin bilan kirish Ubuntu konteynerida tekshirildi.
