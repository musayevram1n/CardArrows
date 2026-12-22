# Card Arrows: oyun dizayn sənədi (GDD)

Versiya 0.1 · 21 dekabr 2026 · İş adı: **Card Arrows** (yekun ad buraxılışdan əvvəl seçiləcək)

Bu sənəd oyun haqqında razılaşdırılmış bütün qərarları bir yerdə saxlayır. Claude Code-da Unity layihəsinə başlayanda ilk iş olaraq bu faylı layihənin kök qovluğuna `GDD.md` adı ilə qoyun və Claude Code-a "əvvəlcə GDD.md-ni oxu" deyin.

Brauzer prototipi: `docs/prototype/index.html` (brauzerdə açın, "4A · Kart oxları" bölməsi). Onlayn versiya: https://claude.ai/artifact/FZGCxtgmkVrLwnWUgUStyH

---

## 1. Qısa təsvir

**Card Arrows** solitaire (TriPeaks) ilə ox tapmacasının (Arrows) birləşməsidir. Masada açıq kartlar düzülüb və hər kartın üzərində ox var. Kartı götürmək üçün iki şərt ödənməlidir:

1. **Oxun yolu açıq olmalıdır:** oxun göstərdiyi istiqamətdə lövhənin kənarına qədər başqa kart olmamalıdır.
2. **Rəqəm uyğun olmalıdır:** kart masa kartından bir vahid böyük və ya kiçik olmalıdır (K ilə A qonşudur).

Məqsəd: masadakı bütün kartları götürmək.

| Parametr | Qərar |
|---|---|
| Platforma | Əvvəlcə iOS (iPhone, iPad), sonra Android |
| Mühərrik | Unity 6 LTS, 2D |
| Ekran | Yalnız portret |
| İnternet | Lazım deyil (reklam olmadan da işləyir) |
| Hesab | Yoxdur, qeydiyyat yoxdur |
| Hədəf auditoriya | 25–65 yaş, solitaire və puzzle oyunçuları |
| Fərqləndirici xüsusiyyət | Kartın "açıq" olması örtülməməyə yox, oxun yoluna bağlıdır. App Store və Google Play-də bu birləşmə tapılmadı. |

---

## 2. Əsas oyun qaydaları

### 2.1 Lövhə
- Kartlar düzbucaqlı şəbəkədə yerləşir (məsələn, 5 sütun × 6 sıra). Bəzi xanalar boşdur.
- Hər kartın rəqəmi (A, 2–10, J, Q, K), rəngi (♠ ♥ ♦ ♣) və bir oxu (↑ → ↓ ←) var.
- Rəng (suit) oyun qaydasına təsir etmir, yalnız görünüş üçündür.
- **Hər kart (rəqəm + rəng) səviyyədə ən çox bir dəfə olur**, adi kart dəstindəki kimi: lövhə, başlanğıc masa kartı, koloda və ədalətli kolodanın gətirdiyi kartlar birlikdə. Ona görə bir rəqəm səviyyədə ən çox 4 dəfə görünür.
- Lövhədə 12 və daha çox kart olan səviyyədə ən azı 8 fərqli rəqəm olur (rəqəmlər geniş yayılır).

### 2.2 Masa kartı və koloda
- Ekranın yuxarısında **masa kartı** (foundation) var.
- Yanında **koloda** (stock): sayı məhduddur. Toxunanda növbəti kart masa kartı olur.
- **Ədalətli koloda** (oyunçu bunu görmür, kart adi çəkiş kimi gəlir):
  - Oyunçu **ilişəndə** (götürülə bilən kart yoxdur) kolodadan gələn kart gizli şəkildə elə seçilir ki, yolu açıq kartlardan biri ilə ±1 uyğun gəlsin (K↔A daxil).
  - **Adi səviyyələrdə** bu hər ilişmədə işləyir; **çətin səviyyələrdə** (hər 5-ci) yalnız lövhədə 3 və daha az kart qalanda.
  - Lövhədə **1–2 kart** qalanda növbəti çəkiş həmişə uyğun gəlir (ilişmə olmasa da, çətin səviyyədə də).
  - Oyunçu ilişməyəndə koloda generatorun qurduğu kimi qalır.
  - Kolodanın əsl kartı artıq açıq kartlardan birinə uyğundursa, o dəyişdirilmir; ona görə generatorun planlanmış həlli pozulmur.
  - Seçim sabitdir: "Geri al"dan sonra yenidən çəkəndə eyni kart gəlir.
  - Gətirilən kart səviyyədə hələ olmayan rəqəm + rəng olur (bax: 2.1).

