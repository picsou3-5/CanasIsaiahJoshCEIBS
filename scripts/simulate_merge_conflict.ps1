# =============================================================================
# Final Activity #4 - Steps 3-5: feature branch, deliberate merge conflict,
# and conflict resolution for the Campus Equipment Inventory & Borrowing System.
#
# Usage:  powershell -ExecutionPolicy Bypass -File scripts\simulate_merge_conflict.ps1
#         [optional] -SourceBranch <branch-with-the-app>
#
# The script stops ON PURPOSE at the merge conflict so you can resolve the
# conflict markers manually (and screenshot it), then stage, commit and push.
# =============================================================================
param(
    [string]$SourceBranch = "origin/arena/2eb05e59-canasisaiahjoshceibs"
)

$ErrorActionPreference = "Stop"

$FeatureBranch = "CanasIsaiahJosh"
$Layout = "InventoryMvcApp/Views/Shared/_Layout.cshtml"

if (git status --porcelain) {
    Write-Error "ERROR: working tree is not clean. Commit or stash your changes first."
    exit 1
}

Write-Host "== Fetching from origin =="
git fetch origin

Write-Host ""
Write-Host "== STEP 3: create feature branch '$FeatureBranch' with the complete application =="
git checkout -B $FeatureBranch $SourceBranch
git push -u origin $FeatureBranch

Write-Host ""
Write-Host "== STEP 4a: modify the footer line of $Layout on '$FeatureBranch' =="
$content = (Get-Content $Layout -Raw) -replace '(?m)^(\s*)&copy; 2026 - InventoryMvcApp.*$', ('$1&copy; 2026 - Cañas, Isaiah Josh - InventoryMvcApp (branch: CanasIsaiahJosh)')
Set-Content -Path $Layout -Value $content -NoNewline
git add $Layout
git commit -m "Step 4: change footer copyright text (feature branch version)"
git push origin $FeatureBranch

Write-Host ""
Write-Host "== STEP 4b: modify the SAME line differently on 'main' =="
git checkout main
# bring the application files onto main (scaffold), as in Step 2
git checkout $FeatureBranch -- .
git commit -m "Step 2: scaffold InventoryMvcApp on main" 2>$null
$content = (Get-Content $Layout -Raw) -replace '(?m)^(\s*)&copy; 2026 - Cañas, Isaiah Josh.*$', ('$1&copy; 2026 - CanasIsaiahJoshCEIBS - Campus Equipment Inventory &amp; Borrowing System (branch: main)')
Set-Content -Path $Layout -Value $content -NoNewline
git add $Layout
git commit -m "Step 4: change footer copyright text (main version)"
git push origin main

Write-Host ""
Write-Host "== STEP 5: merge '$FeatureBranch' into 'main' (a conflict will occur) =="
git merge $FeatureBranch --no-edit
if ($LASTEXITCODE -ne 0) {
    Write-Host ""
    Write-Host "**********************************************************************"
    Write-Host "* MERGE CONFLICT CREATED - exactly as required by the activity.      *"
    Write-Host "**********************************************************************"
    Write-Host ""
    Write-Host "Open $Layout and find the conflict markers:"
    Write-Host "    <<<<<<< HEAD"
    Write-Host "    (main version of the footer line)"
    Write-Host "    ======="
    Write-Host "    ($FeatureBranch version of the footer line)"
    Write-Host "    >>>>>>> $FeatureBranch"
    Write-Host ""
    Write-Host "Then resolve manually, e.g. keep a combined line:"
    Write-Host "    &copy; 2026 - Cañas, Isaiah Josh - Campus Equipment Inventory & Borrowing System"
    Write-Host ""
    Write-Host "Finally run:"
    Write-Host "    git add $Layout"
    Write-Host "    git commit -m `"Resolve merge conflict in _Layout.cshtml footer text`""
    Write-Host "    git push origin main"
    Write-Host "    git push origin $FeatureBranch"
    exit 0
}

Write-Host "Merge completed without conflict (was the conflict already resolved before?)."
Write-Host "Push with: git push origin main"
