# M0: Quraşdırma bələdçisi (Windows, Mac olmadan)

Məqsəd: boş Card Arrows layihəsini GitHub-da yığıb iPhone-a AltStore ilə yükləmək. Bu işləyəndən sonra əsl oyunu (M1) Claude Code ilə yazmağa başlayırıq.

Təxmini vaxt: 1–2 saat (çoxu yükləmə və gözləmədir).

---

## Addım 1. Unity layihəsini yarat
1. **Unity Hub** → **Projects** → **New project**.
2. Versiya: quraşdırdığınız **Unity 6 LTS**.
3. Şablon: **Universal 2D**.
4. Layihənin adı: `CardArrows`. Yer: məsələn `C:\Projects\CardArrows`. Yolda Azərbaycan hərfləri və boşluq olmasın.
5. **Create project** basın və Unity açılana qədər gözləyin.

## Addım 2. Unity-də iOS ayarları
1. **File → Build Profiles** → **iOS** → **Switch Platform**. Birinci dəfə bir neçə dəqiqə çəkə bilər.
2. **Edit → Project Settings → Player → iOS** (alma işarəli tab):
   - **Company Name:** adınız və ya studiya adınız
   - **Product Name:** `Card Arrows`
   - **Bundle Identifier:** `com.SIZINAD.cardarrows` (kiçik hərflərlə, boşluqsuz. **Sonra dəyişmək olmaz**, diqqətlə yazın.)
   - **Default Orientation** (Resolution and Presentation bölməsində): **Portrait**
3. **File → Save Project**, sonra Unity-ni bağlayın.

## Addım 3. Başlanğıc fayllarını layihəyə köçür
Bu paketdəki bütün faylları layihənin **kök qovluğuna** köçürün, yəni `Assets` qovluğunun yanına:
```
C:\Projects\CardArrows\
  Assets\
  Packages\
  ProjectSettings\
  .github\workflows\ios-build.yml   ← paketdən
  .gitignore                        ← paketdən
  .gitattributes                    ← paketdən
  CLAUDE.md                         ← paketdən
  GDD.md                            ← paketdən
  docs\SETUP_AZ.md                  ← paketdən
```
Qeyd: nöqtə ilə başlayan fayllar (`.github`, `.gitignore`) Windows-da gizli görünə bilər. Explorer-də **View → Show → Hidden items** seçin.

## Addım 4. GitHub-da repo yarat və kodu göndər
1. github.com → **New repository**:
   - Ad: `CardArrows`
   - **Public** seçin (açıq repoda GitHub Actions pulsuz və limitsizdir)
   - README, .gitignore və lisenziya **əlavə etməyin** (bizdə artıq var)
2. Kodu göndərməyin ən asan yolu: layihə qovluğunda **Claude Code**-u açıb ona belə yazın:
   > CLAUDE.md və GDD.md-ni oxu. Bu qovluqda git repo yarat, bütün faylları commit et və https://github.com/SIZINAD/CardArrows ünvanına push et.

   Claude Code lazım olsa, GitHub-a daxil olmağınızı istəyəcək. Şifrəni siz özünüz daxil edin.

## Addım 5. Unity lisenziyasını GitHub-a ver
GitHub-ın bulud maşını Unity-ni sizin pulsuz (Personal) lisenziyanızla işlədir.

1. **Unity Hub → Settings (dişli çarx) → Licenses → Add → Get a free personal license.**
   Lisenziya artıq görünsə belə bu addımı edin, çünki lisenziya faylı yalnız belə yaranır.
2. Bu faylı tapın: `C:\ProgramData\Unity\Unity_lic.ulf`
   - Görünmürsə: `C:\Users\SIZINAD\AppData\Local\VirtualStore\ProgramData\Unity\Unity_lic.ulf`
   - `ProgramData` gizli qovluqdur, ünvanı Explorer-in ünvan sətrinə yazın.
