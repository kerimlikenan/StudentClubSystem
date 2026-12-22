# Lokal yoxlama nəticələri

Aşağıdakı nəticələr ilkin versiyanın Release yığımı üçündür. Yeni dəyişikliklərdən sonra eyni yoxlamaları təkrarlamaq lazımdır.

| Yoxlama | Nəticə |
| --- | --- |
| Format, analizatorlar və Release yığımı | 0 xəta, 0 xəbərdarlıq |
| Unit testlər | 34 / 34 |
| PostgreSQL inteqrasiya testləri | 36 / 36 |
| Coverlet sətir örtüyü | 677 / 690 sətir, 98,11% |
| Şərt budaqlarının örtüyü | 92,37% |
| EF Core | Model və ilkin miqrasiya uyğundur |
| Docker Compose | PostgreSQL başladı, miqrasiya tətbiq olundu, Swagger və `/health` HTTP 200 qaytardı |
| Semgrep | 31 C# faylında 4 yerli qayda üzrə 0 tapıntı |
| Trivy | API imicində düzəlişi mövcud olan HIGH və CRITICAL səviyyəli 0 tapıntı |

Bir yerlik tədbirə paralel göndərilən 16 sorğu bir `Confirmed` və 15 `Waiting` qeydi yaratdı. Eyni tələbə üçün səkkiz paralel sorğu bir aktiv qeydiyyat yaratdı. Eyni yer iki dəfə ləğv ediləndə yalnız bir tələbə növbədən keçdi.

Cədvəldə lokal yoxlamaların nəticələri verilib. Hər versiyanın avtomatik yoxlamalarını [GitHub Actions tarixçəsində](https://github.com/kerimlikenan/StudentClubSystem/actions) görmək olar. Testlər real tələbə hesabları və giriş hüquqlarını əhatə etmir.

```sh
docker compose up -d --wait db
dotnet restore
dotnet format StudentClubSystem.slnx --no-restore --verify-no-changes
dotnet build StudentClubSystem.slnx -c Release --no-restore -warnaserror
dotnet test StudentClubSystem.slnx -c Release --no-build --collect "XPlat Code Coverage" --results-directory TestResults --logger trx
```
