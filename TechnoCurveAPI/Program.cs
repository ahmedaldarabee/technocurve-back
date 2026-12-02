using System.Threading.RateLimiting;
using TechnoCurveAPI.Mapping;
using TechnoCurveInfrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.InfrastructureConfiguration(builder.Configuration);

builder.Services.AddCors(options =>
{
    options.AddPolicy("TechnoCurveCORS", policy =>
    {
        policy
        .WithOrigins("http://localhost:5089", "https://localhost:7198")
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});

builder.Services.AddAutoMapper(config =>
    config.AddMaps(typeof(ProductMapping).Assembly));

builder.Services.AddRateLimiter(options => {
    
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    
    options.AddPolicy("AuthLimiter", httpContext => {
        var IPAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "UnKnown";
        
        return RateLimitPartition.GetSlidingWindowLimiter(
            partitionKey: IPAddress,
            factory: _ => new SlidingWindowRateLimiterOptions {
                // attempt time to use endpoint
                PermitLimit = 3,
                // If rate limit happen, the service it will waiting 1m then it will enable to use endpoint again
                //so in 1m, the user can do request 3 time just!
                Window = TimeSpan.FromMinutes(1),
                SegmentsPerWindow = 2,
                //implementing sliding window idea to the 1m / 2
                //If server have too far request, don't let his requests go through the queue of expectations, but reject them immediately, same [ ClockSkew= TimeSpan.Zero ] Idea
                QueueLimit = 0
            }
        );
    });
});


var app = builder.Build();

// Configure the HTTP request pipeline. 
if (app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseRouting();

app.UseCors("TechnoCurveCORS");
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();


app.Use(async (context, next) => {
    await next(); // [ Step 1 ] that mean we enable request to be execute needed endpoints

    //[ Step 2 ] we will do check if rate limiting happen, if true show needed message just
    //context be as: HttpContext [ Main Http Request to the server ]
    if (context.Response.StatusCode == StatusCodes.Status429TooManyRequests){
        await context.Response.WriteAsync("something went wrong.");
    }
});

app.MapControllers();
app.Run();
