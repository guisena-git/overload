import i18n from 'i18next';
import { initReactI18next } from 'react-i18next';
import { getLocales } from 'expo-localization';
import { Platform } from 'react-native';

import en from './locales/en.json';
import ptBR from './locales/pt-BR.json';

export const supportedLanguages = ['en', 'pt-BR'] as const;
export type SupportedLanguage = (typeof supportedLanguages)[number];

/** Maps a BCP 47 tag such as `pt-BR`, `pt` or `en-US` to a language we support. */
function toSupported(tag: string | null | undefined): SupportedLanguage | undefined {
  const lower = tag?.toLowerCase();
  if (!lower) return undefined;
  if (lower === 'pt' || lower.startsWith('pt-')) return 'pt-BR';
  if (lower === 'en' || lower.startsWith('en-')) return 'en';
  return undefined;
}

/**
 * Picks the first user language we support, falling back to English.
 * Native: device settings via expo-localization.
 * Web: expo-localization reads `navigator.languages`; if that is empty (old
 * browsers, privacy modes) fall back to `navigator.language`.
 */
function detectLanguage(): SupportedLanguage {
  for (const locale of getLocales()) {
    const match = toSupported(locale.languageTag) ?? toSupported(locale.languageCode);
    if (match) return match;
  }
  if (Platform.OS === 'web' && typeof navigator !== 'undefined') {
    return toSupported(navigator.language) ?? 'en';
  }
  return 'en';
}

/** Web only: keep `<html lang>` in sync for screen readers and SEO. */
function syncHtmlLang(lng: string) {
  if (Platform.OS === 'web' && typeof document !== 'undefined') {
    document.documentElement.lang = lng;
  }
}

i18n.on('languageChanged', syncHtmlLang);

// `use` must be called on the instance so the plugin is registered on it.
// eslint-disable-next-line import/no-named-as-default-member
i18n.use(initReactI18next).init({
  resources: {
    en: { translation: en },
    'pt-BR': { translation: ptBR },
  },
  lng: detectLanguage(),
  fallbackLng: 'en',
  interpolation: { escapeValue: false },
});

export default i18n;
