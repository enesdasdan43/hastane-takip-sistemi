IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'HastaneDB')
BEGIN
    CREATE DATABASE HastaneDB;
END
GO

USE HastaneDB;
GO

-- =============================================
-- KULLANICILAR TABLOSU (Giris sistemi icin)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'tblKullanicilar')
BEGIN
    CREATE TABLE tblKullanicilar
    (
        ID              INT IDENTITY(1,1) PRIMARY KEY,
        KullaniciAdi    NVARCHAR(50)    NOT NULL UNIQUE,
        Sifre           NVARCHAR(100)   NOT NULL,
        AdSoyad         NVARCHAR(100)   NOT NULL,
        Rol             NVARCHAR(20)    NOT NULL DEFAULT N'Kullanici'
    );
END
GO

-- =============================================
-- HASTALAR TABLOSU
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'tblHastalar')
BEGIN
    CREATE TABLE tblHastalar
    (
        ID          INT IDENTITY(1,1) PRIMARY KEY,
        hAd         NVARCHAR(50)    NOT NULL,
        hSoyad      NVARCHAR(50)    NOT NULL,
        hTc         NVARCHAR(11)    NOT NULL UNIQUE,
        hTel        NVARCHAR(15)    NOT NULL,
        hYas        INT             NOT NULL,
        hCinsiyet   NVARCHAR(10)    NOT NULL,
        hSikayet    NVARCHAR(100)   NOT NULL,
        kTarih      DATE            NOT NULL,
        hDurum      INT             NOT NULL,
        hBolum      INT             NOT NULL,
        hExMi       BIT             NOT NULL DEFAULT 0
    );
END
GO

-- =============================================
-- DOKTORLAR TABLOSU
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'tblDoktorlar')
BEGIN
    CREATE TABLE tblDoktorlar
    (
        ID      INT IDENTITY(1,1) PRIMARY KEY,
        dAd     NVARCHAR(50)    NOT NULL,
        dSoyad  NVARCHAR(50)    NOT NULL,
        dBrans  NVARCHAR(50)    NOT NULL,
        dTel    NVARCHAR(15)    NOT NULL
    );
END
GO

-- =============================================
-- RANDEVULAR TABLOSU (Foreign Key iliskili)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'tblRandevular')
BEGIN
    CREATE TABLE tblRandevular
    (
        ID          INT IDENTITY(1,1) PRIMARY KEY,
        HastaID     INT             NOT NULL,
        DoktorID    INT             NOT NULL,
        rTarih      DATE            NOT NULL,
        rSaat       NVARCHAR(10)    NOT NULL,
        rDurum      NVARCHAR(20)    NOT NULL,
        CONSTRAINT FK_Randevu_Hasta FOREIGN KEY (HastaID) REFERENCES tblHastalar(ID),
        CONSTRAINT FK_Randevu_Doktor FOREIGN KEY (DoktorID) REFERENCES tblDoktorlar(ID)
    );
END
GO

-- =============================================
-- ORNEK VERILER
-- =============================================

-- Kullanicilar (admin/1234 ve doktor/doktor123)
INSERT INTO tblKullanicilar (KullaniciAdi, Sifre, AdSoyad, Rol)
VALUES 
(N'admin',   N'1234',       N'Sistem Yoneticisi', N'Admin'),
(N'doktor',  N'doktor123',  N'Dr. Ahmet Yildiz',  N'Doktor');
GO

