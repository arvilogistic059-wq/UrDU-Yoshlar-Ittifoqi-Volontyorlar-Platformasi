using System;
using System.Collections.Generic;

namespace UrduYoshlarServer
{
    public static class SeedData
    {
        public static Dictionary<string, object> CreateSettings()
        {
            byte[] keyBytes = new byte[32];
            using (var rng = new System.Security.Cryptography.RNGCryptoServiceProvider())
            {
                rng.GetBytes(keyBytes);
            }
            return new Dictionary<string, object>
            {
                { "jwtSecret", Convert.ToBase64String(keyBytes) },
                { "siteTitle", "UrDU Yoshlar Ittifoqi — Volontyorlar Platformasi" },
                { "universityName", "Urganch davlat universiteti" },
                { "heroTitle", "UrDU talabalari volontyorlik harakati — ezgulik va tashabbus markazi!" },
                { "heroSubtitle", "Urganch davlat universiteti Yoshlar Ittifoqi boshlang'ich tashkiloti qoshidagi rasmiy volontyorlar platformasi. Ijtimoiy loyihalarda qatnashing, ezgu soatlar va coinlar yig'ing hamda raqamli sertifikatga ega bo'ling." },
                { "contactPhone", "+998 (62) 224-67-00" },
                { "contactEmail", "yoshlar@urdu.uz" },
                { "telegramUrl", "https://t.me/urdu_yoshlar_ittifoqi" },
                { "address", "Urganch shahri, Hamid Olimjon ko'chasi, 14-uy (UrDU Bosh bino)" },
                { "faculties", new List<string> {
                    "Fizika-matematika fakulteti",
                    "Filologiya fakulteti",
                    "Tabiiy fanlar fakulteti",
                    "Iqtisodiyot fakulteti",
                    "Pedagogika fakulteti",
                    "Texnika fakulteti",
                    "Tarix fakulteti",
                    "Xorijiy filologiya fakulteti",
                    "Kimyoviy texnologiyalar fakulteti",
                    "Jismoniy madaniyat fakulteti"
                }}
            };
        }

        private static Dictionary<string, object> MakeStudent(
            string id, string fullName, string email, string passwordHash,
            string studentId, string faculty, string course, string phone,
            string telegram, int hours, int coins, int eventsCount, string bio, List<string> skills)
        {
            return new Dictionary<string, object>
            {
                { "id", id },
                { "fullName", fullName },
                { "email", email },
                { "passwordHash", passwordHash },
                { "role", "student" },
                { "studentId", studentId },
                { "faculty", faculty },
                { "course", course },
                { "phone", phone },
                { "telegram", telegram },
                { "hours", hours },
                { "coins", coins },
                { "eventsCount", eventsCount },
                { "bio", bio },
                { "skills", skills },
                { "status", "active" },
                { "avatarUrl", "" },
                { "createdAt", DateTime.UtcNow.AddDays(-30).ToString("o") }
            };
        }

