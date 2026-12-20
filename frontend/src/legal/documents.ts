// DRAFT — must be reviewed by a lawyer before going live.
// Versions must match ShareRide.Domain/Common/LegalDocuments.cs.
// Placeholders in [brackets] must be filled in before publishing.

export type LegalSection = {
  title: string
  paragraphs?: string[]
  items?: string[]
}

export type LegalDocument = {
  title: string
  version: number
  updatedAt: string
  sections: LegalSection[]
}

export const privacyNotice: LegalDocument = {
  title: 'Kişisel Verilerin Korunması Aydınlatma Metni',
  version: 1,
  updatedAt: '[GG.AA.YYYY]',
  sections: [
    {
      title: '1. Veri sorumlusu',
      paragraphs: [
        '6698 sayılı Kişisel Verilerin Korunması Kanunu ("KVKK") kapsamında kişisel verileriniz, veri sorumlusu sıfatıyla [Ad Soyad / Şirket unvanı, adres] ("ShareRide") tarafından aşağıda açıklanan şekilde işlenmektedir.',
      ],
    },
    {
      title: '2. İşlenen kişisel veriler',
      items: [
        'Kimlik ve iletişim: ad, soyad, e-posta adresi, telefon numarası.',
        'Hesap ve oturum: dil tercihi, doğrulama kodu kayıtları, oturum bilgileri ve tarayıcı/cihaz bilgisi (User-Agent). IP adresiniz oturum kayıtlarında saklanmaz.',
        'Yolculuk: başlangıç ve varış konumu, kalkış zamanı, kullanmayı seçtiğiniz taksi uygulaması.',
        'Eşleşme: eşleştiğiniz kullanıcıyla yazışmalarınız, yolculuğun bittiğine dair işaretleriniz.',
        'Ödeme kanıtı: yüklediğiniz dekont. Dekontta kart veya hesap numarası gibi bilgilerin kapatılmasını rica ederiz; ShareRide ödeme almaz ve ödeme bilgisi saklamaz.',
      ],
    },
    {
      title: '3. İşleme amaçları',
      items: [
        'Hesabınızı oluşturmak ve e-posta koduyla giriş yapmanızı sağlamak.',
        'Benzer güzergâhta yolculuk yapacak kullanıcıları eşleştirmek.',
        'Eşleşen kullanıcıların uygulama içinde yazışmasını sağlamak.',
        'Ücretin bölüşüldüğüne dair kanıtı saklamak ve olası uyuşmazlıkları çözmek.',
        'Hizmetin güvenliğini sağlamak ve kötüye kullanımı önlemek.',
      ],
    },
    {
      title: '4. Hukuki sebepler',
      items: [
        'Hizmet sözleşmesinin kurulması ve ifası için gerekli olması (KVKK m. 5/2-c).',
        'Bir hakkın tesisi, kullanılması veya korunması için zorunlu olması (KVKK m. 5/2-e).',
        'Temel hak ve özgürlüklerinize zarar vermemek kaydıyla meşru menfaatimiz için zorunlu olması (KVKK m. 5/2-f).',
        'Kanunlarda açıkça öngörülmesi ve hukuki yükümlülüğümüzü yerine getirmemiz (KVKK m. 5/2-a ve 5/2-ç).',
      ],
    },
    {
      title: '5. Aktarım',
      items: [
        'Eşleştiğiniz kullanıcıya: yalnızca adınız (soyadınız değil) ve eşleşmeyle ilgili yolculuk bilgileri.',
        'Hizmet sağlayıcılarımıza (sunucu barındırma, e-posta gönderimi, harita hizmetleri): yalnızca hizmetin sunulması için gerekli ölçüde. [Sağlayıcıların yurt dışında olması hâlinde KVKK m. 9 kapsamındaki aktarım mekanizması belirtilmelidir.]',
        'Yetkili kamu kurum ve kuruluşlarına: kanunen zorunlu olduğu hâllerde.',
      ],
    },
    {
      title: '6. Toplama yöntemi',
      paragraphs: [
        'Kişisel verileriniz, uygulama üzerinden doldurduğunuz formlar, yüklediğiniz dosyalar ve uygulamayı kullanımınız sırasında elektronik ortamda otomatik yollarla toplanır.',
      ],
    },
    {
      title: '7. Saklama süresi',
      items: [
        'Hesap bilgileri: hesabınız açık olduğu sürece; hesabınızı sildiğinizde [süre] içinde silinir veya anonim hâle getirilir.',
        'E-postasını doğrulamamış hesaplar: [süre] sonra silinir.',
        'Oturum kayıtları: en fazla 30 gün.',
        'Yazışmalar ve dekontlar: eşleşmenin bitiminden itibaren [süre].',
      ],
    },
    {
      title: '8. Haklarınız (KVKK m. 11)',
      items: [
        'Kişisel verilerinizin işlenip işlenmediğini öğrenme ve işlenmişse bilgi talep etme,',
        'İşlenme amacını ve amacına uygun kullanılıp kullanılmadığını öğrenme,',
        'Yurt içinde veya yurt dışında aktarıldığı üçüncü kişileri bilme,',
        'Eksik veya yanlış işlenmişse düzeltilmesini isteme,',
        'KVKK m. 7 şartları çerçevesinde silinmesini veya yok edilmesini isteme,',
        'Düzeltme ve silme işlemlerinin aktarıldığı üçüncü kişilere bildirilmesini isteme,',
        'Münhasıran otomatik sistemlerle analiz edilmesi sonucu aleyhinize bir sonuç çıkmasına itiraz etme,',
        'Kanuna aykırı işleme nedeniyle zarara uğramanız hâlinde zararın giderilmesini talep etme.',
      ],
    },
    {
      title: '9. Başvuru',
      paragraphs: [
        'Haklarınıza ilişkin taleplerinizi [e-posta adresi] adresine iletebilirsiniz. Talepleriniz en geç 30 gün içinde ücretsiz olarak sonuçlandırılır.',
      ],
    },
  ],
}

