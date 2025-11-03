using Authenticate;
using BSTU.Results.Collection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Reflection.PortableExecutable;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddTransient<IResultsService, ResultService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Results API",
        Description = "API для работы с результатами"
    });
});

builder.Services.AddDbContext<MyIdentityDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<MyIdentityDBContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };

    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});


builder.Services.AddScoped<IAuthenticateService, AuthenticateService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Results API v1");
    });
}

using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    var reader = await userManager.FindByNameAsync("reader1");
    if (reader == null)
    {
        reader = new IdentityUser { UserName = "reader1", Email = "reader1@test.com" };
        var result = await userManager.CreateAsync(reader, "Reader123!"); 
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(reader, "READER");
        }
    }

    var writer = await userManager.FindByNameAsync("writer1");
    if (writer == null)
    {
        writer = new IdentityUser { UserName = "writer1", Email = "writer1@test.com" };
        var result = await userManager.CreateAsync(writer, "Writer123!"); 
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(writer, "WRITER");
        }
    }
}



app.UseHttpsRedirection();
app.UseCookiePolicy();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();

//Логин: reader1
//Пароль: Reader123!

//Логин: writer1
//Пароль: Writer123!
