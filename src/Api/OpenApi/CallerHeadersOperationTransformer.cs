using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using TouristItineraries.Api.Auth;

namespace TouristItineraries.Api.OpenApi;

public sealed class CallerHeadersOperationTransformer : IOpenApiOperationTransformer
{
    public Task TransformAsync(
        OpenApiOperation operation,
        OpenApiOperationTransformerContext context,
        CancellationToken cancellationToken)
    {
        var role = operation.Tags?.Select(tag => tag.Name).FirstOrDefault(name =>
            name is "Editor Itineraries" or "Operator Proposals") switch
        {
            "Editor Itineraries" => "Editor",
            "Operator Proposals" => "Operator",
            _ => null
        };
        if (role is null)
        {
            return Task.CompletedTask;
        }

        operation.Parameters ??= [];
        var identityHeader = role == "Editor" ? HttpContextCurrentUser.EditorIdHeader : HttpContextCurrentUser.OperatorIdHeader;
        AddHeaderParameter(operation.Parameters, identityHeader, $"Unique identifier of the authenticated {role.ToLowerInvariant()}.");
        AddHeaderParameter(operation.Parameters, HttpContextCurrentUser.UserRoleHeader, $"Caller role (must be {role}).");

        return Task.CompletedTask;
    }

    private static void AddHeaderParameter(IList<IOpenApiParameter> parameters, string name, string description)
    {
        if (parameters.Any(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase)))
        {
            return;
        }

        parameters.Add(new OpenApiParameter
        {
            Name = name,
            In = ParameterLocation.Header,
            Required = false,
            Description = description,
            Schema = new OpenApiSchema { Type = JsonSchemaType.String }
        });
    }
}
