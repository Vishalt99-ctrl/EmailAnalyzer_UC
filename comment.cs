////namespace MarkantEmailAnalyzer.API
////{
////    public class comment
////    {


////    }
////}


//# Markant Email Analyzer API

//## 1. Project Purpose

//**MarkantEmailAnalyzer.API * * is a.NET 10 Web API that connects to Microsoft 365 and reads emails from a shared mailbox using Microsoft Graph.

//The project currently:

//-Starts an ASP.NET Core Web API.
//- Authenticates to Microsoft 365 using Azure application credentials.
//- Reads emails from a configured shared mailbox inbox.
//- Converts Microsoft Graph JSON responses into C# objects.
//- Returns emails through REST API endpoints.
//- Provides a health-check endpoint.

//It is mainly an email-reading backend. The `EmailAnalysisDto` structure is prepared for future analysis, but AI or email analysis logic is not implemented yet.

//## 2. Simple Working Flow

//```text
//API User / Postman / Browser
//		|
//		v
//EmailController
//		|
//		v
//EmailService
//		|
//		+--> GraphAuthService --> Microsoft Azure --> Access Token
//		|
//		v
//GraphService --> Microsoft Graph API --> Shared Mailbox Inbox
//		|
//		v
//Microsoft Graph JSON Response
//		|
//		v
//EmailMessageDto Objects
//		|
//		v
//JSON API Response
//```

//A simple explanation of this flow is:

//1.The user calls an API endpoint.
//2. `EmailController` receives the request.
//3. `EmailService` starts the email process.
//4. `GraphAuthService` obtains an access token from Microsoft.
//5. `GraphService` uses the token to request inbox emails.
//6. Microsoft Graph returns email data as JSON.
//7. `EmailService` converts the JSON into DTO objects.
//8. `EmailController` sends the data to the user.

//## 3. Main Project Structure

//```text
//MarkantEmailAnalyzer.API/
//|
//+-- Controllers/
//|   +-- EmailController.cs
//|   +-- HealthController.cs
//|
//+-- BAL/
//|   +-- Interfaces/
//|   |   +-- IEmailService.cs
//|   |   +-- IGraphAuthService.cs
//|   |   +-- IGraphService.cs
//|   |
//|   +-- Services/
//|       +-- EmailService.cs
//|
//+-- DTOs/
//|   +-- Email/
//|       +-- EmailMessageDto.cs
//|       +-- EmailAnalysisDto.cs
//|       +-- EmailAttachmentDto.cs
//|
//+-- Integrations/
//|   +-- MicrosoftGraph/
//|       +-- GraphAuthService.cs
//|       +-- GraphOptions.cs
//|       +-- GraphService.cs
//|
//+-- Program.cs
//+-- appsettings.json
//+-- appsettings.Development.json
//+-- launchSettings.json
//+-- MarkantEmailAnalyzer.API.csproj
//+-- MarkantEmailAnalyzer.API.http
//```

//## 4. Project Startup

//### `Program.cs`

//`Program.cs` starts and configures the application.

//It is responsible for:

//-Reading Microsoft Graph settings from configuration.
//- Adding ASP.NET Core controller support.
//- Registering `EmailService`.
//- Registering `GraphAuthService`.
//- Registering `GraphService` as an HTTP client.
//- Enabling OpenAPI in the Development environment.
//- Redirecting HTTP requests to HTTPS.
//- Enabling authorization middleware.
//- Mapping controller endpoints.
//- Starting the application.

//Important dependency registrations:

//```csharp
//builder.Services.AddScoped<IEmailService, EmailService>();
//builder.Services.AddScoped<IGraphAuthService, GraphAuthService>();
//builder.Services.AddHttpClient<IGraphService, GraphService>();
//```

//In simple words:

//- `IEmailService` uses `EmailService`.
//- `IGraphAuthService` uses `GraphAuthService`.
//- `IGraphService` uses `GraphService`.

//This is called dependency injection.

//## 5. API Controllers

//### `Controllers/EmailController.cs`

//This file receives requests related to emails.

//#### Get All Emails

//```http
//GET /api/email
//```

//The controller calls:

//```csharp
//_emailService.GetEmailsAsync()
//```

//It returns the email list with HTTP status `200 OK`.

//#### Get Email by ID

//```http
//GET /api/email/{id}
//```

//The controller calls:

//```csharp
//_emailService.GetEmailByIdAsync(id)
//```

//If the email is not found, it returns `404 Not Found`. Otherwise, it returns the email with `200 OK`.

//### `Controllers/HealthController.cs`

//This file checks whether the application is running.

//Endpoint:

//```http
//GET /api/health
//```

