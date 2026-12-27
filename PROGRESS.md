# PROGRESS

## 27 dekabr: yekun vizual (branch `visual-v2`, tapşırıq: `docs/visual_integration_task.md`)

### 1-ci bölmə: şəkillərin köçürülməsi (hazırdır)
- `ASSETS_FINAL.md`-dəki bütün FINAL şəkillər `Assets/Art/Resources/<qovluq>`-dadır: Backgrounds, Tables, Postcards, Cards, UI, Icons, Digits, Shop, FX, Branding. Kod şəkilləri adla yüklədiyi üçün qovluq `Resources` içindədir. App Store ikonu `Assets/Art/Branding`-dədir (oyunun içinə düşmür).
- Köhnə şəkillər silindi. Test yoxlayır ki, `Assets/Art`-da siyahıdan artıq və ya köhnəlmiş fayl olmasın.
- İdxal: sprite, mipmap yoxdur, ASTC 6×6, 9-slice kənarları cədvəldəki kimi. Ölçü həddi 1024 (fon və masa 2048). Kiçik şəkillərə (ikon, rəqəm, işarə) daha kiçik hədd qoyulub, çünki mipmap olmadan 4–5 dəfə kiçildilən şəkil kobud görünür.
- Kartların, `arrow_v1`-in, ikonların, konfeti və parıltıların boş kənarları kəsilir. Qalanları olduğu kimi köçürülür.
- Yeni `CardArrows.Editor.asmdef`: testlər redaktor alətlərini də yoxlaya bilsin deyə.
- Testlər: EditMode 126/126, PlayMode 57/57 (layihənin müvəqqəti surətində, batchmode).

### 2-ci bölmə: ortaq hissələr (hazırdır)
- Yeni `Assets/Scripts/UI/Kit`: bütün ekranların yığıldığı hissələr. `Stage` və `ScreenFit` maketin ölçüsü ilə (390 pt en) işləyir, ona görə koddakı rəqəmlər maketdəki rəqəmlərdir. Yuxarı və aşağı hissələr telefonun təhlükəsiz sahəsinə yapışır, iPad-də oyun ortada 390-lıq sütundur.
- Hissələr: ikonlu və yazılı düymələr, başlıq lövhəsi, lent, sikkə sayğacı, tab sətri, zolaq, pəncərə (uzunu sürüşür), açıqca, kart şəkli, rəqəm şəkilləri.
- Mətn artıq TextMeshPro ilədir: sığmayan yazı 12 pt-ə qədər kiçilir, düymədə sətrə bölünmür. TMP-nin yalnız lazım olan faylları layihədədir.
- `FontBaker` (**CardArrows > Bake fonts**): dil fayllarında işlənən hərfləri şrift faylına yazır.
- Bu bölmədə bütün yazılar müvəqqəti Noto Sans Regular ilə idi; əsl şriftlər 3-cü bölmədə gəldi.
- Köhnə ekranlar hələ köhnə görünüşlə işləyir, yeni hissələrə 3–6-cı bölmələrdə keçir.
- Testlər: EditMode 141/141, PlayMode 57/57.

### 3-cü bölmə: fon və şəhər (hazırdır)
- Şəhər yalnız səviyyənin nömrəsindən gəlir (`Cities.IndexOf`). Sıra: Nyu-York, İstanbul, Bakı, Roma … Rio-de-Janeyro.
- Yeni ekranlar (`Scripts/UI/Screens`): Yükləmə, Ev, Xəritə, Albom, Şəhər tamamlandı. Köhnə səviyyə seçimi silindi, onun yerinə Xəritə var: yol aşağı sürüşür, keçilmiş hər səviyyə yenidən oynana bilir.
- Mağaza və Gündəlik hələ yalnız başlıq və fondur, içi 6-cı bölmədə gəlir. Oyun və Ayarlar hələ köhnə görünüşdədir.
- Gündəlik tapmacanın qaydaları (`Meta/Daily`, `Generation/DailyPuzzle`) yazılıb və testlərlə yoxlanıb.
- Əsl şriftlər yükləndi (sahibin icazəsi ilə, `notofonts` GitHub səhifəsi, OFL): Noto Sans, Noto Serif, onların yapon və koreya variantları. Mənbələr `Assets/Editor/Fonts`-dadır, oyuna yalnız işlənən hərflər düşür.
- 11 dilin mətnləri yazılıb (`Assets/Resources/Localization`), dil seçimi 5–6-cı bölmədə açılır.
- Layihənin rəng rejimi Linear-dan **Gamma**-ya keçdi: yarımşəffaf qatlar və parıltılar maketdəki kimi görünür. Oyunda işıq effekti yoxdur, ona görə başqa təsiri olmur.
- iPhone açılış ekranı: göy fon və loqo. Tətbiq ikonu `app_icon_v1`. Unity-nin öz loqo ekranı söndürülüb.
- Xəritədə kilidli səviyyəyə toxunanda yalnız kilid titrəyir, "Əvvəlcə N-i keç" yazısı maketdə yoxdur.
- **CardArrows > Export screen previews**: ekranları maketdəki rəqəmlərlə çəkir, yan-yana müqayisə üçün.
- Testlər: EditMode 215/215, PlayMode 63/63. Yükləmə, Ev, Xəritə, Albom və Şəhər tamamlandı maketlə yan-yana müqayisə olunub.

### 4-cü bölmə: kartlar və oyun ekranı (hazırdır)
- Oyun ekranı tam yenidən yazılıb (`Scripts/UI/Game`): başlıq, canlar, seriya zolağı, sikkə, lövhə, alt sıra, mesaj sətri, əl. Ölçülər maketdəki kimidir; kiçik telefon (375×667) üçün ayrıca ölçülər var.
- Pəncərələr (`Scripts/UI/Popups`): Fasilə, Çıxış sualı, Qələbə, Uduzma, +2 kart, Yeni kömək, Yeni kart növü, Çətinlik lenti, Ayarlar (dil, bərpa, reklam seçimləri ilə birlikdə).
- **Yeni kartlar:** üzü aşağı (41-ci səviyyədən) və buzlu (101-dən). Saylar GDD 4.3-dədir. İlk dəfə çıxanda qısa izah pəncərəsi açılır (maketdə yoxdur, "Yeni kömək" üslubundadır).
- **"Səhvimi göstər"** işləyir: axtarış arxa planda gedir, cavab hazır olanda link görünür.
- İşıqlandırma 1–5-ci səviyyələrdədir. Əl özü yalnız 1-ci səviyyədə (hər addımda) və 3-cü səviyyədə (kart qalmayanda kolodanı) göstərir; başqa vaxt yalnız İpucu basılanda çıxır. "Az qaldı!" 3 və ya daha az kartdadır.
- Gizlilik və istifadə şərtləri linkləri `Assets/Resources/Config/links.json` faylındadır. Ünvanlar hələ boşdur: linklər görünür, amma toxunanda heç nə açılmır.
- Unity menyusu **CardArrows > Mock**: "Reklam seçimləri" sətrini və mağazanın əlçatmaz olduğu halı sınamaq üçün.
- Testlər: EditMode 239/239, PlayMode 98/98 (hər ekran iPhone SE, 12 Pro, 15 Pro, Pro Max və iPad ölçüsündə, 4 dildə). 03–11 və 16 ekranları maketlə yan-yana müqayisə olunub.

