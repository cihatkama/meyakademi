import { Component, type ReactNode } from 'react';
import { ErrorState } from '@/shared/ui/states';
import { shellTexts } from './texts.tr';

/** Modül sayfası yüklenemez veya çizilemezse kabuk ayakta kalır. */
export class ErrorBoundary extends Component<{ children: ReactNode }, { failed: boolean }> {
  override state = { failed: false };

  static getDerivedStateFromError() {
    return { failed: true };
  }

  override render() {
    if (!this.state.failed) return this.props.children;
    // Başarısız dinamik içe aktarma tarayıcıda önbelleklenir; yeniden denemek sayfayı yeniler.
    return (
      <ErrorState
        message={shellTexts.pageError}
        onRetry={() => {
          window.location.reload();
        }}
      />
    );
  }
}
