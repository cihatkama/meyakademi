# ADR-005: Kimlik doğrulama, oturum ve TOTP

Durum: Önerildi (K2) · 16.12.2026 · A2-06'da güncellendi (M-03, M-08, M-10, M-12, M-13)

## Bağlam

Sistem internetten erişilir (K1-7). Gereksinimler: kullanıcı adı/parola (KIM-01), PBKDF2 veya Argon2id (KIM-10), sızmış parola reddi, kademeli gecikme ve IP sınırı, sabit kilit yok (KIM-06), hareketsizlikte bitiş ve pasifleştirmede anında iptal (KIM-07), ayrılan öğrencinin hesabının hemen kapanması (OGR-07), personelde TOTP ve SY'nin verdiği yedek kod (KIM-09), geçici parolanın ilk girişte değişmesi (KIM-08). Arayüz aynı kökten sunulan SPA'dır. SSO MVP'de yok.

## Seçenekler

1. JWT erişim + yenileme belirteci: iptal için ayrıca liste gerekir; belirteç tarayıcı JavaScript'ine açık olur.
2. OpenID Connect sunucusu (Duende IdentityServer ticari; OpenIddict): tek uygulama için gereksiz karmaşıklık.
3. ASP.NET Core Identity + çerez + sunucu taraflı oturum deposu.

## Karar

Seçenek 3.

- Identity kullanıcı, rol, parola özeti (PBKDF2-HMAC-SHA512, 100.000 tekrar), TOTP doğrulayıcı ve kurtarma kodları için kullanılır; ek paket yok.
- Çerezde yalnız oturum anahtarı; bilet `iam.Sessions` tablosunda (`ITicketStore`). Satırda son etkinlik ve rol bazlı hareketsizlik süresi (personel 30 dk, öğrenci 15 dk; ayarlanabilir). Çerez `HttpOnly`, `Secure`, `SameSite=Strict`; değiştiren isteklerde antiforgery belirteci.
- İptal: çıkış, pasifleştirme, ayrılış, rol değişikliği, parola/TOTP sıfırlama kullanıcının oturum satırlarını siler. Ayrılışta Students `IAccountProvisioning.DeactivateAsync`'i senkron çağırır, `students.student-left` olayı yedektir (M-13, ADR-002). Bilet her istekte doğrulanırken hesabın etkin olduğu da denetlenir. Pasif hesabın oturumu, silme işlemi kaçsa bile reddedilir.
- İzinler girişte hesaplanıp bilete yazılır; rol değişince oturum düştüğü için tutarlıdır.
- Identity kilidi kapalı; hesap başına kademeli gecikme Kimlik modülünde, IP sınırı yerleşik `RateLimiter` ile (vekil arkasında ForwardedHeaders yalnız tanımlı vekile güvenir). **IP sınırı (M-12)** yalnız başarısız denemeleri sayar. Okul ağı (NAT) için `Identity:RateLimit:TrustedRanges` ayarıyla ayrı ve daha yüksek bir sınır tanımlanır. Birincil koruma hesap başı gecikmedir.
- **TOTP ve yedek kod denemeleri (M-08)**: Hatalı kod, parola hatasıyla aynı hesap başı kademeli gecikme sayacını artırır. Bir kısmi oturumda (parola doğru, kod bekleniyor) en çok 5 hatalı kod girilebilir. Sonra kısmi oturum düşer ve parola yeniden istenir.
- **Kısıtlı oturum (M-03)**: Geçici parolalı veya TOTP kurulumu olmayan kullanıcının biletine hiç izin iddiası yazılmaz. Böylece `RequirePermission` her uç noktada reddeder. Tam oturumların biletinde `session=full` iddiası bulunur. "Oturum yeterli" (`authenticated`) politikası ve yedek politika bu iddiayı ister. Kısıtlı oturumun erişebildiği uç noktalar (parola değiştirme, TOTP kurulumu, çıkış, antiforgery, `/me`) ayrı `RestrictedSession` politikasıyla açılır ve MT-08'in sabit istisna listesindedir. MT-16 kısıtlı oturumla diğer tüm uç noktaların 403 döndüğünü doğrular.
- Sızmış parola denetimi çevrimdışı listeyle özel `IPasswordValidator` (dış servise istek yok). Liste kaynağı ve lisansı güvenlik uzmanınca onaylanır.
- TOTP: RFC 6238, 6 hane, 30 sn; aynı zaman adımı ikinci kez kabul edilmez. SY, KY, ÖDS zorunlu; REH/ÖĞT `Identity:Totp:RequiredForRoles` ayarıyla, varsayılan zorunlu (K2-1). Kurulumu olmayan personel ve geçici parolalı kullanıcı kısıtlı oturum alır; yalnız kurulum veya parola değiştirme uç noktalarına erişir.
- Data Protection anahtarları kalıcı birimde, sertifikayla korunur.

## Sonuçlar

- Anında iptal her istekte bir birincil anahtar okuması demektir; bu ölçekte sorun değildir.
- SSO ileride Identity'ye harici oturum açma sağlayıcısı olarak eklenir.
- **TOTP gizli anahtarı ve yedek kodlar (M-10)**: Identity varsayılan olarak bunları açık metin saklar; DB'yi okuyan kişi parolayı kırmadan ikinci etkeni atlayabilir. Bu yüzden Kimlik modülünde `UserStore`'dan türeyen bir sınıf kullanılır. Doğrulayıcı anahtarı yazılırken Data Protection ile şifrelenir, okunurken çözülür. Yedek kodların yalnız özeti saklanır, kullanılan kod özetle karşılaştırılır. Anahtar halkası DB'den ayrı kalıcı birimdedir. Ek paket gerekmez. Identity'nin `ProtectPersonalData` seçeneğinin bu ihtiyacı karşılayıp karşılamadığı A3'te denetlenir; karşılıyorsa özel sınıf yazılmaz.
- TDE ve şifreli yedek yukarıdaki korumaya ek olarak kalır.
- Kare kod arayüzde üretilir; frontend lideri lisansı uygun bir kütüphane ister (ADR-011).

## Açık

- K2-1: REH/ÖĞT için TOTP kapatılabilir mi? Mimari iki yanıtı da ayarla karşılar.
- Sızmış parola listesinin kaynağı (güvenlik uzmanı).
