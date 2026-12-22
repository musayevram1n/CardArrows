# AUDIT: Card Arrows

## Vəziyyət: 22 dekabr 2026, dizayn yenilənməsindən sonra

| # | Köhnə problem | Vəziyyət | Nə edildi |
|---|---|---|---|
| 1 | Koloda son 1–2 kartda bəzən uyğun gəlmir | **düzəldi (qayda dəyişdi)** | Yeni gizli şans (GDD 2.9). Kömək kartı 3 mənbədən tapılır, ona görə "əvəz tapılmadı" halı qalmadı. Uyğunsuz çəkiş indi qəsdən mümkündür, amma nadirdir: son 1–2 kartda adi səviyyədə 16%, Çətində 24%; bir faydasız çəkişdən sonra 5–12%. Çox çətində nadir deyil: son 1 kartda 38%, son 2 kartda 57% (GDD-yə görə orada kömək yalnız son 1 kartdadır). |
| 2 | İpucu səhv "yol yoxdur" deyir | **düzəldi** | Həlledici oyunun öz qaydasını işlədir və çəkilmiş kartları yadda saxlayır. 8748 ipucu yoxlandı: sona qədər izlənən 1192 ipucunun hamısı qələbəyə apardı. Köhnə səhv hallar `SolverExactTests`-dədir. |
| 3 | 1-ci səviyyədə "Çək" səviyyəni udulmaz edir | **düzəldi** | 1–2-də koloda və düymə yoxdur, 3-də yalnız ilişəndə işləyir. Test 1–3-də bütün mümkün gedişləri yoxlayır: heç biri uduzdurmur. |
| 4 | Çətinlik əyrisi qeyri-bərabərdir | **düzəldi** | 300 səviyyənin hər 8 paylaması botla hədəfə salındı: `docs/difficulty.md`. |
| 5 | Mesaj Jokeri xatırlatmır | **düzəldi** | Yalnız açılmış və həqiqətən kömək edən vasitə təklif olunur. |
| 6 | Rəqəm kartdan çıxır, "10" kiçikdir | **düzəldi** | Hamısı üçün eyni, kartın enindən hesablanan ölçü. Test var. |
| 7 | 6×7 lövhədə kartlar kiçikdir | **düzəldi** | Nisbət 5:7, aşağı panel alçaldı. iPhone SE-də kart 38 pt əvəzinə 44,4 pt enindədir. |
| 8 | Əvvəlki şəhərlərə qayıtmaq olmur | **düzəldi** | Əvvəlki / növbəti şəhər düymələri. |
| 9 | Bəzi düymələr alçaqdır | **düzəldi** | Bütün düymələrin toxunma sahəsi ən azı 44×44 pt-dir. |
| 10 | Əl qonşu kartı örtür | **düzəldi** | Əl heç bir kartın rəqəmini, işarəsini və oxunu örtməyən yer tapır. Test var. |

**Qaldı (yoxlanmayıb):** real telefon və barmaq toxunuşu, animasiyaların gözlə görünüşü.
Aşağıdakı köhnə hesabatdır: cədvəllər və rəqəmlər `eeb839b` versiyasına aiddir.

---

## Köhnə hesabat (`eeb839b`)

Yoxlanan versiya: `eeb839b`. Oyun kodu dəyişdirilməyib; yoxlama `C:\Projects\CardArrows_audit` surətində aparılıb.

## Qısa nəticə
- **Kritik problem tapılmadı.** 1–60 səviyyələrin hamısı planlanmış həll ilə 3 ulduzla udulur.
- **6 orta, 4 kiçik problem** var. Əvvəlcə 1, 2, 3 və 6-nı düzəltməyi təklif edirəm.
- **Kartın sağ yarısı problemi təkrarlanmadı:** 510 972 nöqtə yoxlandı, heç bir kartın və ya düymənin üstü örtülü deyil. Real telefonda, barmaqla yoxlanmayıb.

