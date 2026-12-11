# GitHub Workflow — Final Activity #4

This document maps the activity's **GitHub Workflow & Merge Conflict Instructions** (Steps 1–5)
to this repository.

| Step | Requirement | Status |
|------|-------------|--------|
| 1 | Public repo named `LastNameFirstNameCEIBS` | `CanasIsaiahJoshCEIBS` |
| 2 | Scaffold `InventoryMvcApp`, `dotnet new gitignore`, initial commit on `main` | done |
| 3 | Feature branch `LastNameFirst` with models, EF Core migrations, controllers, views | `CanasIsaiahJosh` |
| 4 | Modify the **same line** of `Views/Shared/_Layout.cshtml` differently on **both** branches | script below |
| 5 | Merge `CanasIsaiahJosh` into `main`, resolve the conflict markers, commit, push | script stops at the conflict so **you** resolve it |

## Branches

- `main` — integration branch
- `CanasIsaiahJosh` — feature branch (`LastNameFirst`) containing the complete application

## The deliberate merge conflict

Both branches modify the **same line** of
`InventoryMvcApp/Views/Shared/_Layout.cshtml` (the footer copyright text):

- **main** version: `© 2026 - CanasIsaiahJoshCEIBS - Campus Equipment Inventory & Borrowing System (branch: main)`
- **CanasIsaiahJosh** version: `© 2026 - Cañas, Isaiah Josh - InventoryMvcApp (branch: CanasIsaiahJosh)`

## One-command automation (Steps 3–5)

> Run this from the repository root of a fresh clone (working tree must be clean).

**Git Bash / macOS / Linux**

```bash
bash scripts/simulate_merge_conflict.sh
```

**Windows PowerShell**

```powershell
powershell -ExecutionPolicy Bypass -File scripts\simulate_merge_conflict.ps1
```

The script will:

1. Create & push the feature branch `CanasIsaiahJosh` containing the application.
2. Commit the footer edit on `CanasIsaiahJosh` (Step 4).
3. Create the same-line edit on `main`, committed differently (Step 4).
4. Start `git merge CanasIsaiahJosh` — which **stops with a merge conflict** in
   `_Layout.cshtml` (Step 5), showing the markers:

```
<<<<<<< HEAD
            &copy; 2026 - CanasIsaiahJoshCEIBS - Campus Equipment Inventory &amp; Borrowing System (branch: main)
=======
            &copy; 2026 - Cañas, Isaiah Josh - InventoryMvcApp (branch: CanasIsaiahJosh)
>>>>>>> CanasIsaiahJosh
```

## Resolving the conflict manually (Step 5)

1. Open `InventoryMvcApp/Views/Shared/_Layout.cshtml` and find the `<<<<<<<`, `=======`,
   `>>>>>>>` markers near the footer.
2. Remove the markers and keep (or combine) the text you want, e.g.:

   ```html
   &copy; 2026 - Cañas, Isaiah Josh - Campus Equipment Inventory &amp; Borrowing System
   ```

3. Stage, commit and push:

   ```bash
   git add InventoryMvcApp/Views/Shared/_Layout.cshtml
   git commit -m "Resolve merge conflict in _Layout.cshtml footer text"
   git push origin main
   git push origin CanasIsaiahJosh
   ```

## Screenshot checklist for this section

- [ ] GitHub **Branches** page (or network graph) showing `main` and `CanasIsaiahJosh`
- [ ] The **merge conflict** in the editor (with `<<<<<<<` / `=======` / `>>>>>>>` markers visible)
- [ ] The **resolution** — markers removed and combined text kept
- [ ] The **merge commit** in the GitHub commit history of `main`
