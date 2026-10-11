import { LegalLayout } from "@/components/layouts/LegalLayout";

export default function RefundPolicyPage() {
  return (
    <LegalLayout title="Refund Policy" lastUpdated="30 May 2026">
      <section>
        <h2>1. Introduction</h2>
        <p>
          This Refund Policy outlines how refunds are handled for payments made through the Vettly
          platform.
        </p>
        <p>By making payments on Vettly, users agree to this Refund Policy.</p>
      </section>

      <section>
        <h2>2. Nature of Fees</h2>
        <p>
          Payments made to Vettly are generally administrative and operational fees associated with:
        </p>
        <ul>
          <li>Verification processing</li>
          <li>Platform services</li>
          <li>Employer access</li>
          <li>Profile unlocks</li>
          <li>Trust and verification infrastructure</li>
        </ul>
        <p>
          <strong>Payments do NOT guarantee:</strong>
        </p>
        <ul>
          <li>Employment</li>
          <li>Hiring outcomes</li>
          <li>Worker placement</li>
          <li>Business opportunities</li>
        </ul>
      </section>

      <section>
        <h2>3. Non-Refundable Services</h2>
        <p>The following may become non-refundable once processing begins:</p>
        <ul>
          <li>Identity verification</li>
          <li>Verification reviews</li>
          <li>Employer verification</li>
          <li>Profile unlocks already consumed</li>
          <li>Completed subscription periods</li>
          <li>Premium support services already delivered</li>
        </ul>
      </section>

      <section>
        <h2>4. Eligible Refund Situations</h2>
        <p>Refunds may be considered in limited circumstances including:</p>
        <ul>
          <li>Duplicate payments</li>
          <li>Failed transactions with confirmed non-delivery</li>
          <li>Technical platform errors</li>
          <li>Accidental billing verified by Vettly</li>
        </ul>
        <p>Refund approvals remain at Vettly&rsquo;s discretion.</p>
      </section>

      <section>
        <h2>5. Subscription &amp; Access Expiry</h2>
        <p>
          Employer access and worker verification access may expire after designated periods.
          Failure to renew does not automatically qualify for refunds.
        </p>
      </section>

      <section>
        <h2>6. Fraudulent or Abusive Activity</h2>
        <p>Vettly reserves the right to deny refunds where:</p>
        <ul>
          <li>Fraud is suspected</li>
          <li>Abuse is detected</li>
          <li>Platform misuse occurs</li>
          <li>Terms have been violated</li>
        </ul>
      </section>

      <section>
        <h2>7. Chargebacks</h2>
        <p>
          Users are encouraged to contact Vettly before initiating payment disputes or chargebacks.
        </p>
        <p>Fraudulent chargebacks may result in:</p>
        <ul>
          <li>Account suspension</li>
          <li>Access restrictions</li>
          <li>Legal recovery processes</li>
        </ul>
      </section>

      <section>
        <h2>8. Processing Time</h2>
        <p>Approved refunds may take several business days depending on:</p>
        <ul>
          <li>Payment provider</li>
          <li>Banking institutions</li>
          <li>Payment methods used</li>
        </ul>
      </section>

      <section>
        <h2>9. Policy Changes</h2>
        <p>Vettly may update this Refund Policy periodically.</p>
      </section>

      <section>
        <h2>10. Contact</h2>
        <p>
          <a
            href="mailto:billing@vettly.com"
            className="text-primary underline underline-offset-4 hover:opacity-80"
          >
            billing@vettly.com
          </a>
        </p>
      </section>
    </LegalLayout>
  );
}
