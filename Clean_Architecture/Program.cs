using Microsoft.EntityFrameworkCore;
using Persistance.Context;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


//Mevcut uygulamaya baþka bir katmandan controller oluþturma
builder.Services.AddControllers()
	.AddApplicationPart(typeof(Presantation.AssemblyReferance).Assembly);
builder.Services.AddMediatR(cfr => cfr.RegisterServicesFromAssembly(typeof(Application.AssemblyReferance).Assembly));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
