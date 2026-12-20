import { Link, Stack } from 'expo-router';
import { useTranslation } from 'react-i18next';
import { View } from 'react-native';

import { Button } from '@/components/ui/button';
import { Text } from '@/components/ui/text';

export default function NotFoundScreen() {
  const { t } = useTranslation();

  return (
    <>
      <Stack.Screen options={{ title: t('notFound.title') }} />
      <View className="flex-1 items-center justify-center gap-4 bg-background p-6">
        <Text variant="h3">{t('notFound.title')}</Text>
        <Link href="/" asChild>
          <Button variant="link">
            <Text>{t('notFound.goHome')}</Text>
          </Button>
        </Link>
      </View>
    </>
  );
}
