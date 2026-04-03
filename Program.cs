var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "films_tous",
    pattern: "films",
    defaults: new { controller = "Film", action = "Index" }
    );

app.MapControllerRoute(
    name: "films_genre",
    pattern: "films/{genre?}/{action=Index}/{id?}",
    defaults: new { controller = "Film" }
    );

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Film}/{action=Index}/{id?}");

app.Run();
