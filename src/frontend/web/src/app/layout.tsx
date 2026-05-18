import type { Metadata } from "next";
import type { ReactNode } from "react";
import { AppProviders } from "@/shared/ui/app-providers";
import "./globals.css";

export const metadata: Metadata = {
  title: "Project",
  description: "Clean Architecture template"
};

export default function RootLayout({ children }: { children: ReactNode }) {
  return (
    <html lang="en">
      <body>
        <AppProviders>{children}</AppProviders>
      </body>
    </html>
  );
}
