# EmpiresRTS

**Sürüm: v0.1.0** — Faz 1 çekirdek prototip

Age of Empires 2 tarzı gerçek zamanlı strateji (RTS) oyunu — Unity + C# ile geliştirilmiştir.

> Çalışan demo için: [DEMO.md](DEMO.md)

## Özellikler

- **Kaynak yönetimi:** Yiyecek, odun, taş, altın toplama ve depolama
- **Birim sistemi:** Köylüler (gather/build), askeri birimler (otomatik düşman tarama)
- **Bina sistemi:** Town Center, ev, kışla, kamplar; üretim kuyruğu
- **Yapay zeka:** Kaynak toplama, bina inşası, asker üretimi, saldırı
- **RTS kontrolleri:** Kutu seçimi, sağ tık komutları, kamera (WASD, kenar kaydırma, zoom, Q/E döndürme)
- **Mobil hazırlık:** Dokunmatik girdi desteği (`TouchInputHandler`)
- **Çoklu oyuncu altyapısı:** Komut tabanlı senkronizasyon iskeleti (Mirror/NGO entegrasyonuna hazır)

## Gereksinimler

- Unity 2022.3 LTS veya üzeri
- AI Navigation paketi (manifest'e dahil)
- TextMeshPro (UI için, manifest'e dahil)

## Kurulum

1. Unity Hub'da **Add** → `C:\Users\MesutDemir\EmpiresRTS` klasörünü seçin
2. Proje açıldığında paketlerin indirilmesini bekleyin
3. Menüden **EmpiresRTS → Create Default Game Data** çalıştırın
4. Menüden **EmpiresRTS → Setup Demo Scene** çalıştırın
5. **Play** tuşuna basın

## Oynanış (Demo)

| Kontrol | Eylem |
|---------|-------|
| Sol tık | Birim seç |
| Sürükle | Kutu seçimi |
| Sağ tık | Hareket / kaynak topla / inşa et |
| WASD / kenar | Kamera kaydır |
| Mouse tekerleği | Zoom |
| Q / E | Kamera döndür |
| R / F | Kamera açısı |

## Proje Yapısı

```
Assets/Scripts/
├── Core/           GameManager, GameTick, GameBootstrap, Player
├── Data/           ScriptableObject tanımları (Unit, Building, Tech)
├── Units/          Unit, Villager, MilitaryUnit, UnitFactory
├── Buildings/      Building, ProductionQueue, BuildingPlacer
├── Resources/      ResourceNode, ResourceManager
├── Input/          SelectionManager, TouchInputHandler
├── Camera/         RTSCamera
├── AI/             AIController, AIManager
├── Multiplayer/    NetworkGameManager (iskelet)
└── UI/             GameHUD
```

## Sonraki Adımlar

1. **Görsel assetler:** 3D modeller, animasyonlar, ses efektleri
2. **UI:** Canvas + GameHUD butonları (bina/üretim menüsü)
3. **Teknoloji ağacı:** Yaş ilerlemesi ve araştırma
4. **Çoklu oyuncu:** Mirror veya Netcode for GameObjects entegrasyonu
5. **Mobil build:** Android/iOS dokunmatik UI optimizasyonu
6. **Dengeleme:** Birim/bina maliyetleri ve AI zorluk seviyeleri

## Lisans

Bu proje eğitim ve geliştirme amaçlıdır.
