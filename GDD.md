# Card Arrows: oyun dizayn sənədi (GDD)

Versiya 0.2 · 22 dekabr 2026 · İş adı: **Card Arrows** (yekun ad buraxılışdan əvvəl seçiləcək)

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
- Rəng (suit) kartın götürülə bilməsinə təsir etmir. 11-ci səviyyədən rəng zəncirində əlavə seriya xalı verir (bax: 2.8).
- **Hər kart (rəqəm + rəng) səviyyədə bir dəfə olur**, adi kart dəstindəki kimi: lövhə, başlanğıc masa kartı və koloda birlikdə. Ona görə bir rəqəm ən çox 4 dəfə görünür. Gizli köməyin yeganə istisnası 2.9-dadır.
- Lövhədə 12 və daha çox kart olan səviyyədə ən azı 8 fərqli rəqəm olur (rəqəmlər geniş yayılır).

### 2.2 Masa kartı və koloda
- Ekranın aşağısında **masa kartı** (foundation) var.
- Yanında **koloda** (stock): sayı məhduddur. Toxunanda növbəti kart masa kartı olur.
- 1-ci və 2-ci səviyyədə koloda yoxdur və "Çək" düyməsi görünmür. 3-cü səviyyədə "Çək" yalnız götürülə bilən kart olmayanda işləyir.
- Kolodanın gizli köməyi: bax 2.9.

### 2.3 Hərəkət
Oyunçu lövhədəki karta toxunur:
- **Yol açıq + rəqəm uyğun:** kart uçub masa kartının üstünə düşür və yeni masa kartı olur.
- **Yol bağlı:** kart titrəyir, yolu kəsən kart qırmızı yanır, **1 can itirilir**.
- **Yol açıq, rəqəm uyğun deyil:** kart titrəyir, qısa mesaj göstərilir, **1 can itirilir**.

### 2.4 Canlar
- Hər səviyyədə **3 can** var. Götürülə bilməyən karta hər toxunuş 1 can aparır: yolu bağlı olsa da, yolu açıq olub rəqəmi uyğun gəlməsə də.
- **1–3-cü səviyyələrdə (öyrətmə) can itirilmir:** kart yenə titrəyir, yolu kəsən kart qırmızı yanır, izah göstərilir, amma can itmir (hər iki növ səhvdə).
- **1–3-cü səviyyələrdə heç bir hərəkət səviyyəni udulmaz etmir.**
- **Ümumi enerji sistemi YOXDUR** ("30 dəqiqə gözlə" tipli). Oyunçu istədiyi qədər oynaya bilər.

### 2.5 Qələbə və uduzma
- **Qələbə:** lövhədə kart qalmayıb.
- **Uduzma:** canlar bitib **və ya** koloda boşdur və heç bir hərəkət yoxdur.
- Uduzanda "davam et" təklifi göstərilir (bax: 6.3).

### 2.6 Ulduzlar
- Ulduzlar qələbə anında **kolodada qalan kartların sayına** görə verilir. 1 ulduz = udmaq.
- 2 və 3 ulduz həddi hər paylama üçün botun nəticəsindən hesablanır və `levels.json`-da saxlanılır.
- Əlavə verilən kartlar ("+3 kart", "+2 kart") ulduz üçün sayılmır.
- Koloda olmayan 1–2-ci səviyyələrdə qələbə həmişə 3 ulduzdur.

### 2.7 İşıqlandırma
- Götürülə bilən kartların incə sarı çərçivəsi **yalnız 1–5-ci səviyyələrdədir**. 6-cı səviyyədən yoxdur.
- Ayarlarda bunun açarı yoxdur.

### 2.8 Seriya və rəng zənciri (11-ci səviyyədən)
- **Seriya:** kolodadan çəkmədən ard-arda götürülən kartlar. "Çək" seriyanı sıfırlayır.
- Hər götürülən kart **1 seriya xalı** verir. **Rəng zənciri** xalı artırır: kart masa kartı ilə eyni işarədədirsə (♠♥♦♣) **×2**, yalnız eyni rəngdədirsə (qırmızı/qara) **×1,5**.
- Masa kartının işarəsi yüngülcə parlayır ki, oyunçu zənciri görsün.
- Ekranda zolaq var. Dolanda mükafat verilir: səviyyədə birinci dəfə sikkə, ikinci dəfə pulsuz Joker (bax: 6.1). Hər mükafat hər səviyyədə yalnız bir dəfə alınır ki, eyni səviyyəni təkrarlayıb yığmaq olmasın.
- Zolağın tutumu lövhəyə görədir: (kart sayı + 2) ÷ 2 xal. Botla ölçülüb: oyunların təxminən ¾-ü onu bir dəfə, 1/5-i iki dəfə doldurur.
- Səviyyənin hər iki mükafatı artıq alınıbsa, zolaq göstərilmir. Joker masada olanda zəncir bonusu yoxdur. "Geri al" seriyanı da geri qaytarır.
- 11-ci səviyyədə bir cümləlik izah göstərilir.

