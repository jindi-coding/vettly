export type LegalDoc = {
  href: string;
  label: string;
};

/**
 * The six published documents, in reading order. The sidebar, the mobile chip
 * row and the prev/next pager all read from this one list.
 */
export const legalDocs: LegalDoc[] = [
  { href: "/legal/terms", label: "Terms & Conditions" },
  { href: "/legal/privacy", label: "Privacy Policy" },
  { href: "/legal/verification-consent", label: "Verification Consent" },
  { href: "/legal/refund-policy", label: "Refund Policy" },
  { href: "/legal/community-standards", label: "Community Standards" },
  { href: "/legal/trust-and-safety", label: "Trust & Safety" }
];

export function findLegalDocIndex(pathname: string): number {
  return legalDocs.findIndex((doc) => doc.href === pathname);
}
