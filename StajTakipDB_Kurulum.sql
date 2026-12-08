-- ============================================================================
-- Veritabani II - Staj Takip Sistemi Uygulama Odevi
-- Veritabani Kurulum Scripti: StajTakipDB_Kurulum.sql
-- ============================================================================

-- ============================================================================
-- GOREV 1: Veritabani ve Tablo Tasarimi
-- ============================================================================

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

-- 1. Bolumler tablosu (bagimliligi yok)
CREATE TABLE Bolumler (
    BolumID  INT IDENTITY(1,1) NOT NULL,
    BolumAdi NVARCHAR(100)     NOT NULL,
    CONSTRAINT PK_Bolumler PRIMARY KEY (BolumID),
    CONSTRAINT UQ_Bolumler_BolumAdi UNIQUE (BolumAdi)
);
GO

-- 2. Danismanlar tablosu (Bolumler tablosuna bagimli)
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

-- 3. Ogrenciler tablosu (Bolumler tablosuna bagimli)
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

-- 4. Firmalar tablosu (bagimliligi yok)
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

-- 5. Stajlar tablosu (Ogrenciler, Firmalar ve Danismanlar tablolarina bagimli)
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

-- 6. StajGunlukleri tablosu (Stajlar tablosuna bagimli)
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
