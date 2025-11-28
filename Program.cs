using Mapster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PumaGram.Api.Database;
using PumaGram.Api.Mappings;
using PumaGram.Api.Services.Publications;
using PumaGram.Api.Services.Visibility;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddControllers();

builder.Services.AddDbContext<PumaGramDBContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

//Mapster Configuration
var config = TypeAdapterConfig.GlobalSettings;
config.Scan(typeof(PublicationMapping).Assembly);
builder.Services.AddMapster();

//Custom Services
builder.Services.AddScoped<IPublicationService, PublicationService>();
builder.Services.AddScoped<IVisibilityService, VisibilityService>();
var app = builder.Build();



if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

