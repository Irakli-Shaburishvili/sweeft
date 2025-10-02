using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SchoolApp.Data;
using SchoolApp.Repository;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        var connectionString = context.Configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<SchoolContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<AppService>();
        services.AddScoped<ITeacherRepository, TeacherRepository>();
    })
    .Build();

using var scope = host.Services.CreateScope();
var services = scope.ServiceProvider;

var app = services.GetRequiredService<AppService>();

var teachers = app.GetAllTeachersByStudent("გიორგი");
foreach (var teacher in teachers)
{
    Console.WriteLine($"{teacher.FirstName} {teacher.LastName} - {teacher.Subject}");
}

