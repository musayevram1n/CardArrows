# Task: integrate the final visual set into Card Arrows

Read first, in this order:
1. `docs/mockups/*.jpg` — how all screens must look (approved by the owner).
2. `docs/mockups/layout/*.html` — the exact position, size, font size, colour and image file of every element, on a 390×844 pt canvas. Read them as a specification, do not ship them.
3. `Art/Incoming/ASSETS_FINAL.md` — which files to use, 9-slice borders, special cases.
4. `docs/art_bible.md` — visual standard.
5. `docs/ui_texts.csv` — the words of all screens in Azerbaijani, English, German, Russian and Japanese. These lengths were tested on the mockups.

If these disagree: mockups win, then ASSETS_FINAL.md, then art_bible.md. Where this task and the GDD disagree, this task wins and the GDD gets updated (§7).
Work on a new branch `visual-v2`. Do not touch `.github/`. In `Art/` only read files — never edit or delete them.

## 1. Import
- Copy every FINAL asset from `Art/Incoming/` into `Assets/Art/...` (Backgrounds, Tables, Postcards, Cards, UI, Icons, Digits, Shop, FX, Branding). Copy also those that are already there: they were cleaned again under the same names.
- UI sprites → Sprite (2D and UI), no mipmaps, max size 1024 (backgrounds and tables 2048), ASTC 6×6. Pivot center. "Full Rect" mesh for 9-slice sprites.
- Set the 9-slice borders from the table in ASSETS_FINAL.md, and Pixels Per Unit Multiplier so that corners get the listed scale.
- No scene or prefab may reference a DEPRECATED file.

## 2. Shared prefabs — build these first, use them on every screen
One prefab each, so that the same part is identical everywhere:
- `TopBar`: coin counter left, settings right. x margin 16, y 54, square buttons 52×52, coin counter 148×40.
- `TitlePlate`: title_plate_v2, 250×58, centered, y 122 (in the game screen 222×52 at y 54). Title 22 pt, shrinks to fit 218 pt.
- `CtaButton`: btn_gold_v1, 270×62, centered, y 668 (Map, Home, Daily, City completed).
- `TabBar`: Shop / Home / Album, top at y 744, active icon gold with a soft round glow, inactive icons grey.
- `Popup`: popup_frame_v1 358 wide, height fits the content, plate + frame centered on the screen, title plate overlaps the top edge by half (−29), content width 306, optional btn_close_v1 at the top right corner.
- `ButtonWide` 306×54, `ButtonHalf` 148×54 (two in a row, 10 apart), `Chip` (dark rounded line of text over a city picture), `InfoBox`, `ProgressBar`, `IconButton`, `Postcard`, `CardView`.
- Screens are anchored to the safe area (47 pt top and 34 pt bottom on 390×844). On other phones keep the sizes, and let only the free space between the top group and the bottom group change.
- Safe area shorter than 700 pt (iPhone SE): the canvas fits the height, so everything outside the game screen becomes about 7% smaller. Shop, Album and long popups scroll. The game screen has its own small layout (§4).
- iPad: scale the 390 pt wide column by the screen height, keep it centered. The background fills the whole screen.
- The house button of the game screen opens Pause (04). "Back to map" and "Restart" ask first (07) when a move was already made; Restart uses the same popup with its own words.
- A button of a feature that is not unlocked yet is hidden (Daily: until level 7 is finished).

## 3. Background and city
- One source of truth: the level number gives the city (`Cities.IndexOf`). Picture, table, postcard, name and "City 2 / 15" all come from that one index. Nothing on any screen may name a city directly.
- Loading, Home, Map, Daily, Album, Shop, Settings and their popups use the city of the highest unlocked level. The game screen and its popups use the city of the level being played, so replaying level 7 shows New York again.
- After level 20, 40, … the player sees "City completed"; after its button every screen shows the new city.
- Loading text: "The journey begins · New York" on the first start, later "The journey continues · <city>". The city name always stands alone after "·", so no language needs word endings on it. "SOLITAIRE · PUZZLE" under the logo is part of the brand and stays the same in every language.
- The iOS launch screen (static) shows only the navy background and the logo, no city.
- After the last city the "Next city" box says "New cities coming soon", without a picture.
- Menu screens: bg_<city>. Daily, Album, Shop, Settings, popups: the same picture under a dark layer, as in the mockups.
- Game screen: bg_<city> full screen, table_<city> on top with a vertical alpha fade — transparent above 24% of the screen height, opaque from 36% down (smoothstep). No visible table edge.

