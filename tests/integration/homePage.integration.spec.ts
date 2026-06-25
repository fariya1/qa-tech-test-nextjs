import { expect, test } from '@playwright/test';
import { HomePage } from '../pageObjects/homePage';
import { homePageRoutes } from '../pageObjects/homePageSelectors';

const initialMockedImages = [
  {
    id: 'mock-image-1',
    title: 'Library Desk',
    image: 'https://example.com/library-desk.png',
    keywords: ['book', 'study', 'pages'],
    uploadDate: '2021-01-01T00:00:00.000Z',
  },
  {
    id: 'mock-image-2',
    title: 'Alpine Ridge',
    image: 'https://example.com/alpine-ridge.png',
    keywords: ['mountains', 'snow'],
    uploadDate: '2022-02-22T00:00:00.000Z',
  },
  {
    id: 'mock-image-3',
    title: 'Coffee Counter',
    image: 'https://example.com/coffee-counter.png',
    keywords: ['coffee', 'cup'],
    uploadDate: '2023-03-15T00:00:00.000Z',
  },
];

test.describe('Home page UI integration', () => {
  test.beforeEach(async ({ page }) => {
    const mockedImages = [...initialMockedImages];

    await page.route(homePageRoutes.imagesApi, async (route) => {
      if (route.request().method() === 'POST') {
        const requestBody = route.request().postDataJSON();
        const createdImage = {
          id: `mock-image-${mockedImages.length + 1}`,
          title: requestBody.title,
          image: requestBody.image,
          keywords: requestBody.keywords,
          uploadDate: requestBody.uploadDate,
        };

        mockedImages.push(createdImage);

        await route.fulfill({
          status: 201,
          contentType: 'application/json',
          body: JSON.stringify(createdImage),
        });
        return;
      }

      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify(mockedImages),
      });
    });
  });

  test('renders mocked API images without depending on the backend', async ({ page }) => {
    const homePage = new HomePage(page);

    await homePage.goto();

    await homePage.expectLoaded();
    await homePage.expectImageTitles(['Library Desk', 'Alpine Ridge', 'Coffee Counter']);
    await homePage.expectEveryVisibleImageHasAltText();
  });

  test('filters mocked images by title search', async ({ page }) => {
    const homePage = new HomePage(page);

    await homePage.goto();
    await homePage.searchFor('Alpine');

    await expect(homePage.searchInput).toHaveValue('Alpine');
    await homePage.expectImageTitles(['Alpine Ridge']);
  });

  test('filters mocked images by selected keyword', async ({ page }) => {
    const homePage = new HomePage(page);

    await homePage.goto();
    await homePage.selectKeyword('coffee');

    await homePage.expectImageTitles(['Coffee Counter']);
  });

  test('filters mocked images by date range', async ({ page }) => {
    const homePage = new HomePage(page);

    await homePage.goto();
    await homePage.filterByDateRange('01/01/2022', '01/01/2023');

    await homePage.expectImageTitles(['Alpine Ridge']);
  });

  test('adds an image through the mocked API flow', async ({ page }) => {
    const homePage = new HomePage(page);
    const createdTitle = 'Studio Plant';
    const createdImageResponse = page.waitForResponse(
      (response) => response.url().endsWith('/api/images') && response.request().method() === 'POST',
    );

    await homePage.goto();
    await homePage.addImage({
      title: createdTitle,
      url: 'https://example.com/studio-plant.png',
      keywords: ['plant', 'studio'],
    });

    const response = await createdImageResponse;
    expect(response.status()).toBe(201);
    await page.waitForLoadState('domcontentloaded');
    await homePage.expectLoaded();
    await homePage.searchFor(createdTitle);
    await homePage.expectImageTitles([createdTitle]);
  });
});
