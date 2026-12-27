using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.Text;
using System.Threading.RateLimiting;
using TechnoCurveAPI.Mapping;
using TechnoCurveCore.Entities;
using TechnoCurveInfrastructure;
using TechnoCurveInfrastructure.Data;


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
        .AllowAnyMethod()
        .AllowCredentials();
        //AllowCredentials: that enable from incoming requests to be contain [ Credentials ] cookies or auth headers are based on cookies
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

//enable ASP.NET Core Identity and linked with our database.
//AppUser, IdentityRole [ identity configurations ]: to enable user info and role handling.
//AddEntityFrameworkStores: store info in our database.
builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddLogging();

//How do you identify the user, and what do you do when they aren't logged in?
//Authentication: Who are you?
//Challenge: If you don’t have a card identity, they’ll tell you: entry is not allowed.
//Scheme: Verification method name: JWT or Cookies , ...
builder.Services.AddAuthentication(options =>{
        //this part to check about coming user identity if have token or not !
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        //return 401 if user unauthorized if endpoint that be as [Authorize] By JWT !
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        
        //A fallback for any case for which no specific scheme has been defined.
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
    //another way for user check, where when user try to use our system without do login, we will return 401 rather than do redirection to specific page [ Angular Culture Requirement ]
    .AddCookie(options => {
        options.Cookie.Name = "token";
        options.Events.OnRedirectToLogin = context =>{
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
    })
     //here, to check if received token matched with our token generation to that be changed!
    .AddJwtBearer(options => {
        // that be enable JWTBearer handing by http in development env, but in production must be true!
        options.RequireHttpsMetadata = false;
        //The token is stored within the session, allowing you to retrieve it later in your code whenever you need it.
        options.SaveToken = true;
        //The rules we use to check the token
        options.TokenValidationParameters = new TokenValidationParameters {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Token:SecretKey"]!)),

            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Token:Issuer"],

            ValidateAudience = true,
            ValidAudience = builder.Configuration["Token:Audience"],

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
        //in default way, token exist in header as Authorization: Bearer eyJhbGciOi... and JWT it will do searching about token in header, but by next part, we define token location where be exist in cookies!
        options.Events = new JwtBearerEvents() {
            OnMessageReceived = context => {
                context.Token = context.Request.Cookies["token"];
                return Task.CompletedTask;
            }
        };
    });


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
