# TestPortal UI/API Automation Tests

TestPortal is a .NET UI and API test automation project for a web-based test reporting application. It verifies application behavior across the browser UI and HTTP API, including that report data shown in the UI is consistent with API responses.

## What the tests cover

The end-to-end test scenario exercises the main reporting workflow:

- obtains an authentication token through the API and uses it to access the web application;
- compares test records shown in a project page with records returned by the API;
- creates a project through the UI;
- submits a test record through the API, including log and screenshot attachments;
- checks that the new record and its details appear in the UI, and verifies the uploaded screenshot.

## Structure and approach

- **Page Object** classes encapsulate browser pages and UI interactions.
- **API services** handle requests to the reporting application's endpoints.
- **Models** represent API payloads and test records; the table component maps UI columns into those models.
- **NUnit** provides the test framework and assertions.

## Configuration

- `Resources/settings.json` contains browser and Selenium-related settings.
- `Resources/projectConfig.json` contains the target base URL and supporting configuration.
- `Resources/testData.json` contains scenario-specific values, such as the target variant and project.
- Local credentials are read from `.env`.

## Technology

- .NET 10
- NUnit
- Aquality.Selenium
- RestSharp
- DotNetEnv
