# MovieApi.Core — Klasörler ve yapılacaklar

Bu rehber mevcut MovieCleanArch solution'ındaki MovieApi.Core projesi içindir. Common ve Entities klasörleri ile altı sınıf oluşturuldu. Namespace ve bağımlılık kontrolleri tamamlandı; Domain projesi başarıyla derlendi.

Domain, uygulamanın temel varlıklarını tanımlar. Movie, Actor ve aralarındaki bağlantı burada bulunur. Veritabanına nasıl kaydedileceklerini Persistence katmanı belirler.

## 1. Oluşturacağın klasör yapısı

MovieApi.Core projesinin içine yalnızca Common ve Entities klasörlerini ekle:

```text
MovieApi.Core/
├── Common/
│   └── BaseEntity.cs
├── Entities/
│   ├── Movie.cs
│   ├── MovieDetail.cs
│   ├── Actor.cs
│   ├── Review.cs
│   └── MovieActor.cs
└── MovieApi.Core.csproj
```

Visual Studio'da MovieApi.Core → Add → New Folder ile klasörleri, ilgili klasörde Add → Class ile dosyaları oluşturabilirsin. Class1.cs varsayılan örnek dosyadır; kaldırılabilir.

## 2. Common/BaseEntity.cs

Namespace: MovieApi.Core.Common

Ortak Id alanını tanımlar:

```csharp
namespace MovieApi.Core.Common;

public class BaseEntity<TId>
{
    public TId Id { get; set; } = default!;
}
```

Movie, Actor, Review ve MovieDetail sınıfları BaseEntity<int> üzerinden türeyecek. Bu sınıflarda yeniden Id yazma.

MovieActor bu sınıftan türemeyecek; onun anahtarı MovieId ve ActorId birleşimi olacak.

## 3. Entities/Movie.cs

Namespace: MovieApi.Core.Entities

BaseEntity<int> üzerinden türet. Common namespace'ini using ile ekle.

| Alan | Tip | Anlamı |
| --- | --- | --- |
| Title | string | Film adı |
| Year | int | Çıkış yılı |
| Genre | string | Tür; bu aşamada ayrı Genre entity'si yok |
| Duration | int | Dakika cinsinden süre |
| Details | MovieDetail? | Filmin isteğe bağlı detay kaydı |
| Reviews | List<Review> | Filmin yorumları |
| Actors | List<Actor> | Oyunculara doğrudan erişim |
| MovieActors | List<MovieActor> | Oyuncu bağlantıları ve rol bilgileri |

Actors ve MovieActors aynı ilişkiye iki farklı erişim yoludur. Persistence'ta UsingEntity<MovieActor> ile aynı bağlantıya eşlenecek; ikinci bir Actor kaydı veya ikinci bir bağlantı tablosu oluşturulmayacak.

## 4. Entities/MovieDetail.cs

BaseEntity<int> üzerinden türet.

| Alan | Tip | Anlamı |
| --- | --- | --- |
| MovieId | int | Bağlı olduğu film |
| Synopsis | string | Kısa açıklama |
| Language | string | Dil |
| Budget | decimal | Bütçe |
| Movie | Movie | Film navigation property'si |

Bir film en fazla bir MovieDetail kaydına sahip olacak. MovieId üzerindeki tekillik ve bire bir ilişki Persistence configuration'ında tanımlanacak.

## 5. Entities/Actor.cs

BaseEntity<int> üzerinden türet.

| Alan | Tip | Anlamı |
| --- | --- | --- |
| Name | string | Oyuncu adı |
| BirthYear | int | Doğum yılı |
| Movies | List<Movie> | Oynadığı filmlere doğrudan erişim |
| MovieActors | List<MovieActor> | Film bağlantıları ve film başına rol |

Role alanını Actor'a ekleme. Aynı oyuncu farklı filmlerde farklı karakterleri oynayabilir.

## 6. Entities/Review.cs

BaseEntity<int> üzerinden türet.

| Alan | Tip | Anlamı |
| --- | --- | --- |
| MovieId | int | Yorumun ait olduğu film |
| ReviewerName | string | Yorumlayan kişinin adı |
| Comment | string | Yorum metni |
| Rating | int | 1–5 arası puan |
| Movie | Movie | Film navigation property'si |

