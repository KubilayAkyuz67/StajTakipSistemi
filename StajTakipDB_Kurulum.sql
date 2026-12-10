-- Staj Takip Sistemi Veritabani Kurulumu

-- Gorev 1: Veritabani ve Tablo Tasarimi

-- Veritabani yoksa olustur
IF DB_ID(N'StajTakipDB') IS NULL
BEGIN
    CREATE DATABASE StajTakipDB;
END
GO

USE StajTakipDB;
GO

SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

-- 1. Bolumler tablosu
CREATE TABLE Bolumler (
    BolumID  INT IDENTITY(1,1) NOT NULL,
    BolumAdi NVARCHAR(100)     NOT NULL,
    CONSTRAINT PK_Bolumler PRIMARY KEY (BolumID),
    CONSTRAINT UQ_Bolumler_BolumAdi UNIQUE (BolumAdi)
);
GO

-- 2. Danismanlar tablosu
CREATE TABLE Danismanlar (
    DanismanID INT IDENTITY(1,1) NOT NULL,
    Ad         NVARCHAR(50)      NOT NULL,
    Soyad      NVARCHAR(50)      NOT NULL,
    BolumID    INT               NOT NULL,
    Eposta     NVARCHAR(100)     NOT NULL,
    CONSTRAINT PK_Danismanlar PRIMARY KEY (DanismanID),
    CONSTRAINT UQ_Danismanlar_Eposta UNIQUE (Eposta),
    CONSTRAINT FK_Danismanlar_Bolumler FOREIGN KEY (BolumID) REFERENCES Bolumler(BolumID)
);
GO

-- 3. Ogrenciler tablosu
CREATE TABLE Ogrenciler (
    OgrenciID   INT IDENTITY(1,1) NOT NULL,
    OgrenciNo   CHAR(10)          NOT NULL,
    Ad          NVARCHAR(50)      NOT NULL,
    Soyad       NVARCHAR(50)      NOT NULL,
    BolumID     INT               NOT NULL,
    KayitTarihi DATE              NOT NULL CONSTRAINT DF_Ogrenciler_KayitTarihi DEFAULT GETDATE(),
    CONSTRAINT PK_Ogrenciler PRIMARY KEY (OgrenciID),
    CONSTRAINT UQ_Ogrenciler_OgrenciNo UNIQUE (OgrenciNo),
    CONSTRAINT FK_Ogrenciler_Bolumler FOREIGN KEY (BolumID) REFERENCES Bolumler(BolumID)
);
GO

-- 4. Firmalar tablosu
CREATE TABLE Firmalar (
    FirmaID   INT IDENTITY(1,1) NOT NULL,
    FirmaAdi  NVARCHAR(100)     NOT NULL,
    Sehir     NVARCHAR(50)      NOT NULL,
    Kontenjan INT               NOT NULL CONSTRAINT DF_Firmalar_Kontenjan DEFAULT 0,
    AktifMi   BIT               NOT NULL CONSTRAINT DF_Firmalar_AktifMi DEFAULT 1,
    CONSTRAINT PK_Firmalar PRIMARY KEY (FirmaID),
    CONSTRAINT CK_Firmalar_Kontenjan CHECK (Kontenjan >= 0)
);
GO

-- 5. Stajlar tablosu
CREATE TABLE Stajlar (
    StajID          INT IDENTITY(1,1) NOT NULL,
    OgrenciID       INT               NOT NULL,
    FirmaID         INT               NOT NULL,
    DanismanID      INT               NOT NULL,
    BaslangicTarihi DATE              NOT NULL,
    BitisTarihi     DATE              NOT NULL,
    Durum           NVARCHAR(20)      NOT NULL CONSTRAINT DF_Stajlar_Durum DEFAULT N'Başvuruldu',
    BasvuruTarihi   DATETIME          NOT NULL CONSTRAINT DF_Stajlar_BasvuruTarihi DEFAULT GETDATE(),
    CONSTRAINT PK_Stajlar PRIMARY KEY (StajID),
    CONSTRAINT FK_Stajlar_Ogrenciler  FOREIGN KEY (OgrenciID)  REFERENCES Ogrenciler(OgrenciID),
    CONSTRAINT FK_Stajlar_Firmalar    FOREIGN KEY (FirmaID)    REFERENCES Firmalar(FirmaID),
    CONSTRAINT FK_Stajlar_Danismanlar FOREIGN KEY (DanismanID) REFERENCES Danismanlar(DanismanID),
    -- Kural 1: Staj suresi en az 28 gun olmalidir
    CONSTRAINT CK_Stajlar_Sure CHECK (DATEDIFF(DAY, BaslangicTarihi, BitisTarihi) >= 28),
    -- Kural 2: Durum yalnizca dort izinli degerden birini alabilir
    CONSTRAINT CK_Stajlar_Durum CHECK (Durum IN (N'Başvuruldu', N'Onaylandı', N'Reddedildi', N'Tamamlandı'))
);
GO

