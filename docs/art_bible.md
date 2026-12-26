# Card Arrows: Vizual standart (Art Bible)

Versiya 1.1 · 27 dekabr 2026. Oyundakı bütün vizual elementlər bu sənədə uyğun hazırlanır. Yeni şəkil yaradanda, köhnəsini dəyişəndə və ya Claude Code-a tapşırıq verəndə əvvəlcə bu sənədə baxılır.

---

## 1. Konsepsiya: "Gecə salonu"

- **Səhnə:** hər şəhərin alaqaranlıq mənzərəsi, altında məxmər kart masası, üstündə fil sümüyü rəngli kartlar və cilalanmış qızıl detallar.
- **Hiss:** sakit, lüks, isti. Klassik kazino kart masası, amma qumar havası yoxdur. Cizgi filmi kimi deyil, uşaq oyunu kimi deyil.
- **Auditoriya:** əsasən 35 yaşdan yuxarı. Oxunaqlılıq gözəllikdən öndədir.
- **Dəyişməz qayda:** şəhər şəkilləri dəyişir, **interfeys heç vaxt dəyişmir**. Düymələr, pəncərələr, ikonlar və kartlar bütün şəhərlərdə eynidir.

## 2. Rəng palitrası

| Ad | Hex | İstifadə |
|---|---|---|
| Gecə göyü (fon) | `#0B1A33` | ekran fonu, ən tünd qat |
| Lövhə göyü | `#0F2245` | pəncərələr, ikinci dərəcəli düymələr |
| Qızıl (əsas) | `#D4A84B` | çərçivələr, ikonlar |
| Açıq qızıl | `#F3D48A` | başlıq mətni, parıltılar |
| Tünd qızıl | `#A97C26` / `#6E4E12` | qızılın kölgə tərəfi, düymə alt kənarı |
| Fil sümüyü | `#F7F1E3` | kart üzü, əsas mətn |
| Zümrüd | `#1E8A55` | pulsuz / reklam düymələri |
| Yaqut | `#B3202A` | bağla, bildiriş, "Çox çətin", qırmızı kart işarələri |
| Narıncı | `#D9731A` | "Çətin" |
| Kart qarası | `#1B1B24` | qara kart işarələri və rəqəmləri |

**Rəng rolları (pozulmur):** qızılı düymə = əsas hərəkət · göy düymə + qızılı çərçivə = ikinci dərəcəli · yaşıl düymə + video ikonu = pulsuz/reklam · qırmızı = bağla və ya bildiriş.

## 3. Materiallar və işıq

- **Qızıl:** cilalanmış, isti, yumşaq parıltılı metal. Yuxarı-sol kənarda açıq vurğu, aşağıda tünd kənar. Sarı plastik kimi görünmür.
- **Göy:** dərin tünd göy, hiss olunmayacaq qədər incə məxmər toxuması.
- **Fil sümüyü:** isti krem rəngli kart kağızı, çox incə toxuma.
- **Yaqut və zümrüd:** qiymətli daş kimi dərin, yuxarıda yumşaq parıltı.
- **Buz:** yarımşəffaf açıq mavi, kənarlarda ağ çatlar.
- **İşıq:** həmişə yuxarı-soldan, yumşaq. Şəkillərin özündə düşən kölgə yoxdur, kölgəni kod əlavə edir.

## 4. Yazı

**Kodla yazılır (11 dilə tərcümə olunur):** bütün sözlər. Düymələr, başlıqlar, mesajlar, nişanlardakı sözlər ("Çətin", "Az qaldı!"), ayarlar, mağaza mətnləri.

**Şəkil kimi hazırlanır (dildən asılı deyil):**
- **Kart rəqəmləri:** A, 2–10, J, Q, K. Bir dəst qara rəngdə çəkilir, qırmızı versiyanı kod rəngləyir.
- **Kart işarələri:** ♠ ♥ ♦ ♣.
- **Qızılı rəqəm dəsti:** 0–9, `+`, `×`, `/`, `:`. Yalnız böyük mükafat rəqəmləri bununla yazılır ("+40", "+100", "×3"). Sikkə sayı, səviyyə nömrəsi və nişanlardakı say şriftlə yazılır (maketlərdəki kimi).
- **Loqo:** "Card Arrows".

