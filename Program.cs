using Microsoft.EntityFrameworkCore;
using ProjetoCursoC_.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // <-- precisa do Swashbuckle

var connectionString = builder.Configuration.GetConnectionString("AppDbConnectionString");
builder.Services.AddDbContext<AppDbContext>(options => options.UseMySql(
    connectionString,
    ServerVersion.AutoDetect(connectionString)
));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();        // serve o JSON
    app.UseSwaggerUI();     // serve a UI em /swagger
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
