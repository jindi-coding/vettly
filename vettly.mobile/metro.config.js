// Sentry's Metro config adds debug IDs to bundles so uploaded source maps match crash reports.
const { getSentryExpoConfig } = require('@sentry/react-native/metro');

module.exports = getSentryExpoConfig(__dirname);