INSERT INTO tblHastalar (hAd, hSoyad, hTc, hTel, hYas, hCinsiyet, hSikayet, kTarih, hDurum, hBolum, hExMi)
VALUES 
(N'Elif',    N'Budak',     '24145055548', '5441232545', 32, N'Kadin', N'Ates',          '2025-04-12', 3, 4, 0),
(N'Emre',    N'Budak',     '57145265541', '5444159508', 23, N'Erkek', N'Bas Agrisi',    '2025-04-12', 1, 1, 0),
(N'Nese',    N'Parlak',    '57144422233', '5444542535', 28, N'Kadin', N'Bel Agrisi',    '2025-04-12', 2, 3, 1),
(N'Ahmet',   N'Yilmaz',    '10234567890', '5321234567', 45, N'Erkek', N'Gogus Agrisi',  '2025-04-13', 2, 1, 0),
(N'Fatma',   N'Demir',     '20345678901', '5359876543', 55, N'Kadin', N'Nefes Darligi', '2025-04-13', 2, 1, 0),
(N'Mehmet',  N'Kaya',      '30456789012', '5427654321', 38, N'Erkek', N'Mide Bulantisi','2025-04-14', 1, 3, 0),
(N'Ayse',    N'Celik',     '40567890123', '5551112233', 62, N'Kadin', N'Bas Donmesi',   '2025-04-14', 1, 2, 0),
(N'Mustafa', N'Sahin',     '50678901234', '5362223344', 29, N'Erkek', N'Kol Kirigi',    '2025-04-15', 2, 4, 0),
(N'Zeynep',  N'Arslan',    '60789012345', '5443334455', 71, N'Kadin', N'Kalp Carpintisi','2025-04-15', 2, 1, 1),
(N'Ali',     N'Ozturk',    '70890123456', '5524445566', 41, N'Erkek', N'Sirt Agrisi',   '2025-04-16', 1, 4, 0),
(N'Hulya',   N'Koc',       '80901234567', '5335556677', 36, N'Kadin', N'Migren',        '2025-04-16', 3, 2, 0),
(N'Ibrahim', N'Aydin',     '91012345678', '5466667788', 58, N'Erkek', N'Seker Yukselmesi','2025-04-17', 1, 3, 0),
(N'Derya',   N'Yildiz',    '11123456789', '5377778899', 25, N'Kadin', N'Alerji',        '2025-04-17', 3, 3, 0),
(N'Hasan',   N'Gunes',     '21234567891', '5428889900', 47, N'Erkek', N'Diz Agrisi',    '2025-04-18', 1, 4, 0),
(N'Seda',    N'Aktas',     '31345678902', '5559990011', 33, N'Kadin', N'Karin Agrisi',  '2025-04-18', 1, 3, 0),
(N'Oguz',    N'Erdogan',   '41456789013', '5361112244', 52, N'Erkek', N'Tansiyon',      '2025-04-19', 2, 1, 0),
(N'Merve',   N'Polat',     '51567890124', '5442223355', 19, N'Kadin', N'Bogaz Agrisi',  '2025-04-19', 3, 3, 0),
(N'Yusuf',   N'Ozdemir',   '61678901235', '5533334466', 67, N'Erkek', N'Felc Belirtisi','2025-04-20', 2, 2, 1),
(N'Busra',   N'Kilic',     '71789012346', '5364445577', 30, N'Kadin', N'Cilt Dokuntusi','2025-04-20', 1, 3, 0),
(N'Serkan',  N'Turan',     '81890123457', '5455556688', 43, N'Erkek', N'El Uyusmasi',   '2025-04-21', 1, 2, 0);
GO

INSERT INTO tblDoktorlar (dAd, dSoyad, dBrans, dTel)
VALUES
(N'Ahmet',  N'Yildiz',  N'Kardiyoloji',    '5321112233'),
(N'Fatma',  N'Demir',   N'Noroloji',       '5332223344'),
(N'Mehmet', N'Kaya',    N'Dahiliye',       '5343334455'),
(N'Ayse',   N'Celik',   N'Ortopedi',       '5354445566'),
(N'Ali',    N'Ozturk',  N'Genel Cerrahi',  '5365556677'),
(N'Zeynep', N'Arslan',  N'Goz',            '5376667788'),
(N'Hasan',  N'Sahin',   N'KBB',            '5387778899');
GO

INSERT INTO tblRandevular (HastaID, DoktorID, rTarih, rSaat, rDurum)
VALUES
(1, 1, '2025-04-20', '09:00', N'Tamamlandi'),
(2, 2, '2025-04-20', '10:00', N'Tamamlandi'),
(3, 3, '2025-04-21', '11:00', N'Bekliyor'),
(8, 4, '2025-04-21', '13:30', N'Bekliyor'),
(9, 1, '2025-04-22', '14:00', N'Iptal'),
(15, 5, '2025-04-22', '15:00', N'Bekliyor'),
(20, 7, '2025-04-23', '09:30', N'Bekliyor'),
(13, 6, '2025-04-23', '10:30', N'Tamamlandi');
GO
