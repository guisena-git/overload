import '@/global.css';
import '@/i18n';

import { PortalHost } from '@rn-primitives/portal';
import { Stack } from 'expo-router';
import { ThemeProvider } from 'expo-router/react-navigation';
import { StatusBar } from 'expo-status-bar';
import { useColorScheme } from 'nativewind';
import { useEffect } from 'react';
import { useTranslation } from 'react-i18next';
import { Platform } from 'react-native';

import { NAV_THEME } from '@/lib/theme';

export { ErrorBoundary } from 'expo-router';

/**
 * Root layout: shared by every screen on web, Android and iOS.
 * Loads global styles and i18n, applies the navigation theme and hosts portals
 * (used by overlay components such as dialogs and popovers).
 */
export default function RootLayout() {
  const { colorScheme, setColorScheme } = useColorScheme();
  const { t } = useTranslation();
  const scheme = colorScheme === 'dark' ? 'dark' : 'light';

  // On web, NativeWind uses the `dark` class, so start from the OS preference.
  useEffect(() => {
    if (Platform.OS === 'web' && window.matchMedia?.('(prefers-color-scheme: dark)').matches) {
      setColorScheme('dark');
    }
  }, [setColorScheme]);

  return (
    <ThemeProvider value={NAV_THEME[scheme]}>
      <StatusBar style={scheme === 'dark' ? 'light' : 'dark'} />
      <Stack screenOptions={{ title: t('app.title') }}>
        <Stack.Screen name="index" options={{ headerShown: false }} />
      </Stack>
      <PortalHost />
    </ThemeProvider>
  );
}
