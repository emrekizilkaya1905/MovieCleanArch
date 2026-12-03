# MovieApi.Services — Mevcut NLayer dosyalarını taşıma

Amaç yeni bir yapı tasarlamak değil, Movie NLayer projesindeki dosyaları uygun katmanlara taşımaktır. Mevcut sınıf adları, metot imzaları, klasör düzeni ve davranışlar korunacak. Bu belge taşıma planıdır; kod dosyaları bu düzenleme sırasında taşınmadı.

Kaynak: MovieApi.Api çözümündeki MovieApi.Services ve MovieApi.Repository projeleri.
Hedef: MovieCleanArch çözümündeki MovieApi.Services projesi.

## 1. MovieApi.Services içinden taşınacaklar

| Mevcut dosya veya klasör | MovieApi.Services içindeki yeri |
| --- | --- |
| ServiceResult.cs | ServiceResult.cs |
| Movies klasörü ve içindeki dosyalar | Movies klasörü, aynı alt klasörlerle |
| Actors klasörü ve içindeki dosyalar | Actors klasörü, aynı alt klasörlerle |
| Reviews klasörü ve içindeki dosyalar | Reviews klasörü, aynı alt klasörlerle |
| Extensions/ServiceExtension.cs | Extensions/ServiceExtension.cs |

Movies içindeki DTO, validator, mapping, IMovieService ve MovieService dosyaları aynı isimlerle kalacak.
Actors içindeki Create, Update ve AddToMovie klasörleri korunacak.
Reviews içindeki Create klasörü ve diğer dosyalar korunacak.

Kullanıcının mevcut Contracts/Persistence yerleşimi korunuyor; ilave klasör oluşturulmadı. Result.cs, ErrorType.cs, query sınıfları veya ISeedDataService oluşturulmayacak.

## 2. MovieApi.Repository içinden taşınacak interface'ler

| Mevcut dosya | MovieApi.Services içindeki yeri |
| --- | --- |
| IGenericRepository.cs | Contracts/Persistence/IGenericRepository.cs |
| IUnitWork.cs | Contracts/Persistence/IUnitWork.cs |
| Movies/IMovieRepository.cs | Contracts/Persistence/IMovieRepository.cs |

Bunlar Application'ın kullandığı sözleşmelerdir. GenericRepository, MovieRepository ve UnitOfWork implementasyonları MovieApi.Data'a taşınacak.

IGenericRepository imzalarını değiştirme:

```csharp
Task<bool> AnyAsync(TId id);
IQueryable<T> GetAll();
IQueryable<T> Where(Expression<Func<T, bool>> predicate);
ValueTask<T?> GetByIdAsync(TId id);
ValueTask AddAsync(T entity);
void Update(T entity);
void Delete(T entity);
```

Generic kısıtlar ve BaseEntity tipi korunur; BaseEntity için MovieApi.Core.Common kullanılır.

IMovieRepository içindeki GetWithActorsAsync korunacak. Yeni GetFilteredAsync, GetAllAsync veya repository GetDetailsAsync metotları eklenmeyecek.

IUnitWork adı değişmeyecek. IUnitOfWork olarak yeniden adlandırılmayacak; SaveChangesAsync aynı kalacak.

## 3. ServiceResult ve service davranışları

ServiceResult.cs mevcut içeriğiyle taşınacak:

- ServiceResult ve ServiceResult<T>.
- Data, ErrorMessages, IsSuccess, IsFail ve Status.
- Generic sonuçtaki UrlAsCreated.
- Success, SuccessAsCreated ve Fail metotları.

HttpStatusCode ve oluşturulan kaydın URL bilgisi bu taşıma adımında korunacak. Controller dönüşlerini yeni bir Result modeline göre yeniden yazmayacağız.

Service metotları da korunacak:

- MovieService: listeleme, filtreleme, tek film, detay projection, oluşturma, güncelleme, silme.
- ActorService: listeleme, tek oyuncu, oluşturma, güncelleme ve rol ile filme bağlama.
- ReviewService: filme göre yorum listeleme, yorum oluşturma ve silme.

Select, Where, ToListAsync ve FirstOrDefaultAsync çağrıları mevcut service dosyalarında kalacak. Sorguları başka sınıflara taşıma.

## 4. Namespace düzeltmeleri

| Eski kullanım | Yeni kullanım |
| --- | --- |
| MovieApi.Services | MovieApi.Services |
| MovieApi.Services.Movies | MovieApi.Services.Movies |
| MovieApi.Services.Actors | MovieApi.Services.Actors |
| MovieApi.Services.Reviews | MovieApi.Services.Reviews |
| MovieApi.Services.Extensions | MovieApi.Services.Extensions |
| Repository entity namespace'leri | MovieApi.Core.Entities |
| BaseEntity namespace'i | MovieApi.Core.Common |
| IGenericRepository ve IUnitWork | MovieApi.Services.Contracts.Persistence |
| IMovieRepository | MovieApi.Services.Contracts.Persistence |