export const termsOfUse: LegalDocument = {
  title: 'Kullanım Koşulları',
  version: 1,
  updatedAt: '[GG.AA.YYYY]',
  sections: [
    {
      title: '1. Hizmetin tanımı',
      paragraphs: [
        'ShareRide, aynı güzergâhta yolculuk yapacak kişilerin bir taksiyi paylaşıp ücreti bölüşebilmesi için onları eşleştiren bir platformdur.',
        'ShareRide taşımacılık hizmeti vermez, taksi çağırmaz, yolculuk ücreti tahsil etmez ve kullanıcılar arasındaki ödemeye aracılık etmez.',
      ],
    },
    {
      title: '2. Taksi uygulamaları',
      paragraphs: [
        'Yolculuk, kullanıcıların kendi seçtikleri ve ilgili mevzuata uygun şekilde faaliyet gösteren taksi uygulamaları üzerinden yapılır. Taşıma hizmetine ilişkin sorumluluk ilgili taksi uygulamasına ve sürücüye aittir.',
      ],
    },
    {
      title: '3. Hesap',
      items: [
        'Kayıt sırasında verdiğiniz bilgilerin doğru ve güncel olması sizin sorumluluğunuzdadır.',
        'Hesabınıza yalnızca e-posta adresinize gönderilen kodla giriş yapılır; e-posta hesabınızın güvenliğinden siz sorumlusunuz.',
        'Hizmeti kullanmak için [18] yaşını doldurmuş olmanız gerekir.',
      ],
    },
    {
      title: '4. Kullanım kuralları',
      items: [
        'Eşleştiğiniz kişiye saygılı davranmak ve uygulama içi yazışmaları yalnızca yolculuğu planlamak için kullanmak.',
        'Başkası adına veya sahte bilgiyle hesap açmamak.',
        'Hizmeti ticari taşımacılık veya yolcu taşıma amacıyla kullanmamak.',
        'Yüklediğiniz dekontlarda kart/hesap numarası gibi bilgileri kapatmak.',
      ],
    },
    {
      title: '5. Ücretin bölüşülmesi',
      paragraphs: [
        'Ücretin nasıl bölüşüleceği eşleşen kullanıcılar arasında kararlaştırılır ve ödeme kullanıcılar arasında yapılır. ShareRide yalnızca bölüşümü gösterir ve ödemenin yapıldığına dair kanıtın yüklenmesini sağlar.',
      ],
    },
    {
      title: '6. Sorumluluğun sınırlandırılması',
      paragraphs: [
        'ShareRide, kullanıcılar arasındaki anlaşmazlıklardan, yolculuk sırasında yaşanan olaylardan ve taksi uygulamalarının hizmetinden sorumlu değildir. [Bu madde bir hukukçu tarafından gözden geçirilmelidir.]',
      ],
    },
    {
      title: '7. Hesabın kapatılması',
      paragraphs: [
        'Hesabınızı dilediğiniz zaman kapatabilirsiniz. Bu koşulları ihlal eden hesaplar askıya alınabilir veya kapatılabilir.',
      ],
    },
    {
      title: '8. Değişiklikler',
      paragraphs: [
        'Bu koşullar güncellenebilir. Önemli değişikliklerde yeni sürümü kabul etmeniz istenir; kabul etmediğiniz sürece hizmetin bazı bölümlerini kullanamayabilirsiniz.',
      ],
    },
    {
      title: '9. Uygulanacak hukuk',
      paragraphs: [
        'Bu koşullar Türkiye Cumhuriyeti hukukuna tabidir. Uyuşmazlıklarda [yer] mahkemeleri ve icra daireleri yetkilidir; tüketici sıfatıyla yasal haklarınız saklıdır.',
      ],
    },
  ],
}
