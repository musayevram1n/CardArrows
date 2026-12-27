# Card Arrows — final asset list (Art/Incoming)

Visual standard: docs/art_bible.md. All PNGs have transparent backgrounds.
Exact positions and sizes of everything: docs/mockups/ (32 pictures) and docs/mockups/layout/ (32 HTML files, 390×844 pt, the small phone 375×667 pt, each image named `asset:<file>`).
All FINAL images were cleaned again on 27 December 2026 (pink edge pixels removed, same names and sizes): copy them again even if an older copy is already in Assets.
Use ONLY the files listed under "FINAL". Files under "DEPRECATED" are old duplicates — do not use them.

## FINAL

### Scenes
- bg_<city>_v1.jpg — newyork, istanbul, rome, paris, london, amsterdam, barcelona, cairo, dubai, mumbai, bangkok, tokyo, sydney, rio (1512×2688)
- bg_baku_v4.jpg — Baku (city 3), same series style, skyline at the same height as the other cities
- table_<city>_v1.jpg — felt tables for all 15 cities (approved colours), same frame; Baku = table_baku_v1.jpg
- GAME SCREEN LOOK (approved): bg_<city> full screen, table_<city> full screen on top of it with a vertical alpha fade — fully transparent above 24% of the screen height, fully opaque from 36% down. The city skyline shows in the top quarter and melts into the felt. No hard table edge.