### 2.9 Gizli şans (oyunçu bunu görmür)
Kart həmişə adi çəkiş kimi gəlir. Üç qat var:

**Qat 1: kolodanın xarakteri.** Generator hər paylamanın kolodasını ayrı xarakterlə qurur: *səxavətli*, *xəsis* və ya *dalğalı*. Sabit naxış yoxdur.

**Qat 2: ehtiyat qoruma.** Oyunçu ilişib kolodadan çəkəndə və kart heç nəyə uymayanda (faydasız çəkiş) növbəti çəkişdə uyğun kart ehtimalı artır.
- Başlanğıc ehtimal və artım hər paylamada fərqlidir (seed-dən). Sabit say yoxdur.
- Paylama başına kömək limiti 1–3-dür (seed-dən). Çətin və Çox çətin səviyyədə başlanğıc aşağı, limit azdır.
- Kömək olunan kart həmişə "ən yaxşı" deyil, bəzən sadəcə bir addımdır.

**Qat 3: son kartlar.** Lövhədə 1–2 kart qalanda ehtimal yüksəkdir, amma heç vaxt 100% deyil. Hər faydasız çəkişdə sürətlə artır, 2–3 çəkişdə demək olar zəmanətdir.
- Çox çətin səviyyədə yalnız son 1 kartda işləyir və daha aşağıdan başlayır.
- Koloda boşdursa, zəmanət yoxdur: "Az qaldı!" təklifi çıxır (bax: 6.3).

**Ortaq qaydalar**
- Kömək yalnız oyunçu ilişəndə (götürülə bilən kart yoxdur) işləyir. Kolodanın əsl kartı uyğundursa, dəyişdirilmir.
- Kömək kartının mənbəyi, sıra ilə: (1) səviyyədə istifadə olunmamış kart; (2) kolodada hələ çəkilməmiş uyğun kart önə gətirilir; (3) artıq götürülmüş, görünməyən kartın eynisi. **Lövhədə və ya masada görünən kartın eynisi heç vaxt gəlmir.**
- Hamısı deterministikdir: eyni paylama + eyni hərəkətlər = eyni kartlar, "Geri al"dan sonra da.
- 1–3-cü səviyyələrdə ilişəndə uyğun kart həmişə gəlir (öyrətmə).

---

## 3. Səviyyə generatoru

### 3.0 Sabit forma, təzə paylama
- **Sabit olan:** səviyyənin forması (hansı xanalarda kart var), çətinlik nişanı, xüsusi kartlar, tapşırıq, şəhər.
- **Hər cəhddə dəyişən:** rəqəm, rəng, ox istiqaməti və koloda sırası.
- Hər səviyyənin **8 əvvəlcədən hazırlanmış paylaması** var. Hamısı həll olunur və botla yoxlanıb: eyni çətinlik aralığındadır.
- Hər yeni cəhddə sıra ilə növbəti paylama gəlir (1→8→1), nəticədən asılı olmayaraq. Cəhd ilk hərəkətdən sayılır: səviyyəni açıb heç nə etmədən çıxmaq paylamanı dəyişmir.
- Gündəlik tapmaca hamı üçün eyni paylamadır.

### 3.1 Əsas prinsip
Hər səviyyə **həmişə həll oluna bilən** şəkildə yaradılır. Generator əvvəlcə "ideal həll ardıcıllığını" qurur, sonra kartları bu ardıcıllığın **tərsinə** yerləşdirir.

### 3.2 Alqoritm (prototipdə işləyir və 200/200 testdən keçib)
1. **Rəqəm ardıcıllığı:**
   - Başlanğıc masa kartı təsadüfi seçilir.
   - Kartlar "seriyalar" şəklində qurulur: hər seriya 4–7 kartdır, hər addım ±1 (K↔A keçidi var).
   - Seriya daxilində istiqamət əsasən eyni qalır (25% ehtimalla dəyişir) ki, rəqəmlər müxtəlif olsun.
   - Seriya bitəndə növbəti seriyanın başlanğıcı kolodaya yazılır.
   - Kolodaya əlavə olaraq ehtiyat kartlar qoyulur. Onların sayı və yeri kolodanın xarakterindən asılıdır (bax: 2.9).
