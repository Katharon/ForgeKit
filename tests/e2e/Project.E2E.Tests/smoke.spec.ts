import { expect, test } from "@playwright/test";

test("home page loads", async ({ page }) => {
  await page.goto("/");
  await expect(page).toHaveTitle(
    /ForgeKit|Clean Architecture Template|Project/i,
  );
  await expect(page.locator("body")).toBeVisible();
});
