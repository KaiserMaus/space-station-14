# PKA Upgrade Capacity

## Goal

Add two proto-kinetic accelerators that allow duplicate upgrade tags: an admin variant with enough capacity for all 11 existing PKA upgrades and an experimental variant with four slots.

## Design

Add a Sunrise-owned `AllowDuplicateUpgrades` data field to `UpgradeableGunComponent`, defaulting to `false`. Gate the existing duplicate-tag rejection with this field. Create `SunriseWeaponProtoKineticAcceleratorAdmin` with `maxUpgradeCount: 11` and `SunriseWeaponProtoKineticAcceleratorExperimental` with `maxUpgradeCount: 4`; both enable duplicate upgrades and inherit the standard PKA sprite and behavior. Add English and Russian names and descriptions.

Localize all eight Sunrise PKA upgrade prototypes in English and Russian. For every PKA sprite RSI that defines `animation-icon`, expose that state as the mapped empty-icon layer; keep its visibility driven by the existing ammo visualizer.

## Approaches

- **Configurable component field (selected):** prototypes opt in without binding runtime logic to prototype IDs.
- **Prototype-ID special case:** smaller initial edit, but ties upgrade compatibility logic to individual weapon IDs.

The configurable field was approved by the user. Both variants allow repeating upgrade tags; their only requested distinction is capacity.
