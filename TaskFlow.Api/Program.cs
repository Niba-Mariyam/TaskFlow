//using TaskFlow.Api.Services;

using Asp.Versioning;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using System.Text.Json.Serialization;
using TaskFlow.Api;
using TaskFlow.Api.Data;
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
//builder.Services.AddSingleton<IProjectService, InMemoryProjectService>();
//builder.Services.AddSingleton<ITaskService, InMemoryTaskService>();
//builder.Services.AddSingleton<ICommentService, InMemoryCommentService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<ICommentService, CommentService>();

//ReportService holds only an immutable string and depends on no scoped services,
//so a singleton is the better answer. It's cheaper and safe.
//Scoped is needed only when the service depends on a scoped service,
//like DbContext, or holds per-request state
builder.Services.AddSingleton<IReportService,ReportService>();


builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddDbContext<AppDbContext>(options =>
          options.UseSqlServer(
              builder.Configuration.GetConnectionString("DefaultConnection"),
              sql=>sql.EnableRetryOnFailure(maxRetryCount:3)));
builder.Services.Configure<PaginationOptions>(
    builder.Configuration.GetSection(PaginationOptions.SectionName));
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
}).AddMvc();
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
var group = app.MapGroup("api/minimal/projects").WithTags("Projects (Minimal)");

group.MapGet("/{id:int}", async (int id, IProjectService projectService) =>
{
    var project =await  projectService.GetProjectByIdAsync(id);
    return project is null ? Results.NotFound() : Results.Ok(project);
});
app.Run();
