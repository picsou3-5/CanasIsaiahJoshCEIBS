#!/usr/bin/env bash
# =============================================================================
# Final Activity #4 - Steps 3-5: feature branch, deliberate merge conflict,
# and conflict resolution for the Campus Equipment Inventory & Borrowing System.
#
# Usage:  bash scripts/simulate_merge_conflict.sh [source-branch]
#   source-branch : branch containing the complete application
#                   (default: origin/arena/2eb05e59-canasisaiahjoshceibs)
#
# The script stops ON PURPOSE at the merge conflict so you can resolve the
# conflict markers manually (and screenshot it), then stage, commit and push.
# =============================================================================
set -euo pipefail

FEATURE_BRANCH="CanasIsaiahJosh"
SOURCE_BRANCH="${1:-origin/arena/2eb05e59-canasisaiahjoshceibs}"
LAYOUT="InventoryMvcApp/Views/Shared/_Layout.cshtml"

if [ -n "$(git status --porcelain)" ]; then
    echo "ERROR: working tree is not clean. Commit or stash your changes first."
    exit 1
fi

echo "== Fetching from origin =="
git fetch origin

echo
echo "== STEP 3: create feature branch '$FEATURE_BRANCH' with the complete application =="
git checkout -B "$FEATURE_BRANCH" "$SOURCE_BRANCH"
git push -u origin "$FEATURE_BRANCH"

echo
echo "== STEP 4a: modify the footer line of $LAYOUT on '$FEATURE_BRANCH' =="
sed -i.bak 's|&copy; 2026 - InventoryMvcApp.*|\&copy; 2026 - Cañas, Isaiah Josh - InventoryMvcApp (branch: CanasIsaiahJosh)|' "$LAYOUT"
rm -f "$LAYOUT.bak"
git add "$LAYOUT"
git commit -m "Step 4: change footer copyright text (feature branch version)"
git push origin "$FEATURE_BRANCH"

echo
echo "== STEP 4b: modify the SAME line differently on 'main' =="
git checkout main
# bring the application files onto main (scaffold), as in Step 2
git checkout "$FEATURE_BRANCH" -- .
git commit -m "Step 2: scaffold InventoryMvcApp on main" || true
sed -i.bak 's|&copy; 2026 - Cañas, Isaiah Josh.*|\&copy; 2026 - CanasIsaiahJoshCEIBS - Campus Equipment Inventory \&amp; Borrowing System (branch: main)|' "$LAYOUT"
rm -f "$LAYOUT.bak"
git add "$LAYOUT"
git commit -m "Step 4: change footer copyright text (main version)"
git push origin main

echo
echo "== STEP 5: merge '$FEATURE_BRANCH' into 'main' (a conflict will occur) =="
set +e
git merge "$FEATURE_BRANCH" --no-edit
MERGE_STATUS=$?
set -e

if [ "$MERGE_STATUS" -ne 0 ]; then
    echo
    echo "**********************************************************************"
    echo "* MERGE CONFLICT CREATED - exactly as required by the activity.      *"
    echo "**********************************************************************"
    echo
    echo "Open $LAYOUT and find the conflict markers:"
    echo "    <<<<<<< HEAD"
    echo "    (main version of the footer line)"
    echo "    ======="
    echo "    (CanasIsaiahJosh version of the footer line)"
    echo "    >>>>>>> $FEATURE_BRANCH"
    echo
    echo "Then resolve manually, e.g. keep a combined line:"
    echo "    &copy; 2026 - Cañas, Isaiah Josh - Campus Equipment Inventory & Borrowing System"
    echo
    echo "Finally run:"
    echo "    git add $LAYOUT"
    echo "    git commit -m \"Resolve merge conflict in _Layout.cshtml footer text\""
    echo "    git push origin main"
    echo "    git push origin $FEATURE_BRANCH"
    exit 0
fi

echo "Merge completed without conflict (was the conflict already resolved before?)."
echo "Push with: git push origin main"
