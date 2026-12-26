# Feature Flag Yönetim Platformu

Özellikleri yeniden deploy etmeden açıp kapatmayı sağlayan basit bir platform. İçinde flag'ler, segment kuralları, yüzde dağıtımı ve audit log var. Flag'lerin etkisini göstermek için bir demo mağaza sayfası da bulunuyor.

## Gereksinimler
- .NET 8 SDK

## Çalıştırma
```bash
cd src/FeatureFlags.Web
dotnet run
```
Uygulamayı tarayıcıda konsoldaki adresle açın, örneğin `http://localhost:5xxx`. İlk çalıştırmada `flags.db` (SQLite) oluşturulur ve 4 örnek flag eklenir.

| Sayfa | Adres |
|---|---|
| Flag yönetimi | `/` |
| Audit log | `/Logs` |
| Demo mağaza | `/Store?userId=u1` (u1, u2, u3) |
| API | `/api/evaluate?flag=dark_mode&userId=u1&plan=free` |
| Tüm flag'ler (JSON) | `/api/flags` |

## Testler
```bash
dotnet test tests/FeatureFlags.Tests
```
Testler GitHub Actions'ta her push'ta otomatik olarak çalışır (`.github/workflows/ci.yml`).

## Değerlendirme kuralı
1. Flag yoksa sonuç `false` olur (`FLAG_NOT_FOUND`).
2. Flag kapalıysa sonuç `false` olur (`DISABLED`).
3. Segment tanımlıysa ve kullanıcı eşleşmiyorsa sonuç `false` olur (`SEGMENT_MISMATCH`).
4. `SHA256(flagKey:userId) % 100 >= yüzde` ise sonuç `false` olur (`OUTSIDE_ROLLOUT`).
5. Bunların hiçbiri değilse sonuç `true` olur (`MATCH`).

## Demo kullanıcılar
| Id | Ad | Ülke | Plan | `yeni_odeme_butonu` kovası (%30) |
|---|---|---|---|---|
| u1 | Ali | TR | free | 24 → açık |
| u2 | Ayşe | TR | premium | 86 → kapalı |
| u3 | John | US | free | 93 → kapalı |
