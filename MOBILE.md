# EmpiresRTS — Mobil Uygulama Kılavuzu

## Mobil uygulama var mı?

Evet. Proje **Android APK** olarak derlenebilir. iOS için Mac + Xcode gerekir.

---

## Android APK Nasıl Alınır?

### 1. Gereksinimler
- Unity 2020.3 LTS (kurulu)
- **Android Build Support** (Unity Hub → Installs → Add Modules → Android)
- Android SDK & JDK (Unity Hub genelde otomatik kurar)

### 2. APK Derleme
1. Unity'de projeyi açın: `C:\Users\MesutDemir\EmpiresRTS`
2. Menü: **EmpiresRTS → Build Android APK (Mobil)**
3. Çıktı: `Builds/Android/EmpiresRTS_Mobile.apk`

### 3. Telefona Yükleme
- APK dosyasını telefona kopyalayın
- "Bilinmeyen kaynaklardan yükleme" iznini verin
- APK'ya dokunarak kurun

---

## Mobil Kontroller

| Hareket | Nasıl |
|---------|-------|
| Birim seç | Kısa dokunuş (birime) |
| Kutu seçimi | Sürükle |
| Hareket emri | Birim seç → haritaya dokun |
| Kaynak topla | Köylü seç → kaynağa dokun |
| Kamera kaydır | İki parmak sürükle |
| Zoom | İki parmak pinch |
| Bina inşa | Sağ panel → bina seç → haritaya dokun |
| İptal | İptal butonu veya 2 parmak |

---

## Editor'de Mobil Test (PC'de)

Menü: **EmpiresRTS → Test Mobile UI in Editor**  
Sonra **Play** — mobil arayüz ve dokunmatik simülasyonu açılır.

Unity Remote veya Android emülatör ile de test edebilirsiniz.

---

## iOS (iPhone/iPad)

Windows'ta doğrudan iOS build alınamaz. Gerekli:
- Mac bilgisayar
- Xcode
- Apple Developer hesabı

Unity'de Build Target → iOS seçilir, Xcode projesi export edilir.

---

## Sürüm

- **v0.2.0** — Mobil destek eklendi
- Paket adı: `com.empiresrts.game`
- Yönlendirme: Yatay (landscape)