        public static List<Dictionary<string, object>> CreateUsers()
        {
            string adminHash = SecurityHelper.HashPassword("Admin2026!");
            string studentHash = SecurityHelper.HashPassword("Talaba2026!");

            return new List<Dictionary<string, object>>
            {
                new Dictionary<string, object>
                {
                    { "id", "usr_admin_1" },
                    { "fullName", "Sardorbek Matyoqubov" },
                    { "email", "admin@urdu.uz" },
                    { "passwordHash", adminHash },
                    { "role", "superadmin" },
                    { "studentId", "ADMIN-001" },
                    { "faculty", "UrDU Yoshlar Ittifoqi Markazi" },
                    { "course", "Yetakchi" },
                    { "phone", "+998 90 555-01-01" },
                    { "telegram", "@urdu_yetakchi" },
                    { "hours", 180 },
                    { "coins", 1200 },
                    { "eventsCount", 24 },
                    { "bio", "Urganch davlat universiteti Yoshlar Ittifoqi boshlang'ich tashkiloti yetakchisi." },
                    { "skills", new List<string> { "Boshqaruv", "Tashkilotchilik", "Loyiha menejmenti" } },
                    { "status", "active" },
                    { "avatarUrl", "" },
                    { "createdAt", DateTime.UtcNow.AddDays(-90).ToString("o") }
                },
                MakeStudent("usr_std_1", "Dilnoza Karimova", "talaba@urdu.uz", studentHash,
                    "URDU-2023-1042", "Fizika-matematika fakulteti", "3-kurs", "+998 91 420-11-22",
                    "@dilnoza_k", 52, 340, 7, "IT va ta'lim loyihalarida faol volontyorman.",
                    new List<string> { "Dasturlash", "Mentorlik", "Ingliz tili" }),
                MakeStudent("usr_std_2", "Jasurbek Olloberganov", "jasurbek@urdu.uz", studentHash,
                    "URDU-2022-0819", "Texnika fakulteti", "4-kurs", "+998 93 740-22-33",
                    "@jasur_tex", 78, 520, 11, "Ekologik aksiyalar va sport tadbirlari koordinatori.",
                    new List<string> { "Ekologiya", "Tashkilotchilik", "Foto/Video" }),
                MakeStudent("usr_std_3", "Madina Raximova", "madina@urdu.uz", studentHash,
                    "URDU-2023-2110", "Xorijiy filologiya fakulteti", "3-kurs", "+998 99 810-44-55",
                    "@madina_eng", 64, 430, 9, "Xalqaro forumlarda tarjimon va ko'ngilli sifatida qatnashaman.",
                    new List<string> { "Ingliz tili", "Tarjimonlik", "Muloqot" }),
                MakeStudent("usr_std_4", "Azizbek Sobirov", "azizbek@urdu.uz", studentHash,
                    "URDU-2024-0315", "Iqtisodiyot fakulteti", "2-kurs", "+998 94 230-19-88",
                    "@aziz_econ", 44, 290, 6, "Xayriya yarmarkalari va ijtimoiy aksiyalar ishtirokchisi.",
                    new List<string> { "Moliya", "Sotuv", "Prezentatsiya" }),
                MakeStudent("usr_std_5", "Gulsanam Yusupova", "gulsanam@urdu.uz", studentHash,
                    "URDU-2023-1590", "Tabiiy fanlar fakulteti", "3-kurs", "+998 97 510-77-12",
                    "@gulsanam_bio", 61, 410, 8, "Yashil UrDU loyihasi faol volontyori.",
                    new List<string> { "Ekologiya", "Biologiya", "Liderlik" }),
                MakeStudent("usr_std_6", "Shohruxbek Jumaniyozov", "shohrux@urdu.uz", studentHash,
                    "URDU-2024-0744", "Tarix fakulteti", "2-kurs", "+998 90 432-88-10",
                    "@shohrux_hist", 36, 240, 5, "Madaniy meros va ma'naviy tadbirlarda faolman.",
                    new List<string> { "Notiqlik", "Tarix", "SMM" }),
                MakeStudent("usr_std_7", "Nilufar Matchanova", "nilufar@urdu.uz", studentHash,
                    "URDU-2025-0123", "Pedagogika fakulteti", "1-kurs", "+998 91 900-34-12",
                    "@nilufar_ped", 28, 190, 4, "Bolalar uylari va maktablarda volontyorlik qilaman.",
                    new List<string> { "Pedagogika", "Psixologiya", "Rasm chizish" }),
                MakeStudent("usr_std_8", "Boburmirzo Polvonov", "bobur@urdu.uz", studentHash,
                    "URDU-2022-1904", "Jismoniy madaniyat fakulteti", "4-kurs", "+998 93 311-05-60",
                    "@bobur_sport", 55, 370, 8, "Universitet marafonlari va sport musobaqalari volontyori.",
                    new List<string> { "Sport", "Birinchi yordam", "Logistika" })
            };
        }

