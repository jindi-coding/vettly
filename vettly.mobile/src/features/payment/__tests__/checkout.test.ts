import {
  isFinalPaymentStatus,
  matchCheckoutReturn,
  payableTotal,
  paymentCallbackHref,
} from '../checkout';

jest.mock('expo-linking', () => ({ createURL: (path: string) => `vettly://${path.slice(1)}` }));
jest.mock('expo-secure-store', () => ({}));

const callback = 'vettly://payments/callback';

describe('matchCheckoutReturn', () => {
  it('catches the redirect to the callback with its reference', () => {
    expect(matchCheckoutReturn(`${callback}?trxref=abc&reference=abc`, callback)).toEqual({
      reference: 'abc',
    });
    expect(matchCheckoutReturn(`${callback}/`, callback)).toEqual({ reference: null });
  });

  it('treats Paystack’s close page as a return without a reference', () => {
    expect(matchCheckoutReturn('https://standard.paystack.co/close', callback)).toEqual({
      reference: null,
    });
  });

  it('ignores Paystack’s own pages, even with a reference', () => {
    expect(
      matchCheckoutReturn('https://checkout.paystack.com/xyz?trxref=abc', callback),
    ).toBeNull();
  });

  it('catches a fallback redirect elsewhere that carries trxref', () => {
    expect(
      matchCheckoutReturn('https://vettly.co.za/payment/callback?trxref=r1', callback),
    ).toEqual({ reference: 'r1' });
    // Bank 3-D Secure pages may use `reference` mid-checkout.
    expect(matchCheckoutReturn('https://bank.example/3ds?reference=r1', callback)).toBeNull();
  });
});

describe('payableTotal', () => {
  const pricing = {
    baseVerificationFee: 100,
    checks: [
      { checkType: 'Identity', price: 50, isRequired: true },
      { checkType: 'CriminalCheck', price: 120, isRequired: false },
    ],
  };

  it('adds required checks and only the chosen optional ones', () => {
    expect(payableTotal(pricing, [])).toBe(150);
    expect(payableTotal(pricing, ['CriminalCheck'])).toBe(270);
  });
});

it('knows which payment statuses are final', () => {
  expect(isFinalPaymentStatus('Completed')).toBe(true);
  expect(isFinalPaymentStatus('Pending')).toBe(false);
  expect(isFinalPaymentStatus(null)).toBe(false);
});

describe('paymentCallbackHref', () => {
  it.each([
    [
      'vettly://payments/callback?reference=r1&trxref=r1',
      '/payments/callback?reference=r1&trxref=r1',
    ],
    ['vettly:///payments/callback?reference=r1', '/payments/callback?reference=r1'],
    ['exp://192.168.1.5:8081/--/payments/callback?reference=r1', '/payments/callback?reference=r1'],
    ['/payments/callback/', '/payments/callback'],
    ['payments/callback#done', '/payments/callback'],
  ])('maps %s to the callback route', (link, href) => {
    expect(paymentCallbackHref(link)).toBe(href);
  });

  it.each(['vettly://onboarding', '/payments/callbacks', 'https://vettly.co.za/payments/callback'])(
    'leaves %s alone',
    (link) => {
      expect(paymentCallbackHref(link)).toBeNull();
    },
  );
});
