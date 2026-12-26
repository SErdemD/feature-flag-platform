# Feature Flag Yönetim Platformu

Bir özelliği yeniden deploy etmeden açıp kapatmayı, belirli bir segmente ya da kullanıcıların belli bir yüzdesine vermeyi sağlayan basit bir platform. Yanında, flag'leri HTTP ile bu platformdan alan bir demo mağaza var.

## Mimari

```
tarayıcı ──▶ store (8081) ──HTTP──▶ platform (8080) ──▶ db (postgres, 5432)
             demo mağaza            panel, audit log,    kalıcı volume
                                    REST API
```

| Servis | Proje | Görevi |
|---|---|---|
| `db` | `postgres:16-alpine` | Flag'ler ve audit log |
| `platform` | `src/FeatureFlags.Web` | Yönetim paneli, audit log, REST API |
| `store` | `src/FeatureFlags.Store` | Flag listesini `/api/flags`, sonuçları `/api/evaluate` ile alan demo mağaza |

- Servisler `db → platform → store` sırasıyla, öncekinin healthcheck'i geçince başlar.
- Mağaza sayfası 2 saniyede bir kendini kontrol eder, flag değişikliği yenilemeden görünür.
- Platform 2 saniye içinde yanıt vermezse mağaza çökmez: tüm flag'leri kapalı sayar ve uyarı gösterir.

## Docker ile çalıştırma

Gereken: Docker Desktop.

```bash
cp .env.example .env        # yalnızca ilk seferde
docker compose up --build
```

| Sayfa | Adres |
|---|---|
| Yönetim paneli | http://localhost:8080 |
| Audit log | http://localhost:8080/Logs |
| Demo mağaza | http://localhost:8081 (`?userId=u1`, `u2`, `u3`) |
| API | http://localhost:8080/api/evaluate?flag=dark_mode&userId=u1&plan=free |
| Tüm flag'ler (JSON) | http://localhost:8080/api/flags |

- Durdurma: `docker compose down`. Veriler kalır; `docker compose down -v` verileri de siler.
- **İnternetsiz ortamda** image'ları önceden build et, orada `--build` olmadan `docker compose up` çalıştır.
- Postgres şifresi yalnızca volume ilk oluşurken okunur. `.env` içindeki şifreyi sonradan değiştirirsen `docker compose down -v` gerekir.

## Visual Studio 2022 ile çalıştırma (F5)

Gereken: .NET 8 SDK. Yerelde Postgres yoksa yalnızca veritabanını Docker ile kaldır:

```bash
docker compose up -d db
```

1. `FeatureFlagPlatform.sln` dosyasını aç.
2. Solution'a sağ tıkla → **Configure Startup Projects** → **Multiple startup projects** → `FeatureFlags.Web` ve `FeatureFlags.Store` için **Start** seç.
3. F5'e bas. Adresler Docker ile aynıdır (8080 ve 8081).

Container'lar da çalışıyorsa portlar çakışır, önce `docker compose stop platform store` çalıştır. Bağlantı bilgisi `appsettings.Development.json` içindedir ve `.env.example` ile aynı şifreyi kullanır.

## Testler

```bash
dotnet test
```

Docker gerekmez, entegrasyon testleri geçici bir SQLite dosyası kullanır. GitHub Actions her push'ta testleri çalıştırır ve iki image'ı build eder (`.github/workflows/ci.yml`).

## Değerlendirme kuralı

1. Flag yoksa sonuç `false` olur (`FLAG_NOT_FOUND`).
2. Flag kapalıysa sonuç `false` olur (`DISABLED`).
3. Segment tanımlıysa ve kullanıcı eşleşmiyorsa sonuç `false` olur (`SEGMENT_MISMATCH`).
4. `SHA256(flagKey:userId) % 100 >= yüzde` ise sonuç `false` olur (`OUTSIDE_ROLLOUT`).
5. Bunların hiçbiri değilse sonuç `true` olur (`MATCH`).

Platforma ulaşılamazsa mağaza bu kurallara hiç bakmadan `false` kabul eder (`PLATFORM_UNREACHABLE`).

## Yeni flag ekleme

Panelde oluşturulan flag, mağazanın sonuç tablosunda kendiliğinden görünür. Sayfada bir özelliği açıp kapatması için view'a bir koşul yazılır:

```html
@if (Model.On("ucretsiz_kargo")) { <p>Kargo bedava</p> }
```

## Demo kullanıcılar

| Id | Ad | Ülke | Plan | `yeni_odeme_butonu` kovası (%30) |
|---|---|---|---|---|
| u1 | Ali | TR | free | 24 → açık |
| u2 | Ayşe | TR | premium | 86 → kapalı |
| u3 | John | US | free | 93 → kapalı |

## Demo akışı

Paneli ve mağazayı yan yana iki pencerede aç.

1. **Canlı değişim:** Panelde `dark_mode` anahtarını aç. Mağazada birkaç saniye içinde, yenilenmeden "Koyu tema" tuşu belirir; tema tuşa basınca değişir. Flag kapanınca tuş da kalkar.
2. **Kampanya:** Mağazada `KAMPANYA20` kodunu uygula, fiyatlar %20 düşer. Panelde `kampanya_banner` flag'ini kapat: bant kalkar, fiyatlar eski haline döner.
3. **Segment:** Mağazada Ali'den Ayşe'ye geç. `oneri_bolumu` yalnızca premium kullanıcıya açık olduğu için "Size özel ürünler" belirir.
4. **Yüzde dağıtımı:** Ali "Hemen al", Ayşe ve John "Sepete ekle" görür. Panelde `yeni_odeme_butonu` yüzdesini 90'a çıkar: Ayşe'nin kovası (86) içeri girer, John'unki (93) dışarıda kalır.
5. **Neden:** Mağazanın altındaki tabloda her flag'in sonucu ve nedeni yazar.
6. **Audit log:** Yapılan her değişiklik zaman çizelgesinde görünür.
7. **İstisna yönetimi:** `docker compose stop platform` çalıştır. Mağaza ayakta kalır, uyarı çıkar, tüm flag'ler kapanır. `docker compose start platform` ile birkaç saniyede normale döner.
