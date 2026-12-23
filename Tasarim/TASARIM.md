# Tasarım şablonu

Bu dosya ekibin çizeceği her şeyin listesi ve kuralları.
Kod tarafı bu ölçülere göre yazılıyor. Ölçüyü değiştirmek isterseniz önce kodlayıcıya (Kaan) söyleyin.

## 1. Bölüm resimleri (en önemli iş)

Her bölümün arkasında gizli bir pixel art resim var. Oyuncu doğru dikdörtgen çizdikçe resim parça parça açılır.

### Ölçüler
Her ızgara karesi **16 × 16 piksel**.

| Izgara | Resim boyutu |
|---|---|
| 5 × 5 | 80 × 80 px |
| 6 × 6 | 96 × 96 px |
| 7 × 7 | 112 × 112 px |
| 8 × 8 | 128 × 128 px |

### Şablon nasıl kullanılır (Krita)
1. `sablonlar` klasöründen bölümün boyutundaki `izgara_...png` dosyasını aç. Pembe-şeffaf damalar ızgara karelerini gösterir.
2. Şablon katmanının altına yeni bir katman aç ve resmi oraya çiz.
3. İstersen Krita'nın kendi ızgarasını da aç: Settings → Dockers → Grids and Guides. Aralığı 16 px yap.
4. Bitince **şablon katmanını gizle** ve PNG olarak kaydet.

### Resim kuralları
- **Her kareye bir şey düşsün.** Oyuncu her doğru hamlede resmin bir parçasını açıyor. Açtığı parça tek renk düz bir alansa tatmin olmaz. Yıldız, doku, renk geçişi gibi küçük detaylar serpiştirin.
- **Ana konu tahtaya yayılsın.** Konu ortada küçük kalırsa kenarlardaki parçalar boş görünür.
- **Siluet net olsun.** Resim telefonda küçük görünecek. Uzaktan bakınca ne olduğu anlaşılmalı.
- **Renk sayısı az olsun:** resim başına 8-16 renk. Kenar yumuşatma (anti-aliasing) yok, sadece keskin pikseller.
- **Şekilli bölümlerde (kalp, artı, hayalet...) boşluğa denk gelen yerler hiç görünmez.** Önemli detayları oraya koymayın. Resim boyutu yine kare.
- **Sayılar resmin üstünde duracak.** Resim tamamen açılınca sayılar kaybolur, yani son hali temiz görünür.
- Dosya adı: `resim_tema_isim_5x5.png`. Örnek: `resim_sehir_gece_6x6.png`.
- `ornekler` klasöründeki resimler sadece ölçü ve tarz örneği, yer tutucu.

### Başlangıç paleti (isteğe bağlı)
| Renk | Hex |
|---|---|
| Gece mavisi | #0B1026 |
| Lacivert | #1B2A5A |
| Koyu mor | #2B1D4E |
| Mor | #4A2A6A |
| Erik | #7B3F7A |
| Gül | #C2577A |
| Mercan | #FF8A5B |
| Turuncu | #FFB347 |
| Güneş sarısı | #FFD166 |
| Krem | #F4F1DE |
| Gök mavisi | #8ECAE6 |
| Deniz mavisi | #1F4E79 |
| Koyu yeşil | #386641 |
| Yeşil | #6A994E |
| Açık yeşil | #A7C957 |
| Kahve | #7F5539 |

### Unity'ye koyarken (Kaan yapar)
`Assets/Art/Resimler` klasörüne at. Inspector'da:
- Filter Mode: **Point (no filter)**
- Compression: **None**

## 2. Arayüz renkleri

Prototipte kullanılan renkler. Arayüz çizimleri bunlarla uyumlu olsun.

| Kullanım | Hex |
|---|---|
| Arka plan | #0E1230 |
| Panel | #181E48 |
| Boş kare | #1D2456 |
| Çizgi | #2B3470 |
| Yazı | #EEF0FF |
| Soluk yazı | #9AA3D6 |
| Doğru / onay | #7CF5B0 |
| Puan / seri | #FFCF5C |
| Hata | #FF5D73 |
| Kare sayı | #FF9F43 |
| "?" sayı | #C49BFF |
| Çizim seçimi | #7AA2FF |

## 2b. Tema posterleri

Bir temanın (Deniz, Şehir, Uzay) 10 resmi bitince büyük bir poster açılır.
- Ölçü: **640 × 256 px** (5:2 yatay), pixel art, kenar yumuşatma yok.
- Dosya adı: `poster_tema.png`. Örnek: `poster_deniz.png`.
- Unity: `Assets/Art/Resimler` klasörüne at, Filter Mode Point, Compression None. Kaan `OyunYoneticisi` üzerindeki **Poster Resimleri** listesine sırayla koyar: 0 Deniz, 1 Şehir, 2 Uzay.

## 3. Arayüz parçaları

PNG, şeffaf arka plan. Boyutlar 1080 × 1920 ekrana göre.

| Parça | Boyut | Not |
|---|---|---|
| İkon: albüm | 96 × 96 px | Tek renk, beyaz çiz. Kod renklendirir. |
| İkon: ayarlar | 96 × 96 px | Aynı |
| İkon: geri al | 96 × 96 px | Aynı |
| İkon: baştan | 96 × 96 px | Aynı |
| İkon: ipucu | 96 × 96 px | Aynı |
| İkon: titreşim | 96 × 96 px | Aynı |
| Kilitli resim ("?") | 256 × 256 px | Albümde açılmamış resim yerine |
| Parçacık | 16 × 16 px | Küçük yuvarlak ya da yıldız, beyaz |
| Konfeti | 8 × 16 px | Beyaz, kod renklendirir |

Butonlar ve paneller şimdilik koddan çiziliyor, ayrıca çizim gerekmiyor.

## 4. Mağaza ve uygulama

| Parça | Boyut |
|---|---|
| Uygulama ikonu | 512 × 512 px |
| Google Play öne çıkan görsel | 1024 × 500 px |
| Ekran görüntüleri | Oyundan alınır |

## 5. Yazı tipi

Oyunda **Nunito Bold** kullanılıyor (`Assets/Art/Fontlar/Nunito-Bold.ttf`). Türkçe harflerin hepsi var. Google Fonts'tan ücretsiz indirilir ve ticari kullanıma açıktır.
Prototipteki Fredoka'da `İ ş Ş ğ Ğ` harfleri olmadığı için ondan vazgeçildi.
Başka bir font seçerseniz Türkçe harfleri (ı, ş, ğ, ü, ö, ç, İ) desteklediğinden emin olun.

## 6. Öncelik sırası

1. İlk 10 bölümün resimleri (5×5 ve 6×6 ağırlıklı)
2. Uygulama ikonu
3. Arayüz ikonları
4. Mağaza görselleri