-- Kural 3: Bir ogrencinin ayni anda birden fazla aktif staji olamaz (filtrelenmis tekil indeks)
CREATE UNIQUE INDEX UX_Stajlar_AktifStaj
    ON Stajlar(OgrenciID)
    WHERE Durum IN (N'Başvuruldu', N'Onaylandı');
GO

-- 6. StajGunlukleri tablosu
CREATE TABLE StajGunlukleri (
    GunlukID      INT IDENTITY(1,1) NOT NULL,
    StajID        INT               NOT NULL,
    Tarih         DATE              NOT NULL,
    Aciklama      NVARCHAR(500)     NOT NULL,
    DanismanOnayi BIT               NOT NULL CONSTRAINT DF_StajGunlukleri_DanismanOnayi DEFAULT 0,
    CONSTRAINT PK_StajGunlukleri PRIMARY KEY (GunlukID),
    CONSTRAINT FK_StajGunlukleri_Stajlar FOREIGN KEY (StajID) REFERENCES Stajlar(StajID),
    -- Kural: Bir stajda ayni gune iki gunluk girilemez
    CONSTRAINT UQ_StajGunlukleri_Staj_Tarih UNIQUE (StajID, Tarih)
);
GO

-- Gorev 2: Ornek Veri Girisi

-- Bolumler (4 bolum)
INSERT INTO Bolumler (BolumAdi) VALUES
(N'Bilgisayar Programcılığı'),
(N'Bilişim Güvenliği'),
(N'Web Tasarımı ve Kodlama'),
(N'Grafik Tasarımı');
GO

-- Danismanlar (4 danisman, 4. bolumun danismani yok)
INSERT INTO Danismanlar (Ad, Soyad, BolumID, Eposta) VALUES
(N'Ahmet', N'Yılmaz', 1, N'ahmet.yilmaz@tarsus.edu.tr'),
(N'Ayşe',  N'Demir',  1, N'ayse.demir@tarsus.edu.tr'),
(N'Mehmet', N'Kaya',  2, N'mehmet.kaya@tarsus.edu.tr'),
(N'Fatma', N'Şahin',  3, N'fatma.sahin@tarsus.edu.tr');
GO

-- Ogrenciler (6 ogrenci, 4 farkli bolumden)
INSERT INTO Ogrenciler (OgrenciNo, Ad, Soyad, BolumID) VALUES
('251101001', N'Kubilay', N'Akyüz',   1),
('251101002', N'Elif',    N'Arslan',  1),
('251101003', N'Burak',   N'Çelik',   2),
('251101004', N'Zeynep',  N'Koç',     3),
('251101005', N'Emre',    N'Öztürk',  1),
('251101006', N'Selin',   N'Aydın',   4);
GO

-- Firmalar (5 firma, kontenjanlar 1-4 arasi)
INSERT INTO Firmalar (FirmaAdi, Sehir, Kontenjan, AktifMi) VALUES
(N'Akdeniz Yazılım',  N'Mersin',   4, 1),
(N'Toros Bilişim',    N'Adana',    2, 1),
(N'Çukurova Teknoloji', N'Mersin', 3, 1),
(N'Anadolu Sistem',   N'Ankara',   2, 1),
(N'Mavi Bulut',       N'İzmir',    1, 1);
GO