### 2.3 Hərəkət
Oyunçu lövhədəki karta toxunur:
- **Yol açıq + rəqəm uyğun:** kart uçub masa kartının üstünə düşür və yeni masa kartı olur.
- **Yol bağlı:** kart titrəyir, yolu kəsən kart qırmızı yanır, **1 can itirilir**.
- **Yol açıq, rəqəm uyğun deyil:** kart titrəyir, can itirilmir, qısa mesaj göstərilir.

### 2.4 Canlar
- Hər səviyyədə **3 can** var. Can yalnız yolu bağlı karta toxunanda itirilir.
- **1–3-cü səviyyələrdə (öyrətmə) can itirilmir:** kart yenə titrəyir, yolu kəsən kart qırmızı yanır, izah göstərilir, amma can və ulduz itmir.
- **Ümumi enerji sistemi YOXDUR** ("30 dəqiqə gözlə" tipli). Oyunçu istədiyi qədər oynaya bilər.

### 2.5 Qələbə və uduzma
- **Qələbə:** lövhədə kart qalmayıb.
- **Uduzma:** canlar bitib **və ya** koloda boşdur və heç bir hərəkət yoxdur.
- Uduzanda "davam et" təklifi göstərilir (bax: 6.3).

### 2.6 Ulduzlar
- 3 ulduz: heç bir can itirilməyib.
- 2 ulduz: 1 can itirilib.
- 1 ulduz: 2 can itirilib və ya "davam et" istifadə olunub.

### 2.7 Vizual köməklər
- Götürülə bilən kartların çərçivəsi incə sarı işıqla yanır (ayarlarda söndürmək olar, "çətin rejim" kimi).

---

## 3. Səviyyə generatoru

### 3.1 Əsas prinsip
Hər səviyyə **həmişə həll oluna bilən** şəkildə yaradılır. Generator əvvəlcə "ideal həll ardıcıllığını" qurur, sonra kartları bu ardıcıllığın **tərsinə** yerləşdirir.

### 3.2 Alqoritm (prototipdə işləyir və 200/200 testdən keçib)
1. **Rəqəm ardıcıllığı:**
   - Başlanğıc masa kartı təsadüfi seçilir.
   - Kartlar "seriyalar" şəklində qurulur: hər seriya 4–7 kartdır, hər addım ±1 (K↔A keçidi var).
   - Seriya daxilində istiqamət əsasən eyni qalır (25% ehtimalla dəyişir) ki, rəqəmlər müxtəlif olsun.
   - Seriya bitəndə növbəti seriyanın başlanğıcı kolodaya yazılır.
   - Kolodaya əlavə olaraq ehtiyat kartlar qoyulur (çətinlikdən asılı olaraq 1–4).
2. **Yerləşdirmə (tərs sıra ilə):**
   - Son götürüləcək kartdan başlayaraq hər kart üçün boş xana və istiqamət seçilir.
   - Şərt: həmin istiqamətdəki yolda **artıq yerləşdirilmiş kart olmamalıdır** (yəni ondan sonra götürüləcək kartlar).
   - Uyğun variant yoxdursa, generasiya yenidən başlayır.
3. **Yoxlama:** həll ardıcıllığı simulyasiya ilə yoxlanılır.

