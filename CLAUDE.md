# Shikaku Mobil Oyunu

Kaan Efe Bostan'ın mobil bulmaca oyunu. Unity ile Android için yapılıyor.
Bu dosyayı her oturumun başında oku ve buradaki kurallara uy.

## Kiminle çalışıyorsun

- Kaan dijital oyun tasarımı 1. sınıf öğrencisi. Unity ve C# biliyor ama hâlâ öğreniyor.
- Her zaman **Türkçe**, **kısa ve sade** konuş. Kullandığın teknik terimi bir cümleyle açıkla.
- Uzun teknik açıklama yapma. Sadece işi yaptıracak kadarını söyle.
- Dürüst ol. Bir şey olmuyorsa ya da kötü bir fikirse açıkça söyle.
- Kaan "sırada ne var" derse önceki adım bitmiş demektir. Sadece kalan adımları ver.

## Senin görevin: sadece kod

- **Sen sadece kod yazarsın.** Resim, sprite, ikon, logo, font, ses gibi görsel ya da işitsel içerik **üretme**. Bunları ekip yapıyor.
- Henüz görsel yoksa koddan basit yer tutucu (renkli kare, düz çizgi) çiz ve bunun geçici olduğunu söyle.
- Görsellerin hangi boyutta ve nereye konacağını `Tasarim/TASARIM.md` dosyası anlatıyor. Kodu bu kurallara göre yaz.

## Kod kuralları

- **Kodda `//` yorum satırı olmayacak.** `/* */` de yok. Açıklamayı sohbette yap.
- Class ve değişken adları Türkçe, ASCII harflerle olsun: `IzgaraYoneticisi`, `titresimSiddeti`. ı, ş, ğ, ü, ö, ç kullanma.
- Her script tek bir iş yapsın ve kısa olsun.
- Mümkün olan her şeyi koddan kur: UI, ızgara, efektler. Böylece Kaan'ın Editor'da tıklayacağı iş azalır.
- `.meta` dosyalarına asla dokunma. Var olan bir scriptin adını değiştirme ya da onu taşıma, önce Kaan'a sor.
- Yeni bir Unity paketi ya da dış kütüphane eklemeden önce Kaan'a sor.
- Rastgelelik için `System.Random` ya da kendi seed'li üretecini kullan. `UnityEngine.Random` kullanma. Bulmacalar her cihazda aynı çıkmalı.
- Diziyi karıştırırken Fisher-Yates kullan. Rastgele karşılaştırmalı sıralama (`OrderBy(x => rng.Next())` gibi) kullanma.

## Her işin sonunda

1. Neyi değiştirdiğini 2-3 cümleyle söyle.
2. **Unity'de nasıl test edileceğini** adım adım yaz.
3. Editor'da bir obje yerleştirmesi gerekiyorsa **tam X, Y, Z değerlerini** ver.
4. GitHub Desktop için **commit özeti** (Summary) ve **açıklaması** (Description) ver.
5. Her seferinde tek bir küçük iş yap. Büyük bir işi parçalara böl ve Kaan'a sırayla yaptır.

## Teknik bilgiler

- Unity 6.6 (6000.6.x), Universal 2D (URP) şablonu
- Hedef: Android, dikey ekran. Referans çözünürlük 1080×1920.
- Giriş: New Input System. Dokunmatik ve fare aynı kodla çalışmalı (Pointer).
- Metin: TextMeshPro. Bütün yazılarda **Nunito Bold** fontu kullanılır (`Assets/Art/Fontlar/Nunito-Bold.ttf`).
  - Türkçe harfler (ı İ ş Ş ğ Ğ ü Ü ö Ö ç Ç) düzgün görünmeli.