        public static List<Dictionary<string, object>> CreateEvents()
        {
            return new List<Dictionary<string, object>>
            {
                new Dictionary<string, object>
                {
                    { "id", "evt_1" },
                    { "title", "\"Yashil UrDU\" — Universitet hududini ko'kalamzorlashtirish aksiyasi" },
                    { "category", "Ekologiya" },
                    { "format", "Oflayn" },
                    { "date", "2026-12-20" },
                    { "time", "09:00" },
                    { "location", "UrDU Bosh bino hovlisi va talabalar bog'i" },
                    { "faculty", "Barcha fakultetlar" },
                    { "capacity", 40 },
                    { "registeredCount", 18 },
                    { "hours", 6 },
                    { "coins", 45 },
                    { "status", "open" },
                    { "organizer", "UrDU Yoshlar Ittifoqi & Tabiiy fanlar fakulteti" },
                    { "benefits", new List<string> { "Sertifikat", "Tushlik", "Ekipirovka", "Coin" } },
                    { "description", "Urganch davlat universiteti hududida 300 tup manzarali va mevali daraxt ko'chatlarini ekish, ekologik tozalik hasharini o'tkazish loyihasi. Barcha volontyorlar maxsus qo'lqop, nimcha va issiq tushlik bilan ta'minlanadi." },
                    { "createdAt", DateTime.UtcNow.AddDays(-10).ToString("o") }
                },
                new Dictionary<string, object>
                {
                    { "id", "evt_2" },
                    { "title", "\"IT-Ko'prik\" — Maktab o'quvchilari uchun bepul dasturlash darslari" },
                    { "category", "Ta'lim" },
                    { "format", "Oflayn" },
                    { "date", "2026-12-23" },
                    { "time", "14:00" },
                    { "location", "UrDU IT-Markazi, 3-bino 204-xona" },
                    { "faculty", "Fizika-matematika fakulteti" },
                    { "capacity", 20 },
                    { "registeredCount", 11 },
                    { "hours", 12 },
                    { "coins", 90 },
                    { "status", "open" },
                    { "organizer", "Fizika-matematika fakulteti Yoshlar kengashi" },
                    { "benefits", new List<string> { "Sertifikat", "Coin", "Tavsiyanoma" } },
                    { "description", "Urganch shahridagi maktab o'quvchilariga HTML/CSS, Python va kompyuter savodxonligi bo'yicha mentorlik qilish. Yuqori kurs talabalari o'qituvchi-volontyor sifatida qatnashadilar." },
                    { "createdAt", DateTime.UtcNow.AddDays(-8).ToString("o") }
                },
                new Dictionary<string, object>
                {
                    { "id", "evt_3" },
                    { "title", "\"Mehr ulash\" — Xorazm viloyati ijtimoiy qo'llab-quvvatlash aksiyasi" },
                    { "category", "Xayriya" },
                    { "format", "Oflayn" },
                    { "date", "2026-12-26" },
                    { "time", "10:00" },
                    { "location", "Urganch shahri, 1-son Mehribonlik uyi va mahalla markazi" },
                    { "faculty", "Barcha fakultetlar" },
                    { "capacity", 30 },
                    { "registeredCount", 22 },
                    { "hours", 5 },
                    { "coins", 50 },
                    { "status", "open" },
                    { "organizer", "UrDU Yoshlar Ittifoqi Ijtimoiy bo'limi" },
                    { "benefits", new List<string> { "Sertifikat", "Transport", "Coin" } },
                    { "description", "Yangi yil arafasida bolajonlar uchun badiiy dastur, o'yinlar, kitoblar va sovg'alar ulashish xayriya tadbiri. Pedagogika va san'at yo'nalishi talabalari alohida taklif etiladi." },
                    { "createdAt", DateTime.UtcNow.AddDays(-6).ToString("o") }
                },
                new Dictionary<string, object>
                {
                    { "id", "evt_4" },
                    { "title", "\"UrDU Yoshlar Forumi 2026\" — Tashkiliy va media guruhi" },
                    { "category", "IT va Media" },
                    { "format", "Oflayn" },
                    { "date", "2027-01-12" },
                    { "time", "08:30" },
                    { "location", "UrDU Madaniyat saroyi (Bosh bino)" },
                    { "faculty", "Barcha fakultetlar" },
                    { "capacity", 35 },
                    { "registeredCount", 14 },
                    { "hours", 10 },
                    { "coins", 80 },
                    { "status", "open" },
                    { "organizer", "UrDU Yoshlar Ittifoqi Markazi" },
                    { "benefits", new List<string> { "Sertifikat", "Tushlik", "Ekipirovka", "Coin" } },
                    { "description", "Universitet miqyosidagi eng yirik yoshlar forumida mehmonlarni kutib olish, ro'yxatga olish, sahna koordinatorligi hamda tezkor foto-video yoritish ishlari." },
                    { "createdAt", DateTime.UtcNow.AddDays(-4).ToString("o") }
                },
                new Dictionary<string, object>
                {
                    { "id", "evt_5" },
                    { "title", "Speaking Club — Abituriyentlar uchun bepul ingliz tili marafoni" },
                    { "category", "Ta'lim" },
                    { "format", "Onlayn" },
                    { "date", "2026-12-28" },
                    { "time", "19:00" },
                    { "location", "Onlayn (Zoom & UrDU Telegram Live)" },
                    { "faculty", "Xorijiy filologiya fakulteti" },
                    { "capacity", 25 },
                    { "registeredCount", 9 },
                    { "hours", 8 },
                    { "coins", 60 },
                    { "status", "open" },
                    { "organizer", "Xorijiy filologiya fakulteti Yoshlar kengashi" },
                    { "benefits", new List<string> { "Sertifikat", "Coin" } },
                    { "description", "B2/C1 darajadagi UrDU talabalari tomonidan chekka tumanlardagi maktab bitiruvchilari uchun onlayn suhbat klubi va IELTS tayyorgarlik maslahatlari." },
                    { "createdAt", DateTime.UtcNow.AddDays(-3).ToString("o") }
                },
                new Dictionary<string, object>
                {
                    { "id", "evt_6" },
                    { "title", "\"Kitobxon talaba\" — Fakultetlararo Zakovat va kitob yarmarkasi" },
                    { "category", "Madaniyat" },
                    { "format", "Oflayn" },
                    { "date", "2026-11-25" },
                    { "time", "13:30" },
                    { "location", "UrDU Axborot-resurs markazi" },
                    { "faculty", "Filologiya fakulteti" },
                    { "capacity", 20 },
                    { "registeredCount", 20 },
                    { "hours", 4 },
                    { "coins", 35 },
                    { "status", "completed" },
                    { "organizer", "Filologiya fakulteti & ARM" },
                    { "benefits", new List<string> { "Sertifikat", "Coin" } },
                    { "description", "Talabalar o'rtasida kitobxonlik madaniyatini oshirishga qaratilgan Zakovat bellashuvi va kitob almashinuvi aksiyasi." },
                    { "createdAt", DateTime.UtcNow.AddDays(-25).ToString("o") }
                }
            };
        }

