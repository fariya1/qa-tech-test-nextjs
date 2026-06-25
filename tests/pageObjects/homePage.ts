import { expect, type Locator, type Page } from '@playwright/test';
import { homePageRoutes, homePageSelectors } from './homePageSelectors';

export class HomePage {
  readonly addImageDialog: Locator;
  readonly addImageButton: Locator;
  readonly cancelImageButton: Locator;
  readonly endDateInput: Locator;
  readonly heading: Locator;
  readonly imageCards: Locator;
  readonly imageList: Locator;
  readonly imageKeywordsInput: Locator;
  readonly imageTitleInput: Locator;
  readonly imageUrlInput: Locator;
  readonly keywordSelect: Locator;
  readonly searchInput: Locator;
  readonly startDateInput: Locator;
  readonly submitImageButton: Locator;

  constructor(private readonly page: Page) {
    const selectors = homePageSelectors(page);

    this.addImageDialog = selectors.addImageDialog;
    this.addImageButton = selectors.addImageButton;
    this.cancelImageButton = selectors.cancelImageButton;
    this.endDateInput = selectors.endDateInput;
    this.heading = selectors.heading;
    this.imageCards = selectors.imageCards;
    this.imageList = selectors.imageList;
    this.imageKeywordsInput = selectors.imageKeywordsInput;
    this.imageTitleInput = selectors.imageTitleInput;
    this.imageUrlInput = selectors.imageUrlInput;
    this.keywordSelect = selectors.keywordSelect;
    this.searchInput = selectors.searchInput;
    this.startDateInput = selectors.startDateInput;
    this.submitImageButton = selectors.submitImageButton;
  }

  async goto() {
    await this.page.goto(homePageRoutes.home, { waitUntil: 'domcontentloaded' });
    await expect(this.imageList).toBeVisible();
  }

  async expectLoaded() {
    await expect(this.heading).toBeVisible();
    await expect(this.searchInput).toBeVisible();
    await expect(this.startDateInput).toBeVisible();
    await expect(this.endDateInput).toBeVisible();
    await expect(this.keywordSelect).toBeVisible();
    await expect(this.addImageButton).toBeVisible();
  }

  async expectImageCount(count: number) {
    await expect(this.imageCards).toHaveCount(count);
  }

  async expectAtLeastOneImage() {
    await expect(this.imageCards.first()).toBeVisible();
  }

  async searchFor(title: string) {
    await this.searchInput.fill(title);
  }

  async filterByDateRange(startDate: string, endDate: string) {
    await this.startDateInput.fill(startDate);
    await this.startDateInput.press('Tab');
    await this.endDateInput.fill(endDate);
    await this.endDateInput.press('Tab');
  }

  async openAddImageDialog() {
    await this.addImageButton.click();
    await expect(this.addImageDialog).toBeVisible();
  }

  async addImage(image: { title: string; url: string; keywords: string[] }) {
    await this.openAddImageDialog();
    await this.imageTitleInput.fill(image.title);
    await this.imageUrlInput.fill(image.url);

    for (const keyword of image.keywords) {
      await this.imageKeywordsInput.fill(keyword);
      await this.imageKeywordsInput.press('Enter');
    }

    await this.submitImageButton.click();
  }

  async selectKeyword(keyword: string) {
    await this.keywordSelect.click();
    await homePageSelectors(this.page).keywordOption(keyword).click();
    await this.page.keyboard.press('Escape');
  }

  async expectImageTitles(expectedTitles: string[]) {
    await expect(this.imageCards).toHaveCount(expectedTitles.length);

    for (const title of expectedTitles) {
      await expect(this.imageList.getByText(title, { exact: true })).toBeVisible();
    }
  }

  async expectEveryVisibleImageHasAltText() {
    const images = this.imageCards.locator('img');
    const count = await images.count();

    expect(count).toBeGreaterThan(0);
    for (let index = 0; index < count; index += 1) {
      await expect(images.nth(index)).toHaveAttribute('alt', /.+/);
    }
  }
}
