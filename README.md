# NetCoreAI Project 01 - API Demo

Bu proje, **ASP.NET Core Web API** kullanarak MongoDB üzerinde müşteri kayıtlarını (Customer) yöneten basit bir **CRUD API** örneğidir.  
Amaç, modern .NET uygulamalarında **MongoDB ile temel veri işlemlerini** göstermektir.  

## 🛠️ Kullanılan Teknolojiler
- ASP.NET Core 6 / 7 (Web API)
- MongoDB (NoSQL veritabanı)
- Swagger (API dokümantasyonu için)
- Dependency Injection & Options Pattern

## 📂 Proje Yapısı
- `Entities/Customer.cs` → MongoDB Customer modeli  
- `Services/MongoDbService.cs` → MongoDB CRUD işlemleri için servis  
- `Program.cs` → API yapılandırması (Mongo ayarları, Swagger, middleware)  

## ⚙️ Kurulum ve Çalıştırma
1. Projeyi klonla:
   git clone https://github.com/kullaniciadiniz/NetCoreAI_Project_01_ApiDemo.git
   cd NetCoreAI_Project_01_ApiDemo
appsettings.json içerisine MongoDB bağlantı bilgilerini ekle:


"MongoSettings": {
  "ConnectionString": "mongodb://localhost:27017",
  "Database": "CustomerDb"
}
Uygulamayı çalıştır:
dotnet run
Swagger arayüzünden API’yi test et:

https://localhost:5001/swagger

✨ Özellikler
✔️ MongoDB üzerinde müşteri ekleme

✔️ Tüm müşterileri listeleme

✔️ Id’ye göre müşteri getirme

✔️ Müşteri güncelleme

✔️ Müşteri silme

✔️ Swagger UI ile kolay test