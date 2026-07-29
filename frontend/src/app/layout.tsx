import type { Metadata } from "next";
import { Playfair_Display, Work_Sans, Space_Mono } from "next/font/google";
import { config } from "@fortawesome/fontawesome-svg-core";
import "@fortawesome/fontawesome-svg-core/styles.css";
import "./globals.css";
import { AuthProvider } from "@/lib/auth-context";
import { ToastProvider } from "@/lib/toast-context";

// Import the icon CSS ourselves (above) so there's no flash of oversized, unstyled icons
// while the library's own injected <style> tag would otherwise still be loading.
config.autoAddCss = false;

const display = Playfair_Display({ variable: "--font-display", subsets: ["latin"], weight: ["500", "600", "700"] });
const body = Work_Sans({ variable: "--font-body", subsets: ["latin"], weight: ["400", "500", "600"] });
const mono = Space_Mono({ variable: "--font-mono-ui", subsets: ["latin"], weight: ["400", "700"] });

export const metadata: Metadata = {
  title: "Bazaar — Shop, tracked end to end",
  description: "Product catalog, cart, checkout, and order tracking.",
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="en" className={`${display.variable} ${body.variable} ${mono.variable} h-full antialiased`}>
      <body className="min-h-full flex flex-col font-[family-name:var(--font-body)]">
        <ToastProvider>
          <AuthProvider>{children}</AuthProvider>
        </ToastProvider>
      </body>
    </html>
  );
}
