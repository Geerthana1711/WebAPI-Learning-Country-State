using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using World.API.Common;
using World.API.Data;
using AutoMapper;
using World.API.Repository.IRepository;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

#region Configure CORS

builder.Services.AddCors(options =>
{
    options.AddPolicy("CustomPolicy", x => x.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});
#endregion

#region Configure Database
var ConnectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(Options => Options.UseSqlServer(ConnectionString));
#endregion

#region Configure AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));
#endregion

#region
builder.Services.AddTransient<ICountryRepository,CountryRepository>();
#endregion

#region
builder.Services.AddTransient<IStateRepository, StateRepository>();
#endregion

#region
builder.Services.AddTransient(typeof(IGenericRepository<>),typeof(GenericRepository<>));
#endregion

#region Configure Serilog
builder.Host.UseSerilog((Context,config) =>
{
    config.WriteTo.File("Logs/log.txt",rollingInterval:RollingInterval.Day);

    if(Context.HostingEnvironment.IsProduction() == false)
    {
        config.WriteTo.Console();
    }
});
#endregion

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("CustomPolicy");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
