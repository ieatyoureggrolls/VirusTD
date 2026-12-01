using dotenv.net;
using Neo4j.Driver;
using System.Diagnostics;
using VirusTD.Components;
using VirusTD.Database;

//Database stuff
//Loads the .env file for neo4j credentials
if (!File.Exists(".env"))
{
    Console.WriteLine("ERROR: .env file not found. Copy .env.example to .env and fill in your Neo4j credentials.");
    Console.WriteLine("See the README for setup instructions.");
    Environment.Exit(1);
}

DotEnv.Load(options: new DotEnvOptions(
    envFilePaths: new[] { ".env" },
    ignoreExceptions: false,       // fail fast if the file is missing
    overwriteExistingVars: false   // don't clobber real env vars (e.g. in CI/CD)
));

//Gets credentials from the .env
string? dbUri = Environment.GetEnvironmentVariable("NEO4J_URI");
string? dbUser = Environment.GetEnvironmentVariable("NEO4J_USERNAME");
string? dbPassword = Environment.GetEnvironmentVariable("NEO4J_PASSWORD");



var builder = WebApplication.CreateBuilder(args);

// Register Neo4j driver and Dal in such a way they can be used anywhere in the project
builder.Services.AddSingleton<IDriver>(
    GraphDatabase.Driver(dbUri, AuthTokens.Basic(dbUser, dbPassword)));
builder.Services.AddSingleton<Dal>();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

//Verifies Database Connection
var driver = app.Services.GetRequiredService<IDriver>();
await driver.VerifyConnectivityAsync();
Debug.WriteLine("Connected to Neo4j Aura.");


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
