import { LegalLayout } from "@/components/layouts/LegalLayout";

export default function PrivacyPolicyPage() {
  return (
    <LegalLayout title="Privacy Policy" lastUpdated="30 May 2026">
      <section>
        <h2>1. Introduction</h2>
        <p>
          Vettly respects your privacy and is committed to protecting your personal information.
        </p>
        <p>
          This Privacy Policy explains how Vettly collects, processes, stores, shares, and protects
          personal information when users access the Vettly platform and related services.
        </p>
        <p>
          By using Vettly, you consent to the collection and processing of your information in
          accordance with this policy.
        </p>
      </section>

      <section>
        <h2>2. Information We Collect</h2>
        <p>Vettly may collect the following information:</p>

        <p>
          <strong>Personal Information</strong>
        </p>
        <ul>
          <li>Full name</li>
          <li>Identity/passport number</li>
          <li>Date of birth</li>
          <li>Gender</li>
          <li>Phone number</li>
          <li>Email address</li>
          <li>Residential address</li>
        </ul>

        <p>
          <strong>Verification Information</strong>
        </p>
        <ul>
          <li>Identity documents</li>
          <li>Driver licenses</li>
          <li>Vehicle documentation</li>
          <li>Selfie/liveness verification data</li>
          <li>Company registration information</li>
          <li>Verification results and statuses</li>
        </ul>

        <p>
          <strong>Employer Information</strong>
        </p>
        <ul>
          <li>Company name</li>
          <li>CIPC registration details</li>
          <li>Director/representative information</li>
          <li>Fleet information</li>
        </ul>

        <p>
          <strong>Technical Information</strong>
        </p>
        <ul>
          <li>IP address</li>
          <li>Browser/device information</li>
          <li>Device identifiers</li>
          <li>Login activity</li>
          <li>Usage analytics</li>
        </ul>

        <p>
          <strong>Payment Information</strong>
        </p>
        <ul>
          <li>Payment references</li>
          <li>Billing records</li>
          <li>Transaction statuses</li>
        </ul>

        <p>
          Vettly does NOT store raw card or banking credentials processed through payment providers.
        </p>
      </section>

      <section>
        <h2>3. Purpose of Information Collection</h2>
        <p>Vettly processes information for:</p>
        <ul>
          <li>Identity verification</li>
          <li>Fraud prevention</li>
          <li>Trust and safety operations</li>
          <li>Account management</li>
          <li>Platform functionality</li>
          <li>Payment processing</li>
          <li>Verification workflows</li>
          <li>Legal and regulatory compliance</li>
          <li>Customer support</li>
          <li>Platform analytics and improvement</li>
        </ul>
      </section>

      <section>
        <h2>4. Verification Providers &amp; Third Parties</h2>
        <p>
          Vettly may share limited information with authorized third-party verification providers to
          perform:
        </p>
        <ul>
          <li>Identity verification</li>
          <li>AML/PEP screening</li>
          <li>Company verification</li>
          <li>Vehicle verification</li>
          <li>Related trust services</li>
        </ul>
        <p>These providers may include:</p>
        <ul>
          <li>Authorized identity verification providers</li>
          <li>Authorized company and vehicle verification providers</li>
          <li>Future verification partners</li>
        </ul>
        <p>Only information reasonably necessary for verification purposes will be shared.</p>
      </section>

      <section>
        <h2>5. Data Protection &amp; Security</h2>
        <p>
          Vettly implements reasonable technical and organizational measures to protect personal
          information, including:
        </p>
        <ul>
          <li>Encryption</li>
          <li>Access controls</li>
          <li>Audit logging</li>
          <li>Secure storage</li>
          <li>Restricted access policies</li>
        </ul>
        <p>Despite these measures, no digital platform can guarantee absolute security.</p>
      </section>

      <section>
        <h2>6. Data Retention</h2>
        <p>Vettly retains information only for:</p>
        <ul>
          <li>Operational purposes</li>
          <li>Compliance requirements</li>
          <li>Fraud prevention</li>
          <li>Dispute resolution</li>
          <li>Audit and verification history</li>
        </ul>
        <p>Certain information may be retained after account closure where legally required.</p>
      </section>

      <section>
        <h2>7. User Rights</h2>
        <p>Subject to applicable law, users may:</p>
        <ul>
          <li>Request access to personal information</li>
          <li>Request correction of inaccurate data</li>
          <li>Request deletion where legally permissible</li>
          <li>Object to certain processing activities</li>
          <li>Withdraw consent where applicable</li>
        </ul>
        <p>
          Certain verification-related data may need to be retained for compliance or fraud
          prevention purposes.
        </p>
      </section>

      <section>
        <h2>8. Cookies &amp; Analytics</h2>
        <p>Vettly may use:</p>
        <ul>
          <li>Cookies</li>
          <li>Analytics tools</li>
          <li>Session tracking technologies</li>
        </ul>
        <p>To improve:</p>
        <ul>
          <li>User experience</li>
          <li>Platform performance</li>
          <li>Security monitoring</li>
        </ul>
        <p>
          Users may disable cookies in browser settings, though some functionality may be affected.
        </p>
      </section>

      <section>
        <h2>9. International Transfers</h2>
        <p>
          Certain third-party verification providers may process data outside South Africa. Vettly
          takes reasonable measures to ensure appropriate protection of transferred information.
        </p>
      </section>

      <section>
        <h2>10. POPIA Compliance</h2>
        <p>
          Vettly processes personal information in accordance with applicable privacy and data
          protection laws, including the Protection of Personal Information Act (POPIA) where
          applicable.
        </p>
      </section>

      <section>
        <h2>11. Changes to This Policy</h2>
        <p>
          Vettly may update this Privacy Policy periodically. Continued use of the platform
          constitutes acceptance of revised policies.
        </p>
      </section>

      <section>
        <h2>12. Contact Information</h2>
        <p>For privacy-related inquiries:</p>
        <p>
          <a
            href="mailto:privacy@vettly.com"
            className="text-primary underline underline-offset-4 hover:opacity-80"
          >
            privacy@vettly.com
          </a>
        </p>
      </section>
    </LegalLayout>
  );
}