### Cards
- card_face_v2, card_back_v3, arrow_v1 — the versions the game uses now
- rank_A, rank_2 … rank_10, rank_J, rank_Q, rank_K — WHITE glyphs, tint in code: black #1B1B24, red #B3202A. All 13 share one canvas height (345 px) and one baseline (caps top y=12), so give every rank the SAME height and they line up. Q's tail goes below the line on purpose.
- suit_spade, suit_club (#1B1B24), suit_heart, suit_diamond (#B3202A) — already coloured
- card_joker_v1 — Joker card face
- card_ice_overlay_v1 — ice layer of a frozen card (level 101+). Order: card face → ice (1 pt bigger on every side) → rank, suit and arrow ON TOP of the ice, so that they stay easy to read
- arrow_light_v1 — ivory arrow with a dark outline, same shape as arrow_v1. Use it on face-down cards (level 41+): card_back_v3 + arrow_light_v1 in the middle, 52% of the card width. arrow_v1 is dark and cannot be seen there

### UI kit
- btn_gold_v1, btn_navy_v1, btn_green_v1, btn_close_v1, btn_round_v1, btn_square_v1 (9-slice for the wide ones)
- popup_frame_v1, pill_v1, progress_bar_v1, badge_v1, toggle_on_v1, toggle_off_v1
- tabbar_bg — bottom navigation bar background (9-slice)
- title_plate_v2 — screen/city title plate (Home city name, Daily, Album, Shop, Settings headers; 9-slice)
- tray_v2 — game screen bottom tray behind hint/joker/stock/undo (9-slice), 358×104
- photo_frame_v1 — postcard frame, upright, 596×692, transparent straight window at x33 y34 w530 h524. Put postcard_<city>_v1 behind it, slightly larger than the window. NO tilt: album cards stand straight in even rows.
- photo_frame_mask_v1 — white window shape, same size as the frame (only if a mask is needed)
- postcard_<city>_v1.jpg — 15 ready square city pictures (720×712) for the album and "City completed"
- divider_v1 — thin gold ornament line (top/bottom of Daily, popups, section breaks)
- ribbon_hard (orange, "Çətin"), ribbon_veryhard (red, "Çox çətin") — text drawn by code
- level_node_open (finished levels), level_node_current, level_node_locked — city map level buttons (number drawn by code)
- tutorial_hand — pointing hand for the highlight tutorial on levels 1–5

- card_glow_red — frame around the wrong card, card_glow_gold — frame around the right card ("Show my mistake"). Same size: card + 8 pt on every side
- info_box_frame — the gold frame of info_box with a transparent middle. Same 9-slice borders and scale as info_box. Put it on top when a picture lies in the box
- fade_left_v1 — white, alpha 0 → 1 from left to right. Mask for the city picture in the "Next city" box: info_box, then postcard_<city> (rows 17%–50% of its height) with this mask, then info_box_frame, then the text

### Icons (all _v2, one gold style)
hint, joker, undo, home, restart, back, settings, map, album, shop, sound, music, vibration, globe,
lock, video, gift, timer, calendar, mappin, trophy, shield, warning, info, check, plus, star,
star_empty, heart, heart_empty, coin, sparkle

### Numbers
- digit_0 … digit_9, digit_plus, digit_times, digit_slash, digit_colon — gold number font (rewards). All share one canvas height (320 px): give every digit the same height, spacing −10 px (source pixels) between neighbours.

### Shop
- shop_coins_s, shop_coins_m, shop_coins_l, shop_noads, shop_chest

### Effects
- fx_confetti_01 … fx_confetti_21 (win particles), fx_sparkle_01 … fx_sparkle_06

### Branding
- logo_v2 — game logo emblem (title text drawn by code, localized)
- app_icon_v1 — 1024×1024 App Store icon

## DEPRECATED (do not use)
- button_v1, plate_v1, tray_v1, icons_v1 (old ChatGPT set) → use btn_gold_v1, title_plate_v2, tray_v2, icon_*_v2
- all icon_*_v1 files (replaced by icon_*_v2)
- logo_v1 (had a K♠ on the card)
- bg_baku_v1, bg_baku_v2, bg_baku_v3 (old)
- table_rome_v2, table_barcelona_v2, table_sydney_v2 (unused alternative colours)
- unused versions of card_face / card_back / arrow (in use: card_face_v2, card_back_v3, arrow_v1)
- path_dashed_red (no longer used in "Show my mistake")
- level_node_done (the map uses level_node_open), ribbon_v1 (every title uses title_plate_v2)

## No empty margins
Every UI image is cut exactly at its visible edge: the file size IS the visible size. Center images by their rect, no manual offsets.
Exceptions (soft glow outside the solid shape): level_node_current — solid part 697×703 inside 761×767; cal_day_today — solid part 312×312 inside 360×360. Size them by the solid part.

## 9-slice borders (source px: left, top, right, bottom) and scale
Scale = displayed pt ÷ source px. Corners keep this scale, only the middle stretches.
| image | borders | scale |
|---|---|---|
| btn_gold / navy / green _v1 | 156,150,156,150 | button height ÷ 309 |
| pill_v1 | 150,148,150,148 | pill height ÷ 304 |
| progress_bar_v1 | 79,78,79,78 | bar height ÷ 158 |
| popup_frame_v1 | 215,215,215,215 | 0.28 |
| info_box | 130,118,130,118 | 0.17 |
| tabbar_bg | 170,175,170,40 | 0.25 |
| tray_v2 | 150,160,150,40 | 0.24 (small phones 0.20) |
| btn_square_v1 used as the big level card (160×160) | 90,90,90,90 | 0.27 |
Whole image scaled, no slicing: title_plate_v2 (250×58 and 222×52), btn_square_v1 (icon buttons), btn_round, btn_close, badge, toggles, ribbons, all icons.

## Rules
- No words inside images. All text (11 languages) is drawn by code with Noto Serif / Noto Sans.
- Highlight / tutorial only on levels 1–5.
- City order: New York, Istanbul, Baku, Rome, Paris, London, Amsterdam, Barcelona, Cairo, Dubai, Mumbai, Bangkok, Tokyo, Sydney, Rio.

## Which image goes where
The mockups are built from these files, so docs/mockups/layout/*.html names the exact file for every element. Notes that the HTML cannot show:
- The mockups show New York (city 1); the four *_istanbul files show how everything changes in city 2; 11 and 14 are also in Istanbul, because level 25 and one finished city belong there. In the game use the CURRENT city's bg_<city>, table_<city>, postcard_<city>.
- Square icon buttons (settings, daily, map, album, home, restart, back, hint, joker, undo) = btn_square_v1 + icon on top. Never btn_gold_v1.
- Lives = icon_heart_red_v2 (full) / icon_heart_empty_v2 (lost). icon_heart_v2 (gold) is for rewards only.
- Map: level_node_open (finished), level_node_current (red, glowing), level_node_locked; level number drawn by code; path_dot every 13 pt, evenly spaced between two nodes, never under a node, stars or ribbon.
- Calendar: cal_day_done + small icon_star_v2, cal_day_today, cal_day_missed (+ icon_video_v2 when it can be opened with an ad: missed days up to 7 days back), cal_day_future.
- Difficulty ribbon: "Hard" = ribbon_hard (coins ×2), "Very hard" = ribbon_veryhard (coins ×3), normal level = no ribbon.
- Ribbon text: center it at 34% of the ribbon height (the flat field is above the middle of the image) and bend it along the ribbon: y = k·x² with k = 0.000265 in source pixels, letters turned with the curve. The ribbon overlaps the lower edge of the level circle / level card by 10 pt.
- Coin counter = pill_v1 + icon_coin_v2 + btn_round_v1 with icon_plus_v2; the whole counter is one button.
- Album: the city name is on the white strip of the postcard, for locked cities too — the same as on "City completed".
- "›" arrow = icon_back_v2 mirrored. Faded cards = same sprites with lower brightness.
- Small green / red word tags ("Popular", "Best value", "One time", "+2", "you took", "right card") are plain rounded shapes with text, drawn by code.
- Any small text that lies on a city picture gets a dark rounded background (#050C1C, 72%): messages, "14 / 20 levels", the "+15" reward next to the streak bar.
- City completed: badge_v1 (66 pt) with icon_album_v2 on the right edge of the photo, above the name strip. No words on it.
- Helpers that are not unlocked yet: btn_square_v1 with icon_lock_v2, the whole button at 42% opacity. Empty stock: a dashed rounded outline of the card size, gold at 38%.
- fx_confetti / fx_sparkle must not fall behind words or over a popup.