| # | Problem | Ciddilik |
|---|---|---|
| 1 | Ədalətli koloda bəzən uyğun kart gətirmir | orta |
| 2 | İpucu nadir hallarda səhv cavab verir | orta |
| 3 | 1-ci səviyyədə "Çək" səviyyəni udulmaz edir | orta |
| 4 | Çətinlik əyrisi qeyri-bərabərdir | orta |
| 5 | "Qələbə yolu yoxdur" Jokeri xatırlatmır | kiçik |
| 6 | Rəqəm kartdan çıxır, "10" kiçikdir | orta |
| 7 | 6×7 lövhədə kartlar kiçikdir | kiçik |
| 8 | Əvvəlki şəhərlərə qayıtmaq olmur | orta |
| 9 | Bəzi düymələr alçaqdır | kiçik |
| 10 | Öyrətmədə əl qonşu kartı örtür | kiçik |

## Problemlər

### 1. Ədalətli koloda bəzən uyğun kart gətirmir, son 1–2 kartda da (orta)
- **Harada:** son 1–2 kartda 17, 31, 38, 42 və 55-ci səviyyələr; 17 və 57-də daha çox kart qalanda da olur. Ən pisi 55-cidir: 500 oyunda son 1–2 kartdakı 956 çəkişin 242-si uyğun gəlmədi. 42-cidə 513 çəkişin 49-u.
- **Təkrarlamaq:** 42-ci səviyyəni sarı kartları götürərək, ilişəndə "Çək" basaraq oynayın. Sonda yalnız 7 qalanda çəkilən kart 6 və ya 8 olmaya bilər.
- **Səbəb (yoxlanıb):** iki qayda toqquşur. GDD 2.1 hər kartın (rəqəm + rəng) bir dəfə olmasını, GDD 2.2 isə çəkilən kartın uyğun gəlməsini tələb edir. Bu hallarda lazım olan rəqəmlərin 4 rəngi də artıq səviyyədə var, `FairStock.Choose` əvəz tapmır və adi kartı verir (`Assets/Scripts/Core/FairStock.cs`, `if (ranks.Count == 0) return natural;`).
- **Həll:** əvəz tapılmayanda kolodada hələ çəkilməmiş kartlardan uyğununu önə gətirmək (yer dəyişmək). Dublikat yaranmır. O da yoxdursa, hansı qaydanın üstün olduğuna siz qərar verin və GDD-yə yazın.

### 2. İpucu nadir hallarda səhv "Qələbə yolu yoxdur" deyir (orta)
- **Nəticə:** 990 390 ipucu sorğusunda 17 426 dəfə "yol yoxdur" dedi, 40-ı səhv idi (dəqiq axtarış qələbə yolu tapdı). 24-ü 57-ci səviyyədədir; qalanı 31, 33, 44, 47, 52, 53, 56-da.
- **Əks hal:** 74 387 dəfə ipucunun göstərdiyi yolla sona qədər getdik, 61-də ipucu sonradan "yol yoxdur" dedi (ən çox 33, 29, 52-ci səviyyələrdə). Oyunçu ipucu xərcləyib yenə uduza bilər.
- **Təkrarlamaq:** təsadüfi oyunda nadirdir; audit surətindəki `AuditBot` (seed-lər sabitdir) göstərir.
- **Ehtimal olunan səbəb:** `GameState.IsCardUsed` gələcək çəkişləri "generatorun qurduğu kimi" sayır. Həlledici 2-ci və sonrakı çəkişdə əvvəlki çəkişin dəyişdirilmiş kartını bilmir, ona görə oyunun verəcəyi kartdan fərqli kart hesablaya bilər. `Solver.cs`-dəki "the search is exact" şərhi bu halda düz deyil.
- **Həll:** həlledici çəkilmiş kartları da yadda saxlasın (axtarış açarına daxil etməklə) və ya ədalətli kolodanın seçimi əvvəlki çəkişlərdən asılı olmasın.

