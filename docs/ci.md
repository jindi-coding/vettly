# Continuous integration

`.github/workflows/ci.yml` runs on every push, pull request and manual dispatch. Three independent jobs validate the repository:

- Backend: .NET 10 restore, Release build, all solution tests, and formatting/analyzers at error severity. Test results and Cobertura coverage are retained as `backend-test-results` for 14 days, including on failure when files exist.
- Web (`Vettly-fe`): Node.js 22, locked dependency installation, ESLint with zero warnings, TypeScript checking, and a Next.js production build.
- Billing client (`frontend`): Node.js 22, locked dependency installation, TypeScript checking, and Vitest tests.

No deployment credentials are required. The workflow has read-only repository permissions and cancels superseded runs on the same ref. Existing deployment workflows remain separate; CI does not currently gate their execution.

Run the commands shown in the workflow locally from the corresponding directories. `dotnet format` is included in the SDK; there is no local tool manifest to restore.

Before merging, require all three CI jobs to pass. Configure required status checks in GitHub branch protection separately if enforcement is desired.
