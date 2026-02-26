using Assignment2.Interfaces;
using Assignment2.Services;
var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<ICourseService, CourseService>();
var app = builder.Build();

// Enable Swagger (in Development)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// IMPORTANT: remove HTTPS redirection for now to avoid your warning
// app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

app.Run();