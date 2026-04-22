global using Microsoft.AspNetCore.Mvc;
global using Microsoft.Extensions.Options;
global using NTPS5.BsnsOps.Model;
global using S5NTP.ErrorPublisher;
global using S5NTP.ResourcesBsnsOps;
global using System.Data;

var MyAllowSpecificOrigins = "_NTPS5Origins";

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.Configure<ApplicationDefaults>(builder.Configuration.GetSection("ApplicationDefaults"));
//ConfigurationModel configModel = new ConfigurationModel(builder.Configuration.GetSection("ConnectionStrings").GetSection("DBConnection").Value, (AppSettings)builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings")));
builder.Services.AddCors(options =>
{
    //options.AddPolicy(
    //    name: MyAllowSpecificOrigins,
    //    builder =>
    //    {
    //        builder.WithOrigins("*")
    //                    .AllowAnyHeader()
    //                    .AllowAnyMethod();
    //    });
    options.AddPolicy(
        name: MyAllowSpecificOrigins,
        builder =>
        {
            builder.WithOrigins("http://20.84.124.71:8080", /* new S5 dev */
                        "http://192.168.0.108:8080", /* new S5 QA */
                        "http://localhost:8080",
                        "http://localhost:4200")
                        .AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod();
        });
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();
app.UseRouting();

app.UseCors(MyAllowSpecificOrigins);

app.UseAuthorization();

app.MapControllers();

app.UseDeveloperExceptionPage();

//app.UseWelcomePage();

app.Run();