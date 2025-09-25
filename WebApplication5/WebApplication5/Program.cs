var builder = WebApplication.CreateBuilder();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".MyAppSession";
    options.IdleTimeout = TimeSpan.FromSeconds(3600);
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

app.UseStaticFiles();
app.UseSession();

app.Map("/", async context =>
{
    context.Response.ContentType = "text/html; charset=utf-8";

    var name = context.Session.GetString("name");

    if (string.IsNullOrEmpty(name))
    {
        context.Response.Redirect("/index.html");
    }
    else
    {
        await context.Response.WriteAsync($"<h1>Your name: {name}</h1>");
    }
});

app.MapPost("/setname", async context =>
{
    context.Response.ContentType = "text/html; charset=utf-8";

    var name = (await context.Request.ReadFormAsync())["name"].ToString();

    if (!string.IsNullOrWhiteSpace(name))
    {
        context.Session.SetString("name", name);
        await context.Response.WriteAsync($"<h1>Users name: {name}</h1><a href='/'>Main</a>");
    }
    else
    {
        await context.Response.WriteAsync("Invalid name");
    }
});

app.Run();