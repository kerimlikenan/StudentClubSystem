# Komanda işi və kodun yoxlanması

## Lokal yoxlamalar

Repozitoriyanı ilk dəfə götürəndə layihənin kök qovluğunda bu əmrləri icra edin.

```sh
dotnet restore
dotnet tool restore
git config core.hooksPath .githooks
```

Linux və macOS sistemlərində lazım olsa, `chmod +x .githooks/pre-commit` ilə icra icazəsi verin. Commit-dən əvvəl format, analizatorlar və unit testlər yoxlanır. Format xətasını düzəltmək üçün `dotnet format StudentClubSystem.slnx` işlədin və dəyişikliyə baxın.

GitHub Actions eyni addımlardan əlavə miqrasiyanı, real PostgreSQL ilə inteqrasiya testlərini, örtük hesabatını və Docker yığımını yoxlayır. `test-results` arxivində TRX və Cobertura XML faylları olur. Semgrep yerli dörd qaydanı işlədir. Trivy düzəlişi mövcud olan HIGH və CRITICAL səviyyəli tapıntılar üçün yığımı uğursuz sayır.

## GitHub-da komandanın görəcəyi işlər

1. Komanda üzvlərini və müəllimi repozitoriyaya əməkdaş kimi əlavə edin.
2. `main` üçün qayda yaradın. Birbaşa push-u bağlayın, pull request, ən azı bir təsdiq və uğurlu `verify` yoxlaması tələb edin. İlk CI icrasından sonra yoxlama adını GitHub siyahısından seçin.
3. Dəyişiklikləri mövzu üzrə kiçik PR-lara ayırın. Məsələn, klub və tədbir qaydaları, qeydiyyat növbəsi, Docker və CI ayrı icmal oluna bilər. Öz PR-ınızı komanda yoldaşınız yoxlasın.

## AI istifadəsi

Vaxtım az olduğu üçün bu layihədə AI-dan geniş istifadə etdim. Layihənin ilkin strukturunu, C# kodunu, EF Core miqrasiyasını və testləri hazırlayanda Codex-dən istifadə etdim. Docker və GitHub Actions fayllarını, demo skriptini və sənədləri də onun köməyi ilə hazırladım.

Növbə məntiqini yoxlayanda [EventTransaction](../StudentClubSystem.Infrastructure/Data/EventTransaction.cs), [RegistrationService](../StudentClubSystem.Application/Registrations/RegistrationService.cs), [WaitingList](../StudentClubSystem.Application/Registrations/WaitingList.cs) və [QueueTests](../StudentClubSystem.Tests/IntegrationTests/QueueTests.cs) fayllarını birlikdə oxuyun. Kilidin nə üçün sayımdan əvvəl alındığını və növbədən çıxanın niyə yer boşaltmadığını hər üzv izah edə bilməlidir.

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
