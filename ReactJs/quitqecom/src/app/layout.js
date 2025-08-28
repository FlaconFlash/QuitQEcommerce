"use client";

import "bootstrap/dist/css/bootstrap.min.css";
import "./globals.css";
import Navbar from "../components/common/Navbar";
import { AuthProvider } from "../contexts/AuthContext";
import Script from "next/script";
import { usePathname } from "next/navigation";

export default function RootLayout({ children }) {
  const pathname = usePathname();
  const showNavbar = pathname !== "/login";

  return (
    <html lang="en">
      <body>
        <AuthProvider>
          {showNavbar && <Navbar />}
          <div className="container mt-3">{children}</div>
        </AuthProvider>
        <Script
          src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"
          strategy="afterInteractive"
        />
      </body>
    </html>
  );
}