import i18n from 'i18next';
import { initReactI18next } from 'react-i18next';
import { getLocales } from 'expo-localization';

import en from './locales/en.json';
import ptBR from './locales/pt-BR.json';

export const supportedLanguages = ['en', 'pt-BR'] as const;
export type SupportedLanguage = (typeof supportedLanguages)[number];

/** Picks the first device language we support, falling back to English. */
function detectLanguage(): SupportedLanguage {
  for (const locale of getLocales()) {
    if (locale.languageTag === 'pt-BR' || locale.languageCode === 'pt') return 'pt-BR';
    if (locale.languageCode === 'en') return 'en';
  }
  return 'en';
}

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