## 4. Cards
- 5:7. Rank top left (rank_* white sprite tinted #1B1B24 or #B3202A, one height for all), suit top right, arrow in the center. The open table card has a big suit in the center instead of the arrow.
- Joker: card_joker_v1. Ice cards (level 101+): face → card_ice_overlay_v1 → rank, suit and arrow on top. Face-down cards (level 41+): card_back_v3 with arrow_light_v1. See 03b.
- All cards of a board have one size and stand on one grid.

**Layout of the game screen (03, 03a, 03b).** Numbers in pt on 390×844; "top" and "bottom" are the edges of the safe area.
| Part | Position |
|---|---|
| Title row | top + 7, height 52 |
| Lives, streak bar, "+15", coins | top + 66, height 34 |
| Message | top + 101, one line, height 24, dark rounded background |
| Board | from top + 129 to 9 above the tray, centered. Card gap 4.33 (12 canvas units, as now) |
| Tray | 358×104, 10 above the bottom. Table card and stock 60×84, helper buttons 54×54, five equal places as now |
- Cards are as big as they fit between the message and the tray. Results on 390×844: 5×6 → 58 wide, 6×7 → 49 wide. No board may get cards narrower than 44 pt.
- Safe area shorter than 700 pt (03c, 375×667): title row top + 4, height 44; second row top + 52; board from top + 86; tray 351×84, 6 above the bottom, table card 48×67, buttons 46; card gap 3.4. The message covers the second row while it is shown. On levels 1–3 and 11 the message has its own line, because it stays and the boards are small.
- This replaces "the bottom row has the card size of the biggest board" in GDD §14: the tray now depends only on the screen.
- Message line: empty on normal levels, as in the code now. It shows the lesson of levels 1–3 and 11 and the short answers (blocked path, wrong rank, streak reward, no way to win). Each text fits one line of 334 pt at 12–13 pt in all 11 languages; the long old texts have short versions at the end of `docs/ui_texts.csv`.
- Helpers that are not unlocked yet show a dim button with a lock; a tap says "Opens at level 5 / 10 / 15". On levels without a stock, and when the stock is empty, its place shows a dashed outline.
- Blocked tap: the card in the way gets card_glow_red (03b).
- Coin counter: thousands with a thin space in Azerbaijani and Russian, otherwise as the language does it. Shrinks from 17 to 14 pt for five digits.

## 5. Text and languages
- All words are drawn by code with TextMeshPro: Noto Serif ExtraBold for titles, Noto Sans for the rest. JP/KR: Noto Sans/Serif JP and KR subsets.
- 11 languages: English (default), German, French, Spanish, Portuguese (BR), Italian, Russian, Turkish, Japanese, Korean, Azerbaijani. One localization table, no hard-coded text. The words in the mockups are the Azerbaijani version.
- Text is centered in its button / plate / ribbon by its own rect, with the font's cap height in the optical middle. Check it with a screenshot, not by numbers only.
- Leave a small gap (about 0.1 em) before every colon, so that it does not touch the letter before it.
- Every one-line text uses auto-size down to 12 pt, never wraps inside a button, and never gets closer than 14 pt to the button edge.
- Tested on the mockups in German, Russian, Japanese and English with `docs/ui_texts.csv`: everything fits. Use these texts. Write the other six languages with about the same length. They were not checked by native speakers yet.
- Long names: "Rio-de-Janeyro tamamlandı!" must stay on one line (auto-size, 342 pt wide). Postcard names fit the strip minus 12 pt.
- Japanese and Korean: break lines only between words or after punctuation, never inside a word (put the breaks into the text).
- Numbers go into the texts as parameters. Plural forms (Russian: 1 карта, 2 карты, 5 карт) need their own rule.

## 6. Screens with new behaviour
**Language (16a).** Settings shows only the current language. A tap opens the list of 11, each in its own name, ✓ on the current one. A tap on a language changes the game at once and closes the list.

**Lose popup (06).** Variants of one popup: no moves left → "+3 cards"; no lives left → "+3 lives" (hearts in place of the cards). First time: ad or 120 coins. Second time: only the coin button, 240. Later, or when the gift cannot save the level: title "Out of moves" and the buttons "Play again" and "Map". "So close!" only when 3 or fewer cards are left.

**+2 cards (08).** Players who own No Ads see one golden button "Start with +2 cards" instead of "Watch ad".

**Daily (13).** Months that need six rows use a row step of 38 and tiles of 34. Rewards as in GDD §8; the line under the calendar shows the next streak reward (day 3: +25, day 7: +100 and a helper).

**Settings (16).** "Restore purchases" is one small button; "Privacy policy" and "Terms of use" are two text links in one row (touch area 44 pt). The links open web pages with `?lang=<code>`. Keep both addresses in one config file; they are not online yet, so leave them empty and hide a link whose address is empty.

**Ad choices (16b).** The row "Ad choices" is visible only when `IConsentService.PrivacyOptionsRequired` is true. A tap opens Google's own form. Now: a mock service with a switch in the editor. The real SDK comes in M6 with these rules:
- Google UMP: update the consent info at every app start; show the form just before the first ad would be needed (after level 8), never at the first launch; request ads only when `CanRequestAds()` is true.
- Order: Google's form first (where required), then our screen 12, then Apple's tracking question. If the player refused in Google's form, skip the last two.
- GameAnalytics: call `EnableAdvertisingIdTracking(false)` before it starts. Where consent is required, start it only after the player agreed.
- English stays the main language of the app: AdMob does not list Azerbaijani as a main language.

**Restore (16c, 16d, 16e).** Three answers: restored / nothing found / no connection. Only "No Ads" comes back, also when it was bought inside the Starter pack. Coins and helpers do not.

**Starter pack (15, 15a, 15b).** No Ads + 1000 coins + 3 Hints + 3 Jokers, one purchase per player.
- Opens once as a popup after level 15, then stays in the Shop. Before level 15 it is not in the Shop. No countdown (this replaces "48 hours" in GDD §7.2).
- Hidden when the player already owns No Ads. After buying it disappears and the No Ads box shows "✓ Owned".
- Prices in the mockups are examples. Always show the localized price string from the store; until then a mock price in the editor.

**Show my mistake (10).** Opens from the lose popup. Free, no ad, no limit, view only.
1. When a level is lost because no move is left, look for the turning point: go back through the move history from the end and find the last position that `Solver` can still win. The action made there is the mistake; the first step the solver finds there is the right one.
2. Spread the search over frames or a worker thread. Show the link only when the answer is ready. Hide it when the solver returns `TooHard`, when lives ran out, and on levels 1–3.
3. Cards fly back to that position (about 1 second). In real deals the turning point is often about 10 moves before the end, so show how many moves back it is ("Level 15 · 12 moves earlier"). The wrong card gets card_glow_red and the tag "you took", the right card card_glow_gold and the tag "right card"; everything else gets dark. If the wrong or right action was a draw, the stock gets the frame. The panel also shows the table card of that moment.
4. One sentence, three versions: "If you had taken 5♠ instead of 3♣, you could still have won." / "If you had taken 5♠ instead of drawing, …" / "If you had drawn a card instead of taking 3♣, …". Do not try to explain why.
5. "Got it" returns to the lose popup with its offers unchanged. "Play again" starts the level again (next deal).
- The move history must survive the end of the level (today `CanUndo` is false after a loss). Add unit tests: for baked deals, the found position is winnable and the position after the mistake is not.

**Album (14).** Three columns, vertical scroll, city names on the postcards.

**City completed (17).** The album badge is a picture (badge_v1 + icon_album_v2), no words. It stands on the edge of the photo, never on the name.

## 7. Game rules to update (GDD + code)
- Highlight of playable cards and tutorial_hand: ONLY levels 1–5 (GDD §2.7 said 1–3).
- City order: New York (1), Istanbul (2), Baku (3), Rome, Paris, London, Amsterdam, Barcelona, Cairo, Dubai, Mumbai, Bangkok, Tokyo, Sydney, Rio (15). Update GDD §5.3, `Cities.Keys` and the tests. The fallback picture becomes New York. Level data does not change.
- GDD: add §4 and §6 of this file to §4.3, §6.3, §7.2, §7.3, §8, §13 and §14. §12: 11 languages. Add "Visual standard → docs/art_bible.md, layouts → docs/mockups/".
- Tracking explainer (12): the choice changes in the iPhone Settings, and the number of ads stays the same. Do not write "no forced ads": ads between levels exist from level 11.

## 8. Check before finishing
- Screenshot all 32 screens at 390×844 (03c at 375×667) and compare each one side by side with `docs/mockups/`. The boards in 03, 03a, 03b, 03c and 10 are real deals from `levels.json` (levels 15 deal 4, 34, 1, 241, 300), so the same deal can be opened for the comparison. Screen 10 was calculated without the hidden luck; its cards are only an example. Fix every difference in position, size or colour.
- Repeat the screenshots in German (long words) and Japanese: no overflow, no text on ornaments, no overlaps.
- Repeat Home, Game (levels 15 and 300), Shop, Daily and City completed at 375×667, 375×812 and 430×932, and Home and Game on an iPad.
- Play levels 1, 6, 41, 101 in the editor.
- Go through all 15 cities (levels 1, 21, 41, … 281): right name, picture and table on Loading, Home, Map, Game, Pause, Album and City completed. Longest name: Rio-de-Janeyro.
- No missing sprites, no deprecated files. Touch targets at least 44 pt.
- Commit in small steps. Open a PR `visual-v2` with the screenshots.