### 3.3 Determinizm
- Hər səviyyə nömrəsi sabit **seed** ilə yaradılır, ona görə bütün oyunçular eyni səviyyəni görür.
- Öz PRNG-mizdən istifadə edirik (məsələn, mulberry32 və ya xorshift). `UnityEngine.Random` və `System.Random` istifadə edilmir, çünki platformalar arasında nəticə fərqlənə bilər.
- **Buraxılış səviyyələri əvvəlcədən yaradılır** və `levels.json` faylı kimi oyuna qoşulur. Bu, hər səviyyəni əvvəlcədən yoxlamağa və çətinliyə görə sıralamağa imkan verir.
- Fayl: `Assets/Resources/levels.json`. Unity menyusu **CardArrows → Bake levels.json** onu yaradır və hər səviyyəni yoxlayır. Generator və ya çətinlik parametrləri dəyişəndə yenidən işə salınmalıdır, əks halda oyun köhnə səviyyələri göstərir.

### 3.4 Çətinlik balı
Generator hər səviyyə üçün bal hesablayır:
- **Dar keçid sayı:** hər addımda neçə düzgün hərəkət var (az olsa, çətindir).
- **Tələ sayı:** götürülə bilən, amma sonra çıxılmaz vəziyyətə salan kartlar.
- **Ehtiyat kart sayı:** kolodada artıq kart.
- **Asılılıq dərinliyi:** bir kartı açmaq üçün əvvəlcə neçə kart götürülməlidir.

Bu bal ilə səviyyələr çətinlik əyrisinə uyğun düzülür (bax: 4).

---

## 4. Çətinlik

### 4.1 Çətinliyə təsir edən parametrlər
| Parametr | Asan | Çətin |
|---|---|---|
| Lövhə | 4×5 | 6×7 |
| Kart sayı | 8–12 | 26–32 |
| Seriya uzunluğu | 6–8 | 3–5 |
| Ehtiyat kolodada | 3–4 | 0–1 |
| Tələ sıxlığı | aşağı | yüksək |

### 4.2 Əyri ("mişar dişi")
- Ümumi istiqamət yavaş-yavaş çətinləşir.
- **Hər 5-ci səviyyə "Çətin"** işarəlidir (qırmızı nişan, 2× sikkə).
- Çətin səviyyədən sonrakı səviyyə asan olur.

| Səviyyələr | Lövhə | Kart | Qeyd |
|---|---|---|---|
| 1–3 | 4×5 | 8–10 | Öyrətmə. İstisna: 1-ci səviyyə 6 kart (bax: 9); 2-ci 8, 3-cü 10 kart |
| 4–20 | 5×6 | 12–18 | |
| 21–60 | 5×6 | 18–22 | |
| 61–120 | 5×7 | 20–24 | Üzü aşağı kartlar (41-dən) |
| 121–200 | 6×7 | 22–28 | Buzlu kartlar (101-dən) |
| 201–300 | 6×7 | 26–32 | Hamısı qarışıq |

### 4.3 Xüsusi kart növləri (tədricən açılır)
| Kart | Qayda | Nə vaxt |
|---|---|---|
| **Üzü aşağı** | Yolu açılana qədər rəqəmi görünmür | 41-ci səviyyə (v1.0) |
| **Buzlu** | Birinci toxunuş buzu qırır, ikinci götürür (yolu açıq olmalıdır) | 101-ci səviyyə (v1.0) |
| **Kilidli + açar** | Əvvəlcə lövhədən açar kartı götürülməlidir | v1.1 yeniləməsi |
| **İki oxlu** | Oyunçu iki istiqamətdən birini seçir | v1.2 yeniləməsi |

Hər yeni növ ilk dəfə çıxanda qısa izahlı ekran göstərilir.

### 4.4 Buraxılışdan sonra
- Analitikada (bax: 10) hər səviyyənin qələbə faizinə baxılır.
- Qələbə faizi 40%-dən aşağı olan adi səviyyələr asanlaşdırılır, 95%-dən yuxarı olanlar çətinləşdirilir.

---

## 5. Meta-oyun: səyahət xəritəsi