### 5–7-ci bölmə: mətnlər, yeni davranışlar, GDD (hazırdır)
- **Gündəlik tapmaca:** təqvim, ardıcıl günlər, keçmiş 7 gün reklamla (günə toxunanda seçilir, düymə yaşıl olur), 6 sətirli aylar üçün daha sıx düzülüş.
- **Mağaza:** Reklamsız, Başlanğıc paketi (15-ci səviyyədən), üç sikkə paketi. Qiymətlər `IIapService`-dən gəlir, indi nümunədir (`MockIapService`). Başlanğıc paketi 15-ci səviyyə udulandan sonra bir dəfə pəncərə kimi açılır.
- **Reklam izahı (12):** hazırdır, amma oyunda özü açılmır, çünki Apple-ın əsl sorğusu M6-da gəlir. Görmək üçün: menyu **CardArrows > Mock > Tracking question before the next ad**, sonra hər hansı reklam düyməsi.
- M6 üçün razılıq qaydaları (Google UMP → izah → Apple sorğusu) `IConsentService` faylında və GDD 7.3-də yazılıb.
- Rəqəmlərdə minlik boşluğu maketdəki enliyə gətirildi (1 268).
- Testlər: EditMode 239/239, PlayMode 104/104. 12, 13, 15, 15a, 15b maketlə yan-yana müqayisə olunub.
- GDD yeniləndi: 2.7, 4.3, 6.2, 6.3, 7.2, 7.3, 8, 12, 13, 14.

### 8-ci bölmə: yekun yoxlama (hazırdır)
- **32 ekran** maketlə yan-yana müqayisə olundu (390×844, 03c 375×667). Şəkillər: `docs/screenshots/visual_v2` (solda oyun, sağda maket).
- **Dillər:** alman və yapon dilində bütün ekranlara, qalan dillərdə uzun yazılı ekranlara baxılıb. Yapon mətnlərində sətir yalnız işarələnmiş yerdə (`\u200b`), koreya dilində yalnız boşluqda bölünür; test bunu yoxlayır.
- **Ölçülər:** 375×667, 375×812, 430×932 və iPad. Tapılıb düzəldilən: iPhone SE-də Gündəlik ekranında təqvim mükafat yazısının üstünə düşürdü, "Şəhər tamamlandı" başlığı yuxarıdan kəsilirdi (`ScreenFit.FreeBottomShift`).
- **15 şəhər:** Yükləmə, Ev, Xəritə, Oyun, Fasilə, Albom və Şəhər tamamlandı ekranlarında ad, şəkil və masa düzgündür.
- **1, 6, 41 və 101-ci səviyyələr** Ev ekranından qələbəyə və növbəti səviyyəyə qədər avtomatik oynanılır (`PlayThroughTests`).
- Köhnəlmiş (DEPRECATED) şəkil layihədə yoxdur; toxunma sahələri ən azı 44 pt-dir (`DeviceTests`).
- Testlər: EditMode 241/241, PlayMode 108/108 (layihənin müvəqqəti surətlərində, batchmode).

### Maketlə ikinci, daha sərt tutuşdurma (hazırdır)
Hər şəklin və yazının yeri maketin ölçü faylı ilə rəqəmlə, 32 ekranın hamısı böyüdülmüş şəkildə gözlə tutuşduruldu. Çatışmayan heç nə tapılmadı. Düzəldilən fərqlər:
- İkonlar, konfeti və parıltılar təxminən 5% kiçik idi: `Art/Incoming`-dəki fayllarda boş kənar var. İndi köçürülərkən kəsilir (`ArtImporter`), `Art/` qovluğu dəyişməyib.
- Kartın nazik qızılı xətti və əyilmiş kartın kənarı daha hamardır, Jokerin küncləri qalan kartlar kimidir.
- Pəncərə açıq olanda arxada yalnız şəhər görünür, ekranın özü yox olur, bağlananda qayıdır (`Stage.HideBehindPopups`).
- Xəritə yolunun nöqtələri, linklərin altxətti, boş kolodanın qırıq xətti, əlin kölgəsi, oyundakı sikkə rəqəmi, "Səhvimi göstər" cümləsindəki işarələr, reklam izahının sətirləri, versiya nömrəsi.
- **Qəsdən fərqli qalan:** 11-ci səviyyədən masa kartının işarəsi arxasındakı yumşaq işıq maketdə yoxdur, amma GDD 2.8 onu istəyir. Sahibi təsdiqlədi: qalır.

### Sahibinin 27 dekabr qərarları (hazırdır)
- **"+2 kart" pəncərəsi:** arxada masa yox, maketdəki kimi yalnız şəhər görünür (`Stage.WithoutTable`).
- **Konfeti fişəng kimidir** (`Fireworks`): Qələbə pəncərəsi və "Şəhər tamamlandı" açılanda partlayır, parçalar süzülüb sönür, sonra tək-tək yeniləri partlayır. Heç nə yerində donub qalmır. Maketdəki kimi sabit parçalar (`Confetti`) yalnız yoxlama şəkillərindədir.
- **Gizlilik və istifadə şərtləri** sətri Ayarlarda həmişə görünür.
- Testlər: EditMode 253/253, PlayMode 110/110.
- **Əl işarəsi** indiki kimi qalır: özü yalnız 1-ci və 3-cü səviyyədə çıxır, 2, 4 və 5-ci səviyyədə kartlar yalnız işıqlanır.
- **Hər səhv kart 1 can aparır:** yolu bağlı kart da, yolu açıq olub rəqəmi uyğun gəlməyən kart da (əvvəl ikincisi pulsuz idi). 1–3-cü səviyyələrdə can yenə getmir.

### Nə qalıb
- Real iPhone-da yoxlama: GitHub → Actions → "iOS test build". Açılış ekranı, ikon, vibrasiya və sürət yalnız telefonda görünür.
- Gizlilik və istifadə şərtləri ünvanları (`Assets/Resources/Config/links.json`): buraxılışdan əvvəl mütləq yazılmalıdır, indi toxunanda heç nə açılmır. Əsl qiymətlər.
- M6: real reklam, alış, razılıq və statistika SDK-ları, səviyyələr arası reklam.
- 11 dilin mətnlərini ana dili danışanların oxuması.

