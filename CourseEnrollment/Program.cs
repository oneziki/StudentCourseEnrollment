using CourseEnrollment.Components;
using CourseEnrollment.Shared.Models;
using CourseEnrollment.Shared.Services;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Setting up Blazor components and server-side interactivity
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Configuring the in-memory database for local storage
builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseInMemoryDatabase("EnrollmentDb"));

// Enabling API controllers for the backend CRUD operations
builder.Services.AddControllers();

// Registering the session service to track logged-in students
builder.Services.AddSingleton<UserSession>();

// Registering MudBlazor services for UI components and styling
builder.Services.AddMudServices();

// Adding Razor components to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Registering in-memory data services
builder.Services.AddSingleton<StudentService>();
builder.Services.AddSingleton<CourseService>();
builder.Services.AddSingleton<EnrollmentService>();

// Setting up HttpClient to allow the frontend to call our local API
builder.Services.AddScoped(sp => new HttpClient

{
    BaseAddress = new Uri("https://localhost:7285/")
});

var app = builder.Build();

// Making sure the in-memory database is initialized and seeded on startup
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
}

// Error handling and HSTS for non-development environments
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();

// Mapping API routes for the enrollment logic
app.MapControllers();

// Defining the root component and render mode
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();