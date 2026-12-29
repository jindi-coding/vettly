import { z } from "zod";

const envSchema = z.object({
  NEXT_PUBLIC_APP_NAME: z.string().default("Vettly"),
  NEXT_PUBLIC_APP_URL: z.string().url().default("http://localhost:3001"),
  NEXT_PUBLIC_API_BASE_URL: z.string().url().default("https://localhost:7108/api/v1"),
  NEXT_PUBLIC_GOOGLE_CLIENT_ID: z.string().default(""),
  NEXT_PUBLIC_GOOGLE_MAPS_API_KEY: z.string().default(""),
  NEXT_PUBLIC_ENABLE_MOCKS: z
    .enum(["true", "false"])
    .default("false")
    .transform((value) => value === "true")
});

// Treat empty strings as missing so schema defaults apply. Docker build args
// that are declared but left unset arrive as "", which would fail .url().
const orUndefined = (value: string | undefined) =>
  value === undefined || value.trim() === "" ? undefined : value;

export const env = envSchema.parse({
  NEXT_PUBLIC_APP_NAME: orUndefined(process.env.NEXT_PUBLIC_APP_NAME),
  NEXT_PUBLIC_APP_URL: orUndefined(process.env.NEXT_PUBLIC_APP_URL),
  NEXT_PUBLIC_API_BASE_URL: orUndefined(process.env.NEXT_PUBLIC_API_BASE_URL),
  NEXT_PUBLIC_GOOGLE_CLIENT_ID: orUndefined(process.env.NEXT_PUBLIC_GOOGLE_CLIENT_ID),
  NEXT_PUBLIC_GOOGLE_MAPS_API_KEY: orUndefined(process.env.NEXT_PUBLIC_GOOGLE_MAPS_API_KEY),
  NEXT_PUBLIC_ENABLE_MOCKS: orUndefined(process.env.NEXT_PUBLIC_ENABLE_MOCKS)
});