## 26 dekabr axşam: UI şəkilləri oyunda
- `Art/Incoming`-dəki `button_v1`, `plate_v1`, `tray_v1` və 8 ikon **CardArrows > Import art** ilə `Assets/Art/Resources`-a hazırlanır: `ui_button`, `ui_plate`, `ui_tray` (parıltı və artıq piksellər kəsilir, 9-slice kənarları importer qoyur), `icon_*` (192×192 şəffaf kvadrat). `icons_v1.png` (8 ikonun birgə vərəqi) istifadə olunmur, yalnız mənbə kimi saxlanılır.
- Yeni `SliceScale`: 9-slice şəklin küncləri elementin hündürlüyünə görə miqyaslanır, kiçik düymədə də, böyük paneldə də qızılı çərçivə eyni nisbətdə görünür.
- Yuxarı sıra: ev və restart ikonlu kvadrat düymələr (100×100, toxunma sahəsi `MinTouchArea` ilə ≥ 44 pt), ortada lövhə üstündə serif başlıq (telefonun Georgia / Times şrifti; yoxdursa adi şrift). Ürəklər və sikkə şəkildir.
- **"Rəqəmsiz ikinci sikkə"** seriya zolağının mükafat ikonu idi: zolağın tünd fonu şəhər şəklinin üstündə görünmürdü, sikkə tək qalırdı. İndi zolaq qızılı haşiyəlidir, mükafatın yanında miqdarı yazılır ("+15", Joker üçün "+1").
- Alt sıra: arxada `ui_tray`; masa kartı və koloda panelin içində (sıra kartının 88%-i); kömək düymələri kvadrat, altında tünd-qırmızı nişan; koloda sayı kartın küncündə dairəvi nişandadır ("Çək (N)" yazısı yoxdur).
- Ulduzlar (qələbə pəncərəsi, səviyyə seçimi) `icon_star` şəklidir.
- Testlər: EditMode 123/123, PlayMode 57/57 (yeni `UiArtTests`). Unity redaktoru açıq olduğu üçün testlər layihənin surətində işlədildi, yaranan şəkillər və `.meta` faylları geri köçürüldü.
- Ekran şəkilləri `Logs/ScreenPreview`: `se_*`, `12pro_*`, `15pro_*`, `15promax_*` və `layout_*`.

## 26 dekabr: sahibin qərarları
- **Canlar:** hər səviyyədə 3 can, hər səhv (yolu bağlı karta toxunmaq; 27 dekabrdan rəqəmi uyğun gəlməyən kart da) 1 can aparır. Canlar bitəndə təklif artıq **+3 can** verir (əvvəl +1 idi), canlar yenidən dolur. Səbəb: +1 can çox kiçik kömək idi, sahib dolu canla davam istədi.
- **Sarı işıqlandırma** yalnız 1–3-cü səviyyələrdə (əvvəl 1–10). Səbəb: 4–10-da oyunçunu darıxdırırdı, oyunun özünü öyrənməli olduğu yeri göstərirdi.
- **Kolodanın ölçüsü dəyişmədi.** Səbəb: planlı həll onsuz da 4–8 çəkiş işlədir, ehtiyat cəmi 1–2 kartdır; 3 ulduz üçün 3–4 kart qalmalıdır.
- **Aşağı sıra sabitdir:** İpucu, masa kartı, Joker, Çək, Geri al bütün səviyyələrdə eyni yerdə və eyni ölçüdədir. Ölçü 6×7 lövhənin kartıdır (iPhone SE-də ≥44 pt). Kiçik lövhələrin kartları indi aşağı sıradakılardan böyükdür; uçan kart yolda ölçüsünü masa kartına uyğunlaşdırır.
- Testlər: EditMode 123/123, PlayMode 52/52. Şəkillər: `Logs/ScreenPreview/layout_*.png`.
- Balans hesabatı (CardArrows → Balance report) yenidən işlədilməyib: bot sarı işıqlandırmaya baxmır, canlar dəyişməyib.

## Növbəti sessiya üçün (22 dekabr axşamı yazılıb)

### Nə bitdi
- Dizayn yenilənməsi, 0–6-cı mərhələlər: 8 paylama, gizli şans, ulduzlar, seriya zolağı, təkliflər, 300 səviyyənin balansı.
- Bakı şəkilləri və oyun ekranının yeni düzülüşü.
- `Art/Incoming`-dəki bütün şəkillər repodadır.
- Son testlər: EditMode 122/122, PlayMode 51/51. Onlardan sonra kod dəyişməyib.

### Nə yarımçıq qaldı
Yarımçıq kod yoxdur, WIP commit-ə ehtiyac olmadı. Hələ yoxlanmayanlar və edilməyənlər:
- Yeni ekrana real telefonda və Play rejimində (animasiyalar) heç kim baxmayıb.
- Ana ekran, səviyyə seçimi və ayarlar köhnə yaşıl fondadır.
- Yalnız Bakının şəkilləri var, qalan 14 şəhər Bakınınkını göstərir.

### Ev kompüterində başlamaq
1. Repo varsa `git pull`, yoxdursa `git clone`. Unity versiyası: **6000.3.27f1** (iOS Build Support ilə).
2. Layihəni Unity-də açın. İlk açılış uzun çəkir, çünki `Library` qovluğu yenidən yaranır.
3. Git-də olmayanlar: `Logs/ScreenPreview`-dəki 9 şəkil (yenidən çıxarmaq: **CardArrows > Export layout previews**), oyundakı irəliləyiş (sikkə, səviyyə) və `C:\Projects\CardArrows_audit` surəti. Davam etmək üçün heç biri lazım deyil.
4. `CardArrows.slnx` və `ProjectSettings.asset` iş kompüterində dəyişmiş görünür. Bunu Unity özü edib (boş ikon yerləri və layihə siyahısı), qəsdən commit olunmayıb.

### Növbəti addım
1. Play rejimində 1, 3 və 19-cu səviyyələrə baxın (siyahı aşağıda, "Editor-da yoxlayın"). İstənilən səviyyəni **CardArrows > Test levels** pəncərəsindən açmaq olar (yalnız Unity-də, 23 dekabrda əlavə edildi).
2. Xoşunuza gəlsə, GitHub > Actions > "iOS test build" işə salın və telefonda yoxlayın.
3. Sonra seçin: ana ekran və səviyyə seçiminə də Bakı görünüşü vermək (təklifim budur), yoxsa növbəti şəhərin şəkilləri.

---

## 22 dekabr, şəkillər və oyun ekranının yeni düzülüşü

Hamısı bitdi və `main`-ə push olundu. Testlər: **EditMode 122/122, PlayMode 51/51**. Yeni testlər düzülüş qaydalarını iPhone SE, 12 Pro, 15 Pro və 15 Pro Max ölçülərində yoxlayır. SE-də 6×7 lövhədə kart eni təxminən 45 pt-dir.