### 3. 1-ci səviyyədə "Çək" basmaq səviyyəni udulmaz edir (orta)
- **Təkrarlamaq:** 1-ci səviyyəni açın, heç nə götürmədən "Çək" basın. Bundan sonra qələbə yolu yoxdur (həlledici: Unsolvable).
- **Niyə vacibdir:** bu, yeni oyunçunun gördüyü ilk ekrandır. Koloda bu səviyyədə lazım deyil, amma düymə aktivdir. Kodda belə vəziyyətdə əl işarəsi də itir (`UpdateTutorialPointer` yalnız yol tapılanda göstərir).
- **Həll:** 1-ci (və 2-ci) səviyyədə koloda düyməsini gizlətmək. 2-ci səviyyədə iki lazımsız çəkiş dərhal uduzdurur.
- 30, 41 və 50-ci səviyyələrdə də başlanğıcda bir lazımsız çəkiş qələbəni mümkünsüz edir; bunlar üçün normal çətinlik sayıla bilər.

### 4. Çətinlik əyrisi qeyri-bərabərdir (orta)
Bot "ağılsız" oynayır: təsadüfi düzgün kart götürür, yalnız ilişəndə çəkir, səhv toxunmur.
- **Adi, amma çox çətin:** 57-ci (18% qələbə), 27-ci (58%). 57-ci 60 səviyyənin ən çətinidir, halbuki "çətin" nişanı yoxdur.
- **"Çətin" nişanlı, amma asan:** 20-ci (100%), 55-ci (99%), 45-ci (94%), 15-ci (90%). 2× sikkə boş yerə verilir.
- 57-ci səviyyədə 500 oyunun 234-ü lövhədə 1–2 kart qalanda koloda boş olduğu üçün uduzuldu: ədalətli koloda yalnız kolodada kart olanda kömək edir.
- **Səbəb:** çətinlik yalnız kart sayı və seriya uzunluğu ilə verilir; GDD 3.4-dəki çətinlik balı hələ yazılmayıb.
- **Həll:** botun qələbə faizini bal kimi istifadə edib səviyyələri sıralamaq və ya həmin nömrələrə başqa seed seçmək.

### 5. "Qələbə yolu yoxdur" mesajı Jokeri xatırlatmır (kiçik)
- **Təkrarlamaq:** 10–14-cü səviyyələrdə mesaj yalnız "Yenidən başla" deyir. Botun düşdüyü belə vəziyyətlərin 975-dən 613-də (63%) Joker səviyyəni xilas edirdi. 15-dən sonra 15 059-dan 6 013-ü (40%).
- **Səbəb:** `HintRules.NoWinningMoveKey` yalnız "Geri al"ı yoxlayır.
- **Həll:** Joker açıqdırsa və kömək edirsə, mesajda onu da təklif etmək. GDD 6.2-yə də yazmaq lazımdır.

### 6. Kartın rəqəmi yuxarıdan kənara çıxır, "10" isə çox kiçikdir (orta)
- **Təkrarlamaq:** 300-cü səviyyə, iPhone SE və 12 Pro. 7, 5, 8 və 9-un yuxarısı kartın ağ sahəsindən çıxır. 20-ci səviyyədə də rəqəmlər üst kənara dirənir. "10" qonşu rəqəmlərin təxminən yarısı boydadır, "Q" da kiçikdir.
- **Ehtimal olunan səbəb:** `CardView.cs`-də rəqəm Best Fit ilə böyüyür, amma `UiFactory.Label` `verticalOverflow = Overflow` qoyur. Belə olanda Unity hündürlük limitinə baxmır, ölçünü yalnız en təyin edir.
- **Həll:** kart rəqəmində `verticalOverflow = Truncate` və ya kartın hündürlüyündən hesablanan sabit şrift ölçüsü (hamısı üçün eyni, "10" sığan ölçü).

### 7. 6×7 lövhədə kartlar kiçikdir, yanlarda isə boş yer qalır (kiçik)
- **Harada:** 300-cü səviyyədə iPhone SE-də kart təxminən 38×57 pt-dir; Apple-ın tövsiyəsi ən azı 44×44 pt-dir. Ekran şəklində lövhənin hər yanında təxminən 1/6 en boşdur.
- **Səbəb:** ölçünü hündürlük məhdudlaşdırır: aşağı panel 485, yuxarı panel 210 vahiddir, kart nisbəti isə 2:3-dür.
- **Həll:** aşağı paneli alçaltmaq (masa kartı və "Çək" düyməsi kiçilə bilər) və ya kart nisbətini 3:4-ə yaxınlaşdırmaq. Nisbət GDD-dədir, qərar sizindir.

