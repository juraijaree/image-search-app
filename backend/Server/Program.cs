using Download;
using Microsoft.Extensions.FileProviders;
using Resize;
using Server;
using Shared;

var builder = WebApplication.CreateBuilder(args);

const string CorsPolicy = "frontend";
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? ["http://localhost:4200"];

builder.Services.AddOpenApi();

builder.Services.AddCors(options => options.AddPolicy(CorsPolicy, policy => policy
    .WithOrigins(allowedOrigins)
    .AllowAnyHeader()
    .AllowAnyMethod()));

// Storage: one concrete instance, exposed both as the interface (for the Resize
// slice) and directly (so we can wire static file serving from its root path).
builder.Services.Configure<StorageOptions>(builder.Configuration.GetSection(StorageOptions.SectionName));
builder.Services.AddSingleton<LocalImageStorageService>();
builder.Services.AddSingleton<IImageStorageService>(sp => sp.GetRequiredService<LocalImageStorageService>());

builder.Services.AddDownloadModule(builder.Configuration);
builder.Services.AddResizeModule(builder.Configuration);
builder.Services.Configure<JobOptions>(builder.Configuration.GetSection(JobOptions.SectionName));
builder.Services.AddSingleton<IJobService, JobService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors(CorsPolicy);

// Serve processed images as static files from the configured storage directory.
var storage = app.Services.GetRequiredService<LocalImageStorageService>();
var storageOptions = app.Services.GetRequiredService<Microsoft.Extensions.Options.IOptions<StorageOptions>>().Value;
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(storage.RootPath),
    RequestPath = storageOptions.RequestPath
});

app.MapImageJobEndpoints();

app.Run();
