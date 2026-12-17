/** Uygulama kabuğunun kullanıcıya görünen metinleri. */
export const shellTexts = {
  appName: 'Mey Akademi',
  skipToContent: 'İçeriğe geç',
  menu: 'Menü',
  mainNavigation: 'Ana menü',
  home: { title: 'Ana sayfa', empty: 'Henüz gösterilecek içerik yok.' },
  notFound: { title: 'Sayfa bulunamadı', home: 'Ana sayfaya dön' },
  forbiddenTitle: 'Erişim yok',
  pageError: 'Sayfa yüklenemedi.',
  login: {
    title: 'Giriş',
    notice: 'Giriş henüz kullanılamıyor. Kimlik doğrulama sonraki sürümde eklenecek.',
    userName: 'Kullanıcı adı',
    password: 'Parola',
    submit: 'Giriş',
  },
  readiness: {
    title: 'Sistem durumu',
    checking: 'Veri tabanı durumu denetleniyor…',
    ready: 'Veri tabanı hazır.',
    notReady: 'Veri tabanı hazır değil.',
    unreachable: 'Sunucuya ulaşılamadı; veri tabanı durumu bilinmiyor.',
    recheck: 'Yeniden denetle',
  },
} as const;
