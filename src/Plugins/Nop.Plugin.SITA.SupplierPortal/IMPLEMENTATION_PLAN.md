# Supplier Portal Plugin Implementation Plan

## Purpose

Supplier/vendor interface and bidding system for NopCommerce.

## Responsibilities

- Supplier dashboard and portal
- RFQ viewing for suppliers
- Bidding interface and submission
- Supplier bid management
- Supplier notifications and alerts

## Key Features

- Available RFQs listing
- Bid submission forms with pricing
- Supplier bid history
- RFQ response deadlines

## Implementation Tasks

- [x] Rename plugin to `Nop.Plugin.SITA.SupplierPortal`
- [x] Update plugin.json metadata
- [x] Update output path in csproj
- [x] Rename .csproj file and update solution references
- [x] Update all namespaces from `Nop.Plugin.SITA.eCatalogue` to `Nop.Plugin.SITA.SupplierPortal`
- [x] Rename main plugin class and file from `ECataloguePlugin` to `SupplierPortalPlugin`
- [x] Update all references to the main plugin class
- [x] Update all code files (controllers, services, models, infrastructure, etc.) to use the new namespace
- [x] Update folder names and paths if any hardcoded references exist
- [x] Update any view imports or references to the old namespace
- [x] Update static file references if needed
- [x] Update the solution file to reference the new .csproj name/path
- [x] Build and verify

---

All renaming and migration steps are complete. Next steps: begin feature implementation and testing.
