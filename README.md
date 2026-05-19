# 🏥 Hastane Takip ve Kayıt Sistemi

Hasta, doktor ve randevu yönetimini sağlayan kapsamlı bir **Windows Forms** masaüstü uygulamasıdır. C# ve SQL Server kullanılarak geliştirilmiştir.

---

## 📋 Özellikler

### 🔐 Kullanıcı Giriş Sistemi
- Veritabanı tabanlı kullanıcı doğrulama
- Güvenli şifre girişi
- Varsayılan giriş: `admin` / `1234`

### 👤 Hasta Yönetimi (CRUD)
- Hasta kayıt, güncelleme, silme ve listeleme
- **Anlık arama/filtreleme** (Ad, Soyad, TC, Telefon, Şikayet)
- **Veri doğrulama:**
  - TC Kimlik: 11 haneli sayı kontrolü + tekrar engelleme
  - Telefon: 10-11 hane kontrolü
  - Yaş: 0-150 aralık kontrolü
- Türkçe kolon başlıkları
- Durum çubuğu (toplam kayıt sayısı + son işlem bilgisi)

### 👨‍⚕️ Doktor Yönetimi (CRUD)
- Doktor kayıt, güncelleme, silme ve listeleme
- Branş seçimi: Kardiyoloji, Nöroloji, Dahiliye, Ortopedi, Genel Cerrahi, Göz, KBB

### 📅 Randevu Takip (CRUD)
- **ComboBox ile hasta/doktor seçimi** (veritabanından otomatik doldurma)
- **Foreign Key** ilişkili randevu kaydı (HastaID, DoktorID)
- Saat ve durum yönetimi (Bekliyor, Tamamlandı, İptal)
- JOIN sorguları ile detaylı listeleme

### 📊 İstatistik Paneli
- **Pasta grafik:** Cinsiyet dağılımı
- **Çubuk grafik:** Bölüm bazında hasta dağılımı
- **Çubuk grafik:** Doktor başına randevu sayısı
- Genel özet: Toplam hasta, erkek/kadın sayısı, ex olan, ortalama yaş

### ℹ️ Diğer
- Hakkında penceresi
- Oturum kapatma (çıkış yapma)
- Merkezi bağlantı yönetimi (BaglantiYardimcisi sınıfı)

---

## 🛠️ Teknolojiler

| Teknoloji | Versiyon |
|-----------|----------|
| C# | .NET Framework 4.7.2 |
| Windows Forms | WinForms |
| Veritabanı | SQL Server Express |
| IDE | Visual Studio |
| Grafik | System.Windows.Forms.DataVisualization (Chart) |

---

## 🗄️ Veritabanı Yapısı

```
HastaneDB
├── tblKullanicilar  (ID, KullaniciAdi, Sifre, AdSoyad, Rol)
├── tblHastalar      (ID, hAd, hSoyad, hTc, hTel, hYas, hCinsiyet, hSikayet, kTarih, hDurum, hBolum, hExMi)
├── tblDoktorlar     (ID, dAd, dSoyad, dBrans, dTel)
└── tblRandevular    (ID, HastaID→FK, DoktorID→FK, rTarih, rSaat, rDurum)
```

**İlişkiler:**
- `tblRandevular.HastaID` → `tblHastalar.ID` (Foreign Key)
- `tblRandevular.DoktorID` → `tblDoktorlar.ID` (Foreign Key)
- `tblHastalar.hTc` → UNIQUE constraint

---

## 🚀 Kurulum

### Gereksinimler
- Windows 10/11
- SQL Server Express (LocalDB veya SQLEXPRESS)
- .NET Framework 4.7.2
- Visual Studio (önerilen)

### Adımlar

1. **Projeyi klonlayın:**
   ```bash
   git clone https://github.com/KULLANICI_ADINIZ/hastane-takip-kayit.git
   ```

2. **Veritabanını oluşturun:**
   - SQL Server Management Studio (SSMS) açın
   - `SQL_Veritabani_Olustur.sql` dosyasını çalıştırın
   - Bu script veritabanını, tabloları ve örnek verileri otomatik oluşturur

3. **Bağlantı ayarını kontrol edin:**
   - `BaglantiYardimcisi.cs` dosyasındaki connection string'i kendi SQL Server adresinize göre düzenleyin:
   ```csharp
   public static string ConnectionString { get; } = @"Data Source=.\SQLEXPRESS;Initial Catalog=HastaneDB;Integrated Security=True;";
   ```

4. **Projeyi çalıştırın:**
   - Visual Studio'da `hastane takip,kayıt.slnx` dosyasını açın
   - F5 veya Ctrl+F5 ile çalıştırın

5. **Giriş yapın:**
   - Kullanıcı: `admin` | Şifre: `1234`

---

## 📁 Proje Yapısı

```
hastane takip,kayıt/
├── BaglantiYardimcisi.cs      # Merkezi veritabanı bağlantı sınıfı
├── Program.cs                 # Uygulama giriş noktası
├── Form1.cs / .Designer.cs    # Ana sayfa - Hasta yönetimi
├── Form2.cs / .Designer.cs    # Giriş ekranı
├── Form3.cs / .Designer.cs    # Doktor yönetimi
├── Form4.cs / .Designer.cs    # Randevu takip
├── Form5.cs / .Designer.cs    # İstatistik paneli (Grafikler)
├── Form6.cs / .Designer.cs    # Hakkında penceresi
├── SQL_Veritabani_Olustur.sql  # Veritabanı oluşturma scripti
├── App.config                 # Uygulama yapılandırması
└── packages.config            # NuGet paket listesi
```

---

## 📸 Ekran Görüntüleri

> Uygulama çalıştırıldığında giriş ekranı, hasta yönetim paneli, doktor kayıt, randevu takip ve istatistik sayfaları görüntülenebilir.

---

## 👨‍💻 Geliştirici

Bu proje üniversite **final projesi** kapsamında geliştirilmiştir.

---

## 📄 Lisans

Bu proje eğitim amaçlıdır. © 2025 - Tüm Hakları Saklıdır.
