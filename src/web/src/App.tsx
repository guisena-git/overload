import { useTranslation } from 'react-i18next'
import { supportedLanguages } from './i18n'

function App() {
  const { t, i18n } = useTranslation()

  return (
    <main className="app">
      <h1>{t('app.title')}</h1>
      <p>{t('app.tagline')}</p>
      <nav className="languages" aria-label="Language">
        {supportedLanguages.map((lng) => (
          <button
            key={lng}
            type="button"
            aria-pressed={i18n.resolvedLanguage === lng}
            onClick={() => i18n.changeLanguage(lng)}
          >
            {lng}
          </button>
        ))}
      </nav>
    </main>
  )
}

export default App
