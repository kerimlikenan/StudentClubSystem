# Tələbə klubları üçün tədbir platforması

Bu fərdi semestr layihəsində C# və ASP.NET Core ilə tələbə klubları üçün qeydiyyat sistemi hazırladım.

## Layihə nə edir?

Klub rəhbəri tədbirin vaxtını, məkanını və yer sayını təyin edir. Tələbə öz nömrəsi ilə tədbirə yazılır. Boş yer varsa, qeydiyyat dərhal təsdiqlənir. Bütün yerlər tutulubsa, tələbə gözləmə siyahısına düşür.

Məsələn, şahmat turnirinə 20 yer ayrılıbsa, 21-ci tələbə növbədə gözləyir. Təsdiqlənmiş iştirakçılardan biri qeydiyyatını ləğv edəndə sistem boş yeri növbədəki ilk tələbəyə verir. Klub rəhbəri yer sayını artıranda da eyni sıra qorunur.

## Layihəni necə işə salmaq olar?

Docker Desktop-u başladın. Terminalda `StudentClubSystem.slnx` və `docker-compose.yml` fayllarının olduğu qovluğa keçin və bu əmri icra edin.

```sh
docker compose up
```

Bu əmr PostgreSQL-i və API-ni işə salır. API verilənlər bazasının cədvəllərini miqrasiyalarla yaradır. [Swagger](http://localhost:5080/swagger/index.html) səhifəsində sorğu göndərə bilərsiniz. [Sistemin vəziyyətini yoxlayanda](http://localhost:5080/health) `{"status":"healthy"}` cavabı gəlməlidir.

Kodda dəyişiklik etmisinizsə, konteyneri yenidən yığmaq üçün `docker compose up --build` işlədin. Visual Studio-da F5 ilə işləmək istəyirsinizsə, əvvəlcə ikinci terminalda `docker compose stop api` əmrini icra edin. Beləliklə, 5080 portu boşalır, PostgreSQL isə işləməyə davam edir.

## Testləri necə işə salmaq olar?

Kompüterdə .NET 10 SDK və ya .NET 10-u dəstəkləyən daha yeni SDK olmalıdır. PostgreSQL işləyərkən layihənin kök qovluğunda ikinci terminal açın. Baza bağlıdırsa, əvvəlcə `docker compose up -d --wait db` əmrini icra edin.

Bütün unit və inteqrasiya testlərini işə salmaq və kod örtüyünü ölçmək üçün bu əmri işlədin.

```sh
dotnet test StudentClubSystem.slnx --collect "XPlat Code Coverage"
```

İnteqrasiya testləri ayrıca müvəqqəti baza yaradır və sonda onu silir. Testlərdən biri bir yerlik tədbirə eyni anda 16 qeydiyyat sorğusu göndərir. Yalnız bir tələbənin təsdiqləndiyini və qalan 15 nəfərin növbəyə düşdüyünü yoxlayır.

Yalnız unit testləri işə salmaq üçün PostgreSQL lazım deyil.

```sh
dotnet test StudentClubSystem.slnx --filter FullyQualifiedName~UnitTests --collect "XPlat Code Coverage"
```

## Nümunə qeydiyyat

[Swagger](http://localhost:5080/swagger) səhifəsində əvvəlcə klub yaradın. Hər yeni obyektin cavabındakı `id` növbəti sorğuda istifadə olunur.

**1.** `POST /api/clubs`

```json
{ "name": "Şahmat klubu", "description": "Hər çərşənbə şahmat görüşü keçirilir." }
```

**2.** `POST /api/clubs/{clubId}/events` sorğusunda gələcək tarix seçin.

```json
{
  "title": "Sürətli şahmat",
  "venue": "B-201",
  "startsAt": "2032-05-12T16:00:00+04:00",
  "capacity": 1
}
```

**3.** `POST /api/events/{eventId}/registrations` sorğusunu əvvəl ST-01, sonra ST-02 üçün göndərin.

```json
{ "studentNumber": "ST-01" }
```

Hər ikisi üçün HTTP 201 qaytarılır. ST-01 üçün `status` sahəsi `Confirmed`, ST-02 üçün `Waiting` olur. `DELETE /api/events/{eventId}/registrations/{id}` sorğusunda ST-01-in **qeydiyyat ID-sini** yazın. Cavab 204 olur. Siyahını yenidən açanda ST-02 artıq təsdiqlənib.

## Sorğular

| Metod | Ünvan | Nəticə |
| --- | --- | --- |
| GET, POST | `/api/clubs` | Klubların siyahısı və yeni klub |
| GET, PUT | `/api/clubs/{id}` | Kluba baxış və redaktə |
| POST | `/api/clubs/{clubId}/events` | Həmin klubun yeni tədbiri |
| GET | `/api/events` | Tədbirlər başlanğıc vaxtına görə sıralanır. `?clubId=1` yalnız bir klubu göstərir. |
| GET, PUT | `/api/events/{id}` | Tədbirə baxış və redaktə |
| GET, POST | `/api/events/{eventId}/registrations` | Aktiv siyahı və yeni qeydiyyat |
| GET, DELETE | `/api/events/{eventId}/registrations/{id}` | Qeydiyyatın vəziyyəti və ləğvi |
| GET | `/health` | Baza əlçatandırsa 200, əks halda 503 |

PUT sorğusunda bütün dəyişdirilə bilən sahələri göndərin. Tədbirin klubunu dəyişmək olmur. Vaxtı `Z` və ya `+04:00` kimi açıq saat qurşağı ilə göndərin. Cavabda vaxt UTC ilə göstərilir. Demo üçün giriş məlumatı tələb olunmur.

## Xətaları ayırmaq

| HTTP | Nümunə | Nə etmək olar |
| --- | --- | --- |
| 400 | `invalid_student_number`, `invalid_start`, yarımçıq JSON | Göndərilən sahələri yoxlayın. JSON səhvləri `errors` daxilində görünür. |
| 404 | `not_found` | Klub, tədbir və qeydiyyat ID-lərini tutuşdurun. |
| 409 | `already_registered`, `already_cancelled`, `capacity_too_low`, `event_started` | Əməliyyat mövcud vəziyyətlə ziddiyyət təşkil edir. Əvvəlcə siyahıya yenidən baxın. |
| 500 | `server_error` | `traceId` ilə `docker compose logs api` çıxışını yoxlayın. |

## Sxemi dəyişmək

EF Core aləti bu repozitoriyaya aiddir. Dəyişiklikdən sonra miqrasiyanın həm `Up`, həm də `Down` metodlarını nəzərdən keçirin.

```sh
dotnet tool restore
dotnet ef migrations add AddEventDetails --project StudentClubSystem.Infrastructure --startup-project StudentClubSystem
```

API başladıqda tətbiq edilməmiş miqrasiyaları özü işlədir.
