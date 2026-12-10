using Cortex.Mediator.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Application.CommandServices;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Application.Internal.CommandServices;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Domain.Repositories;
using LuzDelSur.GridOperations.u20211c201prueba2.Outages.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Domain.Repositories;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Infrastructure.Pipeline.Middleware.Components;
using LuzDelSur.GridOperations.u20211c201prueba2.Shared.Interfaces.Rest.ProblemDetails;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Application.Acl;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Application.Internal.QueryServices;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Application.QueryServices;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Domain.Repositories;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using LuzDelSur.GridOperations.u20211c201prueba2.Substations.Interfaces.Acl;

var builder = WebApplication.CreateBuilder(args);

// Controllers with lowercase kebab-case routes
builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options => options.Conventions.Add(new KebabCaseRouteNamingConvention()))
    .ConfigureApiBehaviorOptions(options =>
        options.InvalidModelStateResponseFactory = InvalidRequestResponseFactory.Create);

// Error handling and localization
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddLocalization();
builder.Services.AddSingleton<ProblemDetailsFactory>();

// Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("The database connection string is not configured.");
builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) => options
    .UseMySQL(connectionString)
    .AddInterceptors(serviceProvider.GetRequiredService<DispatchDomainEventsInterceptor>()));

// OpenAPI documentation
builder.Services.AddOpenApi(options => options.AddDocumentTransformer((document, _, _) =>
{
    document.Info.Title = "Luz del Sur Grid Operations API";
    document.Info.Version = "v1";
    document.Info.Description = "Distribution feeders and outage dispatch orders.";
    return Task.CompletedTask;
}));

// Shared bounded context
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<DispatchDomainEventsInterceptor>();
builder.Services.AddCortexMediator([typeof(Program)]);

// Substations bounded context
builder.Services.AddScoped<IDistributionFeederRepository, DistributionFeederRepository>();
builder.Services.AddScoped<IDistributionFeederQueryService, DistributionFeederQueryService>();
builder.Services.AddScoped<ISubstationsContextFacade, SubstationsContextFacade>();

// Outages bounded context
builder.Services.AddScoped<IOutageDispatchOrderRepository, OutageDispatchOrderRepository>();
builder.Services.AddScoped<IOutageDispatchOrderCommandService, OutageDispatchOrderCommandService>();

var app = builder.Build();

// Creates the schema and the tables, and runs the asynchronous seeding
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();
}

app.UseExceptionHandler();

// English by default; Spanish according to Accept-Language
string[] supportedCultures = ["en", "en-US", "es", "es-PE"];
app.UseRequestLocalization(new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures));

app.MapOpenApi();
app.MapScalarApiReference();

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