2. **Yerləşdirmə:** səviyyənin sabit formasında götürülmə sırası qurulur. Hər addımda yolu qalan kartlardan açıq olan xana və istiqamət seçilir. Bu üsul istənilən formada həmişə alınır.
3. **Yoxlama:** həll ardıcıllığı əsl oyun qaydaları (gizli şans daxil) ilə yoxlanılır.
4. **Balans:** iki bot paylamanı yüzlərlə dəfə oynayır. Qələbə faizi hədəfə (4.2) düşməyən paylama atılır, yenisi yaradılır.

### 3.3 Determinizm
- Hər səviyyə nömrəsi sabit **seed** ilə yaradılır, ona görə bütün oyunçular eyni 8 paylamanı eyni sıra ilə görür.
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

### 4.2 Nişanlar, hədəflər və əyri ("mişar dişi")
| Nişan | Ekranda | Hədəf qələbə faizi (ilk cəhd) | Mükafat |
|---|---|---|---|
| 1–10-cu səviyyələr | nişan yoxdur | 90–100% | ×1 |
| Adi | nişan yoxdur | 70–85% | ×1 |
| Çətin | "Çətin" / "Hard" (narıncı) | 40–55% | ×2 sikkə |
| Çox çətin | "Çox çətin" / "Extreme" (qırmızı) | 25–35% | ×3 sikkə |

- **Faizi bot ölçür:** "ağılsız" botun (təsadüfi düzgün gediş) və "ağıllı" botun (ən uzun seriyanı axtaran) qələbə faizlərinin ortası. Nəticələr: `docs/difficulty.md`.
- **Tezlik:** Çətin təxminən hər 5-ci səviyyədir (ilki 15). Çox çətin təxminən hər 12–13-cü səviyyədir (ilki 25). Aralarında həmişə adi səviyyə var.
- "Səviyyə" sözü nişanda yazılmır. Nişan səviyyə seçimində dairənin üstündə və səviyyə başlayanda qısa banner kimi görünür.

| Səviyyələr | Lövhə | Kart | Qeyd |
|---|---|---|---|
| 1–3 | 4×5 | 6 / 8 / 10 | Öyrətmə (bax: 9) |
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
| **İşarəli kilid** | Kilidli kart öz işarəsindən istənilən kart götürüləndən sonra açılır (♠ kilidi istənilən ♠-dən sonra) | v1.1 yeniləməsi |
| **İki oxlu** | Oyunçu iki istiqamətdən birini seçir | v1.2 yeniləməsi |

Hər yeni növ ilk dəfə çıxanda qısa izahlı ekran göstərilir.

**Sayı (səviyyədə):**
| Növ | Səviyyə | Neçə kart |
|---|---|---|
| Üzü aşağı | 41–60 / 61–200 / 201–300 | 2 / 3 / 4 |
| Buzlu | 101–200 / 201–300 | 2 / 3 |

- Yerləri paylamadan hesablanır və həmişə eynidir. Yalnız başlanğıcda yolu bağlı olan kart üzü aşağı ola bilər. Bir kart həm üzü aşağı, həm buzlu olmur.
- Üzü aşağı kartın oxu görünür, rəqəmi və işarəsi yox. Yolu açılan kimi çevrilir.
- Buzu qırmaq hərəkət sayılmır: can getmir (rəqəm uyğun olmasa da), seriya pozulmur, "Geri al" onu geri qaytarmır. Buz qırılandan sonra rəqəmi uyğun gəlməyən karta toxunuş 1 can aparır.
- Gündəlik tapmacada xüsusi kart yoxdur.

### 4.4 Səviyyə tapşırıqları (gələcək, M3)
Hələ yazılmayıb. Nümunələr: "5 ♥ topla", "6 kartlıq seriya qur", qızıl kartları götür. Tapşırıq səviyyənin sabit hissəsidir.

### 4.5 Buraxılışdan sonra
- Analitikada (bax: 10) hər səviyyənin qələbə faizinə baxılır.
- 4.2-dəki aralıqdan çıxan səviyyələrin paylamaları yenidən yaradılır.

---

## 5. Meta-oyun: səyahət xəritəsi

