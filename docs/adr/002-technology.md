# ADR 002. C#, ASP.NET Core və PostgreSQL

**Qərar qəbul edilib.**

## Seçim

İlkin layihə .NET 10 üzərində idi və proqramlaşdırma dili kimi C# seçildi. Eyni layihəni ASP.NET Core Web API-yə çevirdik. Swagger üzərindən sorğu göndərmək və nəticəni göstərmək olur. Semestr demosunda ayrıca veb səhifə hazırlamağa ehtiyac yoxdur.

## Verilənlər bazası

PostgreSQL bir tədbirin sətrini ayrıca kilidləyə bilir. Məsələn, şahmat turnirinin son yeri tutulanda debat görüşünün qeydiyyatı həmin kilidi gözləmir. SQLite ilə də kiçik tətbiq qurmaq mümkündür, amma bu layihədə məhz paralel qeydiyyatı sətir kilidi ilə yoxlamaq istədik.

EF Core cədvəlləri və miqrasiyaları idarə edir. Adi sorğular LINQ ilə yazılıb. Sətir kilidi üçün bir parametrli SQL sorğusu var. Tətbiq vaxtı UTC ilə saxlayır və tədbirin başlanğıcını `TimeProvider` vasitəsilə müqayisə edir.

## Yoxlama və işlətmə

xUnit domen qaydalarını bazasız yoxlayır. İnteqrasiya testləri HTTP sorğusundan başlayıb real PostgreSQL-ə qədər gedir. Yaddaşda saxlanan test bazası PostgreSQL-in kilidini və qismən unikal indeksini eyni şəkildə sınaqdan keçirməzdi.

Docker Compose API və bazanı birlikdə başladır. Serilog sorğunun metodunu, ünvanını, cavab kodunu və müddətini JSON şəklində yazır. Cədvəl strukturu dəyişəndə miqrasiya yaratmaq və test mühitində PostgreSQL işlətmək bu seçimin əlavə işidir.