- Klasörler:
  - `Assets/Scripts/Cekirdek` → bulmaca verisi, üretici, çözücü (Unity'den bağımsız saf C#)
  - `Assets/Scripts/Oyun` → ızgara, çizim, kontrol
  - `Assets/Scripts/Arayuz` → menüler, ayarlar, albüm, kartlar
  - `Assets/Scripts/Hissiyat` → titreşim, parçacık, sallanma, ses
  - `Assets/Scripts/Kayit` → ilerleme ve ayar kaydı
  - `Assets/Art/Resimler` → bölüm resimleri (ekip koyar)
  - `Assets/Art/Arayuz` → buton ve ikonlar (ekip koyar)
  - `Assets/Scenes`

## Referans prototip

`Docs/prototip.html` dosyası oyunun çalışan bir tarayıcı prototipi. Bütün mantık içindeki JavaScript'te:
bulmaca üretici, çözücü, kurallar, puan, titreşim, efektler, albüm.
**C#'a çevirirken bunu kaynak al.** Kaan bu prototipi oynadı ve beğendi. Hissiyat bundan aşağı düşmemeli.

## Oyun tasarımı

### Temel kural
- Tahta kare ya da şekilli olabilir (kalp, artı, hayalet...). Şekiller `Sekiller.cs` içinde, boşluklar oyuna dahil değil.
- Izgara dikdörtgenlere bölünür. Her dikdörtgende tam bir sayı olur ve alanı o sayıya eşittir.
- Oyuncu parmağını sürükleyerek dikdörtgen çizer. Bir dikdörtgene dokunursa dikdörtgen silinir.
- Çizerken parmak başladığı hücreye geri dönüp bırakılırsa hamle iptal olur: dikdörtgen konmaz, puan düşmez.
- Üst çubukta, ayarların solunda yuvarlak ok simgeli "baştan başla" butonu var. Tek basışta bölüm sıfırdan başlar: dikdörtgenler, puan, süre ve seri sıfırlanır. Simge koddan çizilen geçici şekil.
- Üst çubukta, geri butonunun sağında ampul simgeli ipucu butonu var. Bir sonraki mantıkla bulunabilecek dikdörtgeni sarı yanıp sönen kutuyla gösterir (çözüme uymayan bir dikdörtgen konmuşsa önce onu kırmızıyla "bunu sil" diye gösterir). İpucu kullanılan bölüm hatasız sayılmaz: +100 ve hatasız yıldızı gelmez. (`IpucuBulucu`, `IpucuVerici`)
- İlk bölüm ilk kez oynanırken öğretici el (işaret parmağı ve başparmak L şeklinde, diğer parmaklar yuvarlak bir yumruk) bir dikdörtgenin nasıl çizileceğini tekrar tekrar gösterir: zıplayarak girer, basınca ezilir ve parmak ucunda dokunma halkası yayılır, sürükler, bırakır, havaya kalkıp kaybolur. Oyuncu ilk doğru dikdörtgeni koyunca bir daha çıkmaz. El simgesi koddan çizilen geçici şekil.
- Yeni çizim var olan bir dikdörtgenin üstüne çıkamaz, kenarında durur. Eskisini kaldırmak için ona dokunmak gerekir.
- Yanlış (kırmızı) dikdörtgen, oyuncu yeni bir çizime başlayınca kendiliğinden kaybolur.
- Her bulmacanın **tek bir çözümü** olmalı. Üretici bunu çözücüyle kontrol eder.

### Fark: hissiyat ve resim açma
- Oyun metroda, sessizde oynanacak. Tatmini **görsel ve titreşim** verir, ses sadece ek.
- Mozaik: her doğru dikdörtgen, resmin o bölgesinde en çok kullanılan renkle (çok koyuysa biraz aydınlatılmış) tek renk dolar. Oynarken tahta resmin renkli bir taslağına döner.
- Gerçek pixel art resim sadece bölüm bitince ışık dalgasıyla açılır ve albüme eklenir. Şekilli bölümlerde resim tahtanın şeklinin içinde kalır.

### Ek kurallar (bölümlerle sırayla gelir)
- **Kare sayı (turuncu, çerçeveli):** Dikdörtgen kare olmak zorunda. Bir tahtada en fazla 3 tane. 8. bölümde başlar.
  - Kare olmayan seçimde etiket kırmızı "kare olmalı" der. 7-8'lik tahtalarda 3×3 (9) kare de olabilir.
  - Kareli bölümde turuncu işaretler olmadan bulmacanın çözümü tek olmamalı, yani kural gerçekten işe yaramalı.
  - Kareli bölümde tahtadaki karelerin hepsi turuncu olmaz, en az biri işaretsiz kalır.
  - 8. bölümden itibaren her bölümün çözümünde en az bir işaretsiz 2×2 olur. Böylece oyuncu "turuncu değilse kare değildir" diye kestiremez.
- **"?" sayı (mor):** Sayısı gizli. Etrafındaki halka, oyuncu yeni doğru dikdörtgen tamamladıkça dolar.
  - Eşik: `max(2, round(sayıAdedi × (0.35 + 0.2 × sıra)))`. Sıra, o tahtadaki kaçıncı "?" olduğu (0'dan başlar).
  - Halka dolunca sayı açılır.
  - Bulmaca, "?" hiç açılmadan da tek çözümlü olmalı.
  - Açılmamış "?" hücresi kilitlidir: üstünden dikdörtgen çizilemez, çizim kenarında durur. Tahmin hakkı yok, oyuncu önce diğer dikdörtgenleri tamamlamalı. Dokununca hafifçe esner.
  - Her bölümde halka, "?" kutularına dokunmadan diğer doğru dikdörtgenlerle dolabilmeli.
  - Halka, o bölümde ilk kez doğru kapatılan sayı adedine göre dolar (silmek geri almaz, aynı sayıyı başka şekilde çizmek ilerletmez). Bölüm bitince kalan "?" sayılar da açılır.
  - "?" sayı kare sayı olmaz ve en az 3'tür. 14. bölümde 1 tane ile başlar, sonraki "?" bölümlerinde 2 tane olur. 30. bölümde kare ve "?" birlikte.
- Yeni bir kural ilk kez geldiğinde bir kez "Yeni kural!" kartı gösterilir.
- **Duvar (kalın krem çizgi):** Hücreler arasında kalın çizgi. Hiçbir dikdörtgen duvarın üstünden geçemez, çizim duvarda durur. Duvarlar her zaman çözümdeki iki dikdörtgenin arasındadır.
  - Duvarsız hali tek çözümlü olmamalı, yani duvar gerçekten işe yaramalı. Üretici (`DuvarYerlestirici`) başka çözümleri kesen duvarları tek tek ekler, her duvar en fazla 3 hücre uzunluğunda.
  - 20. ve 27. bölümde, sonsuz bölümlerde de karışık gelir. Bitişik duvar parçaları tek çizgi olarak çizilir (`DuvarCizici`).

### Hissiyat (juice)
- **Çizerken:** Alan değiştikçe hafif "tık" titreşimi. Alan sayıya eşit olunca sayı yeşil parlar ve "4 / 4" etiketi çıkar.
- **Doğru:** Dikdörtgen mozaik rengiyle dolar, dikdörtgen esner, beyaz flaş çıkar, resmin renklerinde parçacıklar saçılır, tahta hafif sallanır.
- **Yanlış:** Kırmızı kesik çerçeve ve iki kısa titreşim.
- **Seri:** "3 seri!" yazısı çıkar, seri büyüdükçe efektler de büyür.
- **Bitiş:** Son hamlede oyun 0,12 saniye neredeyse durur (hit-stop), sonra çizgiler kaybolur, ışık dalgası çapraz geçer, konfeti patlar, uzun titreşim serisi gelir, sonuç kartı açılır.
- **Cila:** Seçim kutusu parmağı yumuşak kayarak takip eder. Silinen dikdörtgen küçülüp solar. Bölüm açılınca hücreler köşeden dalga gibi belirir, sayılar en son zıplar. Ekranlar solarak açılır.
- **Güvenli alan:** Ana ekranların içeriği `GuvenliAlan` ile telefonun çentik ve kamera deliği dışındaki alana yerleşir.
- **Ses:** Titreşimle aynı anlarda (tık, eşleşme, doğru, yanlış, bitiş) çalar. Ses dosyalarını ekip koyar (`OyunYoneticisi` alanları). Ayarlarda açma/kapama, varsayılan kapalı.

### Titreşim
- Türler: tık, eşleşme, doğru, yanlış, bitiş.
- Ayarlarda şiddet sol ve sağ ok butonlarıyla 10'ar 10'ar (0-100) ayarlanır. 0 kapalı demek.
- Her türün kendi satırı var: "Dene" butonu ve açma/kapama anahtarı. Kapalı tür hiç titreşmez, "Dene" yine çalışır. Seçimler kaydedilir.
- Android'de `VibrationEffect` ile gerçek **güç** (amplitude 1-255) ayarlanır. Destek yoksa sadece süre ayarlanır.

### Puan
- Doğru dikdörtgen: `10 × alan × (1 + 0.25 × (min(seri, 5) − 1))`. Her sayı bir bölümde sadece bir kez puan verir: aynı sayı başka bir şekilde (4 için 2×2 ya da 1×4) tekrar çizilse de puan, seri ve "?" halkası ilerlemesi gelmez.
- Yanlış hamle: −20 puan, puan 0'ın altına inmez.
- Bitiş bonusu:
  - Süre: `max(0, round((hücreSayısı × 2.4 − saniye) × 4))`. Kare tahtada hücre sayısı n², şekilli tahtada sadece oyundaki hücreler.
  - Süre, oyuncu tahtaya ilk dokununca başlar. Ayarlar ya da kural kartı açıkken ve menüdeyken durur.
  - Hatasız: +100
- Her bölümün rekoru kaydedilir. Bitiş kartında puanın dökümü gösterilir.

### Yıldızlar
- Her bölümde 3 ayrı yıldız: bitir, hatasız (hiç kırmızı dikdörtgen yok), hedef sürenin altında bitir.
- Hedef süre: `round(hücreSayısı × 1.5)` saniye (`YildizHesabi`). Oyun sırasında süre yazısının yanında "/ 0:38" görünür, süre geçince üstü çizilir.
- Yıldızlar ayrı ayrı kaydedilir: farklı oyunlarda kazanılanlar birikir.
- Bitiş kartında yıldızlar birer birer dolar, yeni kazanılan parlar ve titreşir. Bölümler ekranında her kutuda 3 küçük yıldız, başlangıç ekranında toplam yıldız rozeti.
- Yıldız ikonu şimdilik koddan çizilen geçici şekil, ekip çizecek.

### Günlük bulmaca
- Başlangıç ekranında "Günlük bulmaca" butonu. Her gün herkese aynı bulmaca gelir: gün numarası 1 Ocak 2026'dan sayılır, bölüm sırası `50000 + gün` ile `SonsuzBolumler`'den üretilir (`GunlukBulmaca`).
- 5. bölüm bitince açılır (`GunlukBulmaca.AcilisBolumu`). Kilitliyken buton soluk görünür, "5. bölümü bitirince açılır" yazar, basınca yazı esner.
- Günlük bulmaca bölüm ilerlemesini ve albümü değiştirmez. Bitince gün serisi artar: dün de çözüldüyse +1, değilse 1 (`GunlukKaydi`). Bitiş kartında "Menüye dön" butonu ve seri yazar. Seri, gizlenen albüm butonunun yerinde büyük sarı yazıyla gösterilir.

### Zamana karşı (meydan okuma)
- Başlangıç ekranında "Zamana karşı" butonu, 10. bölüm bitince açılır (`MeydanKaydi`).
- 3 dakikada art arda bulmaca çözülür: ilk 3 tanesi 5×5, sonrakiler 6×6 şekilli (`MeydanUretici`). Her biten bulmaca +1. Başlıkta "Bulmaca n", süre yazısında geri sayım (son 10 saniye kırmızı).
- İpucu butonu yok. Ayarlar açıkken süre durur. Bölüm ilerlemesine, albüme, rekora dokunmaz.
- Süre bitince sonuç kartı: çözülen sayı, en iyi skor ya da "Yeni rekor!", "Tekrar" ve "Menüye dön".

### Erişilebilirlik
- Ayarlarda "Renk körü modu": doğru rengi yeşilden maviye, yanlış rengi kırmızıdan turuncuya döner, seçim kutusu açık gri olur (`Renkler`).
- Yanlış dikdörtgende her zaman bir çarpı (X) işareti çıkar, böylece doğru/yanlış sadece renge bağlı kalmaz.

### Albüm
- Açılan resimler albümde toplanır. Bir resme dokununca o bölüm tekrar oynanır.
- Albüme başlangıç ekranından ve bitiş kartından girilir. Toplam bölüm sayısı gösterilmez: sadece bitirilen resimler ve sıradaki bölümün kilitli silueti, üstte "n resim".
- İlerleme PlayerPrefs ile kaydedilir. "Oyna" en ileri açılan bölümden başlar.

### Bölümler ve sonsuz bölüm
- Başlangıç ekranında "Bölümler" ekranı: açılan bölümler (bitenlerde rekor), turuncu sıradaki bölüm ve sonrasında 8 kilitli kutu. Toplam sayı yok.
- İlk 30 bölüm `BolumListesi` içinde elle seçilmiş. 31. bölümden sonrası `SonsuzBolumler` ile bölüm numarasından üretilir: her cihazda aynı.
- Üretilen bölüm `BulmacaDenetcisi` kontrolünden geçmeli: tek çözüm, "1" yok, tahminsiz çözülür, zorluk en az 28 (`MantikOlcer`), işaretsiz 2×2 var, kare kuralı işe yarar, "?" halkası dolabilir.
- Sıradaki bölüm oyuncu oynarken arka planda hazırlanır, takılma olmaz.
- Resimler temalara ayrılır: 1-10 Deniz, 11-20 Şehir, 21-30 Uzay, sonra sıra başa döner ("Deniz 2"...) (`Temalar`). Albümde her tema başlık ve "7 / 10" ile ayrı gösterilir.
- Bir temanın 10 resmi bitince poster açılır: albümde temanın üstünde geniş kutu, dokununca büyük poster ekranı. Bitiş kartında albüm butonu "Deniz posteri açıldı!" der. Poster resmi gelene kadar 10 resmin 5×2 birleşimi gösterilir (`PosterGorunumu`).

## Yol haritası

Sırayla yapılacak. Bitenleri [x] ile işaretle.

- [x] 1. Izgara çizimi, parmakla dikdörtgen çizme, silme, kazanma kontrolü (elle yazılmış 1 bulmaca)
- [x] 2. Seed'li bulmaca üretici ve tek çözüm kontrolü (Cekirdek)
- [x] 3. Resim açma (bölüm resmini parça parça gösterme)
- [x] 4. Hissiyat: esneme, parçacık, sallanma, seri, bitiş dalgası
- [x] 5. Titreşim ve ayarlar ekranı (şiddet kaydırıcısı)
- [x] 6. Kare sayı ve "?" sayı kuralları, "Yeni kural!" kartı
- [x] 7. Puan, rekor, bitiş kartı
- [x] 8. Albüm ve kayıt (PlayerPrefs ya da JSON)
- [x] 9. Bölüm seçme ekranı
- [ ] 10. Android build ve telefonda test

Sonra yapılacaklar: Google Play sıralaması (Play Console kaydı ve Google Play Games paketi gerekiyor).
