using SimpleStore.Api.Data;
using SimpleStore.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// add validation services to the builder
builder.Services.AddValidation();

var connectionString = "Data Source=SimpleStore.db";
builder.Services.AddSqlite<SimpleStoreContext>(connectionString);

var app = builder.Build();
app.MapProductsEndPoints();
app.MigrateDb();
app.Run();