Create, Update ve AddToMovie namespace son ekleri korunacak. Aynı eski using satırı farklı dosyalarda farklı tipe hizmet edebilir; sadece toplu metin değiştirmek yerine kullanılan tipe göre düzelt.

Mapping profillerindeki entity tipleri Domain'den gelecek. MovieActors gibi ignore edilen navigation alanlarını koru.

## 5. Referanslar ve paketler

MovieApi.Services → MovieApi.Core proje referansı mevcut. MovieApi.Data veya API proje referansı ekleme. Application, Persistence implementasyonlarını değil taşınan interface'leri kullanacak.

Mevcut kodu değiştirmeden derlemek için:

- AutoMapper paketini kaynak projeyle uyumlu sürümde ekle.
- FluentValidation.AspNetCore paketini mevcut otomatik doğrulama kaydını korumak için kaynak projeyle uyumlu sürümde ekle.
- Microsoft.EntityFrameworkCore paketini mevcut ToListAsync/FirstOrDefaultAsync çağrıları için Persistence EF sürümüyle eşleştirerek ekle.
- Kaynak projede transitif gelen DI/validation bağımlılıklarının yeni projede de erişilebilir olduğunu derlemede kontrol et.

SQL Server sağlayıcısı, AppDbContext ve EF configuration dosyaları Persistence'ta kalacak. API'nin mevcut ServiceExtension.AddServices çağrısında yalnızca yeni namespace kullanılacak; AddApplication diye yeni bir metot oluşturulmayacak.

Bu tercih mevcut kodu en az değişiklikle katmanlara ayırır. Application'daki EF Core ve HTTP bağımlılıkları korunacağı için framework'ten tamamen bağımsız, daha katı bir Clean Architecture ayrımı değildir. Bu aşamada amaç bu bağımlılıkları yeniden tasarlamak değil, istenen dosya taşımasını tamamlamaktır.

## 6. Application'a taşınmayacaklar

| Dosyalar | Hedef katman |
| --- | --- |
| BaseEntity ve Movie, MovieDetail, Actor, Review, MovieActor entity'leri | MovieApi.Core — tamamlandı |
| GenericRepository, MovieRepository ve UnitOfWork | MovieApi.Data |
| AppDbContext ve configuration dosyaları | MovieApi.Data |
| RepositoryExtensions ve migration dosyaları | MovieApi.Data; migration yolu ayrıca kontrol edilecek |
| Controller'lar ve CustomBaseController | MovieApi.API |
| SeedDataExtensions, Program.cs, appsettings ve Swagger ayarları | MovieApi.API |

Seed için yeni bir interface veya service oluşturulmayacak. Mevcut SeedDataExtensions içindeki namespace ve DbContext erişimi yeni projeye göre uyarlanacak.

## 7. Yapılacaklar

- [x] MovieApi.Services class library projesini oluştur.
- [x] MovieApi.Core proje referansını ekle.
- [x] Kullanılmayan varsayılan Class1.cs dosyasını kaldır.
- [x] Mevcut ServiceResult.cs dosyasını taşı.
- [x] Movies klasörünü alt klasörleri ve mevcut dosyalarıyla taşı.
- [x] Actors klasörünü alt klasörleri ve mevcut dosyalarıyla taşı.
- [x] Reviews klasörünü alt klasörleri ve mevcut dosyalarıyla taşı.
- [x] Extensions/ServiceExtension.cs dosyasını taşı.
- [x] IGenericRepository.cs ve IUnitWork.cs dosyalarını Contracts/Persistence içine taşı.
- [x] IMovieRepository.cs dosyasını Contracts/Persistence içine taşı.
- [x] Namespace ve using ifadelerini MovieApi.Services ve MovieApi.Core tiplerine göre düzelt.
- [x] Mevcut kodun gerektirdiği paketleri ekle; EF sürümlerini eşleştir.
- [x] Sınıf adları, metot imzaları ve sorgu davranışlarının korunduğunu kontrol et.
- [x] MovieApi.Services'ın Persistence veya API proje referansı taşımadığını doğrula.
- [x] MovieApi.Services projesini derle.
- [ ] Diğer katmanlar taşındığında DI, mapping ve endpoint davranışlarını kontrol et.

NLayer sürümünün korunması için kaynak dosyalar oradan silinmeden yeni çözümdeki hedef katmanlara kopyalanabilir. Bu işlem yeni sınıflar tasarlamak değil, mevcut dosyaların yeni çözümde doğru yere yerleştirilmesidir.

