using TouristItineraries.Api.Auth;
using TouristItineraries.Api.Endpoints;
using TouristItineraries.Api.Http;
using TouristItineraries.Api.OpenApi;
using TouristItineraries.Application.Common;
using TouristItineraries.Application.Experiences;
using TouristItineraries.Application.Itineraries;
using TouristItineraries.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<BadRequestExceptionHandler>();
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);
builder.Services.AddOpenApi(options =>
    options.AddOperationTransformer<CallerHeadersOperationTransformer>());
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<ICurrentUser, HttpContextCurrentUser>();
builder.Services.AddScoped<CreateDraftItineraryHandler>();
builder.Services.AddScoped<GetDraftItineraryHandler>();
builder.Services.AddScoped<SaveFixedStopHandler>();
builder.Services.AddScoped<ReorderFixedStopsHandler>();
builder.Services.AddScoped<PublishItineraryHandler>();
builder.Services.AddScoped<SetParticipationStatusHandler>();
builder.Services.AddScoped<ListPublishedItinerariesHandler>();
builder.Services.AddScoped<GetPublishedItineraryHandler>();
builder.Services.AddScoped<OperatorItineraryHandler>();
builder.Services.AddScoped<SubmitProposalHandler>();
builder.Services.AddScoped<ManageProposalHandler>();
builder.Services.AddScoped<CopyProposalHandler>();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapItineraryEndpoints();
app.MapOperatorProposalEndpoints();

app.Run();

public partial class Program;
