using Infrasrtucture.Data;
using Infrasrtucture.Interfaces;
using Infrasrtucture.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddScoped<DataContext>();
builder.Services.AddScoped<IAnaliticsService, AnaliticsService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<IGroupService, GroupService>();
builder.Services.AddScoped<IMentorService, MentorService>();
builder.Services.AddScoped<IStatisticService, StatisticService>();
builder.Services.AddScoped<IStudentGroupService, StudentGroupService>();
builder.Services.AddScoped<IStudentService, StudentService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(s=>s.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1"));
}


app.Run();
app.UseHttpsRedirection();
app.UseRouting();
app.MapControllers();