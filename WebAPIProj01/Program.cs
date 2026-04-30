using Asp.Versioning;
using WebApiProj01;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.ReportApiVersions = true;

    options.ApiVersionReader = ApiVersionReader.Combine(
        new QueryStringApiVersionReader("api-version"),
        new HeaderApiVersionReader("x-api-version"),
        new UrlSegmentApiVersionReader()
    );
}).AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});
builder.Services.AddSwaggerGen();
builder.Services.ConfigureOptions<SwaggerConfigurationOptions>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseHttpsRedirection();
app.MapHealthChecks("/health");

var api = app.NewVersionedApi();

var v1 = api.MapGroup("/api/v{version:apiVersion}")
             .HasApiVersion(1.0);
v1.MapGet("/echo", () => {
    return Results.Ok("echo from v1");
});

var v2 = api.MapGroup("/api/v{version:apiVersion}")
             .HasApiVersion(2.0);

v2.MapGet("/echo", () => {
    return Results.Ok("echo from v2");
});

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    foreach (var desc in app.DescribeApiVersions())
    {
        options.SwaggerEndpoint(
            $"/swagger/{desc.GroupName}/swagger.json",
            desc.GroupName.ToString());
    }
});

app.Run();