# PKA Upgrade Capacity Implementation Plan

> **For agentic workers:** execute natively in this session; no parallel delegation.

**Goal:** Add admin and experimental PKA variants that accept repeated upgrade categories, with 11 and 4 upgrade slots.

**Architecture:** Add a Sunrise data field to the shared upgradeable-gun component and use it to bypass the existing repeated-tag rejection when enabled. Configure both weapon prototypes to enable it.

**Tech Stack:** SS14 C#, YAML prototypes, Fluent localization.

**Spec:** `docs/superpowers/specs/2026-12-01-pka-upgrade-capacity.md`

## Global Constraints

- New Sunrise component code belongs in `Content.Shared/_Sunrise`.
- Keep code comments and XML documentation for Sunrise code in Russian.
- Keep English and Russian localization entries in parity.
- Do not add or run tests unless the user asks.

## Review Focus

- Default weapons retain their current duplicate-tag restriction.
- Both new weapons allow repeated categories and accept their configured maximum count.
- All 11 current upgrade prototypes fit in the admin variant.

## Files and Tasks

### Task 1: Make duplicate upgrade tags configurable

**Files:**
- Create: `Content.Shared/_Sunrise/Weapons/Ranged/Upgrades/Components/UpgradeableGunComponent.Sunrise.cs`
- Modify: `Content.Shared/Weapons/Ranged/Upgrades/GunUpgradeSystem.cs`

- [x] Add a false-by-default `AllowDuplicateUpgrades` `[DataField]` with Russian XML summary in the Sunrise partial component.
- [x] Skip the existing duplicate-tag rejection only when `AllowDuplicateUpgrades` is true; preserve current behavior by default.

### Task 2: Add PKA variants and localizations

**Files:**
- Modify: `Resources/Prototypes/_Sunrise/Entities/Objects/Weapons/Guns/Basic/pka.yml`
- Modify: `Resources/Locale/en-US/_prototypes/_sunrise/entities/objects/weapons/guns/basic/pka.ftl`
- Modify: `Resources/Locale/ru-RU/_prototypes/_sunrise/entities/objects/weapons/guns/basic/pka.ftl`

- [x] Add admin and experimental prototypes using the standard PKA parent and sprite; enable duplicate upgrades and set capacities to 11 and 4.
- [x] Add localized names and descriptions for both prototypes in English and Russian.
- [x] Run `git diff --check` and the repository YAML/FTL linter; report any unrelated existing lint failures.

### Task 3: Localize existing Sunrise PKA upgrade prototypes

**Files:**
- Create: `Resources/Locale/en-US/_prototypes/_sunrise/entities/objects/tools/pka_upgrade.ftl`
- Create: `Resources/Locale/ru-RU/_prototypes/_sunrise/entities/objects/tools/pka_upgrade.ftl`

- [x] Add localized names and descriptions for all eight Sunrise PKA upgrade prototypes, keeping English and Russian keys in parity.

### Task 4: Show the empty state for PKA sprites with animation-icon

**Files:**
- Modify: `Resources/Prototypes/_Sunrise/Entities/Objects/Weapons/Guns/Basic/pka.yml`

- [x] Add a hidden `animation-icon` sprite layer mapped to `empty-icon` to the repeater, heavy accelerator, and carbine. Their existing ammo visualizers switch it on when empty; vanilla and admin/experimental accelerators inherit this from the base accelerator.
- [x] Confirm no other PKA RSI with an `animation-icon` state lacks the mapped sprite layer.
- [x] Run `git diff --check`, build `Content.Shared`, and run the YAML/FTL linter; record unrelated lint failures.