### 5.1 Struktur
- Oyunçu dünya üzrə səyahət edir. **Hər şəhər 20 səviyyədir.**
- Buraxılışda **15 şəhər = 300 səviyyə.**
- Şəhər bitəndə "Səyahət albomu"na həmin şəhərin açıqcası (postcard) əlavə olunur.

### 5.2 Görünüş (razılaşma: klassik masa + şəhər teması)
- Oyun ekranı həmişə klassik kart masasıdır.
- Hər şəhərdə **masanın rəngi və arxa fon** dəyişir (məsələn, Bakı: tünd göy, Paris: bordo, Tokio: albalı çəhrayı).
- Şəhəri yalnız **səviyyənin nömrəsi** təyin edir. Yükləmə, Ev, Xəritə, Gündəlik, Albom, Mağaza və Ayarlar açılmış ən yüksək səviyyənin şəhərini göstərir; oyun ekranı və onun pəncərələri oynanılan səviyyənin şəhərini.
- Kartlar həmişə eyni klassik dizayndadır, çünki oxunaqlılıq vacibdir. Kart üzü, ox və kartın arxası şəkildir; rəqəm və işarələr kodla çəkilir.
- Hər şəhər üçün üç şəkil: fon (`bg_<şəhər>`), masa (`table_<şəhər>`) və açıqca (`postcard_<şəhər>`), `Assets/Art/Resources` qovluğunda. Fon bütün ekranı tutur, masa onun üstündə hündürlüyün 24%-indən 36%-inə qədər yumşaq görünməyə başlayır, aralarında kənar xətti yoxdur. Şəhərin öz şəkli yoxdursa, Nyu-Yorkunku göstərilir.

### 5.3 Şəhər siyahısı (v1.0)
Nyu-York, İstanbul, Bakı, Roma, Paris, London, Amsterdam, Barselona, Qahirə, Dubay, Mumbay, Banqkok, Tokio, Sidney, Rio-de-Janeyro.

- 20, 40, … səviyyələrdən sonra "Şəhər tamamlandı" səhifəsi açılır (açıqca, +100 sikkə, toplanmış ulduzlar, növbəti şəhər), düyməsi yeni şəhərin xəritəsinə aparır.
- Son şəhərdən sonra "Yeni şəhərlər tezliklə" yazılır, şəkil olmur.

### 5.4 Xəritə ekranı
- Şaquli sürüşən yol, üzərində səviyyə dairələri. İndiki səviyyə yuxarıda və böyükdür; aşağıda keçilmişlər (köhnə şəhərlər də daxil), yuxarıda kilidlilər.
- Keçilmiş səviyyələrdə ulduzlar görünür.
- İndiki səviyyə Çətin və ya Çox çətindirsə, altında narıncı və ya qırmızı lent olur.
- Keçilmiş səviyyəyə toxunanda o yenidən açılır. Kilidli səviyyəyə toxunanda kilid titrəyir.

---

## 6. Kömək vasitələri və iqtisadiyyat

### 6.1 Valyuta: sikkə
| Mənbə | Miqdar |
|---|---|
| Başlanğıc (yeni oyunçu) | 200 |
| Qələbə | 10 + 5 × ulduz (Çətin ×2, Çox çətin ×3). Tam mükafat yalnız səviyyə **ilk dəfə** udulanda verilir; təkrar oyunda yalnız yeni qazanılan ulduzlara görə fərq verilir (məsələn, 1 ulduzdan 3 ulduza: +10). |
| Seriya zolağı (11-dən) | səviyyədə 1-ci dolma: 15 sikkə; 2-ci dolma: 1 Joker. Hər biri hər səviyyədə bir dəfə. |
| Gündəlik tapmaca | 50 (seriya bonusu ilə) |
| Mükafatlı reklam: qələbədə "ikiqat al" | qazancın 2 qatı |
| Şəhər tamamlandı | 100 |

### 6.2 Kömək vasitələri
| Vasitə | Nə edir | Açılır | Pulsuz verilir | Qiymət |
|---|---|---|---|---|
| **İpucu** | Götürülə bilən və səviyyəni həll oluna bilən saxlayan kartı göstərir (həlledici hesablayır) | 5-ci səviyyə | 3 | 60 sikkə |
| **Joker** | Masa kartını istənilən rəqəmlə uyğunlaşan joker ilə əvəz edir | 10-cu səviyyə | 2 | 90 sikkə |
| **Geri al** | Son hərəkəti ləğv edir (itirilmiş canı qaytarmır) | 15-ci səviyyə | 3 | 40 sikkə |

