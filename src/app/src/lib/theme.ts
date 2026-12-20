import { DarkTheme, DefaultTheme, type Theme } from 'expo-router/react-navigation';

/**
 * The same tokens as `src/global.css`, for places that need a plain color
 * string instead of a class name (navigation headers, status bar, charts).
 */
export const THEME = {
  light: {
    background: 'hsl(0 0% 100%)',
    foreground: 'hsl(0 0% 14%)',
    card: 'hsl(0 0% 100%)',
    primary: 'hsl(208 85% 40%)',
    destructive: 'hsl(355 86% 42%)',
    border: 'hsl(0 0% 88%)',
  },
  dark: {
    background: 'hsl(0 0% 12%)',
    foreground: 'hsl(0 0% 100%)',
    card: 'hsl(0 0% 16%)',
    primary: 'hsl(210 90% 62%)',
    destructive: 'hsl(355 80% 60%)',
    border: 'hsl(0 0% 26%)',
  },
} as const;

export const NAV_THEME: Record<'light' | 'dark', Theme> = {
  light: {
    ...DefaultTheme,
    colors: {
      background: THEME.light.background,
      border: THEME.light.border,
      card: THEME.light.card,
      notification: THEME.light.destructive,
      primary: THEME.light.primary,
      text: THEME.light.foreground,
    },
  },
  dark: {
    ...DarkTheme,
    colors: {
      background: THEME.dark.background,
      border: THEME.dark.border,
      card: THEME.dark.card,
      notification: THEME.dark.destructive,
      primary: THEME.dark.primary,
      text: THEME.dark.foreground,
    },
  },
};
