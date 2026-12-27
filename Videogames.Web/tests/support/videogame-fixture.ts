import type { Page } from '@playwright/test';

export const E2E_VIDEOGAME = {
  id: 'e2e-fixture-game',
  englishName: 'E2E Fixture Game',
  names: [],
  qr: '',
  codebar: '',
  console: 'PlayStation 5',
  assets: [],
  images: [],
  state: 0,
  releaseDate: '2023-01-01T00:00:00.000Z',
  versionGame: 'E2E',
  description: 'Deterministic videogame fixture for Playwright.',
  urlImg: '',
  generalState: 8,
  averagePrice: 50,
  ownPrice: 45,
  acceptOffersRange: 0,
  score: 80,
  category: 0,
  contents: [{ frontalUrl: '', backUrl: '', rightSideUrl: '', leftSideUrl: '', topSideUrl: '', bottomSideUrl: '' }],
  sellerId: '22222222-2222-2222-2222-222222222222',
};

export async function mockVideogameApi(page: Page): Promise<void> {
  await page.route('**/api/Videogames**', async (route) => {
    if (route.request().method() !== 'GET') return route.continue();
    const url = new URL(route.request().url());
    if (url.pathname.endsWith('/Videogames') && !url.search) {
      return route.fulfill({ status: 200, contentType: 'application/json', body: JSON.stringify([E2E_VIDEOGAME]) });
    }
    if (url.pathname.endsWith('/Videogames')) {
      return route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify({ items: [E2E_VIDEOGAME], totalCount: 1, page: 1, pageSize: 12, hasMore: false }),
      });
    }
    return route.fulfill({ status: 200, contentType: 'application/json', body: JSON.stringify(E2E_VIDEOGAME) });
  });
}