- **İpucu** gizli şansı (2.9) dəqiq simulyasiya edir: çəkiş xilas edirsə, "Çək" düyməsini göstərir.
- Göstərilən ipucu hərəkət edilənə qədər aktivdir. Təkrar basmaq pulsuzdur: nə say, nə sikkə çıxılır.
- **Pulsuz ipucu:** işıqlandırma olan səviyyədə (1–5) cəmi **bir** mümkün hərəkət varsa, ipucu xərclənmir.
- "Qələbə yolu yoxdur" mesajı yalnız açılmış və həqiqətən kömək edən vasitəni təklif edir (Joker, Geri al). Heç biri kömək etmirsə, "Yenidən başla" deyir. Bu mesaj üçün ipucu xərclənmir.

Rəqəmlər ilkindir, test zamanı tənzimlənəcək.

### 6.3 Reklam anları
İkisi də könüllüdür. Yanında eyni ölçüdə "Xeyr" düyməsi olur.

**a) Uduzanda: "+3 kart ilə davam et"**
| Cəhd | Seçim | Nəticə |
|---|---|---|
| 1-ci | Reklam **və ya** 120 sikkə | kolodaya +3 kart (can bitibsə: +3 can, canlar yenidən dolur) |
| 2-ci | Yalnız 240 sikkə | Eyni |
| Daha sonra | yoxdur | Səviyyə yenidən başlayır |

- Lövhədə **3 və ya daha az** kart qalıbsa, başlıq "Az qaldı!" olur. Canlar bitibsə, pəncərədə kartların yerinə ürəklər görünür. Təklif yoxdursa, başlıq "Hərəkət qalmadı" olur, düymələr "Yenidən oyna" və "Xəritə".
- Sikkə çatmırsa, sikkə düyməsi göstərilmir.
- Təklif yalnız həmin 3 kartla (və ya 3 canla) səviyyə həqiqətən udula bilirsə göstərilir. Ümidsiz vəziyyətdə heç nə satılmır.

**b) Eyni səviyyəni 3 dəfə ard-arda uduzanda, növbəti cəhddən əvvəl: "Reklama bax → +2 kartla başla"**
- İmtina edilsə, növbəti 3 uduzmaya qədər soruşulmur.
- "Reklamsız" alana pulsuzdur: ona iki düymə yox, bir qızılı düymə "+2 kartla başla" görünür.

**c) "Səhvimi göstər" (pulsuz, reklamsız, limitsiz)**
- Səviyyə hərəkət qalmadığı üçün uduzulubsa, uduzma pəncərəsində link çıxır. Oyun tarixçəni sondan geriyə yoxlayır və hələ udula bilən son vəziyyəti tapır: orada edilən hərəkət səhvdir, həllin ilk addımı düzgün hərəkətdir.
- Ekran yalnız baxmaq üçündür: neçə hərəkət əvvəl olduğu, səhv kart (qırmızı) və düzgün kart (qızılı) göstərilir. "Başa düşdüm" uduzma pəncərəsinə qaytarır, təkliflər dəyişmir.
- Link yoxdur: canlar bitəndə, 1–3-cü səviyyələrdə, səhv hərəkət Joker olanda və axtarış çox uzun çəkəndə.

### 6.4 Prinsip
- Qələbəni birbaşa satmırıq. Hər səviyyə köməksiz də həll oluna bilər.
- Oyunçu heç vaxt "sikkə al" ekranına məcbur edilmir.

### 6.5 Dürüstlük qaydaları
1. Uduzma şansdan yox, oyunçunun oyunundan asılı olmalıdır: hər paylama həll olunandır.
2. Reklam heç vaxt məcburi deyil: mükafatlı reklamların hamısı könüllüdür.
3. Interstitial ilk 10 səviyyədə yoxdur, yalnız qələbədən sonra çıxır və 3 səviyyədə ən çox 1 dəfə.
4. Çətinlik bot rəqəmləri ilə qurulur, satış üçün yox.
5. Bütün vasitələr oynayaraq qazanılır.
6. Hədiyyələrin çoxu reklamsızdır.
7. "Reklamsız" alanlar əlavə dəyər alır (məsələn, 6.3 b pulsuzdur).

---

## 7. Gəlir modeli

### 7.1 Reklamlar
| Növ | Qayda |
|---|---|
| **Səviyyələr arası (interstitial)** | 11-ci səviyyədən başlayır. Yalnız qələbədən sonra, 3 səviyyədə ən çox 1 dəfə, aralarında ən azı 90 saniyə. Uduzandan sonra və sessiyanın ilk 3 dəqiqəsində göstərilmir. |
| **Mükafatlı (rewarded)** | Yalnız könüllü: davam et, +2 kartla başla, sikkəni ikiqat al, pulsuz ipucu (gündə 3 dəfə). |
| **Banner** | Yoxdur. |

