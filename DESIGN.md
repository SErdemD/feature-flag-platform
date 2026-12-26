# Tasarım

Dünya: optik form. İşaretli yuvarlak "seçildi", boş yuvarlak "seçilmedi" demektir. Zemin aydınlık, çünkü ekran ışıklı bir sınıfta projeksiyondan izlenir.

- **Renk:** Çam yeşili (`--on`) panelde yalnızca "açık" demektir. Ana butonlar mürekkep rengi, silme kırmızı, uyarı sarı. Mağazada yeşil ayrıca "Hemen al" butonundadır; renkli alanlar ürünlere ve kampanyaya aittir.
- **İmza:** 100 kova. Listede 100 çizgi, formda 100 yuvarlak; dolu olanlar özelliği görür.
- **Yazı:** Archivo (arayüz), JetBrains Mono (flag anahtarı ve neden kodu). İkisi de `wwwroot/fonts` içinde, OFL lisanslı.
- **Boşluk ve köşe:** 4px ızgara. Kart 12px, buton ve alan 8px köşe.
- **Hareket:** GSAP, yalnızca kart girişi, anahtar ve mağazada değişen parça. `prefers-reduced-motion` açıksa hiçbiri çalışmaz.
- **Dosyalar:** Değerler `css/base.css` başındadır. Panel ve mağazadaki kopyalar aynı kalmalı; `panel.css` ve `store.css` uygulamaya özeldir.
