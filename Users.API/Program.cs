using CORE.Authentication.Services;
using Microsoft.EntityFrameworkCore;
using Users.APP.Domain;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DbContext, UsersDb>(
    options => options.UseSqlite(
        builder.Configuration.GetConnectionString(nameof(UsersDb))));

foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
{
    builder.Services.AddMediatR(
        config => config.RegisterServicesFromAssemblies(assembly));
}

builder.Services.AddScoped<IJwtAuthService, JwtAuthService>();

if (builder.Configuration["SecurityKey"] is not { Length: >= 32 })
    throw new InvalidOperationException("Set SecurityKey to at least 32 characters.");

builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<UsersDb>();
    db.Database.Migrate();
    if (app.Environment.IsDevelopment())
        UsersDbFactory.SeedDb(db);
}

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();
