import { LegalLayout } from "@/components/layouts/LegalLayout";

export default function VerificationConsentPage() {
  return (
    <LegalLayout title="Verification Consent Policy" lastUpdated="30 May 2026">
      <section>
        <h2>1. Introduction</h2>
        <p>
          This Verification Consent Policy explains how Vettly conducts verification-related
          activities and how users consent to verification processing.
        </p>
        <p>
          By proceeding with verification services on Vettly, users explicitly consent to the
          processing activities described in this policy.
        </p>
      </section>

      <section>
        <h2>2. Verification Services</h2>
        <p>Vettly may facilitate:</p>
        <ul>
          <li>Identity verification</li>
          <li>Document verification</li>
          <li>Face/liveness verification</li>
          <li>Driver license verification</li>
          <li>Company verification</li>
          <li>AML/PEP screening</li>
          <li>Vehicle verification</li>
          <li>Future trust and compliance checks</li>
        </ul>
        <p>
          Verification services may be performed internally or through authorized third-party
          providers.
        </p>
      </section>

      <section>
        <h2>3. Consent to Verification Processing</h2>
        <p>By initiating verification, users authorize Vettly and its verification partners to:</p>
        <ul>
          <li>Process submitted information</li>
          <li>Validate identity information</li>
          <li>Compare uploaded documents</li>
          <li>Perform lawful verification checks</li>
          <li>Store verification outcomes and metadata</li>
        </ul>
        <p>
          Users acknowledge that refusal to provide verification information may limit platform
          access or functionality.
        </p>
      </section>

      <section>
        <h2>4. Third-Party Verification Providers</h2>
        <p>Verification providers may include:</p>
        <ul>
          <li>Authorized identity verification providers</li>
          <li>Authorized company and vehicle verification providers</li>
          <li>Future authorized providers</li>
        </ul>
        <p>These providers may process information necessary to complete verification requests.</p>
      </section>

      <section>
        <h2>5. Information Processed</h2>
        <p>Verification processing may involve:</p>
        <ul>
          <li>Identity numbers</li>
          <li>Photographs/selfies</li>
          <li>Verification documents</li>
          <li>Company registration details</li>
          <li>Vehicle information</li>
          <li>Contact information</li>
        </ul>
        <p>
          Vettly aims to minimize storage of highly sensitive raw data where not operationally
          required.
        </p>
      </section>

      <section>
        <h2>6. Verification Outcomes</h2>
        <p>Verification results may include:</p>
        <ul>
          <li>Approved</li>
          <li>Rejected</li>
          <li>Pending review</li>
          <li>Failed</li>
          <li>Expired</li>
        </ul>
        <p>
          Verification outcomes are intended to improve trust and platform integrity but do not
          guarantee:
        </p>
        <ul>
          <li>Employment</li>
          <li>Legitimacy</li>
          <li>Safety</li>
          <li>Risk elimination</li>
        </ul>
      </section>

      <section>
        <h2>7. User Responsibilities</h2>
        <p>Users agree:</p>
        <ul>
          <li>To provide truthful information</li>
          <li>Not to upload fraudulent documents</li>
          <li>Not to impersonate others</li>
          <li>Not to misuse verification systems</li>
        </ul>
        <p>False submissions may result in:</p>
        <ul>
          <li>Account suspension</li>
          <li>Verification revocation</li>
          <li>Legal reporting where applicable</li>
        </ul>
      </section>

      <section>
        <h2>8. Consent Records</h2>
        <p>Vettly may retain records of:</p>
        <ul>
          <li>Verification consent</li>
          <li>Timestamps</li>
          <li>IP addresses</li>
          <li>User actions</li>
          <li>Verification audit logs</li>
        </ul>
        <p>for:</p>
        <ul>
          <li>Compliance</li>
          <li>Dispute resolution</li>
          <li>Fraud prevention</li>
          <li>Legal protection</li>
        </ul>
      </section>

      <section>
        <h2>9. Withdrawal of Consent</h2>
        <p>Users may withdraw consent for future verification processing. However:</p>
        <ul>
          <li>Existing verification records may be retained where legally necessary</li>
          <li>Withdrawal may impact platform functionality or account eligibility</li>
        </ul>
      </section>

      <section>
        <h2>10. Changes to This Policy</h2>
        <p>
          Vettly may revise this policy periodically. Continued use of verification services
          constitutes acceptance of revised terms.
        </p>
      </section>

      <section>
        <h2>11. Contact</h2>
        <p>
          <a
            href="mailto:verification@vettly.com"
            className="text-primary underline underline-offset-4 hover:opacity-80"
          >
            verification@vettly.com
          </a>
        </p>
      </section>
    </LegalLayout>
  );
}