### 5.1 Struktur
- Oyunçu dünya üzrə səyahət edir. **Hər şəhər 20 səviyyədir.**
- Buraxılışda **15 şəhər = 300 səviyyə.**
- Şəhər bitəndə "Səyahət albomu"na həmin şəhərin açıqcası (postcard) əlavə olunur.

### 5.2 Görünüş (razılaşma: klassik masa + şəhər teması)
- Oyun ekranı həmişə klassik kart masasıdır.
- Hər şəhərdə **masanın rəngi və arxa fon** dəyişir (məsələn, Bakı: tünd göy, Paris: bordo, Tokio: albalı çəhrayı).
- Kartlar həmişə eyni klassik dizayndadır, çünki oxunaqlılıq vacibdir.

### 5.3 Şəhər siyahısı (v1.0)
Bakı, İstanbul, Roma, Paris, London, Amsterdam, Barselona, Qahirə, Dubay, Mumbay, Banqkok, Tokio, Sidney, Rio-de-Janeyro, Nyu-York.

### 5.4 Xəritə ekranı
- Şaquli sürüşən yol, üzərində səviyyə dairələri.
- Keçilmiş səviyyələrdə ulduzlar görünür.
- Çətin səviyyələr qırmızı nişanla işarələnir.

---

## 6. Kömək vasitələri və iqtisadiyyat

### 6.1 Valyuta: sikkə
| Mənbə | Miqdar |
|---|---|
| Başlanğıc (yeni oyunçu) | 200 |
| Qələbə | 10 + 5 × ulduz (çətin səviyyədə 2×). Tam mükafat yalnız səviyyə **ilk dəfə** udulanda verilir; təkrar oyunda yalnız yeni qazanılan ulduzlara görə fərq verilir (məsələn, 1 ulduzdan 3 ulduza: +10). |
| Gündəlik tapmaca | 50 (seriya bonusu ilə) |
| Mükafatlı reklam: qələbədə "ikiqat al" | qazancın 2 qatı |
| Şəhər tamamlandı | 100 |

### 6.2 Kömək vasitələri
| Vasitə | Nə edir | Açılır | Pulsuz verilir | Qiymət |
|---|---|---|---|---|
| **İpucu** | Götürülə bilən və səviyyəni həll oluna bilən saxlayan kartı göstərir (həlledici hesablayır) | 5-ci səviyyə | 3 | 60 sikkə |
| **Joker** | Masa kartını istənilən rəqəmlə uyğunlaşan joker ilə əvəz edir | 10-cu səviyyə | 2 | 90 sikkə |
| **Geri al** | Son hərəkəti ləğv edir (itirilmiş canı qaytarmır) | 15-ci səviyyə | 3 | 40 sikkə |

- **İpucu** ədalətli kolodanı nəzərə alır (bax: 2.2). Ədalətli koloda oyunçunu xilas edə bilirsə, ipucu "qələbə yolu yoxdur" demir, "Çək" düyməsini göstərir.
- **Pulsuz ipucu:** işıqlandırma açıqdırsa və cəmi **bir** mümkün hərəkət varsa (götürülə bilən kart və ya "Çək"), ipucu onu göstərir və sayı/sikkə xərclənmir.
- "Qələbə yolu yoxdur" mesajı yalnız açılmış vasitələrin adını çəkir: "Geri al" hələ açılmayıbsa (15-ci səviyyədən əvvəl) mesaj "Qələbə yolu yoxdur. Yenidən başla." olur.

Rəqəmlər ilkindir, test zamanı tənzimlənəcək.

### 6.3 Uduzanda "davam et"
| Cəhd | Seçim | Nəticə |
|---|---|---|
| 1-ci | Reklam izlə **və ya** 120 sikkə | +1 can **və ya** kolodaya +3 kart (hansı lazımdırsa) |
| 2-ci | Yalnız 240 sikkə | Eyni |
| Daha sonra | — | Səviyyə yenidən başlayır |

### 6.4 Prinsip
- Qələbəni birbaşa satmırıq. Hər səviyyə köməksiz də həll oluna bilər.
- Oyunçu heç vaxt "sikkə al" ekranına məcbur edilmir.

