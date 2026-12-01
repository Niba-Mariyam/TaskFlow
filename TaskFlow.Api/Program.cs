//using TaskFlow.Api.Services;

using Microsoft.OpenApi;
using System.Text.Json.Serialization;
using TaskFlow.Api.Handlers;
using TaskFlow.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().
    AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
    options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_0;
});
builder.Services.AddSingleton<IProjectService, InMemoryProjectService>();
builder.Services.AddSingleton<ITaskService, InMemoryTaskService>();
builder.Services.AddSingleton<ICommentService,InMemoryCommentService>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
var app = builder.Build();
// Configure the HTTP request pipeline.
app.UseExceptionHandler();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "TaskFlow API v1");
    });
}
app.Use(async (context, next) =>
{
    Console.WriteLine($"-> {context.Request.Method},{context.Request.Path}");
    await next();
    Console.WriteLine($"<-{context.Response.StatusCode}");
});
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
