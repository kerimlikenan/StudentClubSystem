# Tələbə klublarının tədbirləri

## İstifadəçi hekayələri

### 1. Klub yaratmaq

Klub rəhbəri kimi klubun adını və qısa açıqlamasını yazmaq istəyirəm ki, tələbələr siyahıda bizi tapa bilsinlər.

- Ad 1–100 simvoldur. Açıqlama könüllüdür və 500 simvola qədər ola bilər.
- Kənar boşluqlar silinir. “İdman” və “idman” eyni ad sayılır. Təkrar ad üçün 409 qaytarılır.

### 2. Klubun məlumatlarını düzəltmək

Klub rəhbəri kimi görüş yerimiz dəyişəndə açıqlamanı redaktə etmək istəyirəm.

- Dəyişiklikdən sonra klubun ID-si və mövcud tədbirləri saxlanır.
- Başqa klubun adı seçilərsə, əvvəlki məlumat olduğu kimi qalır. Mövcud olmayan klub üçün 404 qaytarılır.

### 3. Tədbir yaratmaq

Təşkilatçı kimi tədbirin adını, vaxtını, məkanını və yer sayını elan etmək istəyirəm.

- Tədbirin adı və məkanı ayrı-ayrılıqda 1–150 simvoldur. Yer sayı 1–10 000 aralığında tam ədəddir.
- Klub mövcud olmalıdır. Tarix gələcəkdə olmalı və saat qurşağı göstərilməlidir.
- Eyni klubda eyni anda eyni adlı ikinci tədbir yaradıla bilməz. Eyni vaxtı fərqli saat qurşağı ilə yazmaq bu qaydanı dəyişmir.

### 4. Tədbir seçmək

Tələbə kimi yalnız maraqlandığım klubun tədbirlərini görmək istəyirəm.

- `GET /api/events?clubId=...` yalnız seçilmiş klubun tədbirlərini qaytarır. Filtr verilməsə, bütün tədbirlər göstərilir.
- Tədbirlər başlanğıc vaxtına görə sıralanır. Eyni vaxtda başlayan tədbirlərdə kiçik ID əvvəl göstərilir. Boş siyahı üçün 200 və `[]` qaytarılır.

### 5. Qeydiyyatdan keçmək

Tələbə kimi nömrəmi yazıb yerimin təsdiqlənib-təsdiqlənmədiyini dərhal bilmək istəyirəm.

- Nömrə 3–20 simvoldur. İngilis əlifbasının hərfləri, rəqəmlər və arada tək defis qəbul edilir. Kənar boşluqlar silinir və hərflər böyüdülür.
- Yer varsa `Confirmed`, yoxdursa `Waiting` qaytarılır. Hər iki halda cavab 201-dir.
- Eyni tədbirə ikinci aktiv qeydiyyat 409 qaytarır. Tələbə başqa tədbirə yazıla bilər.

### 6. Qeydiyyatı ləğv etmək

Tələbə kimi tədbirə gələ bilməyəndə yerimi başqa tələbəyə vermək istəyirəm.

- Uğurlu ləğv 204 qaytarır. Qeydiyyat `Cancelled` olur, aktiv siyahıdan çıxır və ID ilə baxanda görünür.
- Yalnız təsdiqlənmiş iştirakçı çıxdıqda növbədəki ilk tələbəyə yer verilir.
- Təkrar ləğv 409, başqa tədbirə aid qeydiyyat 404 qaytarır. Yenidən yazılan tələbə yeni ID alır.

### 7. Yer sayını dəyişmək

Təşkilatçı kimi daha böyük zal tapanda əlavə yerləri gözləyənlərə vermək istəyirəm.

- Yer sayı artdıqda boş yerlərin sayı qədər tələbə qeydiyyat ardıcıllığı ilə təsdiqlənir.
- Yer sayı təsdiqlənmiş iştirakçıların sayından az ola bilməz. Uğursuz redaktə nə tədbiri, nə də növbəni dəyişir.

### 8. İştirakçı siyahısını yoxlamaq

Təşkilatçı kimi görüş başlayanda təsdiqlənmiş iştirakçıları və gözləyənləri görmək istəyirəm.

- Aktiv siyahıda nömrə, qeydiyyat ID-si və status göstərilir. Sıra qeydiyyat ID-sinə görədir.
- Başlanğıc anından etibarən qeydiyyat, ləğv və tədbirin redaktəsi 409 qaytarır. Siyahıya baxmaq mümkündür.

## Gözləmə siyahısının qəbul ssenariləri

| Given | When | Then |
| --- | --- | --- |
| Bir yer boşdur | 16 fərqli tələbə eyni vaxtda yazılır | 1 nəfər təsdiqlənir, 15 nəfər gözləyir |
| Son yer tutulub | Eyni tələbə 8 paralel sorğu göndərir | Bir aktiv qeyd yaranır, 7 cavab 409 olur |
| A yer tutub, B və C gözləyir | A çıxır | B təsdiqlənir, C gözləyir |
| A yer tutub, B və C gözləyir | B çıxıb yenidən yazılır | A yerini saxlayır, C növbədə B-dən əvvəl gəlir |
| A yer tutub, B və C gözləyir | A üçün eyni anda iki ləğv gəlir | Bir 204, bir 409 qaytarılır. Yalnız B təsdiqlənir |
| A və B yer tutub, C və D gözləyir | A və B çıxarkən E yazılır | C və D yer alır, E gözləyir |
| Bir nəfər təsdiqlənib, üç nəfər gözləyir | Limit 1-dən 3-ə qaldırılır | İlk iki gözləyən yer alır, üçüncü gözləyir |
| Bir nəfər təsdiqlənib, biri gözləyir | Limit artımı ilə birlikdə təkrar tədbir adı və vaxtı göndərilir | 409 qaytarılır. Limit və statuslar dəyişmir |
| İki nəfər təsdiqlənib | Limit 1-ə endirilir | 409 qaytarılır. Heç kim siyahıdan çıxmır |
| Başlanğıc vaxtı çatıb | Tələbə qeydiyyatdan keçməyə və ya çıxmağa çalışır | 409 qaytarılır. Siyahı dəyişmir |

Bu ssenariləri [QueueTests](../StudentClubSystem.Tests/IntegrationTests/QueueTests.cs) və [ApiTests](../StudentClubSystem.Tests/IntegrationTests/ApiTests.cs) real PostgreSQL üzərində icra edir. Səhv girişlər [ValidationTests](../StudentClubSystem.Tests/IntegrationTests/ValidationTests.cs) faylındadır.