### 8. Əvvəlki şəhərlərin səviyyələrinə qayıtmaq olmur (orta)
- **Təkrarlamaq:** 20-ci səviyyəni udun, sonra Ana ekran → Səviyyələr. Yalnız İstanbul (21–40) görünür, Bakıya keçid yoxdur. Ulduzları artırmaq üçün geri qayıtmaq mümkün deyil.
- **Səbəb:** `HomeScreen.cs` yalnız cari şəhəri açır, `LevelSelectScreen`-də şəhər dəyişmə düyməsi yoxdur. (Kod oxunaraq tapılıb.)
- **Həll:** GDD 5.4-dəki xəritə hazır olana qədər "əvvəlki / növbəti şəhər" düymələri.

### 9. Bəzi düymələr barmaq üçün alçaqdır (kiçik)
- **Harada (iPhone SE / 12 Pro):** Menyu, Yenidən, Geri və kömək vasitələri 33 / 38 pt hündürlükdədir; ayarlardakı düymələr 36 / 41 pt; təsdiq pəncərəsində Bəli və Xeyr SE-də 42 pt. Apple-ın tövsiyəsi ən azı 44 pt-dir.
- **Həll:** görünüşü saxlayıb toxunma sahəsini böyütmək (`Image.raycastPadding`) və ya hündürlüyü artırmaq.

### 10. Öyrətmədə əl işarəsi qonşu kartın rəng nişanını örtür (kiçik)
- **Təkrarlamaq:** 1-ci səviyyə. Əl 4♣-ə göstərir, amma altındakı 9♠-in ♠ nişanının üstünə düşür. Toxunuşa mane olmur.
- **Həll:** əli bir az sağa çəkmək və ya kiçiltmək.

## Kartın sağ yarısı niyə basılmırdı?
- Hər kart və düymədə 7×7 nöqtə (mərkəz, künclər, bütün sağ yarı) `EventSystem.RaycastAll` ilə yoxlandı: 1–60 səviyyələr, iki telefon ölçüsü, iki dil. İngilis dilində əlavə olaraq ipucu əli görünəndə, kart uçanda və "Geri al"dan sonra.
- Bot 60 səviyyəni kartların **sağ kənarına** (enin 95%-i) toxunaraq oynadı və hamısını uddu.
- Düyməyə aid olmayan `raycastTarget=true` elementləri: `Felt` (fon), `Emblem` (ana ekran), `Top` (masa kartı), pəncərələrdə `Dim` və `Box`. Heç biri kartı və ya öz pəncərəsinin düyməsini örtmür. `Emblem` və `Top` üçün söndürmək olar.
- **Ehtimal (sübut deyil):** köhnə versiyada uçan kart 0,28 saniyə ərzində toxunuşu tuturdu; `ffcb225` bunu düzəldib. Problem yeni versiyada da olsa, ekranın ölçüsünü və kartı yazın, sonra Play rejimində **CardArrows → Debug raycast** basın.

