// Where each missing mandatory requirement is fixed, from
// Vettly-fe/src/features/workers/components/MissingRequirementsPanel.tsx.

const REQUIREMENT_LINKS: Record<string, string> = {
  'Capability Profile': '/capability',
  'Trade Certificate': '/certifications',
  'Forklift Certificate': '/certifications',
  'Food Safety Certificate': '/certifications',
  'First Aid Certificate': '/certifications',
  Identity: '/documents',
  'Criminal Check': '/documents',
  'Driver License': '/documents',
  PDP: '/documents',
  Reference: '/documents',
};

/** The step screen for a requirement name, matched by substring; the checklist otherwise. */
export function missingRequirementHref(requirementName: string): string {
  for (const [key, href] of Object.entries(REQUIREMENT_LINKS)) {
    if (requirementName.toLowerCase().includes(key.toLowerCase())) return href;
  }
  return '/onboarding';
}
