using FirebaseAdmin;
using FirebaseAdminAuthentication.DependencyInjection.Extensions;
using Microsoft.EntityFrameworkCore;
using UserTasks.GraphQL.GraphQL.Types;
using UserTasks.GraphQL.Persistence;
using UserTasks.GraphQL.Types;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLogging(logging =>
{
    logging.AddConsole();
    logging.AddDebug();
    logging.SetMinimumLevel(LogLevel.Debug);
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services
    .AddGraphQLServer()
    .AddTypes()
    .AddType<TaskType>()
    .AddType<UserType>()
    .AddFiltering()
    .AddSorting()
    .AddAuthorization();

builder.Services.AddSingleton(FirebaseApp.Create());
builder.Services.AddFirebaseAuthentication();

var app = builder.Build();

app.UseRouting();
app.MapGraphQL();
app.UseAuthentication();

using var scope = app.Services.CreateScope();
var db = scope.ServiceProvider.GetRequiredService<AppDbContext>(); 
db.Database.Migrate();

app.Run();