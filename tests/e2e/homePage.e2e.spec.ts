import { expect, test } from '@playwright/test';
import { HomePage } from '../pageObjects/homePage';

test.describe('Home page end-to-end', () => {
  test('loads images from the real API', async ({ page }) => {
    const homePage = new HomePage(page);
    const imagesResponse = page.waitForResponse(
      (response) => response.url().endsWith('/api/images') && response.request().method() === 'GET',
    );

    await homePage.goto();
    const response = await imagesResponse;
    await expect(response.status()).toBe(200);
    await homePage.expectLoaded();
    await homePage.expectAtLeastOneImage();
    await homePage.expectEveryVisibleImageHasAltText();
  });

  test('searches real API data rendered in the gallery', async ({ page }) => {
    const homePage = new HomePage(page);

    await homePage.goto();
    await homePage.searchFor('Coffee');

    await expect(homePage.searchInput).toHaveValue('Coffee');
    await homePage.expectImageTitles(['Coffee']);
  });

  test('adds an image through the real API', async ({ page }) => {
    const homePage = new HomePage(page);
    const uniqueTitle = `Playwright Image ${Date.now()}`;
    const createdImageResponse = page.waitForResponse(
      (response) => response.url().endsWith('/api/images') && response.request().method() === 'POST',
    );

    await homePage.goto();
    await homePage.addImage({
      title: uniqueTitle,
      url: 'https://fastly.picsum.photos/id/106/2592/1728.jpg?hmac=YbN4vPzAqB3XSG9o5I_Zo0B_9OPB-Tb_jpRNoLRSYyU',
      keywords: ['playwright', 'created'],
    });

    const response = await createdImageResponse;
    expect(response.status()).toBe(201);
    await page.waitForLoadState('domcontentloaded');
    await homePage.expectLoaded();
    await homePage.searchFor(uniqueTitle);
    await homePage.expectImageTitles([uniqueTitle]);

    const imagesResponse = await page.request.get('/api/images');
    const images = (await imagesResponse.json()) as { id: string; title: string }[];
    const createdImage = images.find((image) => image.title === uniqueTitle);

    if (createdImage) {
      await page.request.delete(`/api/images?id=${createdImage.id}`);
    }
  });
});
