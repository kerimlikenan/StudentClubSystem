# Tələbə klubları üçün tədbir platforması

Klub bir görüş üçün 20 yer ayırıb. 21-ci tələbə də qeydiyyatdan keçə bilir, amma gözləmə siyahısına düşür. İştirakçılardan biri qeydiyyatını ləğv edən kimi həmin tələbə boş yeri tutur. Təşkilatçı siyahını əl ilə dəyişmir.

Bu, müəllimin razılığı ilə fərdi hazırladığım semestr layihəsidir. Vaxtım az olduğu üçün bu layihədə AI-dan geniş istifadə etdim. [Codex-in hansı hissələrdə kömək etdiyini](docs/workflow.md#ai-istifadəsi) ayrıca qeyd etmişəm.

## İşə salmaq

Docker Desktop işləyərkən `StudentClubSystem.slnx` olan qovluqda bu əmri icra edin.

```sh
docker compose up --build
```

PostgreSQL hazır olanda API miqrasiyaları tətbiq edir. [Swagger](http://localhost:5080/swagger) üzərindən sorğuları yoxlamaq olar. [Baza ilə əlaqəni yoxlayan səhifə](http://localhost:5080/health) işləyən sistemdə `{"status":"healthy"}` qaytarır.

PowerShell-də ikinci terminal açıb aşağıdakı nümunəni başladın.

```powershell
./scripts/demo.ps1
```

Skript hər dəfə ayrıca demo klubu və bir yerlik tədbir yaradır. Əvvəl ST-01 təsdiqlənir. O, qeydiyyatını ləğv edəndə ST-02 yerini tutur, ST-03 növbədə qalır. Nəticə bazada saxlanır. Skriptin sonunda göstərilən ünvanda siyahını görə bilərsiniz.

## Testlər

Testlər üçün .NET 10 SDK və PostgreSQL lazımdır. Tətbiq konteyneri işləyirsə, birbaşa `dotnet test --collect "XPlat Code Coverage"` əmrini icra edin. Baza bağlıdırsa, əvvəlcə onu başladın.

```sh
docker compose up -d --wait db
dotnet test StudentClubSystem.slnx --collect "XPlat Code Coverage"
```

İnteqrasiya testləri təsadüfi adlı ayrıca baza yaradır və iş bitəndə onu silir. Başqa PostgreSQL serverindən istifadə edirsinizsə, baza yaratmaq icazəsi olan test hesabının bağlantısını `CLUB_TEST_DB` dəyişəninə yazın. Yalnız domen qaydalarını yoxlamaq üçün verilənlər bazası lazım deyil.

```sh
dotnet test --filter FullyQualifiedName~UnitTests --collect "XPlat Code Coverage"
```

## Visual Studio ilə işləmək

Eyni portu iki dəfə açmamaq üçün API konteynerini `docker compose stop api` ilə dayandırın. `db` konteyneri işləsin. `StudentClubSystem.slnx` faylını açın, başlanğıc layihəsi kimi `StudentClubSystem` seçin və F5 basın. Əvvəlki konsol layihəsi indi API qatıdır.

Lokal quraşdırmada API 5080, PostgreSQL 55432 portunda işləyir. Portları və demo parolunu ilk açılışdan əvvəl `CLUB_API_PORT`, `CLUB_DB_PORT` və `CLUB_DB_PASSWORD` ilə dəyişmək olar. Bu halda Visual Studio üçün `ConnectionStrings__ClubDb`, testlər üçün `CLUB_TEST_DB` dəyərlərini də uyğunlaşdırın. `docker compose down` konteynerləri dayandırır və məlumatları saxlayır.

Bu versiya lokal dərs demosu üçündür. Tələbə nömrəsi istifadəçinin kimliyini təsdiqləmir. Giriş və rol yoxlaması yoxdur. Yalnız nümunə nömrələrdən istifadə edin.

## Layihənin quruluşu

- [API nümunələri, xəta cavabları və işlətmə qaydası](docs/README.md)
- [Səkkiz istifadəçi hekayəsi və qəbul meyarları](docs/requirements.md)
- [C4 diaqramları](docs/c4.md)
- [ADR 001 · Arxitektura](docs/adr/001-architecture.md)
- [ADR 002 · Texnologiya seçimi](docs/adr/002-technology.md)
- [Fərdi iş qaydası, paketlər və AI istifadəsi](docs/workflow.md)
- [Lokal yoxlamaların nəticələri](docs/checks.md)
