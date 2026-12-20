import { useColorScheme } from 'nativewind';
import { useTranslation } from 'react-i18next';
import { ScrollView, View } from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';

import { Button } from '@/components/ui/button';
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from '@/components/ui/card';
import { Label } from '@/components/ui/label';
import { Separator } from '@/components/ui/separator';
import { Text } from '@/components/ui/text';
import { supportedLanguages } from '@/i18n';

export default function HomeScreen() {
  const { t, i18n } = useTranslation();
  const { colorScheme, setColorScheme } = useColorScheme();

  return (
    <SafeAreaView className="flex-1 bg-background">
      <ScrollView contentContainerClassName="flex-grow items-center justify-center gap-8 p-6">
        <View className="items-center gap-2">
          <Text variant="h1" className="text-primary">
            {t('app.title')}
          </Text>
          <Text variant="lead" className="text-center">
            {t('app.tagline')}
          </Text>
        </View>

        <Card className="w-full max-w-md">
          <CardHeader>
            <CardTitle>{t('home.settingsTitle')}</CardTitle>
            <CardDescription>{t('home.settingsDescription')}</CardDescription>
          </CardHeader>
          <CardContent className="gap-4">
            <View className="gap-2">
              <Label>{t('home.language')}</Label>
              <View className="flex-row flex-wrap gap-2">
                {supportedLanguages.map((lng) => (
                  <Button
                    key={lng}
                    size="sm"
                    variant={i18n.resolvedLanguage === lng ? 'default' : 'outline'}
                    aria-pressed={i18n.resolvedLanguage === lng}
                    onPress={() => i18n.changeLanguage(lng)}>
                    <Text>{t(`languages.${lng}`)}</Text>
                  </Button>
                ))}
              </View>
            </View>

            <Separator />

            <View className="gap-2">
              <Label>{t('home.theme')}</Label>
              <View className="flex-row gap-2">
                {(['light', 'dark'] as const).map((scheme) => (
                  <Button
                    key={scheme}
                    size="sm"
                    variant={colorScheme === scheme ? 'default' : 'outline'}
                    aria-pressed={colorScheme === scheme}
                    onPress={() => setColorScheme(scheme)}>
                    <Text>{t(scheme === 'light' ? 'home.themeLight' : 'home.themeDark')}</Text>
                  </Button>
                ))}
              </View>
            </View>
          </CardContent>
        </Card>
      </ScrollView>
    </SafeAreaView>
  );
}
