# 🧩 Product Ekleme ve Listeleme Projesi

Bu proje, kullanıcıların ürün ekleyip listeleyebildiği *.NET 8 Backend API* ve *Next.js 14 Frontend* içeren bir uygulamadır.  
Amaç, backend–frontend entegrasyonunu, katmanlı mimariyi ve modern web geliştirme pratiklerini göstermektir.

---

## ⚙️ Teknolojiler

### Backend (.NET)
- ASP.NET Core 8 Web API  
- Entity Framework Core (SQL Server)  
- Katmanlı Mimari (Controller → Service → Repository)  
- Swagger UI (API dokümantasyonu)  
- CORS, async/await, DTO yapısı  

### Frontend (Next.js)
- Next.js 14 (App Router)
- TypeScript
- TailwindCSS
- Fetch API ile backend entegrasyonu
- .env.local üzerinden yapılandırma (12 Factor App ilkesi)

----------------

##===>> Backend Kurulumu
Terminal üzerinda aşağıdaki komutları girelim 
cd backend
dotnet restore
dotnet ef database update
dotnet run

http://localhost:7240/swagger/index.html  
Yukarıdaki linki tarayıcıda açarak backend'i çalıştırmış oluruz

-------

##===>> Frontend Kurulumu
Yeni terminal açıp aşağıdaki komutları girelim

cd frontend
npm install
npm run dev

Frontend aşağıdaki link üzerinden tarayıcıdan açabiliriz
http://localhost:3000
