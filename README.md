# Etüt Takip

C# Windows Forms ve SQL Server ile yaptığım basit bir etüt takip uygulaması. Derse göre öğretmen seçilip etüt oluşturuluyor, sonra oluşturulan etütlere öğrenci atanıyor.

## Özellikler

- Ders seçilince sadece o branştaki öğretmenler listeleniyor
- Tarih ve saat girilerek etüt oluşturma
- Etüt listesinde satıra çift tıklayınca etüt ID'si otomatik geliyor, öğrenci ID'si yazılarak etüt öğrenciye atanıyor
- Yeni öğrenci ekleme (ad, soyad, sınıf)
- Öğrenci listesi ve etüt listesi tablo olarak görüntüleniyor

## Kullanılanlar

- C# / Windows Forms (.NET Framework 4.7.2)
- Microsoft SQL Server
- ADO.NET (SqlConnection, SqlCommand, SqlDataAdapter)
- Stored procedure (etüt listesi için)

## Veritabanı

Veritabanının adı `SayisalEtut.sql`. Tablolar:

| Tablo | Sütunlar |
|---|---|
| TBLDERSLER | DERSID, DERSAD |
| TBLOGRETMEN | OGRTID, AD, SOYAD, BRANSID |
| TBLOGRENCİ | ID, AD, SOYAD, FOTOGRAF, SINIF |
| TBLETUT | ID, DERSID, OGRETMENID, OGERNCIID, TARIH, SAAT, DURUM |

`TBLETUT.ID` otomatik artan (identity). `OGERNCIID` sütunu `TBLOGRENCİ.ID`'ye bağlı.

Etüt listesi `ETUT` prosedürü ile çekiliyor:

```sql
CREATE PROCEDURE ETUT
AS
Select TBLETUT.ID, DERSAD,
(TBLOGRETMEN.AD + ' ' + TBLOGRETMEN.SOYAD) as 'Öğretmen',
(TBLOGRENCİ.AD + ' ' + TBLOGRENCİ.SOYAD) as 'Öğrenci',
TARIH, SAAT, DURUM
From TBLETUT
inner join TBLDERSLER on TBLETUT.DERSID = TBLDERSLER.DERSID
inner join TBLOGRETMEN on TBLETUT.OGRETMENID = TBLOGRETMEN.OGRTID
left join TBLOGRENCİ on TBLETUT.OGERNCIID = TBLOGRENCİ.ID
```

Öğrencisi olmayan etütlerin de listede görünmesi için öğrenci tablosu `left join` ile bağlandı.

## Çalıştırma

1. SQL Server'da `SayisalEtut.sql` veritabanını ve yukarıdaki tabloları oluşturun, `ETUT` prosedürünü çalıştırın.
2. `Form1.cs` içindeki bağlantı cümlesinde `Data Source` kısmını kendi SQL Server adınızla değiştirin.
3. Projeyi Visual Studio ile açıp çalıştırın.
