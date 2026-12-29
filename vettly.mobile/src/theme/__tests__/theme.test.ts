import { createVettlyTheme, themePalettes } from '..';

describe('createVettlyTheme', () => {
  it('maps the web palette onto Paper colors', () => {
    const theme = createVettlyTheme('vettly-light');

    expect(theme.colors.primary).toBe(themePalettes['vettly-light'].primary.main);
    expect(theme.colors.background).toBe(themePalettes['vettly-light'].background.default);
    expect(theme.dark).toBe(false);
  });

  it('builds a dark theme from vettly-dark', () => {
    expect(createVettlyTheme('vettly-dark').dark).toBe(true);
  });
});
