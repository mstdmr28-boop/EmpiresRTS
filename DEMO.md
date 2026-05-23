# EmpiresRTS v0.1.0 — Çalışan Demo Kılavuzu

## Hızlı Başlangıç (3 adım)

1. **Unity Hub** → **Add** → `C:\Users\MesutDemir\EmpiresRTS`
2. Unity **2020.3.33f1** (veya 2020.3 LTS) ile açın
3. Boş sahne oluşturun veya mevcut sahneyi açın → menüden **EmpiresRTS → Setup Demo Scene** → **Play**

Demo otomatik olarak şunları oluşturur:
- Yeşil harita + NavMesh
- 4 kaynak türünden 6'şar node
- Siz (mavi) + 1 AI rakip (kırmızı)
- Her tarafta Town Center + 3 köylü
- Ekranda demo arayüzü (kaynaklar + hızlı komutlar)

## Demo'da Ne Yapabilirsiniz?

| Eylem | Nasıl |
|-------|-------|
| Köylü seç | Sol tık |
| Çoklu seç | Sürükle |
| Hareket | Sağ tık (boş alan) |
| Odun topla | Sağ tık (kahverengi silindir) |
| Yiyecek topla | Sağ tık (yeşil silindir) |
| Bina inşa | Sağ panelden buton → sol tık yerleştir |
| Köylü üret | Sağ panel "Köylü Üret" |
| Kamera | WASD, kenar kaydırma, tekerlek, Q/E |

## Kaynak Renkleri

- **Yeşil** = Yiyecek
- **Kahverengi** = Odun
- **Gri** = Taş
- **Sarı** = Altın

## Sürüm

- **Tag:** `v0.1.0`
- **Faz:** 1 (Çekirdek prototip)
- **Sonraki:** Faz 2 — Ekonomi & Teknoloji

## Sorun Giderme

**Birimler hareket etmiyor:** NavMesh otomatik oluşturulur; Play modunda birkaç saniye bekleyin.

**Sağ tık çalışmıyor:** Kameranın "MainCamera" tag'ine sahip olduğundan emin olun (bootstrap otomatik ayarlar).

**Script hatası:** Menüden **EmpiresRTS → Create Default Game Data** çalıştırın.

## Windows Build (isteğe bağlı)

Unity'de: **File → Build Settings → PC, Mac & Linux Standalone → Build**

Build çıktısı tek başına çalışan demo exe verir.
