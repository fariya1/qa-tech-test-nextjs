# Home Page Test Structure

## Directory Layout

```text
tests/
  e2e/
    homePage.e2e.spec.ts
  integration/
    homePage.integration.spec.ts
  pageObjects/
    homePage.ts
    homePageSelectors.ts
```

## Test Types

- `tests/integration`: UI integration tests. These use `page.route()` to mock `GET /api/images`, so they do not depend on the backend data store and should be fast and deterministic.
- `tests/e2e`: End-to-end tests. These use the real API served by the Next.js dev server and confirm the browser, page code, API route, and in-memory data work together.

## Selector Strategy

Selectors are centralized in `homePageSelectors.ts` and consumed by the `HomePage` page object.

Preferred order:

1. ARIA roles for semantic controls and headings, for example the page heading and Add Image button. These match how users and assistive tech find UI, but can be affected by copy changes.
2. Labels for form inputs where the component exposes a stable accessible label, for example the MUI date pickers.
3. `data-testid` for app-owned controls and repeated structural elements that do not have a reliable semantic name, for example the search input, keyword select, image list, and image cards.
4. CSS/tag selectors only inside the page object for scoped implementation details, for example checking each image inside an already-located image card has alt text.

Visible text is used for assertions against user-visible results, not as the primary way to find page controls.

## Page Object Design

`HomePage` exposes page-level behaviors such as `goto`, `searchFor`, `selectKeyword`, and gallery assertions. Tests stay focused on scenarios, while locator details and waiting behavior remain in one place. As the app grows, new pages should get their own page object and shared components can be extracted only when more than one page needs them.

## Useful Commands

```bash
npm run test:integration
npm run test:e2e
npm run test:ui
npm run playwright
```