        public static List<Dictionary<string, object>> CreateApplications()
        {
            return new List<Dictionary<string, object>>
            {
                new Dictionary<string, object>
                {
                    { "id", "app_1" },
                    { "eventId", "evt_1" },
                    { "userId", "usr_std_1" },
                    { "status", "approved" },
                    { "note", "Ekologik aksiyada faol qatnashishni xohlayman, do'stlarim bilan kelamiz." },
                    { "adminComment", "Tasdiqlandi! 08:45 da Bosh bino oldida yig'ilamiz." },
                    { "hoursAwarded", 0 },
                    { "coinsAwarded", 0 },
                    { "createdAt", DateTime.UtcNow.AddDays(-3).ToString("o") },
                    { "updatedAt", DateTime.UtcNow.AddDays(-2).ToString("o") }
                },
                new Dictionary<string, object>
                {
                    { "id", "app_2" },
                    { "eventId", "evt_2" },
                    { "userId", "usr_std_1" },
                    { "status", "pending" },
                    { "note", "Python asoslari bo'yicha o'quvchilarga dars bera olaman." },
                    { "adminComment", "" },
                    { "hoursAwarded", 0 },
                    { "coinsAwarded", 0 },
                    { "createdAt", DateTime.UtcNow.AddDays(-1).ToString("o") },
                    { "updatedAt", DateTime.UtcNow.AddDays(-1).ToString("o") }
                },
                new Dictionary<string, object>
                {
                    { "id", "app_3" },
                    { "eventId", "evt_6" },
                    { "userId", "usr_std_1" },
                    { "status", "completed" },
                    { "note", "Ro'yxatga olish va hakamlar hay'atiga yordam beraman." },
                    { "adminComment", "A'lo darajada yordam berdingiz! Rahmat." },
                    { "hoursAwarded", 4 },
                    { "coinsAwarded", 35 },
                    { "createdAt", DateTime.UtcNow.AddDays(-22).ToString("o") },
                    { "updatedAt", DateTime.UtcNow.AddDays(-18).ToString("o") }
                },
                new Dictionary<string, object>
                {
                    { "id", "app_4" },
                    { "eventId", "evt_3" },
                    { "userId", "usr_std_4" },
                    { "status", "pending" },
                    { "note", "Sovg'alarni qadoqlash va tarqatishda yordam beraman." },
                    { "adminComment", "" },
                    { "hoursAwarded", 0 },
                    { "coinsAwarded", 0 },
                    { "createdAt", DateTime.UtcNow.AddHours(-12).ToString("o") },
                    { "updatedAt", DateTime.UtcNow.AddHours(-12).ToString("o") }
                },
                new Dictionary<string, object>
                {
                    { "id", "app_5" },
                    { "eventId", "evt_4" },
                    { "userId", "usr_std_3" },
                    { "status", "pending" },
                    { "note", "Ingliz tilida mehmonlarga tarjimonlik qila olaman." },
                    { "adminComment", "" },
                    { "hoursAwarded", 0 },
                    { "coinsAwarded", 0 },
                    { "createdAt", DateTime.UtcNow.AddHours(-5).ToString("o") },
                    { "updatedAt", DateTime.UtcNow.AddHours(-5).ToString("o") }
                }
            };
        }

