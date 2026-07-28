# Copilot Instructions

## Project Conventions
- This is a .NET 10 class library project
- Use file-scoped namespaces in all C# files
- Use descriptive names for all classes, methods, and properties
- All public methods should include XML documentation comments
- Extension methods should live in a dedicated static class named {TypeName}Extensions
- Service classes should follow the naming pattern: {Domain}Service (e.g., AccountingService, OrderValidationService)

## Naming Conventions
- Entity classes use PascalCase with no suffix (e.g., Order, Person)
- Service classes: {Domain}Service (e.g., AccountingService)
- Extension classes: {TypeName}Extensions (e.g., PersonExtensions)
- Test classes: {ClassName}Tests (e.g., AccountingServiceTests)