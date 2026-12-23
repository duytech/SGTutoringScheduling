import js from "@eslint/js";
import stylistic from "@stylistic/eslint-plugin";
import oxlint from "eslint-plugin-oxlint";
import sonarjs from "eslint-plugin-sonarjs";
import globals from "globals";
import typescriptEslint from "typescript-eslint";

// Flat config. Project-specific rules, each enforcing a convention from
// CLAUDE.md so it is caught by tooling rather than review. oxlint runs first and
// owns the rules in .oxlintrc.json, including `curly` (braces on every body) and
// `no-else-return` (counterpart of Roslynator's RCS1211 in the backend build).
// ESLint owns the rest:
//   - `id-length`: no single-character names, loop indices included. Not in
//     oxlint, whose version also rejects type parameters such as `<T>`.
//   - `@stylistic/padding-line-between-statements`: a blank line above every
//     `return` that is not the first statement in its block.
//   - `sonarjs/cognitive-complexity`: a function's cognitive complexity stays at
//     or below 15 — the same Sonar rule (S3776) the backend build enforces.
//   - `sonarjs/expression-complexity`: at most 3 of `&&`, `||`, `?:` in one
//     expression — Sonar's S1067, also enforced by the backend build.
//   - `@typescript-eslint/no-magic-numbers`: no numeric literal other than -1,
//     0 or 1 outside a named constant — Sonar's S109 (the sonarjs plugin maps
//     S109 to this rule). Test files are exempt.
//   - `sonarjs/no-duplicate-string`: a string literal repeated 3+ times in a
//     file needs a named constant — Sonar's S1192. Test files are exempt.
//   - `sonarjs/no-nested-conditional`: no ternary nested inside another ternary —
//     Sonar's S3358, also enforced by the backend build.
//   - `sonarjs/no-nested-assignment`: no assignment inside another expression —
//     Sonar's S1121, also enforced by the backend build.
export default typescriptEslint.config(
  { ignores: ["dist", "node_modules", "bin", "obj", ".vite", "vite.config.js", "vite.config.d.ts"] },
  js.configs.recommended,
  ...typescriptEslint.configs.recommended,
  {
    files: ["src/**/*.{ts,tsx}"],
    plugins: { "@stylistic": stylistic, sonarjs },
    languageOptions: {
      globals: { ...globals.browser },
    },
    rules: {
      "id-length": ["error", { min: 2, exceptions: ["_"], properties: "never" }],
      "@stylistic/padding-line-between-statements": [
        "error",
        { blankLine: "always", prev: "*", next: "return" },
      ],
      "sonarjs/cognitive-complexity": ["error", 15],
      "sonarjs/expression-complexity": ["error", { max: 3 }],
      "@typescript-eslint/no-magic-numbers": ["error", { ignore: [-1, 0, 1] }],
      "sonarjs/no-duplicate-string": ["error", { threshold: 3 }],
      "sonarjs/no-nested-conditional": "error",
      "sonarjs/no-nested-assignment": "error",
    },
  },
  {
    // Tests are exempt, as Sonar exempts them from S109 and S1192 in the backend.
    files: ["src/**/*.test.{ts,tsx}"],
    rules: {
      "@typescript-eslint/no-magic-numbers": "off",
      "sonarjs/no-duplicate-string": "off",
    },
  },
  // Last, so it turns off every rule above that oxlint already checks.
  ...(await oxlint.buildFromConfigFile("./.oxlintrc.json")),
);