//It returns a JSON response with the application status and a success message.

//Example:

//```json
//{
//  "status": "Healthy",
//  "application": "Markant AI Email",
//  "message": "Application is running successfully."
//}
//```

//## 6. Microsoft Authentication

//### `Integrations/MicrosoftGraph/GraphAuthService.cs`

//This service obtains a Microsoft access token.

//It uses:

//-Tenant ID
//- Client ID
//- Client Secret

//The code uses `ConfidentialClientApplicationBuilder` to identify the application and then asks Microsoft for a token for Microsoft Graph.

//The requested scope is:

//```text
//https://graph.microsoft.com/.default
//```

//The result contains an access token. This token is a temporary credential used to call Microsoft Graph.

//Microsoft Graph cannot return mailbox data until this authentication succeeds.

//### `Integrations/MicrosoftGraph/GraphOptions.cs`

//This class represents Microsoft Graph settings:

//- `TenantId`
//- `ClientId`
//- `ClientSecret`
//- `SharedMailbox`

//These values are loaded from the `GraphOptions` section in `appsettings.json`.

//## 7. Microsoft Graph Configuration

//### `appsettings.json`

//This file contains application configuration.

//The `GraphOptions` section contains:

//-Microsoft tenant ID.
//-Microsoft client / application ID.
//- Microsoft client secret.
//-Shared mailbox address.

//The configured shared mailbox is:

//```text
//aifactorysupport@unifycloud.com
//```

//The client secret should be replaced with a secure secret value and should not be committed to source control. For production, use a secure secret store, environment variables, Azure Key Vault, or another approved secret-management method.

//### `appsettings.Development.json`

//This file contains settings for the Development environment. It currently only overrides logging settings.

//## 8. Reading Emails from Microsoft Graph

//### `Integrations/MicrosoftGraph/GraphService.cs`

//This service contacts Microsoft Graph.

//The main method is:

//```csharp
//GetInboxEmailsAsync(string accessToken)
//```

//It performs the following steps:

//1.Reads the shared mailbox address from `GraphOptions`.
//2. URL-encodes the mailbox address.
//3. Builds the Microsoft Graph inbox URL:

//```text
//https://graph.microsoft.com/v1.0/users/{mailbox}/mailFolders/inbox/messages
//```

//4.Adds the access token as a Bearer token.
//5. Sends an HTTP GET request.
//6. Reads the response body.
//7. Throws an exception if Microsoft Graph returns an error.
//8. Returns the raw JSON response.

//This file is responsible for the communication with Microsoft Graph.

//## 9. Business Logic

//### `BAL/Services/EmailService.cs`

//This is the main email processing service.

//The `GetEmailsAsync()` method:

//1.Gets an access token from `GraphAuthService`.
//2. Gets inbox JSON from `GraphService`.
//3. Parses the JSON using `JsonDocument`.
//4. Finds the email array under the JSON property `value`.
//5. Converts each email into `EmailMessageDto`.
//6. Reads the sender name and sender address.
//7. Reads the subject, body, received date, and attachment flag.
//8. Returns the completed email list.

//The `GetEmailByIdAsync()` method:

//1. Calls `GetEmailsAsync()` to get all inbox emails.
//2. Searches the list for an email with the requested ID.
//3. Returns the matching email or `null`.

//This method currently searches the fetched list. It does not call Microsoft Graph directly for one specific email ID.

//## 10. Interfaces

//Interfaces describe what a service must do. The implementation determines how it does it.

//### `BAL/Interfaces/IEmailService.cs`

//Requires:

//- `GetEmailsAsync()`
//- `GetEmailByIdAsync(string emailId)`

//Implementation: `BAL/Services/EmailService.cs`

//### `BAL/Interfaces/IGraphAuthService.cs`

//Requires:

//- `GetAccessTokenAsync()`

//Implementation: `Integrations/MicrosoftGraph/GraphAuthService.cs`

//### `BAL/Interfaces/IGraphService.cs`

//Requires:

//- `GetInboxEmailsAsync(string accessToken)`

//Implementation: `Integrations/MicrosoftGraph/GraphService.cs`

//## 11. DTO and Data Models

//### `DTOs/Email/EmailMessageDto.cs`

//This is the main email response model.

//| Property | Description |
//|---|---|
//| `Id` | Microsoft Graph email ID |
//| `Subject` | Email subject |
//| `SenderName` | Sender display name |
//| `SenderEmail` | Sender email address |
//| `Body` | Email body content |
//| `ReceivedDateTime` | Date and time the email was received |
//| `HasAttachments` | Indicates whether the email has attachments |

//### `DTOs/Email/EmailAnalysisDto.cs`

