-- =============================================================
-- Update worker emails for testing purposes
-- Appends "-test" before the @ symbol in each worker's email.
-- e.g.  john@example.com  →  john-test@example.com
--
-- WHY the profile was still appearing:
--   Login resolves by GoogleId FIRST, then falls back to email:
--     GetByGoogleId(subject) ?? FindByEmailAsync(email)
--   So renaming the email had no effect — the same Google account
--   always found the same user via GoogleId.
--   This script also clears GoogleId and revokes refresh tokens so
--   the next sign-in with that Google account creates a fresh user.
--
-- Order of execution:
--   1. Run PREVIEW  – read-only, safe to run any time
--   2. Uncomment and run UPDATE  – wraps in a transaction
--   3. Uncomment REVERT to undo everything
-- =============================================================


-- ── PREVIEW ──────────────────────────────────────────────────
-- Shows which worker accounts and active refresh tokens will be affected.
SELECT
    u.Id,
    u.Email                                               AS CurrentEmail,
    STUFF(u.Email, CHARINDEX('@', u.Email), 0, '-test')   AS NewEmail,
    COUNT(rt.Id)                                          AS ActiveRefreshTokens
FROM AspNetUsers u
LEFT JOIN RefreshToken rt
    ON rt.UserId = u.Id
   AND rt.RevokedAt IS NULL
   AND rt.ExpiresAt > GETUTCDATE()
   AND rt.IsActive = 1
WHERE u.UserType = 0
  AND u.Email IS NOT NULL
  AND u.Email NOT LIKE '%-test@%'
GROUP BY u.Id, u.Email;
GO


-- ── UPDATE ───────────────────────────────────────────────────
-- Uncomment and run after reviewing the preview above.
/*
BEGIN TRANSACTION;

-- 1. Rename the email and clear GoogleId so the next sign-in with
--    that Google account creates a fresh user instead of finding this one.
UPDATE AspNetUsers
SET
    Email              = STUFF(Email, CHARINDEX('@', Email), 0, '-test'),
    NormalizedEmail    = UPPER(STUFF(Email, CHARINDEX('@', Email), 0, '-test')),
    UserName           = STUFF(Email, CHARINDEX('@', Email), 0, '-test'),
    NormalizedUserName = UPPER(STUFF(Email, CHARINDEX('@', Email), 0, '-test')),
    GoogleId           = ''
WHERE UserType = 0
  AND Email IS NOT NULL
  AND Email NOT LIKE '%-test@%';

-- 2. Revoke all active refresh tokens for those workers so existing
--    sessions cannot renew their JWTs.
UPDATE rt
SET
    rt.RevokedAt       = GETUTCDATE(),
    rt.RevocationReason = 'Email changed for testing',
    rt.IsActive        = 0,
    rt.UpdatedDate     = GETUTCDATE(),
    rt.UpdatedUser     = 'test-script'
FROM RefreshToken rt
INNER JOIN AspNetUsers u ON u.Id = rt.UserId
WHERE u.UserType = 0
  AND u.Email LIKE '%-test@%'   -- already renamed above in this transaction
  AND rt.RevokedAt IS NULL
  AND rt.ExpiresAt > GETUTCDATE()
  AND rt.IsActive = 1;

-- Verify
SELECT u.Id, u.Email, u.NormalizedEmail, u.UserName,
       COUNT(rt.Id) AS RemainingActiveTokens
FROM AspNetUsers u
LEFT JOIN RefreshToken rt
    ON rt.UserId = u.Id AND rt.RevokedAt IS NULL AND rt.IsActive = 1
WHERE u.UserType = 0
GROUP BY u.Id, u.Email, u.NormalizedEmail, u.UserName
ORDER BY u.Email;

COMMIT;
-- ROLLBACK;
*/


-- ── REVERT ───────────────────────────────────────────────────
-- Strips "-test" back out. Tokens stay revoked (re-login required).
/*
BEGIN TRANSACTION;

UPDATE AspNetUsers
SET
    Email              = REPLACE(Email, '-test@', '@'),
    NormalizedEmail    = UPPER(REPLACE(Email, '-test@', '@')),
    UserName           = REPLACE(Email, '-test@', '@'),
    NormalizedUserName = UPPER(REPLACE(Email, '-test@', '@'))
WHERE UserType = 0
  AND Email LIKE '%-test@%';

COMMIT;
*/
