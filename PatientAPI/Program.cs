using PatientAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddSingleton<PatientService>();

// Configure GraphQL
builder.AddGraphQL().AddTypes();

var app = builder.Build();

app.MapGraphQL();

app.RunWithGraphQLCommands(args);
