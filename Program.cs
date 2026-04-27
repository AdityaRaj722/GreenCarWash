    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.IdentityModel.Tokens;
    using Microsoft.OpenApi;
    using System.Text;
    using Swashbuckle.AspNetCore.SwaggerGen;
    
    using GreenCarWash.Infrastructure.Data;
    using GreenCarWash.Models.Entities;
    using GreenCarWash.Infrastructure.Configuration;
    using GreenCarWash.Common.Exceptions;
    using GreenCarWash.Infrastructure.Identity;
    using GreenCarWash.Common.Email;
    using GreenCarWash.DTOs.Auth;
    
    var builder = WebApplication.CreateBuilder(args);
    
    
   
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
    
    
   
    builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 6;
    })
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();
    
    
    // 🔹 JWT
    var key = Encoding.UTF8.GetBytes("THIS_IS_A_VERY_LONG_SECRET_KEY_FOR_JWT_TOKEN_GENERATION_123456789");
    
    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = "JwtBearer";
        options.DefaultChallengeScheme = "JwtBearer";
    })
    .AddJwtBearer("JwtBearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });
    
    
   
    DependencyInjection.RegisterServices(builder.Services);
    
    
    builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
    
    
    builder.Services.AddControllers();
    
    
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "GreenCarWash API",
            Version = "v1"
        });
    
        options.SchemaFilter<RoleSchemaFilter>();

        
        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Description = "Enter: Bearer {your JWT token}",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer"
        });
    
        options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
    });
    
    
    
    var app = builder.Build();
    
    
   
    app.UseMiddleware<ExceptionMiddleware>();
    
    
    
    app.UseSwagger();
    app.UseSwaggerUI();
    
    
    app.UseAuthentication();
    app.UseAuthorization();
    
    
 
    app.MapControllers();
    
    
    
    using (var scope = app.Services.CreateScope())
    {
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        await IdentitySeeder.SeedRoles(roleManager);
        await IdentitySeeder.SeedAdmin(userManager);
    }
    
    
    app.Run();

    public class RoleSchemaFilter : ISchemaFilter
    {
        public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
        {
            if (context.MemberInfo?.Name == "Role" &&
                context.MemberInfo.DeclaringType == typeof(RegisterDTO) &&
                schema is OpenApiSchema mutableSchema)
            {
                mutableSchema.Enum = new List<System.Text.Json.Nodes.JsonNode?>
                {
                    System.Text.Json.Nodes.JsonValue.Create("Customer"),
                    System.Text.Json.Nodes.JsonValue.Create("Washer")
                };
            }
        }
    }
    