**Kod mətninin stili:**
- **Başlıq:** Noto Serif ExtraBold, açıq qızıl `#F3D48A`, maketlərdəki kimi.
- **Düymə və adi mətn:** Noto Sans Bold / SemiBold. Qızılı düymədə rəng `#2A1D05`, göy düymədə `#F3D48A`, yaşıl düymədə ağ.
- **Yapon və koreya dilləri:** Noto Sans JP / KR. Fayl kiçik olsun deyə yalnız oyunda işlənən simvollar saxlanır.
- **Ölçülər (390×844 ekran üçün):** başlıq lövhəsi 22, əsas düymə 18–24, yarım düymə 15, adi mətn 14–16, ən kiçik köməkçi mətn 12. Dəqiq rəqəmlər: `docs/mockups/layout/`.
- **Uzunluq testi:** hər mətn ən uzun dildə (adətən alman) sığmalıdır. Bir sətirlik mətn 12-yə qədər kiçilə bilər, düymənin içində ikinci sətrə keçmir.
- **Şəhər şəklinin üstündəki xırda yazı** həmişə tünd yumru fonun üstündə olur (#050C1C, 72%).

## 5. Kart

- **Nisbət 5:7.** Üz fil sümüyü rəngdədir, künclər yuvarlaqdır.
- **Quruluş:** sol-yuxarıda rəqəm, sağ-yuxarıda kiçik işarə, ortada ox. Bütün rəqəmlər eyni hündürlükdə, bir xətdə.
- **Kartın arxası:** `card_back_v3`, ətrafında fil sümüyü haşiyə (#F7F1E3, kart eninin təxminən 4,5%-i).
- **Xüsusi kartlar:**
  - **Joker:** öz üzü var.
  - **Üzü aşağı:** kartın arxası və ortada açıq rəngli ox (`arrow_light_v1`).
  - **Buzlu:** buz qatı kartın üzü ilə işarələrin arasındadır: rəqəm, işarə və ox buzun üstündə aydın görünür.
- **İşıqlandırma:** götürülə bilən kartların ətrafında incə qızılı-sarı parıltı. **Yalnız 1–5-ci səviyyələrdə** olur, ayarlarda açarı yoxdur. Kodla çəkilir.
- **Bağlı yol:** yolu kəsən kartın ətrafında qırmızı parıltı. Kodla çəkilir.

## 6. Şəkil yaratma qaydaları

- **Alət:** Gemini. Bütün dəst bir söhbətdə yaradılır.
- **Şəffaf elementlər** (düymə, ikon, çərçivə, kart hissələri):
  - düz **magenta fonda (#FF00FF)** çəkilir, sonra fon şəffaf edilir;
  - fonda kölgə və keçid olmur;
  - elementlər arasında geniş boşluq qalır.
- **Səhnələr:** 9:16 (1512×2688), kənardan-kənara.
  - Mənzərənin bütün təfərrüatı yuxarı üçdə birdədir.
  - Aşağı hissə tünd keçidlə bitir.
- **Masalar:** `table_baku_v1` əsasında yalnız məxmərin rəngi dəyişdirilir. Qızılı çərçivənin yeri hamısında eynidir.
- **Heç bir şəkildə yazı olmur** (loqo istisnadır). İnsan üzü, brend və loqo da olmur.
- **9-slice (künclər əyilməyən uzanan element):** düymə və çərçivələrin kənar qalınlığı hər tərəfdə bərabər olur.
- **Fayl adları:** `kateqoriya_ad_v1.png`, məsələn `btn_gold_v1`, `icon_hint_v1`, `bg_paris_v1`, `table_paris_v1`.

**Bütün promptlara əlavə olunan üslub bloku:**
> Luxury classic casino style for a premium mobile card game: polished warm gold metal with soft top-left highlights, deep navy blue (#0F2245), ivory card paper, ruby and emerald accents. Elegant, calm, clean shapes readable at small phone sizes. No text, no letters, no logos, no drop shadows.

## 7. Aktivlər

Bütün şəkillər hazırdır, yenidən yaradılası heç nə yoxdur. Tam siyahı və istifadə qaydası: `Art/Incoming/ASSETS_FINAL.md`.

## 8. Qəbul edilmiş qərarlar

- **İşıqlandırma:** yalnız 1–5-ci səviyyələrdə.
- **Şəhər sırası:** Nyu-York, İstanbul, Bakı, Roma, Paris, London, Amsterdam, Barselona, Qahirə, Dubay, Mumbay, Banqkok, Tokio, Sidney, Rio-de-Janeyro.
- **Dillər (11):** ingilis, alman, fransız, ispan, portuqal (BR), italyan, rus, türk, yapon, koreya, Azərbaycan.
- **Çətinlik nişanları:** Çətin (narıncı, sikkə ×2), Çox çətin (qırmızı, sikkə ×3). Adi səviyyədə nişan yoxdur.
- **Dürüst interfeys:** "Xeyr" düyməsi "Bəli" ilə eyni ölçüdədir. İstənən seçim sağda, istənməyən solda olur. Mükafatlı reklam həmişə könüllüdür. Səviyyələr arası reklam 11-ci səviyyədən var, ona görə heç yerdə "məcburi reklam yoxdur" yazılmır.
- **Toxunma sahəsi** ən azı 44 pt-dir. Safe area-ya riayət olunur.
- **Maketlər:** "Card Arrows: bütün ekranlar" dizaynı (32 ekran) bu standartın tətbiqidir. Şəkilləri: `docs/mockups/`.
