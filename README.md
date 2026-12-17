# Staj Takip Sistemi (Veritabanı II Projesi)

Tarsus Üniversitesi Bilgisayar Programcılığı **Veritabanı II** dersi kapsamında geliştirilen, **SQL Server (T-SQL)** ve **C# (.NET 8 Windows Forms)** tabanlı Staj Takip Uygulaması.

## Özellikler
- **İlişkisel Veritabanı (`StajTakipDB`):** 6 ana tablo (`Bolumler`, `Danismanlar`, `Ogrenciler`, `Firmalar`, `Stajlar`, `StajGunlukleri`) + `StajLog` log tablosu.
- **Veritabanı Düzeyinde İş Kuralları:**
  - En az 28 gün staj süresi (`CHECK`)
  - Öğrenci başına tek aktif staj (`Filtered Unique Index`)
  - Eşzamanlı başvurularda kontenjan kilidi (`UPDLOCK, HOLDLOCK`) ve `TRANSACTION`
  - `sp_StajBasvurusuOlustur`, `sp_StajDurumGuncelle`, `sp_StajListele` prosedürleri
  - Çok satırlı `UPDATE` destekli `trg_Stajlar_DurumLog` trigger'ı
- **Masaüstü Arayüz (`StajTakipUygulama`):**
  - `Microsoft.Data.SqlClient` ve `App.config` üzerinden parametreli veri erişim katmanı (`Data\Db.cs`)
  - 3 sekmeli yapı: *Stajlar*, *Yeni Başvuru*, *Rapor ve Log*

## Ekran Görüntüleri
![Stajlar Sekmesi](screenshots/s1_tumu.png)
![Yeni Başvuru Sekmesi](screenshots/s2_basvuru.png)
![Rapor ve Log Sekmesi](screenshots/s8_rapor.png)

## Kurulum ve Çalıştırma
1. `StajTakipDB_Kurulum.sql` dosyasını SSMS üzerinde çalıştırarak `StajTakipDB` veritabanını oluşturun.
2. `StajTakipUygulama.slnx` dosyasını Visual Studio 2022 ile açın.
3. Gerekirse `StajTakipUygulama/App.config` içindeki `Server=(localdb)\MSSQLLocalDB` bilgisini kendi SQL Server örneğinize göre güncelleyin.
4. **F5** ile uygulamayı başlatın.
