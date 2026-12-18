Veteriner Kliniği Randevu ve Hasta Takip Sistemi (VeterinerTakipSistemi)

Öğrenci Numarası: B241210080

Adı Soyadı: Koray Çoruh

Ders Grubu: 1. Öğretim A Grubu

GitHub Bağlantısı: https://github.com/koraycoruh/VeterinerTakipSistemi (Depo adresiniz farklıysa güncelleyiniz)

1. Proje Tanıtımı

VeterinerTakipSistemi, ASP.NET Core MVC (.NET 10 LTS) ve Entity Framework Core kullanılarak geliştirilmiş kapsamlı bir veteriner kliniği yönetim, randevu ve hasta takip uygulamasıdır. Sistem; klinik hizmetlerinin, veteriner hekimlerin çalışma saatleri ile uzmanlık alanlarının, evcil hayvanların sağlık/aşı geçmişlerinin ve randevu süreçlerinin tek merkezden yönetilmesini sağlar.

Temel Özellikler

Rol Bazlı Yetkilendirme (ASP.NET Core Identity): Admin, Veteriner ve Uye (Hayvan Sahibi) olmak üzere 3 farklı rol ile güvenli erişim kontrolü. Üyeler yalnızca kendi evcil hayvanlarına, aşı kayıtlarına ve randevularına erişebilir (ID manipülasyonuna karşı sunucu taraflı sahiplik kontrolü).

Akıllı Randevu ve Çakışma Kontrolü: RandevuService katmanı üzerinden veteriner hekimin çalışma saatleri, seçilen hizmetin süresi ve mevcut randevular dikkate alınarak çakışma kontrolü yapılır. Randevular Bekliyor durumunda oluşur; Admin veya ilgili Veteriner tarafından onaylanır/reddedilir.

Aşı Takvimi ve Onay Mekanizması: Evcil hayvanların geçmiş ve yaklaşan aşı dozları takip edilir, durum (Bekliyor, Tamamlandı, İptal) ve veteriner notları yönetilir.

Yönetim Paneli ve Kullanıcı Yönetimi: Admin ve Veterinerler için KPI özet kartları, bekleyen randevu/aşı onay kuyruğu, hizmet bazlı ciro dağılımı ve Admin için kullanıcı rol yönetim modülü.

REST API ve MCP Sunucusu: LINQ filtrelemeli ve DTO döndüren REST API uçları ile yapay zekâ asistanlarının doğrudan klinik verilerine erişmesini sağlayan yetkilendirilmiş MCP (Model Context Protocol) sunucusu.

Kullanılan Teknolojiler

Backend: ASP.NET Core MVC (.NET 10 LTS), C#, Entity Framework Core (Code First), LINQ, ASP.NET Core Identity

Veritabanı: Microsoft SQL Server (LocalDB)

Yapay Zekâ Entegrasyonu: ModelContextProtocol.AspNetCore (MCP C# SDK)

Frontend: Bootstrap 5, HTML5, CSS3 (Glassmorphism & Responsive SaaS Tema), JavaScript, jQuery

2. Veritabanı Modeli (ER Diyagramı)

Uygulama, ilişkisel veritabanı yapısını Entity Framework Core Code First yaklaşımı ile yönetir.

erDiagram
    AspNetUsers ||--o{ EvcilHayvanlar : "sahip olur (SahipId)"
    EvcilHayvanlar ||--o{ AsiKayitlari : "icerir"
    EvcilHayvanlar ||--o{ Randevular : "icin alinir"
    Veterinerler ||--o{ Randevular : "bakar"
    Hizmetler ||--o{ Randevular : "uygulanir"

    AspNetUsers {
        string Id PK
        string UserName
        string Email
    }

    EvcilHayvanlar {
        int Id PK
        string Ad
        string Tur
        string Irk
        datetime DogumTarihi
        double Kilo
        string SahipId FK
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
        string AdSoyad
        string UzmanlikAlani
        string CalismaSaatleri
        string VerdikleriHizmetler
    }

    Hizmetler {
        int Id PK
        string Ad
        int SureDakika
        decimal Ucret
    }

    Randevular {
        int Id PK
        int EvcilHayvanId FK
        int VeterinerId FK
        int HizmetId FK
        datetime BaslangicZamani
        int SureDakika
        decimal Ucret
        string Durum
        string MuayeneNotu
    }