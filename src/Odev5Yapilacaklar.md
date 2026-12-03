# Övning 5 — Movie API Yapılacaklar

Bu plan, mevcut MovieCleanArch uygulamasını Övning 5 gereksinimlerine uyarlamak içindir. Çalışan kodlar taşınacak ve gerekli yerler güncellenecek; CQRS, Queries veya yeni bir Result tasarımı eklenmeyecek. Mevcut ServiceResult korunabilir. Kutular, bu ödev kapsamındaki değişiklikler doğrulandıkça işaretlenecek.

## 1. Hedef proje yapısı

Proje adları MovieApi.* düzenine güncellendi. MovieApi.Core ödevdeki Core, MovieApi.Services Services, MovieApi.Data Data görevini üstlenecek. Yeni projeler MovieApi.Service.Contracts ve MovieApi.Presentation olacak. Namespace, solution yolları ve proje referansları yeni adlara uyarlandı.

| Hedef proje | İçeriği | Mevcut kaynak |
| --- | --- | --- |
| MovieApi.API | Program.cs, appsettings, launchSettings, pipeline ve DI başlangıcı | MovieApi.API |
| MovieApi.Presentation | Controllers ve CustomBaseController | MovieApi.API/Controllers |
| MovieApi.Services | Service implementasyonları, ServiceManager, validator ve mapping profilleri | MovieApi.Services |
| MovieApi.Service.Contracts | IMovieService, IActorService, IReviewService, IServiceManager | MovieApi.Services |
| MovieApi.Core | Entities, DTOs, repository interface'leri, IUnitOfWork, ServiceResult ve sayfalama modelleri | MovieApi.Core ve MovieApi.Services |
| MovieApi.Data | DbContext, EF configuration, repository, UnitOfWork, migration ve seed | MovieApi.Data ve API seed kodu |

Ödevin ilk bölümünde mapping Data katmanında, sonraki bölümünde Services katmanında belirtilmiş. Bu planda request/response mapping profilleri Services içinde tutulur; EF configuration dosyaları Data içinde kalır.

- [x] Mevcut dosyaları koruyarak altı projeyi MovieApi.* düzeninde adlandır; Contracts ve Presentation class library projelerini solution içinde bulundur.
- [x] Entity dosyaları MovieApi.Core/Entities, BaseEntity dosyası MovieApi.Core/Common içinde bulunuyor; yeniden taşımaya gerek yok.
- [x] DTO dosyalarını MovieApi.Core/DTOs içine taşı; mevcut Create/Update gruplamasını koru.
- [x] Repository interface'lerini ve mevcut IUnitWork'ü MovieApi.Core/DomainContracts içine taşı.
- [x] ServiceResult ve ServiceResult<T> dosyalarını ortak erişim için Core içine taşı.
- [x] Service interface'lerini Service.Contracts projesine taşı.
- [x] Service, validator ve mapping dosyalarını Services projesine taşı.
- [x] Veritabanı dosyalarını Data projesine taşı; mevcut migration geçmişini koru.
- [x] Controller'ları ve CustomBaseController'ı Presentation projesine taşı.
- [x] Seed kodunu Data katmanına taşı; API başlangıcından çağrılabilir hale getir.
- [x] Namespace, using ve NuGet referanslarını yeni konumlara göre düzelt.

### Proje referansları

- [ ] Core dış katmanlara referans vermesin.
- [ ] Service.Contracts → Core referansını ekle.
- [ ] Services → Core ve Service.Contracts referanslarını ekle.
- [ ] Data → Core referansını ekle.
- [ ] Presentation → Service.Contracts ve Core referanslarını ekle.
- [ ] API → Presentation, Services ve Data referanslarını ekle; DI kayıtlarını burada birleştir.
- [ ] Presentation için MVC framework referansını ve controller keşfini kontrol et; gerekirse AddApplicationPart kullan.
- [ ] Circular dependency oluşmadığını ve solution'ın derlendiğini doğrula.

## 2. Repository ve UnitOfWork

Bizde IUnitWork yalnızca SaveChangesAsync sağlar ve servisler repository'leri ayrı alır. Ödev repository'lerin de UnitOfWork üzerinden sunulmasını istiyor. Mevcut generic repository kullanılabilir.

- [ ] IUnitWork adını ödevle uyumlu IUnitOfWork olarak düzenle ve tüm kullanımlarını güncelle.
- [ ] IUnitOfWork içine Movies, Actors ve Reviews repository property'lerini ekle.
- [ ] Genre işlemleri için gerekli repository sözleşmesini ve erişimini ekle.
- [ ] Eksik özel repository interface ve implementasyonlarını oluştur; gereksiz metot ekleme.
- [ ] UnitOfWork property'lerinin aynı scoped DbContext ile çalışmasını sağla.
- [ ] SaveChangesAsync metodunu koru veya CompleteAsync olarak yeniden adlandır; tek tutarlı kayıt noktası kullan.
- [ ] Servislerin repository'lere IUnitOfWork üzerinden erişmesini sağla.
- [ ] UnitOfWork, repository ve DbContext yaşam sürelerini scoped olarak kaydet.
- [ ] Services katmanında EF Core sorgu çalıştıran kodları repository metotlarına taşı; EF Core bağımlılığını kaldır.