## Düzgün işləyənlər
- **Dublikat kart:** yoxdur (lövhə, masa kartı, koloda və ədalətli kolodanın gətirdikləri).
- **Rəqəm müxtəlifliyi:** 12 və daha çox kartlı bütün səviyyələrdə 8–13 fərqli rəqəm.
- **Ədalətli koloda:** 1-ci problemdən başqa qaydaya uyğundur. Çətin səviyyədə yalnız 3 və daha az kart qalanda qarışır; "Geri al"dan sonra eyni kart gəlir.
- **Can və ulduz:** 1–3-də can itmir; sonra 0 / 1 / 2 səhv = 3 / 2 / 1 ulduz, 3-cü səhvdə uduzma.
- **Sikkə:** başlanğıc 200; 60 səviyyədən sonra 2300, GDD ilə eynidir. Təkrar oyunda yalnız yeni ulduzların fərqi verilir.
- **Vasitələr:** İpucu 5-də (3 pulsuz), Joker 10-da (2), Geri al 15-də (3). Daha tez görünmür və açılmamış vasitə təklif edilmir.
- **İpucunun sürəti:** ən yavaşı 33 ms (bu kompüterdə).
- **Ekranlar:** safe area hər iki telefonda düzgündür, EN və AZ mətnlər sığır. İngiliscə çıxış sualı iki sətrə keçir ("lost." tək qalır), amma sığır.
- **Kart ölçüsü:** 5×6 lövhədə SE-də 45×67 pt, 12 Pro-da 51×77 pt.
- **Mövcud testlər:** PlayMode 10/10, EditMode 99/99.

## Səviyyə cədvəli
"Ağılsız" bot hər səviyyəni 500 dəfə oynayıb. "Uyğunsuz" sütunu: son 1–2 kartda uyğun gəlməyən çəkişlər / bütün belə çəkişlər.

| Səviyyə | Kart | Fərqli rəqəm | Koloda | Qələbə | Uduzanda qalan kart (orta) | Uyğunsuz |
|---|---|---|---|---|---|---|
| 1 | 6 | 6 | 1 | 100% | – | 0 / 0 |
| 2 | 8 | 5 | 2 | 100% | – | 0 / 290 |
| 3 | 10 | 9 | 4 | 100% | – | 0 / 0 |
| 4 | 12 | 8 | 5 | 100% | – | 0 / 302 |
| 5 (çətin) | 14 | 13 | 4 | 76% | 4,0 | 0 / 317 |
| 6 | 12 | 9 | 5 | 100% | – | 0 / 0 |
| 7 | 13 | 8 | 5 | 100% | – | 0 / 344 |
| 8 | 14 | 11 | 5 | 90% | 1,9 | 0 / 197 |
| 9 | 14 | 10 | 6 | 100% | – | 0 / 583 |
| 10 (çətin) | 15 | 11 | 5 | 55% | 6,9 | 0 / 106 |
| 11 | 13 | 9 | 5 | 100% | – | 0 / 310 |
| 12 | 15 | 10 | 6 | 100% | – | 0 / 499 |
| 13 | 15 | 11 | 5 | 100% | 1,0 | 0 / 539 |
| 14 | 16 | 11 | 6 | 100% | – | 0 / 610 |
| 15 (çətin) | 17 | 11 | 5 | 90% | 5,0 | 0 / 512 |
| 16 | 15 | 9 | 5 | 100% | 1,0 | 0 / 395 |
| 17 | 17 | 9 | 6 | 99% | 3,0 | 1 / 385 |
| 18 | 17 | 12 | 6 | 80% | 2,5 | 0 / 379 |
| 19 | 18 | 12 | 6 | 97% | 1,0 | 0 / 396 |
| 20 (çətin) | 18 | 11 | 6 | 100% | – | 0 / 609 |
| 21 | 18 | 9 | 6 | 100% | – | 0 / 280 |
| 22 | 18 | 12 | 6 | 79% | 2,1 | 0 / 368 |
| 23 | 18 | 9 | 6 | 75% | 1,2 | 0 / 511 |
| 24 | 18 | 9 | 6 | 100% | – | 0 / 549 |
| 25 (çətin) | 19 | 11 | 6 | 49% | 6,0 | 0 / 246 |
| 26 | 18 | 11 | 6 | 89% | 1,5 | 0 / 600 |
| 27 | 19 | 11 | 6 | 58% | 1,6 | 0 / 645 |
| 28 | 19 | 8 | 6 | 100% | – | 0 / 383 |
| 29 | 19 | 12 | 6 | 87% | 1,5 | 0 / 318 |
| 30 (çətin) | 20 | 11 | 5 | 39% | 7,9 | 0 / 167 |
| 31 | 18 | 11 | 6 | 98% | 2,3 | 0 / 336 |
| 32 | 19 | 10 | 6 | 100% | 1,0 | 0 / 322 |
| 33 | 19 | 10 | 6 | 82% | 1,3 | 0 / 654 |
| 34 | 19 | 13 | 6 | 100% | – | 0 / 669 |
| 35 (çətin) | 20 | 11 | 6 | 50% | 2,2 | 0 / 203 |
| 36 | 19 | 12 | 6 | 98% | 1,0 | 0 / 649 |
| 37 | 20 | 11 | 6 | 100% | – | 0 / 314 |
| 38 | 20 | 13 | 6 | 96% | 1,3 | 0 / 297 |
| 39 | 20 | 12 | 5 | 84% | 2,1 | 0 / 370 |
| 40 (çətin) | 21 | 10 | 6 | 34% | 6,7 | 0 / 176 |
| 41 | 19 | 11 | 6 | 100% | – | 0 / 256 |
| 42 | 20 | 10 | 6 | 80% | 2,5 | 49 / 513 |
| 43 | 20 | 9 | 5 | 98% | 2,1 | 0 / 520 |
| 44 | 20 | 10 | 5 | 90% | 1,5 | 0 / 441 |
| 45 (çətin) | 21 | 11 | 6 | 94% | 3,8 | 0 / 463 |
| 46 | 20 | 13 | 6 | 100% | – | 0 / 257 |
| 47 | 21 | 13 | 6 | 96% | 1,2 | 0 / 618 |
| 48 | 21 | 13 | 5 | 79% | 1,6 | 0 / 422 |
| 49 | 21 | 11 | 6 | 94% | 1,0 | 0 / 566 |
| 50 (çətin) | 22 | 12 | 6 | 27% | 5,3 | 0 / 101 |
| 51 | 20 | 13 | 7 | 99% | 1,0 | 0 / 572 |
| 52 | 21 | 11 | 6 | 97% | 2,0 | 0 / 450 |
| 53 | 21 | 13 | 6 | 99% | 1,0 | 0 / 597 |
| 54 | 21 | 12 | 6 | 100% | – | 0 / 481 |
| 55 (çətin) | 22 | 11 | 7 | 99% | 1,0 | 242 / 956 |
| 56 | 21 | 10 | 6 | 100% | – | 0 / 429 |
| 57 | 22 | 11 | 6 | 18% | 2,6 | 0 / 247 |
| 58 | 22 | 10 | 6 | 93% | 1,1 | 0 / 550 |
| 59 | 22 | 10 | 6 | 99% | 1,1 | 0 / 592 |
| 60 (çətin) | 22 | 11 | 6 | 84% | 5,6 | 0 / 221 |

