// src/app/head.js

export const metadata = {
  title: "QuitQEcom",
  description: "A modern e-commerce platform",
};

// You can optionally add other head elements here if needed
export default function Head() {
  return (
    <>
      <title>{metadata.title}</title>
      <meta name="description" content={metadata.description} />
    </>
  );
}