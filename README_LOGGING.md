# 📋 FocusGarden - Log Dosyası Kullanımı

## 📍 Log Dosyası Konumu

Log dosyası şu konumda oluşturulur:
```
%LOCALAPPDATA%\FocusGarden\app_debug.log
```

Tam yol örneği:
```
C:\Users\[KullanıcıAdı]\AppData\Local\FocusGarden\app_debug.log
```

## 🔍 VS Code'da Log Dosyasını Görüntüleme

### Yöntem 1: Quick Open (Hızlı Açma)
1. `Ctrl + P` tuşlarına basın
2. Log dosyası yolunu yapıştırın:
   ```
   %LOCALAPPDATA%\FocusGarden\app_debug.log
   ```
3. Enter'a basın

### Yöntem 2: Terminal'den Görüntüleme
```powershell
# Son 50 satırı göster
Get-Content "$env:LOCALAPPDATA\FocusGarden\app_debug.log" -Tail 50

# Tüm log dosyasını göster
Get-Content "$env:LOCALAPPDATA\FocusGarden\app_debug.log"

# Canlı takip (tail -f benzeri)
Get-Content "$env:LOCALAPPDATA\FocusGarden\app_debug.log" -Wait -Tail 20
```

### Yöntem 3: VS Code Terminal'den
VS Code terminalinde şu komutu çalıştırın:
```powershell
code "$env:LOCALAPPDATA\FocusGarden\app_debug.log"
```

## 📊 Log Formatı

Her log satırı şu formatta:
```
[YYYY-MM-DD HH:mm:ss.fff] [LEVEL] Mesaj
```

Örnek:
```
[2024-01-10 14:30:45.123] [INFO] 📁 Database path: C:\Users\...\focusgarden.db3
[2024-01-10 14:30:45.456] [ERROR] ❌ LOGIN ERROR
  Exception: SQLiteException
  Message: database is locked
  StackTrace: ...
```

## 🎯 Log Seviyeleri

- **INFO**: Normal bilgilendirme mesajları
- **WARN**: Uyarı mesajları
- **ERROR**: Hata mesajları (Exception detayları ile)

## 🧹 Log Dosyasını Temizleme

```powershell
Remove-Item "$env:LOCALAPPDATA\FocusGarden\app_debug.log" -ErrorAction SilentlyContinue
```

## 💡 İpuçları

1. **Canlı Takip**: Uygulama çalışırken log dosyasını açık tutun ve `-Wait` parametresi ile canlı takip edin
2. **Filtreleme**: PowerShell'de belirli hataları filtrelemek için:
   ```powershell
   Get-Content "$env:LOCALAPPDATA\FocusGarden\app_debug.log" | Select-String "ERROR"
   ```
3. **Log Boyutu**: Log dosyası çok büyürse temizleyin veya eski logları arşivleyin
