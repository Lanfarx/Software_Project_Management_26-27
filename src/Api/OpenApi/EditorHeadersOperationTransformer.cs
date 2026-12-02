using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using TouristItineraries.Api.Auth;

namespace TouristItineraries.Api.OpenApi;

public sealed class EditorHeadersOperationTransformer : IOpenApiOperationTransformer
{
    public Task TransformAsync(
        OpenApiOperation operation,
        OpenApiOperationTransformerContext context,
        CancellationToken cancellationToken)
    {
        var isEditorOperation = operation.Tags?.Any(t =>
            string.Equals(t.Name, "Editor Itineraries", StringComparison.Ordinal)) ?? false;

        if (!isEditorOperation)
        {
            return Task.CompletedTask;
        }

        operation.Parameters ??= [];
        AddHeaderParameter(operation.Parameters, HttpContextCurrentUser.EditorIdHeader, "Unique identifier of the authenticated editor.");
        AddHeaderParameter(operation.Parameters, HttpContextCurrentUser.UserRoleHeader, "Caller role (must be Editor for editor endpoints).");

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