---

## 7. Gəlir modeli

### 7.1 Reklamlar
| Növ | Qayda |
|---|---|
| **Səviyyələr arası (interstitial)** | 9-cu səviyyədən başlayır. Hər 2 qələbədən sonra, aralarında ən azı 90 saniyə. Uduzandan sonra və sessiyanın ilk 3 dəqiqəsində göstərilmir. |
| **Mükafatlı (rewarded)** | Yalnız könüllü: davam et, sikkəni ikiqat al, pulsuz ipucu (gündə 3 dəfə). |
| **Banner** | Yoxdur. |

### 7.2 Pullu alışlar
| Məhsul | Məzmun |
|---|---|
| **Reklamı sil** (birdəfəlik) | Interstitial reklamları silir. Mükafatlı reklamlar könüllü olaraq qalır. |
| **Sikkə paketləri** | Kiçik, orta, böyük |
| **Başlanğıc paketi** | Reklamı sil + sikkə + kömək vasitələri endirimlə. Bir dəfə, 15-ci səviyyədən sonra təklif olunur, 48 saat keçərlidir. |

Qiymətlər buraxılışdan əvvəl rəqiblərə baxılaraq təyin ediləcək (orientir: solitaire oyunlarında paketlər əsasən 1,99–9,99 $ arasındadır).

### 7.3 Texniki
- Reklam: **Google AdMob** (Unity plugin). Sonra lazım olsa, mediasiya əlavə olunur.
- Alışlar: **Unity IAP**. Apple Small Business Program-a mütləq qoşulmaq lazımdır (komissiya 15%).
- Ayarlarda "Alışları bərpa et" düyməsi (Apple tələbidir).

---

## 8. Gündəlik tapmaca
- Hər gün bütün oyunçular üçün eyni tapmaca (seed = tarix).
- Çətinlik: orta.
- Mükafat: 50 sikkə. Ardıcıl günlər üçün seriya: 3-cü gün +25, 7-ci gün +100 və kömək vasitəsi.
- Təqvim ekranı: həll olunmuş günlər işarələnir. Keçmiş 7 günü reklamla açıb həll etmək olar.
- Gündəlik tapmaca 7-ci səviyyədən sonra açılır.

---

## 9. İlk açılış və öyrətmə
- **Yeni oyunçu** oyunu açanda menyu görmür, **dərhal 1-ci səviyyə başlayır**. Uzun giriş yoxdur. Qayıdan oyunçu (1-ci səviyyəni artıq udub) ana ekranı görür.
- **1-ci səviyyə** (6 kart, rəqəmlər bir düz ardıcıllıqdır, koloda lazım deyil): əl işarəsi götürülə bilən karta işarə edir. Mətn: "Kartın oxu açıq yola baxanda onu götürə bilərsən."
- **2-ci səviyyə** (8 kart): rəqəm qaydası öyrədilir. Mətn: "Masa kartından bir vahid böyük və ya kiçik kart götür."
- **3-cü səviyyə** (10 kart, koloda mütləq lazımdır): koloda öyrədilir. Götürülə bilən kart varsa əsas qayda mətni göstərilir; "Hərəkət yoxdursa, kolodadan kart çək." mətni və "Çək" düyməsinə işarə edən əl yalnız götürülə bilən kart olmayanda çıxır.
- Əl işarəsi kartın aşağı-sağ küncünə işarə edir (ox və rəqəm görünür qalır) və ekrandan çıxmır.
- Səhv toxunuşun izahı 2 saniyədən sonra yox olur, öyrətmə mətni geri qayıdır.
- Hər kömək vasitəsi açılanda qısa göstəriş və pulsuz ədədlər verilir.
- Mətnlər qısadır, bir cümlə. Mümkün olan yerdə göstərmə mətndən üstündür.

---

## 10. Analitika
- **GameAnalytics** (pulsuz, Unity SDK var, oyunlar üçün hazırlanıb).
- Şəxsi məlumat toplanmır, yalnız anonim oyun hadisələri.

