# Google sign-in

The app uses the native Google Sign-In SDKs (`@react-native-google-signin/google-signin`,
wrapped in `src/features/auth/google.ts`) to get a Google **ID token**, then posts it to the API:

```
POST /api/v1/auth/google   { "idToken": "<token>", "userType": 0 }
```

`userType: 0` is `UserType.Worker`. The same call signs a new user up (the API creates a worker
account and sends the welcome email) and signs an existing user in. An existing employer or admin
account signs in as itself and is shown the "use the web app" screen.

## OAuth clients for `za.co.jindi.vettly`

All clients must be in the **same Google Cloud project** as the web client the API validates
against. Create them in Google Cloud Console → APIs & Services → Credentials → Create
credentials → OAuth client ID.

| Client      | Identifier                                    | Used by                                                                     |
| ----------- | --------------------------------------------- | --------------------------------------------------------------------------- |
| Web         | already exists: `717403915287-bjkg…`          | API (`Values:Google:ClientId`) and app (`EXPO_PUBLIC_GOOGLE_WEB_CLIENT_ID`) |
| Android × n | package `za.co.jindi.vettly` + one SHA-1 each | Nothing in config. Google matches the installed app's package and signature |
| iOS         | bundle ID `za.co.jindi.vettly`                | `EXPO_PUBLIC_GOOGLE_IOS_CLIENT_ID`, and the URL scheme in `app.config.ts`   |

### Web client (exists)

The app passes it to the SDK as `webClientId`, so the ID token is issued **for the web client**.
The API's `GoogleAuthenticationService` accepts only that audience. Without `webClientId` the
SDKs return no ID token at all. Don't create a new web client for the app: the API would reject
its tokens unless `Values:Google:ClientId` changed too, which would break the web app.

### Android clients (one per signing key)

An Android client is a package name + SHA-1 pair, and the console takes one SHA-1 per client.
Create one for every key that signs a build that should offer Google sign-in. If one is missing,
the picker fails with `DEVELOPER_ERROR` on builds signed with that key.

| Key                         | Where to get the SHA-1                                                     |
| --------------------------- | -------------------------------------------------------------------------- |
| EAS upload/build keystore   | `npx eas-cli@latest credentials -p android` → the build profile's keystore |
| Google Play App Signing key | Play Console → Test and release → App integrity → App signing              |
| Local debug key (optional)  | `npx expo run:android` builds: `cd android && ./gradlew signingReport`     |

Builds installed from Play are re-signed with the App Signing key, so that one is required for
production. Internal-distribution EAS builds use the EAS keystore.

### iOS client

1. Create an iOS client with bundle ID `za.co.jindi.vettly`.
2. Set `EXPO_PUBLIC_GOOGLE_IOS_CLIENT_ID` to it (`.env` locally, an EAS environment variable for
   builds).
3. `app.config.ts` reverses it into the `com.googleusercontent.apps.…` URL scheme and only then
   adds the google-signin config plugin, which throws without one. The scheme is baked into the
   native build, so changing the client needs a new build, not `eas update`.

While the iOS client id is unset, iOS hides the Google button.

### OAuth consent screen

The consent screen is per project and is shared with the web app. The SDK asks for the default
`openid`, `email` and `profile` scopes, which need no verification. Use the app name users
recognise ("Vettly"). If the app is still in _Testing_, only listed test users can sign in.

## Environment variables

| Variable                           | Where                  | Value                                             |
| ---------------------------------- | ---------------------- | ------------------------------------------------- |
| `EXPO_PUBLIC_GOOGLE_WEB_CLIENT_ID` | `.env` + every EAS env | the web client above                              |
| `EXPO_PUBLIC_GOOGLE_IOS_CLIENT_ID` | `.env` + every EAS env | the iOS client. Empty hides Google sign-in on iOS |

Create them with `npx eas-cli@latest env:create` (visibility: plain; client ids are public).

## Builds

The library has native code, so Expo Go can't run it. Without the native module, `google.ts`
hides the Google button and logs a dev warning instead of crashing. Rebuild the development client
after installing or changing the iOS client id:

```bash
npx eas-cli@latest build --profile development --platform all
# or locally
npx expo run:android
npx expo run:ios
```

There is no web implementation in the free library, so the web build shows email sign-in only.
