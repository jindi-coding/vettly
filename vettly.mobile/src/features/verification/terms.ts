// Copied from Vettly-fe/src/pages/worker/verification-submit.tsx so both clients show the same terms.

export const VERIFICATION_CONSENT_TYPE = 'VerificationConsent';
export const VERIFICATION_TERMS_VERSION = 'verification-consent-v1';

export const verificationTerms: { title: string; body: string }[] = [
  {
    title: '1. Accuracy of Information.',
    body: 'You confirm that all personal information, documents, certifications, and work history submitted through the Vettly platform are truthful, accurate, and up to date. Any deliberate misrepresentation may result in immediate suspension of your account.',
  },
  {
    title: '2. Document Authenticity.',
    body: 'All documents uploaded (identity documents, qualifications, certifications, proof of address, etc.) must be genuine and unaltered originals or certified copies. Submission of fraudulent documents is a criminal offence and will be reported to the relevant authorities.',
  },
  {
    title: '3. Verification Process.',
    body: 'By submitting your profile, you consent to Vettly and its authorised verification partners conducting background checks, identity verification, and validation of your stated qualifications and work history. This may include contacting previous employers, issuing bodies, or government agencies.',
  },
  {
    title: '4. Data Processing.',
    body: "Your personal information will be processed in accordance with the Protection of Personal Information Act (POPIA) and Vettly's Privacy Policy. Your data will only be used for verification, profile display to potential employers, and platform operation purposes.",
  },
  {
    title: '5. Employer Visibility.',
    body: 'Once verified, your profile — including your name, occupations, skills, and verification status — will be visible to registered employers on the Vettly platform. Sensitive documents (e.g. ID numbers, passport numbers) will not be shared with employers.',
  },
  {
    title: '6. Profile Updates.',
    body: 'You are responsible for keeping your profile information current. If any detail changes (address, certifications, availability), you must update your profile promptly. Failure to maintain accurate information may affect your verification status.',
  },
  {
    title: '7. Platform Rules.',
    body: "You agree to comply with Vettly's platform rules and code of conduct at all times. Vettly reserves the right to suspend or remove profiles that violate these terms or engage in fraudulent activity.",
  },
  {
    title: '8. No Employment Guarantee.',
    body: 'Submission and verification of your profile does not guarantee employment. Vettly is a marketplace that connects workers with employers; final hiring decisions rest solely with employers.',
  },
];

export const verificationTermsClosing =
  "By checking the box below you acknowledge that you have read, understood, and agree to these Terms & Conditions and Vettly's Privacy Policy.";