        public static List<Dictionary<string, object>> CreateCertificates()
        {
            return new List<Dictionary<string, object>>
            {
                new Dictionary<string, object>
                {
                    { "id", "cert_1" },
                    { "code", "URDU-2026-0001" },
                    { "userId", "usr_std_1" },
                    { "studentName", "Dilnoza Karimova" },
                    { "faculty", "Fizika-matematika fakulteti" },
                    { "eventTitle", "\"Kitobxon talaba\" — Fakultetlararo Zakovat va kitob yarmarkasi" },
                    { "hours", 4 },
                    { "issuedAt", "2026-11-26" },
                    { "status", "valid" }
                },
                new Dictionary<string, object>
                {
                    { "id", "cert_2" },
                    { "code", "URDU-2026-0002" },
                    { "userId", "usr_std_1" },
                    { "studentName", "Dilnoza Karimova" },
                    { "faculty", "Fizika-matematika fakulteti" },
                    { "eventTitle", "UrDU Birinchi kurs talabalarini kutib olish haftaligi" },
                    { "hours", 10 },
                    { "issuedAt", "2026-09-10" },
                    { "status", "valid" }
                },
                new Dictionary<string, object>
                {
                    { "id", "cert_3" },
                    { "code", "URDU-2026-0003" },
                    { "userId", "usr_std_2" },
                    { "studentName", "Jasurbek Olloberganov" },
                    { "faculty", "Texnika fakulteti" },
                    { "eventTitle", "\"Yashil Xorazm\" ekologik volontyorlik marafoni" },
                    { "hours", 12 },
                    { "issuedAt", "2026-10-18" },
                    { "status", "valid" }
                }
            };
        }

        public static List<Dictionary<string, object>> CreateNews()
        {
            return new List<Dictionary<string, object>>
            {
                new Dictionary<string, object>
                {
                    { "id", "news_1" },
                    { "title", "UrDU Yoshlar Ittifoqi volontyorlarining yangi raqamli platformasi ishga tushdi!" },
                    { "category", "E'lon" },
                    { "summary", "Endilikda Urganch davlat universitetining har bir talabasi barcha volontyorlik tadbirlariga onlayn ariza topshirishi, ezgu soatlarini kuzatishi va raqamli sertifikat olishi mumkin." },
                    { "body", "Urganch davlat universiteti Yoshlar Ittifoqi boshlang'ich tashkiloti tashabbusi bilan talabalar uchun yagona volontyorlik ekotizimi ishga tushirildi. Platforma orqali fakultetlar kesimidagi barcha ijtimoiy, ekologik, ta'lim va madaniy loyihalarni bir joyda kuzatish, reytingda bellashish hamda to'plangan UrDU Coinlar evaziga rag'batlantirish dasturlarida qatnashish imkoniyati yaratildi." },
                    { "published", true },
                    { "author", "UrDU Yoshlar Ittifoqi Matbuot xizmati" },
                    { "createdAt", DateTime.UtcNow.AddDays(-2).ToString("o") }
                },
                new Dictionary<string, object>
                {
                    { "id", "news_2" },
                    { "title", "\"Kitobxon talaba\" aksiyasida 200 dan ortiq talabalar ishtirok etdi" },
                    { "category", "Tadbir natijasi" },
                    { "summary", "Filologiya fakulteti va universitet Axborot-resurs markazi hamkorligida o'tkazilgan tadbirda 20 nafar volontyor tashkiliy ishlarda faollik ko'rsatdi." },
                    { "body", "Tadbir davomida 10 ta fakultet jamoalari o'zaro Zakovat bahslarida bellashdi, shuningdek, 'Bir talaba — bir kitob' aksiyasi doirasida yig'ilgan 150 ga yaqin badiiy kitoblar talabalar turar joylari kutubxonasiga topshirildi. Faol volontyorlarga elektron sertifikatlar va coinlar taqdim etildi." },
                    { "published", true },
                    { "author", "Madina Raximova" },
                    { "createdAt", DateTime.UtcNow.AddDays(-7).ToString("o") }
                },
                new Dictionary<string, object>
                {
                    { "id", "news_3" },
                    { "title", "Eng faol 10 nafar UrDU volontyori Rektor stipendiyasi tavsiyanomasiga ega bo'ldi" },
                    { "category", "Yutuqlar" },
                    { "summary", "O'quv yili davomida 50 dan ortiq ezgu soat to'plagan va ijtimoiy loyihalarda yetakchilik qilgan talabalar taqdirlandi." },
                    { "body", "UrDU Yoshlar Ittifoqi kengashi qaroriga ko'ra, reytingning yuqori o'rinlaridan joy olgan faol ko'ngillilar universitet ma'naviyat va ma'rifat bo'limi hamda rektorat tomonidan faxriy yorliqlar va maxsus tavsiyanomalar bilan taqdirlandilar." },
                    { "published", true },
                    { "author", "UrDU Yoshlar Ittifoqi" },
                    { "createdAt", DateTime.UtcNow.AddDays(-14).ToString("o") }
                }
            };
        }