### 7.2 Pullu alışlar
| Məhsul | Məzmun |
|---|---|
| **Reklamsız** (birdəfəlik) | Interstitial reklamları silir, "+2 kartla başla" pulsuz olur. Mükafatlı reklamlar könüllü olaraq qalır. |
| **Sikkə paketləri** | 500, 1200 ("Populyar"), 3000 ("Ən sərfəli") |
| **Başlanğıc paketi** | Reklamsız + 1000 sikkə + 3 İpucu + 3 Joker. Hər oyunçuya bir dəfə satılır. |

- Başlanğıc paketi 15-ci səviyyədən sonra bir dəfə pəncərə kimi açılır, sonra Mağazada qalır. 15-ci səviyyəyə qədər Mağazada yoxdur. **Geri sayım yoxdur.**
- Oyunçunun "Reklamsız"ı varsa, paket göstərilmir. Paket alınandan sonra yox olur, "Reklamsız" qutusunda "✓ Alınıb" yazılır.
- Mağazada həmişə App Store-un öz qiymət yazısı görünür (oyunçunun ölkəsi və valyutası). Maketdəki qiymətlər nümunədir.

Qiymətlər buraxılışdan əvvəl rəqiblərə baxılaraq təyin ediləcək (orientir: solitaire oyunlarında paketlər əsasən 1,99–9,99 $ arasındadır).

### 7.3 Texniki
- Reklam: **Google AdMob** (Unity plugin). Sonra lazım olsa, mediasiya əlavə olunur.
- Alışlar: **Unity IAP**. Apple Small Business Program-a mütləq qoşulmaq lazımdır (komissiya 15%).
- Ayarlarda "Alışları bərpa et" düyməsi (Apple tələbidir). Üç cavab var: bərpa olundu, alış tapılmadı, bağlantı yoxdur. Yalnız "Reklamsız" qayıdır (Başlanğıc paketi ilə alınmış olsa da); sikkə və köməklər qayıtmır.
- **Razılıq sırası (M6):** oyun hər açılanda Google UMP məlumatı yenilənir. İlk reklam lazım olanda (8-ci səviyyədən sonra, heç vaxt ilk açılışda yox): əvvəl Google-un forması (tələb olunan ölkələrdə), sonra bizim izah ekranımız, sonra Apple-ın sorğusu. Google formasında imtina olunubsa, son ikisi göstərilmir. Reklam yalnız `CanRequestAds()` doğru olanda istənilir.
- GameAnalytics başlamazdan əvvəl `EnableAdvertisingIdTracking(false)` çağırılır. Razılıq tələb olunan yerdə yalnız razılıqdan sonra başlayır.
- AdMob-da əsas dil ingiliscədir (Azərbaycan dili əsas dil kimi siyahıda yoxdur).

---

## 8. Gündəlik tapmaca
- Hər gün bütün oyunçular üçün eyni tapmaca (seed = tarix).
- Hamı üçün eyni paylama (8 paylama dövrəsi burada yoxdur).
- Çətinlik: orta.
- Mükafat: 50 sikkə. Ardıcıl günlər üçün seriya: 3-cü gün +25, 7-ci gün +100 və kömək vasitəsi.
- Təqvim ekranı: həll olunmuş günlər işarələnir. Keçmiş 7 günü reklamla açıb həll etmək olar: günə toxunanda o seçilir, aşağıdakı düymə yaşıl olur ("▶ Tapmaca · 22"). Açılmış gün yenidən oynananda ikinci reklam istənmir. Keçmiş gün 50 sikkə verir, seriyaya sayılmır.
- Təqvimin altındakı sətir növbəti seriya mükafatını göstərir (3-cü gün: +25, 7-ci gün: +100 və bir İpucu). Hər 7 gündən sonra sayma yenidən başlayır.
- Gündəlik tapmaca 7-ci səviyyədən sonra açılır.

---

