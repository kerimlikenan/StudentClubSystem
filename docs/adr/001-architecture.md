# ADR 001. Üç modullu monolit və Clean Architecture

**Qərar qəbul edilib.**

## Problem

Təşkilatçı yer sayını artıranda tədbirin məlumatı və gözləyən tələbələrin statusu birlikdə dəyişməlidir. Limit dəyişib siyahı köhnə qalsa, növbədə olan tələbədən əvvəl yeni gələn biri yer tuta bilər.

## Qərar

Bir API və bir PostgreSQL bazası istifadə edirik. Klublar, tədbirlər və qeydiyyatlar ayrıca modullardır. Onların açıq interfeysləri Application qatındadır.

| Modul | İnterfeys | Məsuliyyət |
| --- | --- | --- |
| Clubs | `IClubService` | Klubu yaratmaq, tapmaq və redaktə etmək |
| Events | `IEventService`, `IEventTransaction` | Tədbiri idarə etmək və eyni tədbirdə dəyişiklikləri ardıcıl icra etmək |
| Registrations | `IRegistrationService`, `IWaitingList` | Qeydiyyat, ləğv və növbədən yer vermək |

Domain qaydaları saxlayır və digər layihələrə istinad etmir. Application əməliyyatların ardıcıllığını müəyyənləşdirir. Infrastructure repozitoriyaları, kilidi və EF Core miqrasiyalarını reallaşdırır. API HTTP sorğusunu qəbul edir, asılılıqları qoşur və nəticəni qaytarır.

## Bir yerə iki sorğu gələndə

1. `EventTransaction` PostgreSQL tranzaksiyası açır və tədbirin sətrini `SELECT ... FOR UPDATE` ilə kilidləyir.
2. Kilidi alan sorğu tədbirin başlanmadığını yoxlayır və təsdiqlənmiş iştirakçıları sayır.
3. Qeydiyyat yazılır və tranzaksiya təsdiqlənir. İkinci sorğu yalnız bundan sonra sayır. `ReadCommitted` rejimində yeni sayım birinci sorğunun nəticəsini görür.
4. Növbədə sıra qeydiyyatın bazada yaranan ID-si ilə müəyyən olunur. Paralel sorğularda brauzerdə düymənin basıldığı anı bilmirik. Kilidi alıb yazını yaradan sorğu əvvəl sayılır.

Ləğv və yer sayının redaktəsi eyni kiliddən keçir. İlk gözləyənin seçilməsi və statusların yazılması bir tranzaksiyada baş verir. Saxlama uğursuz olsa, dəyişikliklər geri qaytarılır. Eyni tədbir və tələbə üçün ikinci aktiv qeydiyyatı bazadakı `ux_active_registration` indeksi də bloklayır.

## Nəticə

Ayrı servislər arasında mesaj göndərməyə ehtiyac qalmır. Bir tədbirə eyni anda çox müraciət olsa, sorğular bir-birini gözləyir. Başqa tədbir üçün ayrıca sətir kilidlənir. Yeni qeydiyyat əməliyyatı əlavə olunanda onun da `IEventTransaction` vasitəsilə işləməsi vacibdir.

[Paralel sorğuların testləri](../../StudentClubSystem.Tests/IntegrationTests/QueueTests.cs)