Scoped seçimi: Bir HTTP isteğinin işlemleri aynı DbContext ve değişiklik takibini paylaşır; farklı istekler aynı context'i paylaşmaz.

## 3. ServiceManager ve controller'lar

- [ ] IServiceManager oluştur; MovieService, ActorService ve ReviewService property'lerini tanımla.
- [ ] ServiceManager implementasyonunu oluştur; servisleri constructor üzerinden al.
- [ ] IServiceManager ve servisleri DI'a kaydet.
- [x] Controller constructor'larını yalnızca IServiceManager alacak şekilde güncelle.
- [x] Controller'larda DbContext, repository, UnitOfWork ve AutoMapper kullanımı bırakma.
- [ ] Mevcut endpoint route'larını ve başarılı yanıt davranışlarını koru.
- [ ] Swagger/OpenAPI'nin Presentation içindeki endpoint'leri gösterdiğini doğrula.

## 4. Paging ve metadata

- [ ] Ortak query modeli oluştur: page varsayılan 1, pageSize varsayılan 10.
- [ ] pageSize 100'ü aşınca 100'e sınırla; bu durum için 400 döndürme.
- [ ] page veya pageSize sıfır/negatif olduğunda tutarlı doğrulama uygula; örneğin 400 ProblemDetails.
- [x] Controller'da query modelini [FromQuery] ile al.
- [ ] PagedResult<T> oluştur: items, totalItems, currentPage, totalPages, pageSize.
- [ ] Filtrelenmiş toplam kayıt sayısını sayfalama uygulanmadan hesapla.
- [ ] Sorguda kararlı sıralamadan sonra Skip/Take uygula; tüm kayıtları belleğe çekme.
- [ ] Film, oyuncu ve filme ait yorum listeleri dahil tüm liste endpoint'lerine uygula.
- [ ] Mevcut genre/year/actor filtrelerini sayfalama ile birlikte çalıştır.
- [ ] Varsayılan, pageSize=110, boş sonuç ve son sayfa senaryolarını doğrula.

Doğru query örneği: /api/movies?pageSize=20&page=3. Ödevde iki soru işareti kullanılan örnek yazım hatasıdır.

## 5. Genre normalizasyonu

- [ ] Genre entity'sini oluştur: Id, Name ve Movies navigation property.
- [ ] Movie.Genre string alanını GenreId ve Genre navigation property ile değiştir.
- [ ] Bir genre → çok film ilişkisini Fluent API ile tanımla.
- [ ] DbSet ve gerekli repository metotlarını ekle.
- [ ] Create/Update DTO'larını mevcut genre kimliği alacak şekilde güncelle.
- [ ] Response DTO ve mapping'lerde genre bilgisini uygun biçimde göster.
- [ ] Var olmayan GenreId için açıklayıcı ProblemDetails üret.
- [ ] Documentary dahil örnek genre kayıtlarını seed'e ekle.
- [ ] Mevcut film genre değerlerini yeni tabloya aktaracak veri koruyan migration hazırla; filmleri silme.
- [ ] Seed ve genre filtresini yeni ilişkiye göre güncelle.
- [ ] Migration'ı incele, uygula ve mevcut film ilişkilerini doğrula.

## 6. İş kuralları

Kuralları service katmanında uygula. Oluşturma, güncelleme ve PATCH işlemlerinde ilgili kuralların atlanmamasını sağla.

- [ ] Film başına en fazla 10 yorum kuralını uygula.
- [ ] 20 yıldan eski filmlerde en fazla 5 yorum kuralını uygula; Year alanıyla yaş sınırını açıkça tanımla.
- [ ] Aynı oyuncunun aynı filme yeniden eklenmesini engelleyen mevcut kontrolü koru ve test et.
- [ ] Budget negatif olamasın.
- [ ] Documentary filminde oyuncu sayısı 10'u aşamasın.
- [ ] Documentary filminde bütçe 1.000.000'u aşamasın.
- [ ] Genre Documentary olarak değiştirilirken mevcut oyuncu sayısı ve bütçeyi de kontrol et.
- [ ] Aynı isimde ikinci film oluşmasını engelle; Trim ve büyük/küçük harf politikasını tutarlı uygula.
- [ ] Güncellemede filmin kendi kaydını isim çakışması kontrolünden çıkar.
- [ ] Reddedilen işlemlerin veritabanında değişiklik bırakmadığını doğrula.

