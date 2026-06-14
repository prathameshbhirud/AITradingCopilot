using System.Text.Json.Serialization;

using AITradingCopilot.Api.Endpoints;
using AITradingCopilot.Api.Extensions;
using AITradingCopilot.Infrastructure.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.Configure<AlphaVantageOptions>(builder.Configuration.GetSection(AlphaVantageOptions.SectionName));
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapMarketDataEndpoints();
app.MapTechnicalEndpoints();
app.MapRiskEndpoints();
app.MapFinancialEndpoints();
app.MapValuationEndpoints();
app.MapEarningsEndpoints();
app.MapResearchEndpoints();
app.MapResearchReportEndpoints();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.Run();