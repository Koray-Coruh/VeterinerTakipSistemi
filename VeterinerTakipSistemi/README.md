# Veteriner Kliniği Randevu ve Hasta Takip Sistemi (VetTakip)

- **Öğrenci Numarası:** B241210080
- **Adı Soyadı:** Koray Çoruh
- **Ders Grubu:** 1. Öğretim A Grubu
- **GitHub Bağlantısı:** https://github.com/Koray-Coruh/VeterinerTakipSistemi

## Proje Hakkında
ASP.NET Core MVC (.NET 10 LTS) kullanılarak geliştirilen **VetTakip**, veteriner kliniklerinin sunduğu hizmetleri, veteriner hekimlerin uzmanlık alanlarını ve çalışma saatlerini, evcil hayvanların aşı ve muayene geçmişini ve hayvan sahiplerinin randevu süreçlerini yöneten web uygulamasıdır.

Sistemde üç kademeli rol bazlı yetkilendirme (**Admin**, **Veteriner**, **Üye**), LINQ tabanlı **REST API** raporlama uçları ve yapay zekâ asistanlarının doğrudan uygulama iş kurallarına erişebilmesi için **MCP (Model Context Protocol)** sunucusu yer almaktadır.

## Kullanılan Teknolojiler
- **Backend:** ASP.NET Core MVC (.NET 10 LTS), C#
- **Veritabanı & ORM:** SQL Server (LocalDB), Entity Framework Core (Code First, Migrations), LINQ
- **Kimlik Doğrulama & Yetkilendirme:** ASP.NET Core Identity (Rol bazlı yetkilendirme)
- **Yapay Zekâ Entegrasyonu:** `ModelContextProtocol.AspNetCore` (MCP C# SDK)
- **Frontend:** Bootstrap 5, Bootstrap Icons, HTML5, CSS3, JavaScript

## Rol Bazlı Yetkilendirme
- **Admin (`B241210080@sakarya.edu.tr` / Şifre: `sau`):** Hizmet, veteriner hekim, kullanıcı rol yönetimi, yönetim paneli, randevu ve aşı onayları.
- **Veteriner:** Randevu ve aşı kaydı onay/red işlemleri, tamamlanan randevular için muayene notu girişi, yönetim paneli erişimi.
- **Üye (Hayvan Sahibi):** Yalnızca kendi evcil hayvanlarını, aşı kayıtlarını ve randevularını yönetebilir (ID manipülasyonuna karşı sahiplik kontrolü uygulanmıştır).

## Veritabanı Modeli (ER Diyagramı)
```mermaid
erDiagram
    AspNetUsers ||--o{ EvcilHayvanlar : "SahipId"
    EvcilHayvanlar ||--o{ AsiKayitlari : "EvcilHayvanId"
    EvcilHayvanlar ||--o{ Randevular : "EvcilHayvanId"
    Veterinerler ||--o{ Randevular : "VeterinerId"
    Hizmetler ||--o{ Randevular : "HizmetId"

    EvcilHayvanlar {
        int Id PK
        string SahipId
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