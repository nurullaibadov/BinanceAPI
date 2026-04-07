# ASP.NET Core Onion Architecture + Binance API

## Kurulum
1. Bu klasörü Visual Studio'da Solution olarak açın.
2. Projeler arası referansları verin:
   - Infrastructure -> Core
   - Application -> Core
   - API -> Application, Infrastructure
3. Gerekli NuGet paketlerini yükleyin:
   - Microsoft.EntityFrameworkCore.SqlServer
   - Microsoft.EntityFrameworkCore.Tools
   - BCrypt.Net-Next
   - Microsoft.AspNetCore.Authentication.JwtBearer

## Çalıştırma
1. Package Manager Console'da Update-Database komutunu çalıştırın.
2. Projeyi başlatın (Swagger açılacaktır).

## Test Kullanıcıları
- Admin: admin / admin123
- API Key testi için veritabanındaki Users tablosuna kendi Binance API keylerinizi girmelisiniz.
