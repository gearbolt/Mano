# Repository Instructions

This repository is a .NET 10 Blazor web app using **TailwindCSS v4** for styling. The app uses Interactive Server rendering mode with static asset optimization. Follow these conventions when creating or modifying code:

- Keep feature code organized by feature folder, not by technical layer. Prefer paths like `Feature/<FeatureName>/...` for pages, components, and feature-specific helpers.
- Put shared UI building blocks in a shared area under `Components/Shared/` or another clearly named shared folder.
- Use Razor components and Blazor patterns that fit the existing interactive server setup in `Program.cs`.
- Prefer Tailwind utility classes for styling. Avoid adding new Bootstrap-style markup or component libraries unless the user asks for them.
- Keep custom CSS minimal. Add app-wide styles only when utilities are not enough, and prefer component-scoped styles for local exceptions.
- Keep files and components small, focused, and close to the feature they serve.
- When adding pages or components, update routing and imports only when necessary and preserve existing app structure.
- Use nullable reference types correctly and keep code consistent with the project's `net10.0` target.

When in doubt, choose the simplest change that fits the current Blazor + feature-folder + Tailwind approach.