Rating int olarak kalacak. İstek için 1–5 kontrolü Application validator'ında, veritabanı check constraint'i Persistence configuration'ında olacak. Sadece int property tanımlamak aralık kuralını otomatik uygulamaz.

## 7. Entities/MovieActor.cs

BaseEntity'den türetme ve ayrı Id alanı ekleme.

| Alan | Tip | Anlamı |
| --- | --- | --- |
| MovieId | int | Bağlanan film |
| ActorId | int | Bağlanan oyuncu |
| Role | string | Oyuncunun bu filmdeki rolü |
| Movie | Movie | Film navigation property'si |
| Actor | Actor | Oyuncu navigation property'si |

Örnek: The Matrix → Keanu Reeves → Neo.

MovieId + ActorId birleşik anahtarı Persistence'ta HasKey ile tanımlanacak. Domain sınıfında iki property bulunması tek başına birleşik anahtar tanımlamaz.

## 8. Başlangıç değerleri ve namespace

- Entities altındaki bütün sınıflar MovieApi.Core.Entities namespace'ini kullansın.
- BaseEntity kullanan sınıflara using MovieApi.Core.Common ekle.
- Metinleri string.Empty ile başlat.
- Koleksiyonları boş listeyle başlat: `public List<Review> Reviews { get; set; } = [];`.
- Zorunlu reference navigation alanları mevcut yaklaşımımızda default! ile başlayabilir.
- Movie.Details nullable kalsın; film detay kaydı olmadan oluşturulabilir.

`default!`, C# nullable uyarısını bastırır; ilişkili kaydı oluşturmaz veya veritabanında zorunluluk sağlamaz. Bu ilişkilerin eşleştirmesi Persistence'ta yapılacak.

## 9. Domain'e koymayacağın dosyalar

| Dosya / yapı | Gideceği proje |
| --- | --- |
| AppDbContext | MovieApi.Data |
| MovieConfiguration ve diğer configuration'lar | MovieApi.Data |
| GenericRepository, MovieRepository, UnitOfWork | MovieApi.Data |
| Migration dosyaları | MovieApi.Data |
| Repository interface'leri ve IUnitOfWork | Bu projede seçtiğimiz düzene göre MovieApi.Services |
| DTO, validator, mapping profile ve service | MovieApi.Services |
| Controller, Swagger ve Program.cs | MovieApi.API |

Bu kapsamda boş Enums, Exceptions, Events veya ValueObjects klasörleri oluşturmana gerek yok. İhtiyaç oluşursa daha sonra eklenebilir.

## 10. Proje referansları

MovieApi.Core başka bir uygulama projesini referans almayacak. EF Core, AutoMapper ve FluentValidation paketleri burada gerekmiyor.

Diğer katmanlar Domain'i kullanacak:

```text
MovieApi.Services → MovieApi.Core
MovieApi.Data → MovieApi.Core
```

Domain içinde MovieApi.Data veya MovieApi.Services using'i görürsen sorumlulukları yeniden kontrol et.

## 11. Yapılacaklar

- [x] MovieApi.Core class library projesini oluştur.
- [x] Varsayılan Class1.cs dosyasını kaldır.
- [x] Common klasörünü oluştur.
- [x] Common/BaseEntity.cs dosyasını oluştur.
- [x] Entities klasörünü oluştur.
- [x] Entities/Movie.cs dosyasını oluştur.
- [x] Entities/MovieDetail.cs dosyasını oluştur.
- [x] Entities/Actor.cs dosyasını oluştur.
- [x] Entities/Review.cs dosyasını oluştur.
- [x] Entities/MovieActor.cs dosyasını oluştur.
- [x] Navigation property'lerini ve boş koleksiyon başlangıçlarını tamamla.
- [x] MovieActor'a ayrıca Id eklenmediğini kontrol et.
- [x] Namespace'leri MovieApi.Core.Common ve MovieApi.Core.Entities olarak düzenle.
- [x] Domain'in başka proje veya EF Core bağımlılığı olmadığını kontrol et.
- [x] MovieApi.Core projesini derle.

Bu adımda migration oluşturulmaz. Önce Domain entity'leri, ardından Application sözleşmeleri ve Persistence configuration/DbContext kurulumu tamamlanır.