### Nə edildi
- Şəkillər `Art/Incoming`-dən hazırlanıb `Assets/Art/Resources` qovluğuna yazıldı: `bg_baku_v1`, `table_baku_v1`, `card_face`, `card_back`, `arrow`. iPhone və Android üçün ASTC sıxılması var.
- `Art/Incoming`-dəki fayllara toxunulmadı. Qovluq sonradan repoya əlavə edildi (11 şəkil, 23 MB, seçilməmiş variantlarla birlikdə).
- Yeni menyu: **CardArrows > Import art** (şəkilləri yenidən hazırlayır) və **CardArrows > Export layout previews** (aşağıdakı 9 şəkil).
- Yeni şəhər: `Art/Incoming`-ə `bg_<şəhər>_v1.jpg` və `table_<şəhər>_v1.jpg` qoyun, **Import art** seçin. Kod dəyişmir. Şəhər adları: `istanbul`, `rome`, `paris`, `london`, `amsterdam`, `barcelona`, `cairo`, `dubai`, `mumbai`, `bangkok`, `tokyo`, `sydney`, `rio`, `newyork`. Şəkli olmayan şəhər Bakınınkını göstərir.

### Qərarlar (sual verilmədi, mən seçdim)
- **Kömək düymələri alt sıranın boş yerlərindədir:** İpucu 1-ci sütunda, Joker ortada, Geri al sonuncu sütunda. Ayrıca sıra olsaydı, iPhone SE-də 6×7 lövhənin kartları 44 pt-dən kiçik olardı.
- **Mesaj sətri** yuxarıya, canların altına keçdi.
- **1–2-ci səviyyədə** (koloda yoxdur) masa kartı da 2-ci sütundadır. Əvvəl ortada idi.
- **Masa** ekranın hündürlüyünə görə uzanır ki, çərçivə bütöv görünsün: SE-də bir az basıqdır. Çərçivə home indikatorunun üstündə bitir, altında masanın kənar rəngi davam edir.
- **Kartlar çərçivənin künc qövslərinə də dəymir.** Bütün şəhərlərin masasında çərçivə eyni yerdə olmalıdır.
- **iPhone SE-də** yuxarı zolaq alçaqdır: qüllələrin ucu və keçidin bir hissəsi düymələrin arxasında qalır.
- **Kartın arxası** 5:7-yə gətiriləndə təxminən 1% uzanıb, gözlə bilinmir.
- **Yaşıl fon** ana ekranda, səviyyə seçimində və ayarlarda qaldı: tapşırıq yalnız oyun ekranı haqqında idi.

### Ekran şəkilləri (`Logs/ScreenPreview`)
Unity-nin Device Simulator pəncərəsində yox, eyni ölçülər və təhlükəsiz zonalarla kodla çəkilib.

| Cihaz | 4×5 (səviyyə 3) | 5×6 (səviyyə 19) | 6×7 (səviyyə 299) |
|---|---|---|---|
| iPhone SE | `layout_se_4x5.png` | `layout_se_5x6.png` | `layout_se_6x7.png` |
| iPhone 12 Pro | `layout_12pro_4x5.png` | `layout_12pro_5x6.png` | `layout_12pro_6x7.png` |
| iPhone 15 Pro Max | `layout_15promax_4x5.png` | `layout_15promax_5x6.png` | `layout_15promax_6x7.png` |

`Logs` qovluğu git-ə düşmür, şəkillər yalnız bu kompüterdədir.

### Editor-da yoxlayın
1. 1-ci səviyyə: əl işarəsi, kartın masa kartına uçması (indi kiçilmir).
2. 19-cu səviyyə: "Çək" kartın arxasıdır; koloda bitəndə solğunlaşır.
3. 10-cu və sonrakı səviyyələr: Joker basanda masa kartında "Joker" yazısı və ulduz.
4. Window > General > Device Simulator: iPhone SE və 15 Pro Max.

## 22 dekabr, dizayn yenilənməsi (0–6-cı mərhələlər)

Altı mərhələnin hamısı bitdi. Testlər: **EditMode 118/118, PlayMode 37/37**. Hər iş ayrıca commit edildi və `main`-ə push olundu.
Testlər redaktorda yox, layihənin surətlərində batchmode ilə işlədi.

### Nə bitdi

| Mərhələ | İş | Commit |
|---|---|---|
| 0 | GDD.md: təsdiqlənmiş 14 qərar | `548e737` |
| 1 | İpucu hərəkətə qədər aktivdir, təkrar basmaq pulsuzdur | `cb48f7b` |
| 1 | "Qələbə yolu yoxdur": yalnız kömək edən açıq vasitə təklif olunur | `25dbb47` |
| 1 | Masa kartı uçan kart çatanda dəyişir, uçan kart mətnin altından keçir | `1be1276` |
| 1 | Kilidli səviyyə: kilid titrəyir, "Əvvəlcə N-i keç" | `de46336` |
| 1 | Əvvəlki / növbəti şəhər düymələri | `29ebddb` |
| 1 | Bütün düymələrin toxunma sahəsi ən azı 44×44 pt | `2d69a8b` |
| 1 | Yerləşmə: sikkə sağda, lövhə mərkəzdə, kənarlardan 8 pt, üç iPhone üçün test | `bbe8aab` |
| 1 | Öyrətmə əli kartların rəqəmini, işarəsini, oxunu örtmür | `925c890` |
| 2 | Kartlar 5:7, aşağı panel alçaq, SE-də kart eni 44,4 pt | `149f8b6` |
| 2 | Rəqəmlər üçün bir hesablanan ölçü | `126dd82` |
| 2 | İşıqlandırma yalnız 1–10, ayar açarı silindi | `0f6f805` |
| 2 | Rəqəmlər bir az böyüdü | `0972b95` |
| 2 | "Çətin" / "Çox çətin" nişanları və başlanğıc banneri, sikkə ×2 / ×3 | `38f1d24` |
| 3 | Sabit forma + 8 paylama, gizli şans, dəqiq həlledici, 1–2-də "Çək" yoxdur | `bace4bd` |
| 4 | Ulduzlar kolodada qalan kartlara görə | `31af6e9` |
| 4 | Seriya zolağı, mükafat, rəng zənciri, 11-ci səviyyədə izah | `0728f9c` |
| 5 | "+3 kart ilə davam et", "+2 kartla başla", `IRewardedAds` | `0a592f1` |
| 6 | Bot aləti repoda, README, `docs/difficulty.md` | `7724fb2` |

### Qərarlar (sual verilmədi, mən seçdim)
**Gizli şans**
- Kömək yalnız oyunçu ilişəndə işləyir. Götürülə bilən kart varkən çəkəndə koloda olduğu kimi gəlir.
- Son kartlarda ehtimal ən çox 97%-dir. Heç vaxt 100% olmur.
- Öyrətmədə (3-cü səviyyə) ilişəndə uyğun kart həmişə gəlir.

**Paylama və balans**
- Cəhd ilk hərəkətdən sayılır: səviyyəni açıb çıxmaq paylamanı dəyişmir.
- Qələbə faizi = "ağılsız" və "ağıllı" botun ortası. Paylama yalnız hədəfin içindədirsə saxlanır (1000 təzə oyunla təkrar yoxlanır).
- 11-ci səviyyədən "ağıllı" bot ən azı 5% çox udmalıdır. Yəni düşünmək fayda verməlidir.
- Çətin: 15, 20, 30, 40, 45, 55... Çox çətin: 25, 37, 50, 62, 75, 87, 100... Nişanlı səviyyələr yan-yana gəlmir.