        public static List<Dictionary<string, object>> CreateResources()
        {
            return new List<Dictionary<string, object>>
            {
                new Dictionary<string, object>
                {
                    { "id", "res_1" },
                    { "title", "UrDU Volontyorining odob-axloq va xavfsizlik qoidalari" },
                    { "category", "Qo'llanma" },
                    { "readTime", "4 daqiqa" },
                    { "content", "1. Har bir tadbirga belgilangan vaqtdan 15 daqiqa oldin kelish.\n2. Yoshlar Ittifoqi ekipirovkasi va beydjigini tartibli kiyish.\n3. Ishtirokchilar va mehmonlar bilan xushmuomala bo'lish.\n4. Favqulodda vaziyatlarda darhol tadbir koordinatoriga xabar berish." }
                },
                new Dictionary<string, object>
                {
                    { "id", "res_2" },
                    { "title", "Ezgu soatlar, UrDU Coinlar va darajalar qanday hisoblanadi?" },
                    { "category", "Tizim qoidalari" },
                    { "readTime", "3 daqiqa" },
                    { "content", "Har bir yakunlangan tadbir uchun admin tomonidan ishtirok tasdiqlangach, tadbiringizdagi soatlar va Coinlar avtomatik ravishda profilga qo'shiladi.\n• 0–19 soat: Yangi ko'ngilli\n• 20–49 soat: Faol volontyor\n• 50–99 soat: Yetakchi volontyor\n• 100+ soat: Oltin lider" }
                },
                new Dictionary<string, object>
                {
                    { "id", "res_3" },
                    { "title", "QR-kodli raqamli sertifikatdan qayerda foydalanish mumkin?" },
                    { "category", "Imtiyozlar" },
                    { "readTime", "3 daqiqa" },
                    { "content", "Sizning profilingizdagi barcha sertifikatlar maxsus noyob kodga (URDU-2026-XXXX) ega. Ularni ishga kirishda rezyumega biriktirish, universitet ichki tanlovlari, grantlar va Yoshlar Ittifoqi tavsiyanomalarini olishda rasmiy tasdiq sifatida taqdim etish mumkin." }
                }
            };
        }

        public static List<Dictionary<string, object>> CreateMessages()
        {
            return new List<Dictionary<string, object>>
            {
                new Dictionary<string, object>
                {
                    { "id", "msg_1" },
                    { "userId", "usr_std_1" },
                    { "senderName", "Dilnoza Karimova" },
                    { "senderEmail", "talaba@urdu.uz" },
                    { "subject", "IT-Ko'prik tadbirida noutbuklar bo'ladimi?" },
                    { "body", "Assalomu alaykum! IT-Ko'prik tadbirida o'z noutbugimizni olib kelishimiz kerakmi yoki IT-markazda kompyuterlar tayyormi?" },
                    { "reply", "Va alaykum assalom, Dilnoza! IT-markazda 20 ta zamonaviy kompyuter tayyorlangan, o'z noutbugingizni olib kelishingiz shart emas." },
                    { "status", "replied" },
                    { "createdAt", DateTime.UtcNow.AddDays(-1).ToString("o") },
                    { "repliedAt", DateTime.UtcNow.AddHours(-18).ToString("o") }
                }
            };
        }