//This model is prepared for future email analysis.

//It can store:

//- Email language.
//- Email category.
//- Customer name.
//- Vendor name.
//- Order date.
//- Delivery address.
//- Product names.
//- GTIN values.
//- Summary text.
//- Confidence score.

//No code currently fills these values or performs AI analysis.

//### `DTOs/Email/EmailAttachmentDto.cs`

//This model is prepared for attachment information.

//It can store:

//- Attachment ID.
//- File name.
//- Content type.
//- File size.
//- Whether the attachment is inline.

//Attachment downloading and processing are not implemented yet.

//## 12. Server Configuration

//### `Properties/launchSettings.json`

//This file configures the local server profiles.

//HTTP profile:

//```text
//http://localhost:5259
//```

//HTTPS profile:

//```text
//https://localhost:7242
//http://localhost:5259
//```

//It also sets `ASPNETCORE_ENVIRONMENT` to `Development`.

//### `MarkantEmailAnalyzer.API.csproj`

//This file defines the project.

//Important settings:

//- Target framework: `.NET 10`.
//- Nullable reference types: enabled.
//- Implicit usings: enabled.
//- ASP.NET Core OpenAPI package.
//- Microsoft Identity Client package.

//## 13. Responsible Code Summary

//| Work | Responsible File |
//|---|---|
//| Start the API | `Program.cs` |
//| Receive email requests | `Controllers/EmailController.cs` |
//| Health check | `Controllers/HealthController.cs` |
//| Manage email workflow | `BAL/Services/EmailService.cs` |
//| Generate Microsoft access token | `Integrations/MicrosoftGraph/GraphAuthService.cs` |
//| Connect to Microsoft Graph | `Integrations/MicrosoftGraph/GraphService.cs` |
//| Store Microsoft configuration | `Integrations/MicrosoftGraph/GraphOptions.cs` |
//| Supply mailbox credentials and settings | `appsettings.json` |
//| Define email API output | `DTOs/Email/EmailMessageDto.cs` |
//| Prepare analysis output | `DTOs/Email/EmailAnalysisDto.cs` |
//| Prepare attachment output | `DTOs/Email/EmailAttachmentDto.cs` |
//| Register services | `Program.cs` |
//| Configure local URLs | `Properties/launchSettings.json` |

//## 14. What Is Implemented

//The project currently includes:

//- ASP.NET Core Web API setup.
//- Microsoft 365 application authentication.
//- Shared mailbox configuration.
//- Microsoft Graph inbox email request.
//- Microsoft Graph JSON parsing.
//- Email DTO conversion.
//- Get all emails endpoint.
//- Get email by ID endpoint.
//- Health-check endpoint.
//- OpenAPI support.
//- Interfaces for main services.

//## 15. What Is Not Implemented Yet

//Based on the current source code:

//- AI/NLP email analysis.
//- Email language detection.
//- Email category classification.
//- Customer and vendor extraction.
//- Product and GTIN extraction.
//- Attachment download.
//- Attachment content analysis.
//- Database storage.
//- Email pagination.
//- Inbox filtering and sorting parameters.
//- Email caching.
//- API user authentication.
//- Detailed API error handling and logging.

//The `EmailAnalysisDto` and `EmailAttachmentDto` classes are data structures, but their values are not currently produced by the application.

//## 16. API Endpoints

//| Method | Endpoint | Description |
//|---|---|---|
//| `GET` | `/api/health` | Check application health |
//| `GET` | `/api/email` | Fetch all inbox emails |
//| `GET` | `/api/email/{id}` | Find an email by ID from the fetched email list |

//## 17. Example API Request

//### Get Emails

//```http
//GET http://localhost:5259/api/email
//Accept: application/json
//```

//### Get One Email

//```http
//GET http://localhost:5259/api/email/<email-id>
//Accept: application/json
//```

//## 18. Security Recommendations

//- Remove the real client secret from source files and configuration files.
//- Never commit credentials to Git.
//- Use environment variables or Azure Key Vault for production secrets.
//- Validate that Microsoft Graph application permissions are limited to the required mailbox.
//- Prefer Least-Privilege permissions and, if possible, application access policies for the shared mailbox.
//- Add API authentication before exposing the endpoint publicly.
//- Add centralized logging without logging access tokens or secrets.
//- Avoid returning raw email body data publicly unless this is required.

//## 19. One-Line Summary

//This project is a .NET 10 API that authenticates with Microsoft 365, opens a shared mailbox through Microsoft Graph, reads inbox emails, converts them into DTO objects, and exposes them through REST endpoints; AI email analysis and attachment processing are prepared but not implemented yet.


