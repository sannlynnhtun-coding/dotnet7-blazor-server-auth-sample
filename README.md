# BlazorAuthSample

A Blazor Server sample application demonstrating JWT authentication with cookie-based authentication.

## Prerequisites

- .NET 7 SDK (or later)

## Step-by-Step Guide

1. **Clone the Repository** (if not already done):
   ```
   git clone <repository-url>
   cd BlazorAuthSample
   ```

2. **Navigate to the Project Directory**:
   ```
   cd BlazorAuthSample
   ```

3. **Restore Dependencies**:
   ```
   dotnet restore
   ```

4. **Build the Project**:
   ```
   dotnet build
   ```

5. **Run the Application**:
   ```
   dotnet run
   ```

6. **Open the Application**:
   - Open your web browser and navigate to `https://localhost:7078`
   - The application will launch automatically in your default browser due to launch settings.

7. **Login**:
   - On the login page, use the following credentials (for demonstration purposes only):
     - Username: `test`
     - Password: `123456`

8. **Explore the Application**:
   - After logging in, you can access authenticated pages like the AuthView.
   - The application uses JWT tokens stored in HttpOnly cookies for session management.

## Project Explanation

This section provides a step-by-step breakdown of how the BlazorAuthSample project is structured and how authentication works.

### Project Structure

- **BlazorAuthSample.csproj**: The main project file defining .NET 7 Blazor Server app with JWT packages.
- **Program.cs**: Configures services, authentication, and endpoints.
- **Pages/**:
  - `Index.razor`: Public home page.
  - `Login.razor`: Login form for user authentication.
  - `AuthView.razor`: Protected page requiring authentication.
  - `Counter.razor` and `FetchData.razor`: Standard Blazor sample pages.
- **Shared/**: Layout and navigation components.
- **JwtService.cs**: Utility class for generating JWT tokens.
- **appsettings.json**: Configuration for JWT issuer, audience, and key.

### Authentication Flow Step by Step

1. **User Access**: User navigates to the app (e.g., https://localhost:7078). If not authenticated, they are directed to the login page.

2. **Login Form**: On `Login.razor`, user enters username and password.

3. **Authentication Request**: Form submits a POST request to `/api/auth/login` with credentials.

4. **Credential Validation**: In `Program.cs`, the endpoint checks if username is "test" and password is "123456" (hardcoded for demo).

5. **Token Generation**: If valid, `JwtService` generates a JWT token with user claims, valid for 120 minutes.

6. **Token Response**: API returns the JWT token.

7. **Cookie Setting**: Client-side JavaScript (in Login.razor) redirects to `/set-token?access_token=<token>`.

8. **Cookie Storage**: The `/set-token` endpoint sets the JWT in an HttpOnly cookie and redirects to the home page (/).

9. **Subsequent Requests**: For each request, JWT Bearer middleware reads the token from the cookie and validates it.

10. **Authorization**: Protected pages (like `AuthView.razor`) use `[Authorize]` attribute; unauthorized users are redirected to login.

### Key Components

- **JWT Bearer Authentication**: Configured in `Program.cs` with custom events to read tokens from cookies.
- **Cookie-Based Auth**: Tokens stored in HttpOnly cookies for security.
- **Blazor Server**: State managed on server, with SignalR for real-time updates.
- **Authorization**: Uses ASP.NET Core's authorization system with policies.

This setup demonstrates a secure way to handle authentication in Blazor Server apps using JWTs stored in cookies.

## Configuration

JWT settings are configured in `appsettings.json`:
- Issuer: `https://localhost:7078`
- Audience: `https://localhost:7078`
- Key: A secret key (change this in production)

## Security Notes

This is a sample application for educational purposes. In a real-world scenario:
- Use secure, randomly generated keys
- Implement proper user authentication against a database
- Use HTTPS in production
- Validate certificates properly
- Implement proper password policies

## API Endpoints

- `POST /api/auth/login`: Authenticates user and returns JWT token
- `GET /set-token`: Sets JWT token in cookie and redirects to home</content>
<parameter name="filePath">D:\slh\proj\BlazorAuthSample\README.md