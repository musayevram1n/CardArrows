# PROGRESS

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