## 9. İlk açılış və öyrətmə
- **Yeni oyunçu** oyunu açanda menyu görmür, **dərhal 1-ci səviyyə başlayır**. Uzun giriş yoxdur. Qayıdan oyunçu (1-ci səviyyəni artıq udub) ana ekranı görür.
- **1-ci səviyyə** (6 kart, rəqəmlər bir düz ardıcıllıqdır, koloda yoxdur): əl işarəsi götürülə bilən karta işarə edir. Mətn: "Kartın oxu açıq yola baxanda onu götürə bilərsən."
- **2-ci səviyyə** (8 kart, koloda yoxdur): rəqəm qaydası öyrədilir. Mətn: "Masa kartından bir vahid böyük və ya kiçik kart götür."
- **3-cü səviyyə** (10 kart, koloda mütləq lazımdır): koloda öyrədilir. Götürülə bilən kart varsa əsas qayda mətni göstərilir; "Hərəkət yoxdursa, kolodadan kart çək." mətni və "Çək" düyməsinə işarə edən əl yalnız götürülə bilən kart olmayanda çıxır.
- Əl işarəsi heç bir kartın rəqəmini, rəngini və oxunu örtmür və ekrandan çıxmır.
- **11-ci səviyyə:** seriya və rəng zənciri bir cümlə ilə izah olunur.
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
- Dil cihazın dilinə görə avtomatik seçilir, ayarlarda dəyişmək olar. Ayarlarda yalnız cari dil görünür; toxunanda 11 dilin siyahısı açılır, hər dil öz adı ilə yazılır.
- Şriftlər: Noto Sans və Noto Serif, yapon və koreya dilləri üçün onların JP və KR variantları (OFL lisenziyası).
- App Store səhifəsi (təsvir, açar sözlər, ekran görüntülərindəki yazılar) hər dil üçün ayrıca hazırlanır.
- Sonrakı yeniləmələr üçün namizədlər: indoneziya, rumın, polyak, holland, Çin.

---

## 13. Ayarlar, gizlilik, Apple tələbləri
- **Ayarlar ekranı:** musiqi, səslər, vibrasiya, dil, alışları bərpa et, gizlilik siyasəti, istifadə şərtləri, versiya nömrəsi. Bu, ayrıca ekran yox, pəncərədir. "Reklam seçimləri" sətri yalnız Google bunu tələb edən ölkələrdə görünür və Google-un formasını açır.
- **Linklər:** gizlilik siyasəti və istifadə şərtlərinin ünvanı `Assets/Resources/Config/links.json` faylındadır, sonuna `?lang=<dil>` əlavə olunur. Hər iki link həmişə görünür. Ünvan boş olanda toxunuş heç nə açmır. **Buraxılışdan əvvəl hər iki ünvan mütləq yazılmalıdır.**
- **Gizlilik siyasəti:** GitHub Pages-də (pulsuz), App Store Connect-də linki göstərilir.
- **ATT (izləmə icazəsi):** ilk reklamdan əvvəl, təxminən 8-ci səviyyədən sonra. Əvvəlcə öz izah ekranımız göstərilir, sonra Apple-ın sistem sorğusu. İzah ekranı deyir: seçim iPhone Ayarlarında dəyişir, reklamların sayı dəyişmir. "Məcburi reklam yoxdur" yazılmır, çünki 11-ci səviyyədən səviyyələr arası reklam var.
- **Yaş reytinqi:** hədəf 4+. Reklam şəbəkəsinin tələbinə görə dəyişə bilər.
- **App Privacy (Apple forması):** reklam identifikatoru, istifadə məlumatları, diaqnostika (AdMob və GameAnalytics səbəbindən).
- Uşaqlara yönəlik deyil (Kids kateqoriyası seçilmir).

---

## 14. Ekranlar
**Vizual standart:** `docs/art_bible.md`. **Yerləşmə və ölçülər:** `docs/mockups/` (32 maket) və `docs/mockups/layout/`. Şəkillərin siyahısı: `Art/Incoming/ASSETS_FINAL.md`. Maketlə bu sənəd fərqlənirsə, maket düzgündür.

