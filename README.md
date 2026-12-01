# Ev Cihazları Yönetim Sistemi

Bu proje, Nesneye Yönelik Programlama (NYP) dersi kapsamında C# ile geliştirilen konsol tabanlı bir ev cihazları yönetim sistemidir.

## Hafta 2 Güncellemeleri

### 1. Hafta 1'deki `Cihaz` sınıfı Hafta 2'de nasıl değişti?
Hafta 1'de doğrudan nesnesi oluşturulabilen genel bir sınıf olan `Cihaz`, Hafta 2'de `abstract` (soyut) bir temel sınıfa dönüştürüldü. Tüm cihazlarda ortak olan `Ad`, `AcikMi` özellikleri ile `Ac()` ve `Kapat()` metotları bu sınıfta toplandı; her cihazın kendi detaylarını farklı şekilde gösterebilmesi için soyut `DurumGoster()` metodu eklendi.

### 2. Neden `Lamba`, `Klima` ve `GuvenlikSistemi` ayrı sınıflara ayrıldı?
Her cihazın tuttuğu veriler ve çalışma kuralları birbirinden farklıdır (`Lamba` 0–100 arası parlaklık, `Klima` 16–30°C arası sıcaklık, `GuvenlikSistemi` ise aktif/pasif sensör durumu tutar). Hepsini tek bir sınıfta toplamak yerine kalıtım ile ayırmak kod tekrarını engeller, her cihazın kendi sınır kontrollerini (kapsülleme) ayrı yönetmesini sağlar ve ileride yeni bir cihaz türü eklemeyi kolaylaştırır.

### 3. `IAyarlanabilir` neden yalnızca `Lamba` ve `Klima` sınıflarında kullanıldı?
`Lamba` (parlaklık) ve `Klima` (sıcaklık) sayısal bir değer girilerek ayarlanabilen cihazlardır. `GuvenlikSistemi` ise yalnızca açılıp kapatılan bir yapıda olduğu için sayısal ayar gerektirmez. `IAyarlanabilir` arayüzü yalnızca bu özelliği taşıyan sınıflara uygulanarak `GuvenlikSistemi` sınıfının kullanmayacağı bir metodu uygulamak zorunda kalması önlendi.