**Ulduz və seriya**
- 3 ulduzu bot qələbələrinin təxminən 30%-i, ən azı 2 ulduzu təxminən 70%-i alır. İtirilən can artıq ulduza təsir etmir.
- Qələbə pəncərəsi kolodada neçə kart qaldığını və 3 ulduz üçün neçə lazım olduğunu yazır.
- Seriya zolağı: 1-ci dolma 15 sikkə, 2-ci dolma 1 Joker, hər səviyyədə cəmi bir dəfə. İkisi də alınıbsa, zolaq görünmür.

**Təkliflər**
- "+3 kart ilə davam et": 1-ci dəfə reklam və ya 120 sikkə, 2-ci dəfə yalnız 240 sikkə, sonra yoxdur. Can bitibsə, +1 can verilir.
- Təklif yalnız həlledici sübut edəndə çıxır ki, bu kartlarla səviyyə həqiqətən udulur.
- Lövhədə 5 və ya az kart qalanda başlıq "Az qaldı!" olur.
- "+2 kartla başla": eyni səviyyədə 3 dəfə ard-arda uduzandan sonra. "Xeyr" də, "Bəli" də sayğacı sıfırlayır. Davam edilən oyun uduzma sayılmır.

**Digər**
- Reklam SDK yoxdur: reklam düyməsi mükafatı dərhal verir (`InstantRewardedAds`). M3-də yalnız bu sinif əvəz olunacaq.
- "Reklamları sil" bayrağı hazırdır (`Purchases.RemoveAds`), amma oyunda onu hələ heç nə açmır.

### Ölçülər
Tam cədvəl: `docs/difficulty.md`. Hər paylamanı hər bot 500 dəfə, paylamanı seçəndə işlənməyən təsadüfi oyunlarla oynayıb.

| Qrup | Hədəf | Orta | Səviyyələr |
|---|---|---|---|
| 1–10 | 90–100% | 99% | 97–100% |
| Adi (232) | 70–85% | 78% | 75–81% |
| Çətin (35) | 40–55% | 48% | 45–51% |
| Çox çətin (23) | 25–35% | 30% | 29–32% |

Hədəfdən kənar səviyyə yoxdur.

**Son kartlarda uyğun gəlməyən çəkişlər**

| | Son 1 kart | Son 2 kart | Bir faydasız çəkişdən sonra |
|---|---|---|---|
| Adi | 17% | 15% | 5–6% |
| Çətin | 25% | 23% | 11–12% |
| Çox çətin | 38% | 57% (qat 3 burada işləmir) | 21% (son 1 kart) |

Çox çətində bu, nadir deyil: GDD-yə görə orada kömək yalnız son 1 kartdadır və aşağıdan başlayır.

**Uyğun kart neçənci çəkişdə gəlir:** 1-ci 71%, 2-ci 22%, 3-cü 5–6%, 4-cü və sonra 1–2%.
Paylamalar bir-birindən fərqlidir: orta say 1,15-dən 1,65-ə qədər (ən çox 2,76), sabit naxış yoxdur.

**İpucu:** 8748 sorğu, ən yavaşı 0,26 saniyə. Sona qədər izlənən 1192 ipucunun hamısı qələbəyə apardı.

**Davam təklifi:** "ağılsız" botun 269 uduzmasının 215-də (80%) çıxdı. Qalanında 3 əlavə kartla qələbə tapılmadı. "+2 kartla başla" yoxlanan 97 səviyyənin hamısında mümkündür.

### Nə qaldı
- Real telefonda heç nə yoxlanmayıb. Yerləşmə yalnız iPhone SE, 12 Pro və 15 Pro ölçülərində testlə və şəkillə yoxlanıb.
- Animasiyaları (kartın uçması, işarənin parlaması, bannerin itməsi) gözlə görməmişəm.
- Faizlər botundur. Real oyunçuların nəticəsi fərqli ola bilər.
- GDD-də olub hələ yazılmayanlar: üzü aşağı və buzlu kartlar, xəritə, gündəlik tapmaca, "ikiqat al", səs, reklam SDK, mağaza.
- `CardArrows.slnx` və `ProjectSettings.asset` dəyişikliklərini Unity özü edib, commit etmədim.

### Editor-da yoxlayın
**Mərhələ 1**
1. 12-ci səviyyədə İpucunu iki dəfə basın: say yalnız bir dəfə azalmalıdır.
2. Kart götürün: masa kartı yalnız uçan kart çatanda dəyişməlidir.
3. 1–2-ci səviyyədə "Çək" düyməsi olmamalıdır. Əl heç bir kartın rəqəmini və oxunu örtməməlidir.
4. Səviyyələr ekranında kilidli səviyyəyə basın: kilid titrəməli, "Əvvəlcə N-i keç" yazılmalıdır. 20-dən sonra şəhər düymələri görünməlidir.
5. Device Simulator-da iPhone SE, 12 Pro və 15 Pro seçin: heç nə çentikin və ya aşağı xəttin altına düşməməlidir.

**Mərhələ 2**
6. 10-cu səviyyədə sarı çərçivə var, 11-də yoxdur. Ayarlarda işıqlandırma açarı yoxdur.
7. 15 və 25-ci səviyyənin əvvəlində narıncı "Çətin" və qırmızı "Çox çətin" banneri çıxıb itməlidir.

**Mərhələ 3**
8. Eyni səviyyəni açıb bir kart götürün, sonra "Yenidən" basın: kartların yeri eyni, rəqəmləri başqa olmalıdır.
9. Kart çəkin, "Geri al" basın, yenə çəkin: eyni kart gəlməlidir.

**Mərhələ 4**
10. 11-ci səviyyədə izah cümləsi, zolaq və masa kartının işarəsində parıltı görünməlidir. Çəkəndə zolaq boşalmalıdır.
11. Udanda pəncərədə "Kolodada qalan kart" yazılmalıdır.

**Mərhələ 5**
12. Qəsdən uduzun: davam təklifi çıxmalı, "Xeyr" başqa düymələrlə eyni ölçüdə olmalıdır. Bəzən təklif çıxmır: həmin vəziyyət 3 kartla da udulmur.
13. Eyni səviyyədə 3 dəfə uduzun və "Xeyr" deyin. Növbəti cəhddə "+2 kartla başla" təklifi çıxmalıdır.

**Mərhələ 6**
14. **CardArrows → Balance report**: `docs/difficulty.md` yenilənməli, Console-da hədəfdən kənar səviyyə olmamalıdır.

---

# Əvvəlki hissələr