| Hadisə | Parametrlər |
|---|---|
| `level_start` | səviyyə, cəhd nömrəsi |
| `level_complete` | səviyyə, ulduz, müddət, itirilmiş can, istifadə olunan köməklər |
| `level_fail` | səviyyə, səbəb (can / hərəkət yoxdur), qalan kart sayı |
| `booster_used` | növ, səviyyə |
| `continue_offer` | qəbul edildi / rədd edildi, ödəniş növü |
| `ad_shown` | növ, yer |
| `iap_purchase` | məhsul |
| `daily_complete` | tarix, seriya |

Əsas izlənən göstəricilər: 1-ci, 7-ci, 30-cu gün qayıdışı (retention), səviyyə üzrə qələbə faizi, oyunçuların oyunu tərk etdiyi səviyyələr.

---

## 11. Səs, musiqi, vibrasiya
- **Musiqi:** sakit, fon üçün, şəhər temasına uyğun (lisenziyasız və ya pulsuz lisenziyalı).
- **Səslər:** kart götürmə, səhv (yumşaq), seriya (rəqəm ardıcıllığı uzandıqca səs tonu yüksəlir), qələbə, ulduzlar, sikkə.
- **Vibrasiya:** iOS haptic: kart götürmədə yüngül, səhvdə orta, qələbədə uğur nümunəsi.
- Ayarlarda hər üçü ayrıca söndürülür.

---

## 12. Dillər
**v1.0 (11 dil):** ingilis (əsas), alman, fransız, ispan, portuqal (Braziliya), italyan, rus, türk, yapon, koreya, Azərbaycan.

- Oyundakı mətnlər bir lüğət faylında saxlanılır (açar → tərcümə).
- Dil cihazın dilinə görə avtomatik seçilir, ayarlarda dəyişmək olar.
- App Store səhifəsi (təsvir, açar sözlər, ekran görüntülərindəki yazılar) hər dil üçün ayrıca hazırlanır.
- Sonrakı yeniləmələr üçün namizədlər: indoneziya, rumın, polyak, holland, Çin.

---

## 13. Ayarlar, gizlilik, Apple tələbləri
- **Ayarlar ekranı:** musiqi, səslər, vibrasiya, götürülə bilən kartların işıqlanması, dil, alışları bərpa et, gizlilik siyasəti, istifadə şərtləri, versiya nömrəsi.
- **Gizlilik siyasəti:** GitHub Pages-də (pulsuz), App Store Connect-də linki göstərilir.
- **ATT (izləmə icazəsi):** ilk reklamdan əvvəl, təxminən 8-ci səviyyədən sonra. Əvvəlcə öz izah ekranımız göstərilir, sonra Apple-ın sistem sorğusu.
- **Yaş reytinqi:** hədəf 4+. Reklam şəbəkəsinin tələbinə görə dəyişə bilər.
- **App Privacy (Apple forması):** reklam identifikatoru, istifadə məlumatları, diaqnostika (AdMob və GameAnalytics səbəbindən).
- Uşaqlara yönəlik deyil (Kids kateqoriyası seçilmir).

---

## 14. Ekranlar
1. **Yükləmə** (qısa, loqo)
2. **Xəritə** (əsas ekran): səviyyə yolu, sikkə, gündəlik tapmaca düyməsi, ayarlar, mağaza
3. **Oyun:** yuxarıda canlar, səviyyə nömrəsi, fasilə. Ortada lövhə. Aşağıda masa kartı, koloda, kömək vasitələri.
   - Lövhə yuxarı və aşağı panellər arasındakı bütün yeri tutur. Kartlar sütun/sıra sayına görə mümkün qədər böyükdür, nisbəti həmişə 2:3, aralarında kiçik boşluq.
   - Bütün ekranlar və pop-up-lar təhlükəsiz zonanın (safe area: kəsik, home indicator) içindədir.
   - **Menyu / Yenidən başla** səviyyənin ortasında təsdiq soruşur: "Səviyyədən çıxırsan? İrəliləyiş itəcək." (Bəli / Xeyr). Hələ heç bir hərəkət edilməyibsə (kart götürülməyib, çəkilməyib, joker işlənməyib, can itməyib) soruşmadan çıxır.
