# Code Quality Analyzers

All projects inherit analyzer configuration from `Directory.Build.props`.

## Required Analyzers
- `Microsoft.CodeAnalysis.NetAnalyzers`
- `SonarAnalyzer.CSharp`
- `StyleCop.Analyzers`
- `StyleCop.CSharp.Async.Rules`

## Build Configuration
- `TreatWarningsAsErrors: true` in both Debug and Release
- `GenerateDocumentationFile: true`
- Ruleset: `global.ruleset` at solution root
- StyleCop config: `stylecop.json` at solution root
- Using directives: `outsideNamespace` placement

## Rules
- All public classes, enums, interfaces, functions, properties must have XML documentation.
- **No Tautologies**: Do not write redundant comments. Documentation must add context (the "why" or domain specific rules). If a property is `NationalId`, document its expected format (e.g., 10 digits), not just "Gets the National Id".
- Comments describe why, not how
- Code style must match existing solution conventions
- Never suppress analyzer warnings without team discussion
- Test projects are exempt from TreatWarningsAsErrors

## Nullability & Warnings
- **Strict Null Checks**: Nullable reference types are enabled. You must correctly use `?` for nullable properties and ensure non-nullable properties are initialized (e.g., via constructors or `required` keywords) to avoid `CS8618`.
- **Pre-Validation**: Because `TreatWarningsAsErrors` is true, double-check all generated code for unused variables, missing `await` statements, and nullability issues before finalizing.
