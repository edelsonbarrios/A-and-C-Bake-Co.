# Conventional Commits Guide

A&C Bake Co. uses **Conventional Commits** to keep its Git history consistent, readable, and easy to understand.

## 1. Commit message format

Use this format:

```text
<type>(<optional scope>): <description>
```

- **Type** describes the kind of change.
- **Scope** is optional and identifies the part of the project affected, such as `orders`, `products`, or `frontend`.
- **Description** briefly explains what changed.

Example:

```text
feat(orders): add order creation endpoint
```

This means a new feature was added to the orders area.

## 2. Common commit types

| Type | When to use it | Example |
|---|---|---|
| `feat` | Add new application functionality | `feat(products): add product listing` |
| `fix` | Correct a bug or broken behavior | `fix(orders): correct order total calculation` |
| `docs` | Add or update documentation | `docs(readme): update project description` |
| `style` | Make code-formatting changes that do not affect behavior | `style(frontend): format product component` |
| `refactor` | Restructure or improve code without changing its behavior | `refactor(orders): simplify order validation` |
| `test` | Add or update automated tests | `test(products): add product service tests` |
| `chore` | Perform general maintenance or housekeeping | `chore(git): update gitignore` |
| `build` | Change build tools, build configuration, or dependencies | `build(backend): update Maven dependencies` |
| `ci` | Change continuous integration or delivery configuration | `ci(github): add build workflow` |
| `perf` | Improve application performance | `perf(products): optimize product queries` |

Use the type that best describes the main purpose of the commit. The list is a practical guide, not a requirement to use every type.

## 3. What does `chore` mean?

`chore` is for general project maintenance that does not directly add a user-facing feature or fix a bug.

Examples:

```text
chore: initialize project structure
chore(git): add gitignore configuration
chore(deps): update project dependencies
chore(backend): configure development environment
chore(frontend): initialize Angular workspace
```

For comparison:

```text
feat(products): add product creation endpoint
fix(products): prevent negative product prices
chore(backend): update development configuration
```

- `feat` adds functionality.
- `fix` corrects broken or incorrect behavior.
- `chore` handles maintenance and setup work.

## 4. Writing good commit descriptions

### Use the imperative mood

Describe the change as an action.

Recommended:

```text
feat(products): add product management
```

Less recommended:

```text
feat(products): added product management
```

### Keep the description concise

Recommended:

```text
fix(orders): correct subtotal calculation
```

Less recommended:

```text
fix(orders): fix the problem where the subtotal was not calculating correctly
```

### Use lowercase

```text
feat(auth): implement admin authentication
```

### Do not add a period at the end

```text
docs: update system documentation
```

## 5. Examples for A&C Bake Co.

### Project setup

```text
chore: initialize project structure
docs: add system context documentation
chore(git): configure gitignore
```

### Backend development

```text
feat(products): implement product endpoints
feat(orders): implement order creation
feat(auth): implement admin authentication
fix(orders): validate product availability
test(products): add product service tests
```

### Frontend development

```text
feat(home): implement homepage layout
feat(products): implement product catalog
feat(cart): implement shopping cart
feat(admin): implement dashboard layout
style(global): update application typography
```

### Documentation and configuration

```text
docs: update installation instructions
chore: configure local development environment
ci: add GitHub Actions workflow
build: configure production build
```

## 6. Breaking changes

A breaking change is a change that may cause existing code or integrations to stop working.

Add `!` after the type (or scope) to mark a breaking change:

```text
feat(api)!: replace order response structure
```

Explain the impact in the commit body or footer when more detail is needed. For example:

```text
feat(api)!: replace order response structure

BREAKING CHANGE: The order endpoint now returns `items` instead of `products`.
```

## 7. Recommended workflow

A commit should ideally represent **one logical change**. Avoid combining unrelated features, bug fixes, and documentation updates into one commit when they can reasonably be separated.

A typical workflow is:

```powershell
# Review changed files
git status

# Stage the changes
git add .

# Review what is staged
git diff --cached

# Create a commit
git commit -m "feat(products): add product catalog"

# Push committed changes
git push
```

Remember:

- `git add` stages changes.
- `git commit` saves a snapshot of staged changes in your local repository.
- `git push` uploads commits to the remote repository.

## 8. Quick reference

Start by learning these six types:

| Type | Remember it as |
|---|---|
| `feat` | New functionality |
| `fix` | Bug fix |
| `docs` | Documentation |
| `refactor` | Code improvement without behavior changes |
| `test` | Tests |
| `chore` | Project maintenance |

When unsure, ask: **What is the main purpose of this change?** Choose the type that best answers that question.

---

## Further reading

- [Conventional Commits specification](https://www.conventionalcommits.org/en/v1.0.0/)
