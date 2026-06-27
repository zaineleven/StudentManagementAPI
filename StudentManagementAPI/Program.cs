var builder = WebApplication.CreateBuilder(args);

// FORCE DEVELOPMENT (temporary fix)
builder.Environment.EnvironmentName = "Development";

// Services
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DI
builder.Services.AddSingleton<StudentManagementAPI.Data.DbInitializer>();
builder.Services.AddScoped<StudentManagementAPI.Data.StudentRepository>();

var app = builder.Build();

// DB init
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<StudentManagementAPI.Data.DbInitializer>();
}

// Swagger always ON (for debugging)
app.UseSwagger();
app.UseSwaggerUI();

//app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();