4. **Qələbə:** ulduzlar, sikkə, "ikiqat al" (reklam), "Növbəti"
5. **Uduzma:** "davam et" təklifi, "Yenidən başla", "Lövhədə N kart qaldı"
6. **Fasilə:** davam et, yenidən başla, ayarlar, xəritəyə qayıt
7. **Mağaza:** sikkə paketləri, reklamı sil, başlanğıc paketi
8. **Gündəlik tapmaca təqvimi**
9. **Səyahət albomu**
10. **Ayarlar**
11. **Yeni kart növü və ya kömək vasitəsi açıldı** (pop-up)

---

## 15. Texniki arxitektura (Claude Code üçün)

### 15.1 Əsas qaydalar
- **Unity 6 LTS**, 2D, URP 2D və ya Built-in, portret.
- **Oyun məntiqi təmiz C#-dadır** (MonoBehaviour yoxdur): `Board`, `Card`, `GameState`, `MoveValidator`, `LevelGenerator`, `Solver`, `Prng`. Bu, Unity-siz unit test yazmağa imkan verir (EditMode testləri).
- Görünüş qatı (MonoBehaviour) yalnız məntiqi çağırır və nəticəni göstərir.
- Səhnələr minimaldır: bir `Main` səhnəsi və UI panelləri. Səhnəyə əl ilə çox obyekt qoymaq əvəzinə obyektlər koddan yaradılır, beləliklə Unity redaktorunda az əl işi qalır.
- UI: **uGUI** (Canvas). Ekran ölçüsünə uyğunlaşma: Canvas Scaler, referans 1080×1920, Safe Area nəzərə alınır.

### 15.2 Qovluq strukturu (təklif)
```
Assets/
  Scripts/
    Core/        (Card, Board, GameState, MoveValidator, Prng)
    Generation/  (LevelGenerator, Solver, DifficultyScorer)
    Meta/        (Progress, Economy, DailyPuzzle, Boosters)
    UI/          (ekran kontrollerləri)
    Services/    (Ads, IAP, Analytics, Audio, Haptics, Localization, Save)
  Resources/ və ya StreamingAssets/
    levels.json
    localization/*.json
  Art/  Audio/  Prefabs/
Tests/EditMode/
Tools/LevelBaker/   (səviyyələri əvvəlcədən yaradan alət, Editor skripti)
```

### 15.3 Yaddaş
- Oyunçunun irəliləyişi JSON faylında, `Application.persistentDataPath` qovluğunda saxlanılır: səviyyə, ulduzlar, sikkə, kömək vasitələri, gündəlik seriya, ayarlar.
- Saxlama hər səviyyədən sonra və tətbiq fona keçəndə edilir.

### 15.4 Servislər interfeys arxasında
- `IAdsService`, `IIapService`, `IAnalyticsService`: test zamanı və redaktorda "saxta" (mock) versiyaları işləyir. Real SDK-lar sonuncu mərhələdə qoşulur.

### 15.5 Yığma və test (Mac olmadan)
- Kod GitHub-da saxlanılır (açıq repo).
- **GitHub Actions:** GameCI ilə Linux-da Unity iOS Xcode layihəsini çıxarır, macOS-da imzasız `.ipa` yığır.
- **AltStore:** `.ipa` Windows-dakı AltServer ilə telefona yüklənir (pulsuz Apple ID, 7 gün).
- **Son buraxılış:** borc alınan Mac-də Xcode ilə imzalanıb App Store Connect-ə göndərilir.
- **Bundle ID:** `com.<ad>.cardarrows` (sonra dəyişdirilə bilməz, diqqətlə seçin).

---

## 16. Mərhələlər

