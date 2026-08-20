# 🛒 Ürün Satış ve Stok Takip Sistemi

C# Windows Forms ve MS SQL Server kullanılarak geliştirilmiş, arka uç (backend) veritabanı mimarisi ve CRUD operasyonları üzerine kurgulanmış temel bir satış yönetim simülasyonudur.

## 🚀 Teknolojiler
* **Dil:** C#
* **Veritabanı:** MS SQL Server
* **Arayüz:** Windows Forms
* **Veri Erişimi:** ADO.NET (System.Data.SqlClient)

## ⚙️ Temel Özellikler
* Ürün, Müşteri, Kategori ve Personel bazlı CRUD (Ekle, Sil, Güncelle, Listele) işlemleri.
* Kritik stok seviyesi takibi ve anlık veri analizi.
* İlişkisel (relational) veritabanı tasarımı.

## 🛠️ Kurulum ve Çalıştırma
Projeyi kendi bilgisayarınızda hatasız çalıştırmak için aşağıdaki adımları izleyin:

1. Projeyi bilgisayarınıza indirin veya klonlayın (`git clone`).
2. Proje klasörünün içinde yer alan `.sql` (veritabanı yedeği) dosyasını **SQL Server Management Studio (SSMS)** üzerinden çalıştırarak tabloları ve örnek verileri kendi sunucunuza aktarın.
3. C# projesi içerisindeki `SqlConnection` (Bağlantı Adresi) dizesini kendi SQL Server adınıza göre güncelleyin.
4. Visual Studio üzerinden projeyi başlatın (F5).