22 dekabr 2026-cı il: 1 saatlıq avtonom iş (sahib yox idi, sual verilmədi).
Hər iş kompilyasiyadan və EditMode testlərindən keçdi (sonda **58/58**), ayrıca commit edildi və `main`-ə push olundu.
Heç bir əmr bloklanmadı, heç bir işdə 10 dəqiqədən çox ilişib qalmadım.

| # | İş | Commit |
|---|---|---|
| 1 | Ox və kart rəngləri kodla çəkilən şəkillərlə | `1253cb1` |
| 2 | Yaddaş: açılmış səviyyələr, ulduzlar, sikkələr | `4db9eee` |
| 3 | Kömək vasitələri: İpucu, Geri al, Joker | `fdc1437` |
| 4 | 1–3-cü səviyyə öyrətməsi | `6b535d1` |
| 5 | Ana ekran və Bakının 20 səviyyəlik seçimi | `26b2e6b` |
| 6 | Ayarlar ekranı (EN / AZ) | `e5c8199` |
| 7 | Animasiyalar | `6210177` |

---

## Verdiyim qərarlar və səbəbləri

### 1. Ox və rənglər
- TextMeshPro yox, **kodla çəkilən sprite-lar** seçdim (`UI/Icons.cs`). Səbəb: TMP-də "Essential Resources" əl ilə
  import olunmalı və bu simvolları olan şrift tapılmalıdır. Sprite-lara heç nə lazım deyil, iPhone-da boş kvadrat çıxmır.
- Kodla çəkilənlər: ox, 4 kart rəngi, ürək, ulduz, kilid, əl, sikkə, dairə və kartlar üçün yumru künclü düzbucaqlı.

### 2. Yaddaş
- Siz PlayerPrefs dediniz, GDD 15.3-də isə JSON faylı yazılıb. PlayerPrefs etdim, amma `ISaveService` interfeysi
  arxasında. Sonra dəyişmək lazım olsa, bir sinif yazmaq kifayətdir.
- **Sikkə (sizin təsdiqiniz lazımdır):** tam mükafat (10 + 5 × ulduz, çətin səviyyədə 2×) səviyyə yalnız
  **ilk dəfə** udulanda verilir. Təkrar oynayanda yalnız yeni qazanılan ulduzlara görə verilir. Səbəb: əks halda
  1-ci səviyyəni dəfələrlə oynayıb sonsuz sikkə toplamaq olar. GDD bu barədə heç nə demir.
- Şəhər bonusu (+100) 20, 40, ... səviyyələr ilk dəfə udulanda bir dəfə verilir.

### 3. Kömək vasitələri
- **Geri al** son hərəkəti (kart götürmə, kolodadan çəkmə, joker) ləğv edir. GDD-yə uyğun olaraq itirilmiş canı qaytarmır.
- **Joker:** masa kartı istənilən rəqəmlə uyğunlaşan jokerə çevrilir.
- **Açılma və pulsuz say:** İpucu 5-ci səviyyədə (3 ədəd), Joker 10-cu səviyyədə (2 ədəd), Geri al 15-ci səviyyədə
  (3 ədəd) açılır. Pulsuz ədədlər bir dəfə verilir. Ədəd bitəndə düymə vasitəni sikkəyə alır: 60 / 90 / 40.
- **İpucu necə tapılır:**
  1. Əvvəlcə səviyyənin planlanmış həlli bu vəziyyətdən hələ işləyirmi, ona baxılır. Bu, dərhal olur.
  2. İşləmirsə, həlledici (solver) axtarır.
  3. Axtarış çox böyük olsa, hər hansı düzgün hərəkət göstərilir.
  4. Qələbə yolu artıq qalmayıbsa, bunu yazır və ipucunu **xərcləmir**.

  Səbəb: böyük səviyyələrdə (məsələn, 246) həlledici başlanğıcdan 2 milyondan çox vəziyyətə baxmalı olurdu. Kartlar
  azaldıqca isə tez işləyir.
- İpucu karta (və ya "Çək" düyməsinə) işarə edən əl ilə göstərilir.

### 4. Öyrətmə
- **1-ci səviyyə:** 6 kart, rəqəmlər bir düz ardıcıllıqdır, koloda lazım deyil. Əl həmişə növbəti düzgün karta işarə edir.
  GDD 9 (6 kart) GDD 4.2 cədvəlindən (8–10 kart) üstün tutuldu, çünki daha konkret qaydadır.
- **2-ci səviyyə:** 8 kart, rəqəm qaydası öyrədilir, yalnız mətn.
- **3-cü səviyyə:** 10 kart, qısa seriyalar olduğu üçün koloda mütləq lazımdır. Hərəkət qalmayanda əl "Çək" düyməsini göstərir.
- Mətnlər GDD 9-dakı cümlələrdir.
- Diqqət: bu dəyişiklikdən sonra 1–3-cü səviyyələr əvvəlkindən fərqli görünür.

### 5. Ana ekran və səviyyə seçimi
- **Yeni oyunçu** oyunu açanda menyu görmür, dərhal 1-ci səviyyə başlayır (GDD 9). **Qayıdan oyunçu** ana ekranı görür.
- **Ana ekran:** ad, sikkələr, şəhər, "Oyna – Səviyyə N" (ən son açıq səviyyə), Səviyyələr, Ayarlar.
- **Səviyyə seçimi:** cari şəhərin 20 səviyyəsi 4×5 şəbəkədə.
  - Kilidli səviyyə boz rəngdə, üstündə kilid.
  - Çətin səviyyə qırmızı dairədə.
  - Növbəti səviyyənin ətrafında sarı halqa var.
  - Hər dairənin altında ulduzlar, küncdə şəhərin ümumi ulduz sayı.
- 15 şəhərin hamısı üçün işləyir: Bakıdan sonra İstanbul göstərilir.
- Oyun ekranına "Menyu" düyməsi, qələbə/uduzma pəncərəsinə də "Menyu" əlavə olundu.

### 6. Ayarlar
- **Açarlar:** musiqi, səslər, vibrasiya, kartların işıqlanması, dil (English / Azərbaycan) və versiya nömrəsi.
- **Dil:** dəyişəndə ekran dərhal yeni dildə yenidən çəkilir. Dil seçilməyibsə, cihazın dili götürülür
  (Azərbaycan dili olan cihazda AZ, qalanlarında EN).
- **İşıqlandırma** söndürüləndə götürülə bilən kartlar sarı yanmır. Bu, GDD 2.7-dəki "çətin rejim"dir.
- Musiqi, səs və vibrasiya açarları yadda saxlanır, amma hələ heç nə etmir: səs və vibrasiya M5-dədir.
- Gizlilik siyasəti, şərtlər və "Alışları bərpa et" M6-ya saxlanıldı.

### 7. Animasiyalar
- Götürülən kart qövs üzrə masa kartının üstünə uçur, masa kartı qısa böyüyüb kiçilir.
- Kolodadan çəkəndə və joker istifadə olunanda masa kartı yenə böyüyüb kiçilir.
- Yolu bağlı karta toxunanda kart titrəyir, yolu kəsən kart qırmızı yanır, itirilən ürək döyünür.
- Qələbə və uduzma pəncərəsi böyüyərək açılır, ulduzlar bir-bir çıxır.

