# Fərdi iş qaydası və kodun yoxlanması

Müəllimin razılığı ilə layihəni fərdi hazırladım. Dəyişiklikləri üç hissəyə ayırdım ki, qeydiyyat qaydalarını, onların bazada necə işlədiyini və avtomatik yoxlamaları ayrı-ayrılıqda izləmək olsun.

| Dəyişiklik | Nəyi yoxlamaq olar? |
| --- | --- |
| [1. Tədbir və qeydiyyat qaydaları](https://github.com/kerimlikenan/StudentClubSystem/pull/1) | Yer dolanda tələbənin növbəyə düşməsi, ləğv və yer limitinin dəyişməsi |
| [2. API və PostgreSQL](https://github.com/kerimlikenan/StudentClubSystem/pull/2) | Eyni yer üçün paralel sorğular, ləğvdən sonra növbənin irəliləməsi və səhv girişlər |
| [3. GitHub Actions və sənədlər](https://github.com/kerimlikenan/StudentClubSystem/pull/4) | Test hesabatı, Docker yığımı, Semgrep və Trivy yoxlamaları |

## Dəyişiklikləri necə birləşdirmək olar?

Yeni dəyişiklik üçün ayrıca budaq açın. Pull request-də dəyişikliyin səbəbini, test nəticəsini və AI-dan harada istifadə edildiyini qeyd edin. `main` budağına birbaşa push etməyin. Birləşdirməzdən əvvəl GitHub Actions-da `verify` yoxlamasının uğurla bitməsini gözləyin. Fərdi iş axınında başqa şəxsin təsdiqi tələb olunmur.

## AI istifadəsi

Vaxtım az olduğu üçün bu layihədə AI-dan geniş istifadə etdim. Codex layihə strukturunu, C# kodunu, unit və inteqrasiya testlərini, Docker fayllarını, CI konfiqurasiyasını, demo skriptini və sənədləri hazırlamaqda mənə kömək etdi. İlkin miqrasiya EF Core aləti ilə yaradıldı.

## Gözləmə siyahısını necə yoxlamaq olar?

Bir yerlik tədbirə iki tələbə eyni vaxtda yazılanda [EventTransaction](../StudentClubSystem.Infrastructure/Data/EventTransaction.cs) əvvəlcə tədbirin sətrini kilidləyir. [RegistrationService](../StudentClubSystem.Application/Registrations/RegistrationService.cs) bundan sonra yerləri sayır. İlk qeydiyyat təsdiqlənəndən sonra növbəti sorğu yerin tutulduğunu görür.

Təsdiqlənmiş iştirakçı çıxdıqda [WaitingList](../StudentClubSystem.Application/Registrations/WaitingList.cs) ilk gözləyən tələbəyə yer verir. Növbədəki tələbə çıxanda isə boş yer yaranmır. [QueueTests](../StudentClubSystem.Tests/IntegrationTests/QueueTests.cs) hər iki halı və paralel sorğuları yoxlayır.

## Lokal yoxlamalar

Repozitoriyanı ilk dəfə götürəndə layihənin kök qovluğunda bu əmrləri icra edin.

```sh
dotnet restore
dotnet tool restore
git config core.hooksPath .githooks
```

Linux və macOS sistemlərində lazım olsa, `chmod +x .githooks/pre-commit` ilə icra icazəsi verin. Commit-dən əvvəl format, analizatorlar və unit testlər yoxlanır. Format xətasını düzəltmək üçün `dotnet format StudentClubSystem.slnx` işlədin və dəyişikliyə baxın.

GitHub Actions eyni addımlardan əlavə miqrasiyanı, real PostgreSQL ilə inteqrasiya testlərini, örtük hesabatını və Docker yığımını yoxlayır. `test-results` arxivində TRX və Cobertura XML faylları olur. Semgrep yerli dörd qaydanı işlədir. Trivy düzəlişi mövcud olan HIGH və CRITICAL səviyyəli tapıntılar üçün yığımı uğursuz sayır.

## Birbaşa NuGet asılılıqları

Versiyalar və lisenziyalar bərpa edilmiş paketlərin `.nuspec` məlumatlarından götürülüb.

| Paket | Versiya | Lisenziya |
| --- | --- | --- |
| Microsoft.EntityFrameworkCore, .Relational, .Design | 10.0.16 | MIT |
| dotnet-ef | 10.0.16 | MIT |
| Npgsql.EntityFrameworkCore.PostgreSQL | 10.0.4 | PostgreSQL |
| Swashbuckle.AspNetCore | 10.3.1 | MIT |
| Serilog.AspNetCore | 10.0.0 | Apache-2.0 |
| Microsoft.AspNetCore.Mvc.Testing | 10.0.16 | MIT |
| Microsoft.NET.Test.Sdk | 18.13.0 | MIT |
| xunit | 2.9.3 | Apache-2.0 |
| xunit.runner.visualstudio | 3.1.5 | Apache-2.0 |
| coverlet.collector | 6.0.4 | MIT |

Paket siyahısını yenidən çıxarmaq üçün `dotnet list StudentClubSystem.slnx package --include-transitive` istifadə edin.
