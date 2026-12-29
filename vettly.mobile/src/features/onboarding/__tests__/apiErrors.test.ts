import { getApiErrorMessages, isNotFoundError } from '../apiErrors';

const fallback = ['Something went wrong. Please try again.'];

describe('getApiErrorMessages', () => {
  it('falls back when there is no error body', () => {
    expect(getApiErrorMessages(undefined)).toEqual(fallback);
    expect(getApiErrorMessages('boom')).toEqual(fallback);
    expect(getApiErrorMessages({ status: 'FETCH_ERROR', error: 'offline' })).toEqual(fallback);
    expect(getApiErrorMessages({ status: 500, data: 'Server error' })).toEqual(fallback);
  });

  it('collects validation, message and error-array text in order', () => {
    expect(
      getApiErrorMessages({
        status: 400,
        data: {
          validation: { message: 'Invalid', messages: ['First name required'], errors: ['Bad ID'] },
          message: 'Request failed',
          errors: ['Phone required'],
        },
      }),
    ).toEqual(['Invalid', 'First name required', 'Bad ID', 'Request failed', 'Phone required']);
  });

  it('flattens ProblemDetails field errors when nothing else is present', () => {
    expect(
      getApiErrorMessages({
        status: 400,
        data: { errors: { FirstName: ['Required'], Phone: ['Too short', 'Invalid'] } },
      }),
    ).toEqual(['Required', 'Too short', 'Invalid']);
  });

  it('falls back to the save message for an empty body', () => {
    expect(getApiErrorMessages({ status: 400, data: {} })).toEqual([
      'Unable to save. Please review the form and try again.',
    ]);
  });

  it('reads the base query ApiError shape', () => {
    expect(
      getApiErrorMessages({ status: 409, messages: ['ignored'], data: { message: 'Taken' } }),
    ).toEqual(['Taken']);
  });
});

describe('isNotFoundError', () => {
  it('matches HTTP 404 only', () => {
    expect(isNotFoundError({ status: 404, messages: [] })).toBe(true);
    expect(isNotFoundError({ status: 400 })).toBe(false);
    expect(isNotFoundError({ status: 'FETCH_ERROR' })).toBe(false);
    expect(isNotFoundError(null)).toBe(false);
    expect(isNotFoundError(undefined)).toBe(false);
  });
});