1. **Yükləmə:** cari şəhərin mənzərəsi, loqo, zolaq.
2. **Ev:** cari səviyyə böyük kartda, şəhərdəki irəliləyiş, "Oyna"; Gündəlik, Xəritə, Albom düymələri. Aşağıda üç bölmə: Mağaza, Ev, Albom.
3. **Şəhər xəritəsi:** səviyyələrin yolu. Aşağı sürüşdürəndə əvvəlki şəhərlər görünür, keçilmiş səviyyəni yenidən oynamaq olar.
4. **Oyun:** yuxarıda Ev düyməsi, "Səviyyə N", Yenidən başla. Altında canlar, seriya zolağı və növbəti mükafat, sikkə. Aşağıda lövhə və alt sıra.
   - Yuxarıda şəhərin mənzərəsi, aşağıda şəhərin masası, aralarında yumşaq keçid.
   - Bütün kartların nisbəti həmişə **5:7**-dir, lövhə ona sığan ən böyük ölçüdədir. Kart eni ən azı 44 pt-dir.
   - **Alt sıra bütün səviyyələrdə eynidir**, yalnız ekrandan asılıdır. 5 yer: İpucu, masa kartı, Joker, koloda (Çək), Geri al. Hələ açılmayan köməyin yerində solğun kilid görünür; toxunanda hansı səviyyədə açılacağı yazılır.
   - Düymənin altında tünd-qırmızı nişan: say, bitibsə sikkə və qiymət. Kolodanın küncündə qalan kart sayı.
   - Mesaj sətri canların altındadır. Adi səviyyədə boşdur, yalnız cavab lazım olanda görünür. Kiçik telefonda ikinci sıranın yerində çıxır.
   - Təhlükəsiz zonası 700 pt-dən qısa olan telefonlarda (375×667) düymələr və alt sıra kiçilir ki, kartlar böyük qalsın.
   - Ev düyməsi Fasiləni açır. **Xəritəyə qayıt / Yenidən başla** səviyyənin ortasında təsdiq soruşur. Hələ heç bir hərəkət edilməyibsə soruşmadan keçir.
5. **Fasilə:** davam et, yenidən başla, ayarlar, xəritəyə qayıt
6. **Qələbə:** ulduzlar, kolodada qalan kart və 3 ulduz üçün lazım olan say, sikkə, "ikiqat al" (reklam), "Növbəti". Pəncərə açılanda ətrafında konfeti fişəng kimi partlayır, parçalar süzülüb sönür, pəncərə açıq qaldıqca yeniləri partlayır; yerləri hər dəfə başqadır. "Şəhər tamamlandı" ekranında da belədir. Konfeti yazının arxasına və pəncərənin üstünə düşmür
7. **Uduzma:** qalan kartlar, "+3 kart ilə davam et" (reklam / sikkə), eyni ölçüdə "Xeyr", "Səhvimi göstər" (bax: 6.3)
8. **Çətin / Çox çətin lenti:** səviyyə başlayanda təxminən 2 saniyə görünür, toxunanda bağlanır
9. **Yeni kömək və ya yeni kart növü** (pəncərə)
10. **Gündəlik tapmaca təqvimi**
11. **Səyahət albomu:** 3 sütun, sürüşür, kartların üstündə şəhər adları
12. **Şəhər tamamlandı**
13. **Mağaza** və **Başlanğıc paketi** pəncərəsi
14. **Ayarlar** və dil siyahısı (pəncərə)
15. **Reklam izahı** (Apple-ın sorğusundan əvvəl)

Bütün düymələrin toxunma sahəsi ən azı 44×44 pt-dir. Yazılar və düymələr təhlükəsiz zonanın (safe area) içindədir; yalnız aşağıdakı bölmə zolağı home indicator zonasına girir.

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
- `IRewardedAds` (mükafatlı reklam; SDK qoşulana qədər mükafatı birbaşa verir), `IAdsService`, `IIapService`, `IAnalyticsService`: test zamanı və redaktorda "saxta" (mock) versiyaları işləyir. Real SDK-lar sonuncu mərhələdə qoşulur.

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
| **M3** | Kömək vasitələri, sikkə, "davam et", öyrətmə, səviyyə tapşırıqları (4.4), reklam SDK | Bütün köməklər işləyir |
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
| **v1.1** | Buraxılışdan 3–4 həftə sonra | İşarəli kilid kartları (4.3), 5 yeni şəhər (+100 səviyyə), analitikaya görə çətinlik düzəlişləri |
| **v1.2** | +4 həftə | İki oxlu kartlar, həftəlik tədbir (xüsusi səviyyələr, mükafat), +100 səviyyə |
| **v1.3** | +4 həftə | Android versiyası, yeni dillər |
| **Daimi** | Hər ay | +100 səviyyə, mövsümi temalar (yeni il, yay) |

---

## 20. Açıq suallar (sonra qərar veriləcək)
- Yekun oyun adı və Bundle ID.
- Pullu alışların dəqiq qiymətləri.
- Musiqi mənbəyi (pulsuz kitabxana və ya AI musiqi aləti).
- Sikkə və kömək vasitələrinin qiymətləri: test oyunçularının nəticəsinə görə tənzimlənəcək.
