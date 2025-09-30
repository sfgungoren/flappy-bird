# Flappy Bird (C# WinForms)

Basit ve akıcı bir Flappy Bird klonu. WinForms üzerinde 60 FPS'e yakın animasyon, kuş kanat animasyonu, gradient gökyüzü ve boru/zemin dokuları ile modernleştirilmiştir.

## Özellikler
- Kuş zıplama mekaniği (Space)
- Kanat animasyonu (3 kare), açıya göre dönme
- Gradient gökyüzü, boru ve zemin dokuları
- Skor takibi ve dinamik zorluk (boru hızı artar)
- Çift tamponlama ile daha akıcı çizim

## Kurulum
```bash
# .NET 8 SDK gerekli
cd FlappyBird
 dotnet build
 dotnet run
```

## Kontroller
- Space: Zıplama (Oyun bittiyse yeniden başlatır)

## Ayar İpuçları
`Form1.cs` içinde:
- `flapStrength`: Zıplama gücü (öneri: 8–11)
- `gravity`: Yerçekimi (öneri: 0.5–3 arası; projede 0.5f kullanıldı)
- `pipeSpeed`: Başlangıç boru hızı (öneri: 4–6)

## Derleme Hedefi
- net8.0-windows

## Ekran Görüntüsü
Depoya eklendikten sonra buraya bir görsel eklenebilir.

## Lisans
MIT
