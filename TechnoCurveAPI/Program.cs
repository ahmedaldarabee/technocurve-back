using TechnoCurveAPI.Mapping;
using TechnoCurveInfrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.InfrastructureConfiguration(builder.Configuration);

builder.Services.AddCors(options => {
    options.AddPolicy("TechnoCurveCORS", policy => {
        policy
        .WithOrigins("http://localhost:5089","https://localhost:7198")
        .AllowAnyHeader()
        .AllowAnyMethod();
    });

});

builder.Services.AddAutoMapper(config =>
    config.AddMaps(typeof(ProductMapping).Assembly));
var app = builder.Build();



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("TechnoCurveCORS");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
