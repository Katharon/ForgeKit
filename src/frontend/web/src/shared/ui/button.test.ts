import { render, screen } from "@testing-library/react";
import { createElement } from "react";
import { describe, expect, it } from "vitest";

import { Button } from "./button";

describe("Button", () => {
  it("renders as a button by default", () => {
    render(createElement(Button, null, "Save"));

    expect(screen.getByRole("button", { name: "Save" })).toHaveAttribute("type", "button");
  });
});
