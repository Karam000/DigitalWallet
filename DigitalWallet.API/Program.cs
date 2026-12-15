using DigitalWallet.API.Formatters;
using DigitalWallet.API.Helpers.Parsers.RegexParsers;
using DigitalWallet.API.Mapping;
using DigitalWallet.API.OpenApi;
using DigitalWallet.API.Repositories;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

var logger = new LoggerConfiguration()
     .WriteTo.Console()
     .CreateLogger();

// Add services to the container.
builder.Logging.ClearProviders();
builder.Logging.AddSerilog(logger);

builder.Services.AddControllers(options =>
{
    options.InputFormatters.Insert(0, new TextPlainInputFormatter());
});

builder.Services.AddOpenApiDocument(config =>
{
    config.OperationProcessors.Add(new TextPlainRequestBodyProcessor());
});

builder.Services.AddScoped<ITransactionRepository, SQLTransactionRepository>();
builder.Services.AddKeyedScoped<IRegexParser, PaytechPayloadRegexParser>("Paytech");
builder.Services.AddKeyedScoped<IRegexParser, AcmePayloadRegexParser>("Acme");

builder.Services.AddAutoMapper(cfg => { }, typeof(AutoMapperProfiles).Assembly);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
