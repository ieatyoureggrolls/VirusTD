using VirusTD.Components;
using dotenv.net;
using Neo4j.Driver;

//Database stuff
//Loads the .env file for neo4j credentials
DotEnv.Load(options: new DotEnvOptions(
    envFilePaths: new[] { ".env" },
    ignoreExceptions: false,       // fail fast if the file is missing
    overwriteExistingVars: false   // don't clobber real env vars (e.g. in CI/CD)
));

//Gets credentials from the .env
string? dbUri = Environment.GetEnvironmentVariable("NEO4J_URI");
string? dbUser = Environment.GetEnvironmentVariable("NEO4J_USERNAME");
string? dbPassword = Environment.GetEnvironmentVariable("NEO4J_PASSWORD");

//Connects to the database
await using var driver = GraphDatabase.Driver(dbUri, AuthTokens.Basic(dbUser, dbPassword));
await driver.VerifyConnectivityAsync();
//test
await using var session = driver.AsyncSession(conf => conf.WithDatabase("c56b2214"));
await session.ExecuteWriteAsync(async tx =>
{
    await tx.RunAsync(
        """
        CREATE (t:TestNode {message: 'hello', created: $now})
        RETURN t
        """,
        new { now = DateTime.UtcNow });
});
Console.WriteLine("Test node created.");
//

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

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