İsteğe bağlı ek görev: Her 10 dakikada yaş sınırına giren filmleri kontrol eden, fazla yorumların en eskilerini kaldıran background service. Yorumlarda tarih bilgisi yoksa bu işlem için eklenmesi gerekir.

## 7. Movie ve MovieDetails için PATCH

- [ ] Movie ve MovieDetails alanlarını birlikte taşıyan patch DTO tasarla.
- [ ] Kullanılan .NET sürümüne uygun JsonPatchDocument desteğini yapılandır.
- [ ] PATCH /api/movies/{id} endpoint'ini ekle.
- [ ] application/json-patch+json request formatını destekle.
- [ ] Entity yerine DTO kopyası üzerinde patch uygula; Id ve ilişki koleksiyonları gibi alanları düzenlemeye açma.
- [ ] Hatalı operation/path durumlarında ProblemDetails döndür.
- [ ] Patch sonrası DTO doğrulamasını ve tüm ilgili iş kurallarını çalıştır.
- [ ] MovieDetails yoksa oluşturma veya hata davranışını açıkça belirle.
- [ ] Film ve detay değişikliklerini aynı işlemde kaydet; hata durumunda kısmi kayıt oluşmasın.
- [ ] Tek istekte film başlığı ve detay bütçesinin güncellendiğini doğrula.

## 8. Hata yanıtları

ServiceResult korunabilir. CustomBaseController hatalı sonucu ProblemDetails'e çevirir; servisler HTTP controller metotlarını çağırmaz.

- [ ] ServiceResult hatalarını CustomBaseController içinde ProblemDetails'e dönüştür.
- [ ] Otomatik request validation yanıtlarını ValidationProblemDetails ile tutarlı tut.
- [ ] Bulunamayan kaynaklar için 404, geçersiz istek/iş kuralı için uygun 400 yanıtını doğrula.
- [ ] Desteklenmeyen Accept türü için 406 content negotiation davranışını yapılandır ve test et.
- [ ] Desteklenmeyen request Content-Type durumunu 415 olarak ayır.
- [ ] Beklenmeyen hataları merkezi handler ile ele al; istemciye iç hata ayrıntılarını sızdırma.
- [ ] Mevcut 201/Location ve gövdesiz 204 davranışlarını koru.

## 9. Testler ve son kontrol

- [ ] Service katmanı için en az 3 bağımsız unit test yaz.
- [ ] Örnek test: Var olmayan genre ile film oluşturma reddedilir ve kaydedilmez.
- [ ] Örnek test: Yorum sınırına ulaşmış filme yeni yorum eklenmez.
- [ ] Örnek test: Aynı oyuncu aynı filme tekrar eklenmez.
- [ ] Documentary, duplicate title, negatif bütçe ve PATCH kuralları için ek anlamlı testler ekle.
- [ ] Swagger/Postman ile mevcut CRUD, actor bağlama, paging, PATCH ve ProblemDetails yanıtlarını kontrol et.
- [ ] Seed'i iki kez çalıştır; kayıtların çoğalmadığını ve gerçek rol değerlerinin korunmasını doğrula.
- [ ] Tüm solution'ı derle ve testleri çalıştır.
- [ ] README'yi yeni katmanlar, çalıştırma, migration ve endpoint örnekleriyle güncelle.
- [ ] Önceki mimariyle farkları, katmanların avantajlarını ve gerçek projede kullanımını kısa bir reflection bölümünde anlat.

## Önerilen uygulama sırası

1. Dosyaları hedef katmanlara taşı ve derle.
2. UnitOfWork ve ServiceManager geçişini tamamla; eski endpoint'leri doğrula.
3. ProblemDetails dönüşümünü ve sayfalamayı ekle.
4. Genre dönüşümü, veri koruyan migration ve seed güncellemesini yap.
5. İş kurallarını ve PATCH işlemini tamamla.
6. Testleri ve README'yi tamamla.

Bu belge bir uygulama planıdır; kutuların boş olması mevcut CRUD veya migration'ın çalışmadığı anlamına gelmez. Kullanıcı mevcut veritabanı migration'ını uyguladığını ve uygulamanın çalıştığını bildirmiştir.
### Katman taşıma doğrulaması

- Altı proje derlendi: 0 hata, 0 uyarı.
- Movies, Actors ve Reviews endpoint'lerinde boş request için 400 validation yanıtı doğrulandı.
- Migration dosyalarının içerikleri taşıma sırasında değiştirilmedi.
- Seed artık Data katmanındaki IServiceProvider extension metodudur; API app.Services.SeedData() çağrısını kullanır.
- IUnitWork adı korundu; repository property'leri ve ServiceManager sonraki adımların kapsamındadır.