| Mərhələ | Məzmun | Hazır sayılır, əgər |
|---|---|---|
| **M0** | Unity layihəsi, GitHub, GitHub Actions, AltStore ilə telefonda test | Boş layihə telefonda açılır |
| **M1** | Əsas oyun: lövhə, qaydalar, canlar, koloda, generator, qələbə və uduzma | Prototipdəki oyun telefonda işləyir |
| **M2** | `levels.json`, xəritə, şəhərlər, ulduzlar, yaddaş | 300 səviyyə ardıcıl oynanılır |
| **M3** | Kömək vasitələri, sikkə, "davam et", öyrətmə | Bütün köməklər işləyir |
| **M4** | Xüsusi kartlar (üzü aşağı, buzlu), gündəlik tapmaca | |
| **M5** | Səs, musiqi, vibrasiya, ayarlar, 11 dil | |
| **M6** | AdMob, Unity IAP, GameAnalytics, ATT, gizlilik siyasəti | Test reklamları və test alışları işləyir |
| **M7** | Cilalama: animasiyalar, effektlər, ikon, App Store materialları | |
| **M8** | Mac-də yığma, TestFlight, App Store-a göndərmə | Apple təsdiqlədi |

---

## 17. App Store səhifəsi
- **Ad:** "Card Arrows" + açıqlayıcı alt sözlər (məsələn, "Card Arrows: Solitaire Puzzle"). Yekun ad açar söz araşdırmasından sonra seçiləcək.
- **İkon:** ChatGPT və ya Gemini ilə hazırlanır (Claude prompt verəcək). Tək, aydın simvol: üzərində ox olan kart. Yazı olmayacaq.
- **Ekran görüntüləri (6 ədəd):**
  1. Əsas oyun + "Kartları düzgün ardıcıllıqla çıxar"
  2. Qayda: ox + rəqəm
  3. Səyahət xəritəsi
  4. Çətin səviyyə
  5. Gündəlik tapmaca
  6. Şəhər temaları
- **Açar sözlər** hər dil üçün ayrıca: solitaire, tripeaks, arrow, puzzle, card, logic, brain və s.
- **Tanıtım videosu (App Preview):** 15–30 saniyəlik oyun görüntüsü, sonra əlavə olunacaq.

---

## 18. Marketinq (büdcəsiz başlanğıc)
1. **ASO (mağaza optimallaşdırması):** düzgün ad, açar sözlər, 11 dildə ekran görüntüləri. Əsas pulsuz kanal budur.
2. **Qısa videolar:** TikTok, Instagram Reels, YouTube Shorts üçün oyun klipləri ("bunu həll edə bilərsən?" formatı). Hər həftə 3–5 klip.
3. **Apple-a təqdimat:** App Store Connect-dəki "Featuring Nominations" forması ilə Apple redaktorlarına oyun haqqında məlumat göndərmək.
4. **Tanışlar və icmalar:** ilk 50–100 oyunçu, rəy və reytinq üçün.
5. **İsteğe bağlı:** Apple Search Ads-da kiçik test (50–100 $). Məcburi deyil, yalnız ilk nəticələr yaxşı olsa.

---

## 19. Buraxılışdan sonrakı plan
| Versiya | Vaxt | Məzmun |
|---|---|---|
| **v1.1** | Buraxılışdan 3–4 həftə sonra | Kilidli + açar kartlar, 5 yeni şəhər (+100 səviyyə), analitikaya görə çətinlik düzəlişləri |
| **v1.2** | +4 həftə | İki oxlu kartlar, həftəlik tədbir (xüsusi səviyyələr, mükafat), +100 səviyyə |
| **v1.3** | +4 həftə | Android versiyası, yeni dillər |
| **Daimi** | Hər ay | +100 səviyyə, mövsümi temalar (yeni il, yay) |

---

## 20. Açıq suallar (sonra qərar veriləcək)
- Yekun oyun adı və Bundle ID.
- Pullu alışların dəqiq qiymətləri.
- Musiqi mənbəyi (pulsuz kitabxana və ya AI musiqi aləti).
- Sikkə və kömək vasitələrinin qiymətləri: test oyunçularının nəticəsinə görə tənzimlənəcək.
