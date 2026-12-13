using StackExchange.Redis;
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

builder.Services.AddCors(options => {
    options.AddPolicy("TechnoCurveCORS", policy => {
        policy
        .WithOrigins("http://localhost:5089", "https://localhost:7198", "http://localhost:4200")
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

//Handle DOM XSS Vulnerabilities when we use cookies to save token
builder.Services.ConfigureApplicationCookie(options => {
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

//Redis Connection
builder.Services.AddSingleton<IConnectionMultiplexer>(sp => {
    var connectionString = builder.Configuration.GetConnectionString("redis");
    var config = ConfigurationOptions.Parse(connectionString!);
    return ConnectionMultiplexer.Connect(config);
});

builder.Services.AddLogging();

var app = builder.Build();

// Configure the HTTP request pipeline. 
if (app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseRouting();

app.UseCors("TechnoCurveCORS");
//app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();


app.Use(async (context, next) => {
    //Reflect XSS:
    //The browser is forced to adhere to the data type being sent(JSON) and not interpret it as HTML.
    context.Response.Headers.Append("X-Content-Type-Options", "nosniff");

    //The content security policy header is a list of [ strict commands ] that the server sends to the users browser, telling it exactly what [ files and code ] are allowed to run on the page, and any code that violates these rules is [ immediately refused ] to run by the browser, even if the hacker succeeds in injecting it.

    context.Response.Headers["Content-Security-Policy"] =
        "default-src 'self'; script-src 'self'; object-src 'none'; base-uri 'self';frame-ancestors 'none';"; // [ For Modular Browsers ]

    context.Response.Headers["X-Frame-Options"] = "DENY"; // Avoid show our website as i-frame from another websites [ this way for Legacy Browsers ]
    //Note: [ Recommended way is to use both in X-Frame and Content-Security as frame-ancestors part ]

    await next(); // that mean we enable request to be execute needed endpoints
});

app.MapControllers();
app.Run();
