using BusinessLayer;
using Microsoft.Extensions.FileProviders;
using PresentationLayer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddSignalR();
builder.Services.AddSingleton<IChatService, ChatService>();
builder.Services.AddSingleton<IStorageService, StorageService>();

var app = builder.Build();

// Serve media files from storage
var storageRootPath = builder.Configuration["Storage:RootPath"];

if (string.IsNullOrWhiteSpace(storageRootPath))
{
    throw new Exception("Storage:RootPath is not configured.");
}

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(storageRootPath),
    RequestPath = "/media",
    ServeUnknownFileTypes = true
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.MapHub<ChatHub>("/chatHub");

app.Run();