## Necə yoxlanıb və nə yoxlanmayıb
- Oyun qaydaları botu oyunun öz C# kodunu və `levels.json`-u istifadə edir, amma sürət üçün Unity-dən kənarda işlədilib. UI testi və ekran şəkilləri Unity 6000.3.27f1 batchmode-dadır.
- İpucu yoxlaması vaxta görə məhdudlaşdırılıb (40 saniyə), ona görə 2-ci problemin sayları təkrar işlədəndə bir az fərqlənə bilər.
- Yoxlanmayıb: real telefon və barmaq toxunuşu, animasiyaların görünüşü, səs, pulsuz vasitələr bitəndən sonra sikkə ilə alış (yalnız mövcud testlər), 61–300-cü səviyyələr (300-ün yalnız şəklinə baxılıb).
- Bilinən, hələ yazılmamış hissələr problem sayılmayıb: "davam et" (GDD 6.3), üzü aşağı kartlar (41-dən), xəritə, gündəlik tapmaca, səs.
- Bot: `C:\Projects\CardArrows_audit\Assets\Editor\AuditBot.cs`; UI testi: `C:\Projects\CardArrows_audit\Assets\Tests\PlayMode\AuditUiTests.cs`; şəkillər: `C:\Projects\CardArrows_audit\Logs\ScreenPreview`. Bunlar repoda deyil.