        public static List<Dictionary<string, object>> CreateLogs()
        {
            return new List<Dictionary<string, object>>
            {
                new Dictionary<string, object>
                {
                    { "id", "log_1" },
                    { "actorName", "Sardorbek Matyoqubov" },
                    { "actorEmail", "admin@urdu.uz" },
                    { "action", "Tizim ishga tushirildi" },
                    { "detail", "UrDU Yoshlar Ittifoqi boshlang'ich bazasi muvaffaqiyatli yaratildi." },
                    { "createdAt", DateTime.UtcNow.ToString("o") }
                }
            };
        }

        public static List<Dictionary<string, object>> CreateMarketItems()
        {
            return new List<Dictionary<string, object>>
            {
                new Dictionary<string, object>
                {
                    { "id", "mkt_1" },
                    { "title", "UrDU Yoshlar Ittifoqi Polo futbolkasi" },
                    { "category", "Kiyim-kechak" },
                    { "price", 150 },
                    { "stock", 20 },
                    { "emoji", "👕" },
                    { "imageUrl", "" },
                    { "active", true },
                    { "description", "UrDU Yoshlar Ittifoqi rasmiy logotipi tushirilgan 100% paxta matoli sifatli polo futbolka (S, M, L, XL)." },
                    { "createdAt", DateTime.UtcNow.AddDays(-2).ToString("o") }
                },
                new Dictionary<string, object>
                {
                    { "id", "mkt_2" },
                    { "title", "UrDU Volontyor Termos krujkasi" },
                    { "category", "Aksessuarlar" },
                    { "price", 120 },
                    { "stock", 15 },
                    { "emoji", "🥤" },
                    { "imageUrl", "" },
                    { "active", true },
                    { "description", "Issiq va sovuq ichimliklar haroratini 8 soatgacha saqlaydigan zanglamas po'lat termos." },
                    { "createdAt", DateTime.UtcNow.AddDays(-2).ToString("o") }
                },
                new Dictionary<string, object>
                {
                    { "id", "mkt_3" },
                    { "title", "Smart Bloknot va Ruchka to'plami" },
                    { "category", "Kanselyariya" },
                    { "price", 80 },
                    { "stock", 30 },
                    { "emoji", "📓" },
                    { "imageUrl", "" },
                    { "active", true },
                    { "description", "Universitet darslari va volontyorlik tadbirlari uchun maxsus dizayndagi qattiq muqovali kundalik." },
                    { "createdAt", DateTime.UtcNow.AddDays(-1).ToString("o") }
                },
                new Dictionary<string, object>
                {
                    { "id", "mkt_4" },
                    { "title", "UrDU Xudi (Qishki kolleksiya)" },
                    { "category", "Kiyim-kechak" },
                    { "price", 320 },
                    { "stock", 10 },
                    { "emoji", "🧥" },
                    { "imageUrl", "" },
                    { "active", true },
                    { "description", "Issiq va qulay UrDU Volontyor kashtali xudisi. Sovuq kunlarda o'tkaziladigan tadbirlarda ajralib turing." },
                    { "createdAt", DateTime.UtcNow.AddDays(-1).ToString("o") }
                },
                new Dictionary<string, object>
                {
                    { "id", "mkt_5" },
                    { "title", "Powerbank 10 000 mAh (UrDU logosi bilan)" },
                    { "category", "Texnika" },
                    { "price", 450 },
                    { "stock", 8 },
                    { "emoji", "🔋" },
                    { "imageUrl", "" },
                    { "active", true },
                    { "description", "Tez quvvatlash funksiyali ko'chma zaryadlovchi qurilma." },
                    { "createdAt", DateTime.UtcNow.ToString("o") }
                },
                new Dictionary<string, object>
                {
                    { "id", "mkt_6" },
                    { "title", "UrDU IT-Markaz & ARM VIP vaucheri" },
                    { "category", "Imtiyozlar" },
                    { "price", 100 },
                    { "stock", 25 },
                    { "emoji", "🎟️" },
                    { "imageUrl", "" },
                    { "active", true },
                    { "description", "Universitet kovorking hududidan ustuvor foydalanish va Yoshlar Ittifoqi tadbirlariga maxsus taklifnoma." },
                    { "createdAt", DateTime.UtcNow.ToString("o") }
                }
            };
        }
    }
}
