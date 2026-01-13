var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

//app.Run(async (Context) =>
//{
//    await Context.Response.WriteAsync("Welcome to ASP.NET Core ");
//});

app.Use(async (Context, next) =>
{
    await Context.Response.WriteAsync("Welcome to ASP.NET Core \n");
    await next(Context);
});

app.Run(async (Context) =>
{
    await Context.Response.WriteAsync("Hello Viewers");
});

app.Run();