### Əlavə alətlər (Unity menyusu → CardArrows)
- **Export icon preview:** ikonları PNG kimi `Logs/IconPreview/` qovluğuna yazır.
- **Export screen previews:** ekranların şəklini EN və AZ dillərində `Logs/ScreenPreview/` qovluğuna yazır.
  Sizin irəliləyişinizə toxunmur. Ekranların görünüşünü bununla yoxladım.

---

## Nə qaldı
- **M2-dən:**
  - ~~`levels.json`~~: hazırdır (bax: dördüncü hissə). Çətinlik balı və bala görə sıralama (GDD 3.4) hələ yoxdur.
  - GDD 5.4-dəki sürüşən səyahət xəritəsi hələ yoxdur, indi sadə səviyyə şəbəkəsi var.
  - Hər şəhər üçün masa rəngi yoxdur (GDD 5.2).
  - Səyahət albomu yoxdur.
- **Uduzanda "davam et"** (GDD 6.3) yazılmayıb, M3 işidir.
- **Animasiyaları gözlə yoxlamamışam:** batch rejimdə animasiya görünmür.
- Bu dəyişiklikləri GDD.md-yə yazmamışam, çünki hələ təsdiqiniz yoxdur. Təsdiq etsəniz, GDD-ni yeniləyərəm.
  Bunlar: sikkə qaydası, 1-ci səviyyədə 6 kart, yeni oyunçunun dərhal oyuna düşməsi.
- `ProjectSettings/ProjectSettings.asset` və `CardArrows.slnx` fayllarını Unity Editor özü dəyişib (boş iOS ikon
  yerləri). Onlara toxunmadım və commit etmədim.

## Sizin yoxlamalı olduqlarınız
1. **Yeni oyunçu kimi başlayın:** Unity-də Edit → Clear All PlayerPrefs, sonra Play.
   1-ci səviyyə dərhal açılmalı, əl karta işarə etməlidir.
2. **1–3-cü səviyyələr:** mətnlər oxunurmu? 3-cü səviyyədə hərəkət qalmayanda əl "Çək" düyməsini göstərirmi?
3. **Kömək vasitələri:** 5, 10 və 15-ci səviyyələrə çatanda düymələr çıxırmı və pulsuz say verilirmi?
   İpucu, Geri al və Joker işləyirmi? Ədəd bitəndə sikkə çıxılırmı?
4. **Qələbədən sonra:** "Menyu" → Səviyyələr ekranında ulduzlar və açılmış səviyyələr düzgün görünürmü?
   Oyunu bağlayıb yenidən açanda yadda qalırmı?
5. **Ayarlar:** dili dəyişin, bütün ekranlar o dildə olmalıdır. İşıqlandırmanı söndürün, sarı çərçivələr itməlidir.
6. **Animasiyalar:** kartın uçması, ulduzların bir-bir çıxması gözəl görünürmü? Çox sürətli və ya yavaşdırmı?
7. **Sikkə qaydasını təsdiqləyin:** tam mükafat yalnız ilk qələbədə verilir.
8. **Telefonda:** indi iOS build-i işə salmağa dəyər (GitHub → Actions → "iOS test build").
   Ox və kart rəngləri artıq şəkil olduğu üçün telefonda boş kvadrat çıxmamalıdır.

---

## 22 dekabr, ikinci hissə

- GDD.md yeniləndi (`a7271c5`): sikkə qaydası, öyrətmə səviyyələrinin kart sayı (6 / 8 / 10), yeni oyunçunun dərhal
  1-ci səviyyəyə düşməsi.
- **Ədalətli koloda** (`Core/FairStock.cs`, GDD 2.2): ilişəndə kolodadan gələn kart yolu açıq kartlardan birinə ±1
  uyğun olur. Adi səviyyədə hər dəfə, çətin səviyyədə yalnız 3 və daha az kart qalanda; 1–2 kart qalanda həmişə.
  Ayrıca testlər: `Tests/EditMode/FairStockTests.cs` (13 test). Hamısı birlikdə 71/71 keçir.
- **İpucu ədalətli kolodanı nəzərə alır:** həlledici hər çəkişdə oyunun verəcəyi eyni kartı hesablayır.
  Ədalətli koloda xilas edə bilirsə, əl "Çək" düyməsini göstərir, "qələbə yolu yoxdur" demir.
  Testlər: `Tests/EditMode/FairStockHintTests.cs` (5 test). Hamısı birlikdə 76/76 keçir.
- **Yoxlayın:** çətin olmayan səviyyədə qəsdən ilişin və "Çək" basın: gələn kart açıq kartlardan birinə uyğun
  olmalıdır. Son 1–2 kartda da çəkiş həmişə uyğun gəlməlidir.

---

## 22 dekabr, üçüncü hissə: 13 problem

Unity redaktoru açıq idi (layihəni kilidləyir), ona görə testləri və ekran şəkillərini layihənin
müvəqqəti surətində batchmode ilə işlətdim. Redaktoru bağlamadım. Yeni faylların `.meta` faylları da o surətdən
götürülüb, ona görə GUID-lər sabitdir. Redaktora qayıdanda Unity yeni faylları özü import edəcək.
Testlər: **EditMode 94/94, PlayMode 9/9 keçir.** `CardArrows.slnx` və `ProjectSettings.asset`
(redaktorun öz dəyişiklikləri) yenə commit edilmədi.

