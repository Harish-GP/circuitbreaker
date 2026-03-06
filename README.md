.NET 8 Web API: Resilience Patterns with Polly
This project demonstrates how to implement the Circuit Breaker and Retry patterns in a .NET 8 Web API using the Polly library.

🚀 Resilience Patterns Implemented
The application uses a PolicyWrap to layer three distinct resilience strategies on an HttpClient named ExternalApi:

Circuit Breaker (Outer Layer): Monitored via ExceptionsBeforeBreaking. If the external service fails 5 times, the circuit opens for 30 seconds to prevent cascading failures.

Wait and Retry (Middle Layer): If a request fails due to a transient error (5xx, 408), the system retries up to 3 times with an exponential backoff.

Timeout (Inner Layer): Ensures that no individual request hangs for more than 60 seconds.

🛠️ Configuration
The policies are centrally managed in HttpPolicies.cs using the following constants for easy maintenance:

MaxRetries: 3

ExceptionsBeforeBreaking: 5

SecondsToBreak: 30 seconds

OverallTimeoutSeconds: 60 seconds

🧪 How to Test
Run the application.

Trigger the failure: The ExternalApiService is currently hardcoded to call https://postman-echo.com/status/500, which always returns an Internal Server Error.

Watch the Console:

You will see Retry attempts logged as the Retry policy tries to recover.

After the 5th failed request, you will see Circuit opened for 30 seconds.

During the "Open" state, further requests will fail immediately without hitting the network (Fail-fast).

📁 Project Structure
HttpPolicies.cs: Contains the Polly policy definitions.

ExternalApiService.cs: The service consuming the external API.

Program.cs: Configures the HttpClient and attaches the policies in the correct order.

