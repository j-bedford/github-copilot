---
applyTo: "**/*Tests.cs"
---

# Test Conventions
- Use xUnit as the test framework
- Use Moq for mocking dependencies
- Follow the Arrange-Act-Assert pattern in all tests
- Name test methods using the pattern: MethodName_Scenario_ExpectedResult
- Each test class should test a single class
- Use meaningful assertion messages where appropriate