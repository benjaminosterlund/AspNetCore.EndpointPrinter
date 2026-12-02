# ASP.NET Core Endpoint Printer

Lightweight extension methods for listing registered HTTP endpoints in ASP.NET Core applications.

Supports both Controller-based APIs and Minimal APIs without requiring OpenAPI or additional NuGet packages.

## Getting Started

Copy `EndpointRouteBuilderExtensions.cs` into your ASP.NET Core project.

## Usage

Print registered HTTP route endpoints to the console in the Development environment:

```csharp
// Controller-based APIs
app.MapControllers();

// Minimal APIs
app.MapGet("/", () => "Hello World!");

// Print registered endpoints
app.PrintEndpointsInDevelopment();

app.Run();
```

Call `PrintEndpointsInDevelopment()` after registering your endpoints and before calling `app.Run()`.

## Example Output

Depending on the endpoints registered in your application, the output may look like this:

```text
GET        /openapi/{documentName}.json
GET        api/Products
GET        api/Products/{id}
POST       api/Products
PUT        api/Products/{id}
DELETE     api/Products/{id}
GET        /
```

## Custom Output

Provide your own output action:

```csharp
app.PrintEndpoints(Console.WriteLine);
```

Or use the application's logger:

```csharp
app.PrintEndpoints(line =>
    app.Logger.LogInformation("{Endpoint}", line));
```

## How It Works

Endpoints are retrieved from the registered endpoint data sources using `IEndpointRouteBuilder`. Route patterns and supported HTTP methods are extracted from each endpoint and its metadata.

## References

- [ASP.NET Core endpoint definition](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/routing#aspnet-core-endpoint-definition)
- [IEndpointRouteBuilder.DataSources](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.routing.iendpointroutebuilder.datasources)
- [IHttpMethodMetadata](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.routing.ihttpmethodmetadata)

## License

This project is released under [The Unlicense](LICENSE).

Feel free to use, modify and distribute the code without attribution.