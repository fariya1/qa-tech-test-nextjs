import { Page } from '@playwright/test';

export const homePageRoutes = {
  home: '/',
  imagesApi: '**/api/images',
};

export const homePageSelectors = (page: Page) => ({
  heading: page.getByRole('heading', { name: 'Image Gallery' }),
  addImageButton: page.getByRole('button', { name: 'Add Image' }),
  addImageDialog: page.getByRole('dialog', { name: 'Submit an Image' }),
  imageTitleInput: page.getByPlaceholder('Title'),
  imageUrlInput: page.getByPlaceholder('Url'),
  imageKeywordsInput: page.getByLabel('Keywords'),
  submitImageButton: page.getByRole('button', { name: 'Submit' }),
  cancelImageButton: page.getByRole('button', { name: 'Cancel' }),
  searchInput: page.getByTestId('home-search-input').locator('input#input'),
  startDateInput: page.getByLabel('Start Date'),
  endDateInput: page.getByLabel('End Date'),
  keywordSelect: page.getByTestId('keyword-select'),
  keywordOption: (keyword: string) => page.getByRole('option', { name: keyword }),
  imageList: page.getByTestId('image-list'),
  imageCards: page.getByTestId('image-card'),
});
