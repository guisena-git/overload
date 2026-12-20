// Lets TypeScript accept side-effect imports of stylesheets (e.g. `import '@/global.css'`),
// which Metro + NativeWind handle at build time.
declare module '*.css';
