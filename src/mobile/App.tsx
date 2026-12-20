import './src/i18n';

import { StatusBar } from 'expo-status-bar';
import { useTranslation } from 'react-i18next';
import { Pressable, StyleSheet, Text, View } from 'react-native';

import { supportedLanguages } from './src/i18n';

export default function App() {
  const { t, i18n } = useTranslation();

  return (
    <View style={styles.container}>
      <Text style={styles.title}>{t('app.title')}</Text>
      <Text style={styles.tagline}>{t('app.tagline')}</Text>
      <View style={styles.languages}>
        {supportedLanguages.map((lng) => (
          <Pressable key={lng} onPress={() => i18n.changeLanguage(lng)}>
            <Text style={[styles.language, i18n.language === lng && styles.languageActive]}>
              {lng}
            </Text>
          </Pressable>
        ))}
      </View>
      <StatusBar style="auto" />
    </View>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#fff',
    alignItems: 'center',
    justifyContent: 'center',
    padding: 24,
  },
  title: { fontSize: 32, fontWeight: '700' },
  tagline: { marginTop: 8, fontSize: 16, textAlign: 'center' },
  languages: { flexDirection: 'row', gap: 16, marginTop: 24 },
  language: { fontSize: 14, color: '#666' },
  languageActive: { color: '#000', fontWeight: '700' },
});
