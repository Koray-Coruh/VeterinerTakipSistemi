# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

- **Öğrenci Numarası:** B241210080
- **Adı Soyadı:** Koray Çoruh
- **Ders Grubu:** 2. Öğretim A Şubesi
- **GitHub Bağlantısı:** [https://github.com/Koray-Coruh/VeterinerTakipSistemi](https://github.com/Koray-Coruh/VeterinerTakipSistemi)

## 1. Proje Tanıtımı
Bu proje, ASP.NET Core MVC (.NET 10 LTS) ve Entity Framework Core kullanılarak geliştirilmiş bir **Veteriner Kliniği Randevu ve Hasta Takip Sistemi**dir. Klinik hizmetleri, veteriner hekimlerin uzmanlık alanları ile verebildikleri hizmetler ve çalışma saatleri, evcil hayvanların aşı/muayene kayıtları ve çakışmasız randevu süreçleri tek uygulama üzerinden yönetilmektedir.

Sistemde üç kademeli rol bazlı yetkilendirme (**Admin**, **Veteriner**, **Uye**), LINQ filtrelemeli ve DTO döndüren **REST API** uçları ile yapay zekâ asistanlarının aynı iş kurallarına erişmesini sağlayan **MCP (Model Context Protocol)** sunucusu yer almaktadır.

### Kullanılan Teknolojiler
- **Backend:** ASP.NET Core MVC (.NET 10 LTS), C#, Entity Framework Core (Code First), LINQ, ASP.NET Core Identity
- **Veritabanı:** Microsoft SQL Server (LocalDB)
- **Yapay Zekâ Entegrasyonu:** `ModelContextProtocol.AspNetCore` (MCP C# SDK)
- **Frontend:** Bootstrap 5, Bootstrap Icons, HTML5, CSS3, JavaScript, jQuery

### Rol Bazlı Yetkilendirme ve Test Hesapları
- **Admin (`B241210080@sakarya.edu.tr` / Şifre: `sau`):** Hizmet, veteriner hekim ve kullanıcı rol yönetimi, yönetim paneli, tüm randevu ve aşı onayları.
- **Veteriner (`veteriner@sakarya.edu.tr` / Şifre: `sau`):** Yalnızca kendisine ait randevuları onaylama/reddetme ve muayene notu girme, aşı kaydı onayı.
- **Üye (Hayvan Sahibi):** Yalnızca kendi evcil hayvanlarını, aşı kayıtlarını ve randevularını yönetebilir; URL üzerinden başka bir kaydın `id` değerine erişim engellenmiştir (`403 Forbidden`).

---

## 2. Veritabanı Modeli (ER Diyagramı)
Veritabanı tabloları Entity Framework Core Code First yaklaşımı ile modellenmiştir.

```mermaid
erDiagram
    AspNetUsers ||--o{ EvcilHayvanlar : "SahipId"
    EvcilHayvanlar ||--o{ AsiKayitlari : "EvcilHayvanId"
    EvcilHayvanlar ||--o{ Randevular : "EvcilHayvanId"
    Veterinerler ||--o{ Randevular : "VeterinerId"
    Hizmetler ||--o{ Randevular : "HizmetId"

    EvcilHayvanlar {
        int Id PK
        string SahipId FK
        string Ad
        string Tur
        string Irk
        datetime DogumTarihi
        double Kilo
    }

    AsiKayitlari {
        int Id PK
        int EvcilHayvanId FK
        string AsiAdi
        datetime YapildigiTarih
        datetime SonrakiDozTarihi
        string Durum
        string Notlar
    }

    Veterinerler {
        int Id PK
        string UserId
        string AdSoyad
        string UzmanlikAlani
        string VerebildigiHizmetler
        timespan BaslangicSaati
        timespan BitisSaati
    }

    Hizmetler {
        int Id PK
        string Ad
        string Aciklama
        int SureDakika
        decimal Ucret
    }

    Randevular {
        int Id PK
        int EvcilHayvanId FK
        int VeterinerId FK
        int HizmetId FK
        datetime RandevuTarihi
        decimal Ucret
        string Durum
        string MuayeneNotu
    }

    ```

---

## 3. REST API Uçları (`/api/klinik`)
`KlinikApiController` tüm uçlarda entity yerine **DTO** (`VeterinerDto`, `AsiKaydiDto`, `CiroRaporuDto`, `RandevuOlusturDto`) döndürür ve uygun HTTP durum kodlarını (`200`, `201`, `400`, `404`) kullanır.

| Metot | Uç Nokta | Açıklama | Durum Kodları |
|---|---|---|---|
| `GET` | `/api/klinik/veterinerler?uzmanlik=Cerrahi` | Veteriner hekimleri uzmanlık alanına göre LINQ ile filtreler | `200 OK` |
| `GET` | `/api/klinik/uygun-saatler?veterinerId=1&hizmetId=1&tarih=2026-12-20` | Seçilen hekim, hizmet süresi ve tarihe göre boş saatleri döner | `200 OK`, `404 Not Found` |
| `GET` | `/api/klinik/asi-takvimi/{hayvanId}` | Evcil hayvanın aşı geçmişini ve sonraki doz tarihlerini döner | `200 OK`, `404 Not Found` |
| `GET` | `/api/klinik/ciro-raporu` | Hizmet türüne göre randevu sayısı ve toplam ciro raporunu döner | `200 OK` |
| `POST` | `/api/klinik/randevular` | Hizmet süresini ve çakışmayı kontrol ederek yeni randevu oluşturur | `201 Created`, `400 Bad Request` |

### Örnek İstek ve Cevap
**İstek:**
```http
GET /api/klinik/uygun-saatler?veterinerId=1&hizmetId=1&tarih=2026-12-20
```

**Cevap (`200 OK`):**
```json
{
  "veterinerId": 1,
  "hizmetId": 1,
  "tarih": "2026-12-20",
  "uygunSaatler": ["09:00", "09:30", "10:00", "10:30", "11:00"]
}
```

---

## 4. MCP (Model Context Protocol) Entegrasyonu (`/mcp`)
Uygulama, `ModelContextProtocol.AspNetCore` paketi ile `/mcp` adresinde yetkilendirme korumalı (`RequireAuthorization()`) bir MCP sunucusu sunar. Tüm araçlar MVC sayfaları ve REST API ile aynı `RandevuService` katmanını kullanır ve yalnızca giriş yapan kullanıcının verisini döndürür.

| Araç Adı | Parametreler | Açıklama |
|---|---|---|
| `uygun_saatler` | `hizmetId`, `tarih` (`YYYY-MM-DD`) | Seçilen gün ve hizmet için boş olan veterinerleri ve saatleri listeler |
| `asi_takvimi` | `hayvanAdi` | Kullanıcının evcil hayvanına ait geçmiş ve yaklaşan aşı kayıtlarını döndürür |
| `randevu_olustur` | `evcilHayvanId`, `veterinerId`, `hizmetId`, `randevuTarihi` | Çakışma ve mesai kontrolü yaparak `Bekliyor` durumunda randevu oluşturur |

### MCP Inspector Çağrı Ekran Görüntüsü
![MCP Inspector Testi](docs/screenshots/mcp-inspector.png)

---

## 5. Uygulama Ekran Görüntüleri
![Ana Sayfa](docs/screenshots/ana-sayfa.png)
![Yönetim Paneli](docs/screenshots/admin-panel.png)
![Randevu Oluşturma](docs/screenshots/randevu-al.png)
![Aşı Takvimi](docs/screenshots/asi-takvimi.png)