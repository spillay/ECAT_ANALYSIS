# Generic Questionnaire Migration Test Guide

## Migration Details

- **File**: `20250728_GenericQuestionnaireMigration.cs`
- **Migration ID**: `2025-07-28 12:00:00`
- **Description**: `SITA.SupplierPortal.GenericQuestionnaire`

## Fixed Issues for Uninstallation

### 1. Changed Migration Base Class

- **Before**: `AutoReversingMigration` (could fail silently)
- **After**: `Migration` with explicit `Down()` method

### 2. Simplified Down Method

- **Removed**: Complex foreign key and index cleanup
- **Added**: Simple table drops in reverse dependency order
- **Added**: Try-catch wrapper to prevent silent failures

### 3. Drop Order (Child to Parent)

1. `QuestionnaireResponse` (has most foreign keys)
2. `QuestionnaireQuestionOption`
3. `QuestionnaireQuestion`
4. `Questionnaire` (parent table)

## Testing the Migration

### To Test Installation:

1. Install plugin from NopCommerce admin
2. Check that 4 tables are created:
   - `Questionnaire`
   - `QuestionnaireQuestion`
   - `QuestionnaireQuestionOption`
   - `QuestionnaireResponse`

### To Test Uninstallation:

1. Uninstall plugin from NopCommerce admin
2. Check that all 4 tables are dropped
3. Verify no silent failures in logs

## What Was Changed from Previous Version

### ✅ Fixed Issues:

1. **Foreign Key Constraints**: Kept `Rule.None` for Customer references to avoid cascade issues
2. **Down Method**: Simplified to just drop tables in correct order
3. **Error Handling**: Added try-catch to prevent silent failures
4. **Dependencies**: Removed complex constraint and index cleanup

### ⚠️ Important Notes:

- The migration will drop all questionnaire data during uninstall
- Foreign keys are created with proper cascade rules for questionnaire relationships
- Customer references use `Rule.None` to avoid impacting Customer table
- File downloads are handled with `Rule.SetNull` for safety

## Database Schema Created

### Tables:

- **Questionnaire**: Main questionnaire definitions
- **QuestionnaireQuestion**: Individual questions within questionnaires
- **QuestionnaireQuestionOption**: Options for multiple choice questions
- **QuestionnaireResponse**: Generic responses linking to any context

### Foreign Keys:

- Questionnaire ← QuestionnaireQuestion (CASCADE)
- QuestionnaireQuestion ← QuestionnaireQuestionOption (CASCADE)
- QuestionnaireQuestion ← QuestionnaireResponse (CASCADE)
- Questionnaire ← QuestionnaireResponse (CASCADE)
- Customer ← Questionnaire (NONE)
- Customer ← QuestionnaireResponse (NONE)
- Download ← QuestionnaireResponse (SET NULL)

This should resolve the silent uninstallation failure you were experiencing.