| # | Problem | Nə etdim | Commit |
|---|---|---|---|
| 1 | Kartlar toxunuşa cavab vermir | `UI/RaycastProbe.cs`: hər kartın mərkəzinə və 4 küncünə `EventSystem.RaycastAll` atır. Menyu: **CardArrows → Debug raycast** (Play rejimində). PlayMode test 1–20-ci səviyyələri yoxlayır, uçan kart zamanı da. Uçan kart artıq toxunuşu tutmur (`CanvasGroup.blocksRaycasts=false`). | `ffcb225`, `72184cf` |
| 2 | Təkrar kartlar | Rəqəm səviyyədə ən çox 4 dəfə; rənglər real dəstdəki kimi paylanır. Ədalətli koloda yalnız boş rəqəm+rəng gətirir. Testlər: 1–300, 1000 təsadüfi seed, ədalətli koloda ilə "səhlənkar oyun". | `87fa9ec` |
| 3 | Rəqəmlər dar aralıqda | Yeni ardıcıllıq cari rəqəmdən 3+ addım uzaqda, az işlənmiş rəqəmdən başlayır. 12+ kartlı səviyyədə ≥8 fərqli rəqəm (4–300 test). Həll oluna bilmə testləri keçir. | `2636d0a` |
| 4 | 1–3-də can itməsin | `GameState.ForgiveBlocked`; titrəmə, qırmızı kart və izah qalır, can/ulduz itmir. | `622a3f7` |
| 5 | 3-cü səviyyənin mətni | `Meta/Tutorial.cs`: "Çək" mətni və əl yalnız hərəkət olmayanda; qalan vaxt əsas qayda mətni. | `084b8af` |
| 6 | Əl kartı örtür | Barmaq kartın aşağı-sağ küncündə; sağ kənarda əl güzgü kimi çevrilir, aşağıda yuxarıdan göstərir, ekrandan çıxmır. PlayMode test. | `2822e3b` |
| 7 | Səhv mesajı qalır | 2 saniyədən sonra öyrətmə mətni qayıdır. PlayMode test. | `c570a60` |
| 8 | İpucu + ədalətli koloda | Əvvəl edilmişdi (`68fd7a0`), testləri (`FairStockHintTests`) yenə keçir. | `68fd7a0` |
| 9 | "Qələbə yolu yoxdur" mesajı | 15-ci səviyyədən əvvəl (Geri al yoxdur): "Qələbə yolu yoxdur. Yenidən başla." | `bc05ff8` |
| 10 | Tək hərəkət = pulsuz ipucu | İşıqlandırma açıq və cəmi 1 hərəkət (kart və ya "Çək") varsa, ipucu pulsuzdur. | `bc05ff8` (9 ilə bir commit) |
| 11 | Safe area | Bütün ekranlar və pop-up-lar safe area içində; dəyişəndə yenidən tətbiq olunur. Ekran şəkilləri indi iPhone SE və iPhone 12 Pro ölçüsündə. | `6557c2a` |
| 12 | Lövhə bütün yeri tutsun | Yuxarı və aşağı panellər sabit hündürlükdə, lövhə aradakı bütün yeri tutur; kartlar maksimum, həmişə 2:3. SE-də sığır (şəkillərdə yoxladım). | `6557c2a` (11 ilə bir commit) |
| 13 | Pop-up və naviqasiya | Uduzma paneli "Lövhədə N kart qaldı" yazır, hündürlüyü məzmuna görədir. Menyu/Yenidən səviyyənin ortasında Bəli/Xeyr soruşur, hərəkət yoxdursa soruşmur. | `dd4a8c1` |
| GDD | | 200 başlanğıc sikkə, 1–3-də can itmir, unikal kartlar, pulsuz ipucu, təsdiq qaydası, lövhə düzülüşü. | `ff174ad` |

### Şübhəli və ya həll olunmamış
- **Problem 1:** testlərdə heç bir kartın üstündə gizli element tapılmadı (mərkəz + 4 künc, 1–20-ci səviyyələr,
  uçan kart zamanı da). Tapılan yeganə real səbəb uçan kartın 0,28 saniyə ərzində başqa kartların üstündən
  keçərkən toxunuşu tutması idi; düzəldildi. Yeni düzülüşdə kartlar da tamamilə yenidən yerləşdirildi.
  Problem yenə olsa: Play rejimində **CardArrows → Debug raycast** basın və Console-dakı sarı sətirləri mənə göndərin.
  Telefonda (toxunuşla) ayrıca yoxlamaq lazımdır, çünki testlər siçan/kod toxunuşu ilə işləyir.
- 9 və 10, həmçinin 11 və 12 bir-birinə çox bağlı olduğu üçün cüt-cüt bir commit-də getdi.
- Kart üzərindəki rəqəm şrifti indi kartla birlikdə böyüyür; çox böyük kartlarda (1-ci səviyyə) rəqəm iri görünür.

### Redaktorda yoxlayın (problem nömrəsinə görə)
1. Play → bir neçə səviyyədə kartların **sağ yarısına**, xüsusən sağ sütunda, toxunun. Sonra **CardArrows → Debug raycast**:
   Console-da "all cards receive taps" yazmalıdır.
2. Bir səviyyədə eyni kartı (məs. iki dənə 7♥) axtarın: olmamalıdır. Çəkişlərdə də.
3. 6-cı səviyyəyə baxın: rəqəmlər A-dan K-ya qədər geniş yayılmalıdır.
4. 1–3-cü səviyyədə qəsdən bağlı karta toxunun: ürək itməməlidir, qələbədə 3 ulduz.
5. 3-cü səviyyə: əvvəl əsas qayda mətni; hərəkət qalmayanda "Hərəkət yoxdursa…" və "Çək"ə işarə edən əl.
6. 1-ci səviyyə və ipucu: əl kartın aşağı-sağ küncündə, ox və rəqəm görünür; sağ və aşağı kənardakı kartlarda da.
7. Səhv toxunuşdan sonra mesaj 2 saniyəyə itir, öyrətmə mətni qayıdır.
8. Adi səviyyədə ilişin və İpucu basın: "Çək" göstərilməlidir.
9. 5–14-cü səviyyədə qələbə yolu itəndə İpucu: "Qələbə yolu yoxdur. Yenidən başla."
10. Ayarlarda işıqlandırma açıq, tək bir hərəkət qalanda İpucu: sayı azalmamalıdır.
11–12. Game görünüşündə ölçünü dəyişin (məs. 750×1334 və 1170×2532) və ya **Device Simulator**-da iPhone SE /
   iPhone 12 Pro seçin: hər şey safe area içində, lövhə panellər arasında, kartlar 2:3.
   Hazır şəkillər: **CardArrows → Export screen previews** → `Logs/ScreenPreview` (`se_*`, `12pro_*`).
13. Uduzun: panel kiçik, "Lövhədə N kart qaldı" yazır. Bir kart götürün, sonra Menyu və Yenidən: sual çıxmalıdır;
   yeni başlanan səviyyədə sual çıxmamalıdır.
- **Telefon:** bu dəyişikliklər (toxunuş, safe area, düzülüş) telefonda yoxlanmağa dəyər: GitHub → Actions → "iOS test build".

---

## 22 dekabr, dördüncü hissə: levels.json

- 300 səviyyə əvvəlcədən yaradılıb `Assets/Resources/levels.json` faylına yazıldı (təxminən 95 KB). Oyun səviyyəni oradan oxuyur.
- **Səviyyələr dəyişməyib:** eyni generator və eyni seed-lərdir, ona görə irəliləyiş və ulduzlar təsirlənmir.
- **Yaradan alət:** `Assets/Editor/LevelBaker.cs`, menyu **CardArrows → Bake levels.json**. Hər səviyyəni yoxlayır:
  lövhə ölçüsü, kart sayı, təkrar kart, planlanmış həll. Biri səhv olsa, fayl dəyişmir.
- **Diqqət:** generator və ya `LevelParams` dəyişəndə bu menyunu yenidən işə salmaq lazımdır.
- Faylda səviyyə tapılmasa və ya korlansa, oyun onu əvvəlki kimi özü yaradır və Console-a yazır (`UI/LevelLibrary.cs`).
- Testlər: **EditMode 99/99, PlayMode 10/10 keçir.**
- **Qalıb:** çətinlik balı və səviyyələrin bala görə sıralanması (GDD 3.4).
