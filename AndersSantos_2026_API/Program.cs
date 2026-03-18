using AndersSantos_2026_API.Data;
using AndersSantos_2026_API.Repositories;
using AndersSantos_2026_API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Repositories
builder.Services.AddScoped<IElementoRepository, ElementoRepository>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();

// Services
builder.Services.AddScoped<ElementoService>();
builder.Services.AddScoped<CategoriaService>();

// Domain Services
builder.Services.AddScoped<ElementoDomainService>();
builder.Services.AddScoped<CategoriaDomainService>();

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();