-- Stajlar (5 staj, 4 durumun hepsi var, 6. ogrencinin staji yok)
INSERT INTO Stajlar (OgrenciID, FirmaID, DanismanID, BaslangicTarihi, BitisTarihi, Durum) VALUES
(1, 1, 1, '2026-12-01', '2027-01-15', N'Onaylandı'),
(2, 1, 2, '2026-12-10', '2027-01-20', N'Başvuruldu'),
(3, 2, 3, '2026-07-01', '2026-08-05', N'Tamamlandı'),
(4, 3, 4, '2026-11-01', '2026-12-05', N'Reddedildi'),
(5, 4, 1, '2026-12-05', '2027-01-10', N'Onaylandı');
GO

-- Aktif stajlar (Basvuruldu ve Onaylandi) kadar firma kontenjanini dusur
UPDATE Firmalar SET Kontenjan = Kontenjan - 2 WHERE FirmaID = 1;
UPDATE Firmalar SET Kontenjan = Kontenjan - 1 WHERE FirmaID = 4;
GO

-- StajGunlukleri (4 gunluk, en az 1 tanesi onayli)
INSERT INTO StajGunlukleri (StajID, Tarih, Aciklama, DanismanOnayi) VALUES
(1, '2026-12-02', N'Veritabanı şeması incelendi ve kurulum yapıldı.', 1),
(1, '2026-12-03', N'Tablo ilişkileri ve kısıtlamalar test edildi.', 0),
(3, '2026-07-02', N'Proje gereksinimleri analiz edildi.', 1),
(5, '2026-12-06', N'Geliştirme ortamı ve Visual Studio kuruldu.', 0);
GO

-- Gorev 1 kurallarini sinayan hatali INSERT denemeleri
-- 1) 28 gunden kisa staj suresi testi
BEGIN TRY
    INSERT INTO Stajlar (OgrenciID, FirmaID, DanismanID, BaslangicTarihi, BitisTarihi, Durum)
    VALUES (6, 2, 1, '2026-12-01', '2026-12-15', N'Başvuruldu');
END TRY
BEGIN CATCH
    SELECT N'Kural 1 Testi (28 gun)' AS Test, ERROR_NUMBER() AS HataNo, ERROR_MESSAGE() AS HataMesaji;
END CATCH;
GO

-- 2) Gecersiz staj durumu testi
BEGIN TRY
    INSERT INTO Stajlar (OgrenciID, FirmaID, DanismanID, BaslangicTarihi, BitisTarihi, Durum)
    VALUES (6, 2, 1, '2026-12-01', '2027-01-10', N'Beklemede');
END TRY
BEGIN CATCH
    SELECT N'Kural 2 Testi (Durum)' AS Test, ERROR_NUMBER() AS HataNo, ERROR_MESSAGE() AS HataMesaji;
END CATCH;
GO

-- 3) Ayni ogrenciye ikinci aktif staj testi
BEGIN TRY
    INSERT INTO Stajlar (OgrenciID, FirmaID, DanismanID, BaslangicTarihi, BitisTarihi, Durum)
    VALUES (1, 2, 1, '2026-12-15', '2027-01-25', N'Başvuruldu');
END TRY
BEGIN CATCH
    SELECT N'Kural 3 Testi (Tek Aktif Staj)' AS Test, ERROR_NUMBER() AS HataNo, ERROR_MESSAGE() AS HataMesaji;
END CATCH;
GO

-- Gorev 3: T-SQL Sorgulama Islemleri

-- 3.1 Tum stajlarin ayrintisini ve gun cinsinden suresini baslangic tarihine gore sirali getirir
SELECT
    o.OgrenciNo,
    o.Ad + N' ' + o.Soyad AS OgrenciAdSoyad,
    f.FirmaAdi,
    d.Ad + N' ' + d.Soyad AS DanismanAdSoyad,
    s.BaslangicTarihi,
    s.BitisTarihi,
    DATEDIFF(DAY, s.BaslangicTarihi, s.BitisTarihi) AS SureGun,
    s.Durum
FROM Stajlar s
INNER JOIN Ogrenciler o  ON s.OgrenciID  = o.OgrenciID
INNER JOIN Firmalar f    ON s.FirmaID    = f.FirmaID
INNER JOIN Danismanlar d ON s.DanismanID = d.DanismanID
ORDER BY s.BaslangicTarihi;
GO

