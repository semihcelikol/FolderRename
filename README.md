# FolderRename

Windows için toplu dosya adı değiştirme programı (Windows Forms, .NET Framework 4.8).

## Özellikler

### 1- Manuel Değişim
Windows'ta dosyaya sağ tıklayıp ad değiştirmenin aynısı. Farkı, birden fazla dosyayı listeye atıp
tek tek ilerleyerek daha hızlı değiştirebilmenizdir. Bir dosyanın adı değişince sıradaki dosya otomatik seçilir.

### 2- Manuel Değişim 2
Dosyaları istediğiniz şablonla adlandırır. Örneğin taban ad `AA`, ayraç `_`, başlangıç `1` ise:
`AA_1, AA_2, AA_3...`

Örnek: http://semihcelikol.com/wp-content/uploads/2019/01/FolderRenameManuelChange2.gif

### 3- Otomatik Sıralı Değişim 1
Seçilen sayıdan başlayarak her dosya adının **başına** sıra numarası ekler: `1dosya, 2dosya, 3dosya...`

### 4- Otomatik Sıralı Değişim 2
Seçilen sayıdan başlayarak her dosya adının **sonuna** (uzantıdan önce) sıra numarası ekler:
`dosya1, dosya2, dosya3...`

### 5- Otomatik Sıralı Değişim 3
Mevcut adı silip uzantıyı koruyarak yalnızca sıra numarası yazar: `1, 2, 3...`

Örnek: http://semihcelikol.com/wp-content/uploads/2017/04/FileNameAutoChange.gif

## Güvenlik

- **Önizleme:** Toplu değişimlerde eski ve yeni adlar, değişiklik yapılmadan önce yan yana gösterilir.
- **Çakışma denetimi:** Var olan bir dosyanın üzerine yazacak, aynı ada çıkan ya da Windows'un kabul etmediği
  adlar önceden yakalanır; bu durumda hiçbir dosyaya dokunulmaz.
- **Ya hepsi ya hiçbiri:** Değişim yarıda bir hataya takılırsa tüm dosyalar eski adlarına döndürülür.
- **Geri al:** Son yapılan değişim tek tıkla geri alınabilir.

## Derleme

Visual Studio ile `FolderRename.sln` dosyasını açıp derleyin ya da komut satırından:

```
msbuild FolderRename.sln -p:Configuration=Release
```
