
/// <summary>
/// Provides extension methods for listing registered HTTP endpoints in an ASP.NET Core application.
/// </summary>
/// <remarks>
/// Endpoints are retrieved from the registered endpoint data sources.
/// Route patterns and supported HTTP methods are extracted from each endpoint and its metadata.
/// </remarks>
/// <seealso href="https://learn.microsoft.com/en-us/aspnet/core/fundamentals/routing#aspnet-core-endpoint-definition">
/// ASP.NET Core endpoint definition
/// </seealso>
/// <seealso href="https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.routing.iendpointroutebuilder.datasources">
/// IEndpointRouteBuilder.DataSources
/// </seealso>
/// <seealso href="https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.routing.ihttpmethodmetadata.httpmethods">
/// IHttpMethodMetadata.HttpMethods
/// </seealso>
public static class EndpointRouteBuilderExtensions
{
    /// <summary>
    /// Prints all registered HTTP endpoints to the console
    /// when the application is running in the Development environment.
    /// </summary>
    /// <param name="app">The web application.</param>
    /// <remarks>
    /// No output is produced in other environments.
    /// </remarks>
    public static void PrintEndpointsInDevelopment(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.PrintEndpoints(Console.WriteLine);
        }
    }

    /// <summary>
    /// Prints the registered HTTP endpoints, one HTTP method and route per line.
    /// </summary>
    /// <param name="builder">
    /// The endpoint route builder containing the registered endpoints.
    /// </param>
    /// <param name="writeLine">
    /// The action invoked for each formatted endpoint line.
    /// </param>
    public static void PrintEndpoints(this IEndpointRouteBuilder builder, Action<string> writeLine)
    {
        var endpointSources = builder.DataSources;

        var endpoints = endpointSources
            .SelectMany(source => source.Endpoints);

        var routeEndpoints = endpoints
            .OfType<RouteEndpoint>();

        foreach (var endpoint in routeEndpoints)
        {
            var methodMetadata = endpoint.Metadata.GetMetadata<IHttpMethodMetadata>();
            var methods = methodMetadata?.HttpMethods ?? [];

            if (methods.Count == 0)
            {
                methods = ["*"];
            }

            foreach (var method in methods)
            {
                writeLine($"{method.PadRight(10)} {endpoint.RoutePattern.RawText}");
            }
        }
    }
}