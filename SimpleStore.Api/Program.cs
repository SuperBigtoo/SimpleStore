using SimpleStore.Api.Data;
using SimpleStore.Api.Endpoints;
using SimpleStore.Api.Models;

var builder = WebApplication.CreateBuilder(args);

// add validation services to the builder
builder.Services.AddValidation();
builder.AddSimpleStoreDb();

var app = builder.Build();
app.MapProductsEndPoints();
app.MigrateDb();

app.Run();