-- 3.2 Bolumlere gore toplam staj sayisini ve onayli staj sayisini listeler (staji olmayan bolum 0 gorunur)
SELECT
    b.BolumAdi,
    COUNT(s.StajID) AS ToplamStaj,
    COUNT(CASE WHEN s.Durum = N'Onaylandı' THEN 1 END) AS OnayliStaj
FROM Bolumler b
LEFT JOIN Ogrenciler o ON b.BolumID = o.BolumID
LEFT JOIN Stajlar s    ON o.OgrenciID = s.OgrenciID
GROUP BY b.BolumAdi;
GO

-- 3.3 En az 2 aktif stajyeri olan firmalari ve kalan kontenjanlarini getirir
SELECT
    f.FirmaAdi,
    f.Sehir,
    f.Kontenjan AS KalanKontenjan,
    COUNT(s.StajID) AS AktifStajyer
FROM Firmalar f
INNER JOIN Stajlar s ON f.FirmaID = s.FirmaID
WHERE s.Durum IN (N'Başvuruldu', N'Onaylandı')
GROUP BY f.FirmaID, f.FirmaAdi, f.Sehir, f.Kontenjan
HAVING COUNT(s.StajID) >= 2;
GO

-- 3.4 Hic staj kaydi olmayan ogrencileri NOT EXISTS ile listeler
SELECT
    o.OgrenciNo,
    o.Ad,
    o.Soyad
FROM Ogrenciler o
WHERE NOT EXISTS (
    SELECT 1
    FROM Stajlar s
    WHERE s.OgrenciID = o.OgrenciID
);
GO

-- 3.5 Durumu Onaylandi olan stajlar icin ogrenci ad-soyad ve bitise kalan gun sayisini getirir
SELECT
    o.Ad + N' ' + o.Soyad AS OgrenciAdSoyad,
    DATEDIFF(DAY, GETDATE(), s.BitisTarihi) AS BitisKalanGun
FROM Stajlar s
INNER JOIN Ogrenciler o ON s.OgrenciID = o.OgrenciID
WHERE s.Durum = N'Onaylandı';
GO

-- Gorev 4: View ve Fonksiyon

-- 4.1 Aktif stajlari listeleyen view (Basvuruldu ve Onaylandi)
CREATE VIEW vw_AktifStajlar
AS
SELECT
    s.StajID,
    o.OgrenciNo,
    o.Ad + N' ' + o.Soyad AS OgrenciAdSoyad,
    b.BolumAdi,
    f.FirmaAdi,
    f.Sehir,
    d.Ad + N' ' + d.Soyad AS DanismanAdSoyad,
    s.BaslangicTarihi,
    s.BitisTarihi,
    s.Durum
FROM Stajlar s
INNER JOIN Ogrenciler o  ON s.OgrenciID  = o.OgrenciID
INNER JOIN Bolumler b    ON o.BolumID    = b.BolumID
INNER JOIN Firmalar f    ON s.FirmaID    = f.FirmaID
INNER JOIN Danismanlar d ON s.DanismanID = d.DanismanID
WHERE s.Durum IN (N'Başvuruldu', N'Onaylandı');
GO

-- View testi
SELECT * FROM vw_AktifStajlar;
GO

-- 4.2 Secilen ogrencinin tum staj gecmisini donduren tablo fonksiyonu
CREATE FUNCTION fn_OgrenciStajGecmisi (@OgrenciID INT)
RETURNS TABLE
AS
RETURN
(
    SELECT
        s.StajID,
        f.FirmaAdi,
        s.BaslangicTarihi,
        s.BitisTarihi,
        s.Durum
    FROM Stajlar s
    INNER JOIN Firmalar f ON s.FirmaID = f.FirmaID
    WHERE s.OgrenciID = @OgrenciID
);
GO

-- Fonksiyon testi (en az iki farkli ogrenci icin)
SELECT * FROM dbo.fn_OgrenciStajGecmisi(1);
SELECT * FROM dbo.fn_OgrenciStajGecmisi(3);
GO