3. Faylı **Notepad** ilə açın, içindəkilərin **hamısını** kopyalayın.
4. GitHub-da repo → **Settings → Secrets and variables → Actions → New repository secret**. Üç sirr əlavə edin:

| Ad | Dəyər |
|---|---|
| `UNITY_LICENSE` | `.ulf` faylının bütün mətni |
| `UNITY_EMAIL` | Unity hesabınızın e-poçtu |
| `UNITY_PASSWORD` | Unity hesabınızın şifrəsi |

Bu sirlər açıq repoda da gizli qalır, heç kim görə bilmir. `.ulf` faylının özünü isə **heç vaxt** repoya qoymayın (`.gitignore` buna mane olur).

Qeyd: Unity hesabınızda iki addımlı doğrulama (2FA) açıqdırsa, yığma uğursuz ola bilər. Belə olsa, xətanı Claude-a göstərin.

## Addım 6. Birinci iOS yığmasını başlat
1. GitHub-da repo → **Actions** → solda **iOS test build** → **Run workflow** → yaşıl **Run workflow** düyməsi.
2. Gözləyin: birinci dəfə **30–60 dəqiqə** çəkə bilər, sonrakı yığmalar daha tez olur.
3. Yaşıl ✓ görünəndə yığmanı açın. Aşağıda, **Artifacts** bölməsində `CardArrows-unsigned-ipa` faylını yükləyin.
4. Yüklənən `.zip`-i açın, içində `CardArrows-unsigned.ipa` olacaq.

Qırmızı ✗ çıxsa, xəta olan addıma basın, log-u kopyalayın və Claude-a göstərin.

## Addım 7. AltStore-u quraşdır (bir dəfəlik)
1. **iTunes** və **iCloud**-u **birbaşa Apple saytından** yükləyin (Microsoft Store versiyası AltServer ilə işləmir).
2. **AltServer**-i Windows üçün altstore.io saytından yükləyib quraşdırın.
3. iPhone-u USB kabellə kompüterə qoşun, telefonda **"Bu kompüterə etibar et"** seçin.
4. iTunes-da telefonu seçin və **"Wi-Fi ilə sinxronizasiya"** seçimini aktiv edin.
5. Ekranın sağ aşağısındakı AltServer işarəsinə basın → **Install AltStore** → telefonunuzu seçin → Apple ID ilə daxil olun.
   - Pulsuz Apple ID kifayətdir. Şifrə yalnız Apple-a göndərilir.
6. iPhone-da: **Ayarlar → Ümumi → VPN və cihaz idarəetməsi** → Apple ID-nizə **etibar edin**.
7. iOS 16 və yuxarıdırsa: **Ayarlar → Məxfilik və təhlükəsizlik → Developer Mode**-u aktiv edin, telefon yenidən başlayacaq.

AltStore-un öz rəsmi təlimatı: altstore.io (addımlar dəyişərsə, oradakı təlimata əməl edin).

## Addım 8. Oyunu telefona yüklə
1. `CardArrows-unsigned.ipa` faylını telefona ötürün. Ən asanı: faylı **iCloud Drive** qovluğuna qoyun.
2. Telefonda **AltStore → My Apps → "+"** → faylı seçin.
3. AltStore tətbiqi sizin Apple ID ilə imzalayıb quraşdırır.
4. Hələlik oyun boş ekrandır. Əsas odur ki, açılır.

**Vacib:** pulsuz Apple ID ilə tətbiq **7 gün** işləyir. Kompüterdə AltServer açıq olanda və telefon eyni Wi-Fi-da olanda AltStore onu avtomatik yeniləyir.

---

## M0 bitdi ✅
Boş oyun telefonda açıldısa, M0 tamamlandı. Claude Code-a belə yazın:

> GDD.md-dəki M1 mərhələsinə başla: əsas oyun (lövhə, qaydalar, canlar, koloda, səviyyə generatoru, qələbə və uduzma). Məntiqi brauzer prototipindən köçür, testlərini yaz. Hər addımda mənə qısa Azərbaycan dilində izah ver.
