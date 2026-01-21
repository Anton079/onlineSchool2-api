using System.Text;
using FluentMigrator.Runner;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using online_school.Auth.Models;
using online_school.Auth.Services;
using online_school.Data;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "online_school API",
                Version = "v1",
                Description = "API for online_school management"
            });

            var jwtSecurityScheme = new OpenApiSecurityScheme
            {
                Scheme = "bearer",
                BearerFormat = "JWT",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Description = "Enter 'Bearer {token}'.",
                Reference = new OpenApiReference
                {
                    Id = JwtBearerDefaults.AuthenticationScheme,
                    Type = ReferenceType.SecurityScheme
                }
            };

            options.AddSecurityDefinition(jwtSecurityScheme.Reference.Id, jwtSecurityScheme);
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                { jwtSecurityScheme, Array.Empty<string>() }
            });
        });

        builder.Services.AddCors(options =>
            options.AddPolicy("online_school_api", policy =>
                policy.WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? Array.Empty<string>())
                      .AllowAnyHeader()
                      .AllowAnyMethod()
                      .AllowCredentials()
            )
        );

        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseMySql(
                builder.Configuration.GetConnectionString("Default")!,
                new MySqlServerVersion(new Version(8, 0, 21))
            )
        );

        builder.Services.AddAutoMapper(typeof(Program).Assembly);

        builder.Services.AddScoped<online_school.Students.Repository.IStudentRepo, online_school.Students.Repository.StudentRepo>();
        builder.Services.AddScoped<online_school.Courses.Repository.ICourseRepo, online_school.Courses.Repository.CourseRepo>();
        builder.Services.AddScoped<online_school.Books.Repository.IBookRepo, online_school.Books.Repository.BookRepo>();
        builder.Services.AddScoped<online_school.Enrolments.Repository.IEnrolmentRepo, online_school.Enrolments.Repository.EnrolmentRepo>();
        builder.Services.AddScoped<online_school.StudentIdCards.Repository.IStudentIdCardRepo, online_school.StudentIdCards.Repository.StudentIdCardRepo>();

        builder.Services.AddScoped<online_school.Students.Service.ICommandServiceStudent, online_school.Students.Service.CommandServiceStudent>();
        builder.Services.AddScoped<online_school.Students.Service.IQueryServiceStudent, online_school.Students.Service.QueryServiceStudent>();

        builder.Services.AddScoped<online_school.Courses.Service.ICommandServiceCourse, online_school.Courses.Service.CommandServiceCourse>();
        builder.Services.AddScoped<online_school.Courses.Service.IQueryServiceCourse, online_school.Courses.Service.QueryServiceCourse>();

        builder.Services.AddScoped<online_school.Books.Service.IQueryServiceBook, online_school.Books.Service.QueryServiceBook>();
        builder.Services.AddScoped<online_school.Enrolments.Service.IQueryServiceEnrolment, online_school.Enrolments.Service.QueryServiceEnrolment>();

        builder.Services.AddScoped<online_school.StudentIdCards.Service.ICommandServiceStudentIdCard, online_school.StudentIdCards.Service.CommandServiceStudentIdCard>();
        builder.Services.AddScoped<online_school.StudentIdCards.Service.IQueryServiceStudentIdCard, online_school.StudentIdCards.Service.QueryServiceStudentIdCard>();

        builder.Services.AddScoped<IUserAuthenticator, UserAuthenticator>();
        builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        builder.Services.AddScoped<IRolePermissionResolver, RolePermissionResolver>();

        builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
        builder.Services.Configure<RolePermissionsOptions>(builder.Configuration.GetSection("RolePermissions"));
        builder.Services.Configure<AuthDefaults>(builder.Configuration.GetSection("AuthDefaults"));

        var jwtSection = builder.Configuration.GetSection("Jwt");
        var jwtKey = jwtSection["Key"];
        if (string.IsNullOrWhiteSpace(jwtKey))
            throw new InvalidOperationException("Jwt:Key is missing.");

        var key = Encoding.UTF8.GetBytes(jwtKey);

        builder.Services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = false;
            options.SaveToken = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateIssuerSigningKey = true,
                ValidateLifetime = true,
                ValidIssuer = jwtSection["Issuer"],
                ValidAudience = jwtSection["Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ClockSkew = TimeSpan.FromSeconds(30)
            };
        });

        builder.Services.AddAuthorization(options =>
        {
            options.AddPolicy("read:student", p => p.RequireAssertion(ctx =>
                ctx.User.HasClaim("permission", "read:student") || ctx.User.HasClaim("permission", "read")));
            options.AddPolicy("write:student", p => p.RequireAssertion(ctx =>
                ctx.User.HasClaim("permission", "write:student") || ctx.User.HasClaim("permission", "write")));

            options.AddPolicy("read:course", p => p.RequireAssertion(ctx =>
                ctx.User.HasClaim("permission", "read:course") || ctx.User.HasClaim("permission", "read")));
            options.AddPolicy("write:course", p => p.RequireAssertion(ctx =>
                ctx.User.HasClaim("permission", "write:course") || ctx.User.HasClaim("permission", "write")));

            options.AddPolicy("read:book", p => p.RequireAssertion(ctx =>
                ctx.User.HasClaim("permission", "read:book") || ctx.User.HasClaim("permission", "read")));
            options.AddPolicy("write:book", p => p.RequireAssertion(ctx =>
                ctx.User.HasClaim("permission", "write:book") || ctx.User.HasClaim("permission", "write")));

            options.AddPolicy("read:enrolment", p => p.RequireAssertion(ctx =>
                ctx.User.HasClaim("permission", "read:enrolment") || ctx.User.HasClaim("permission", "read")));
            options.AddPolicy("write:enrolment", p => p.RequireAssertion(ctx =>
                ctx.User.HasClaim("permission", "write:enrolment") || ctx.User.HasClaim("permission", "write")));

            options.AddPolicy("read:card", p => p.RequireAssertion(ctx =>
                ctx.User.HasClaim("permission", "read:card") || ctx.User.HasClaim("permission", "read")));
            options.AddPolicy("write:card", p => p.RequireAssertion(ctx =>
                ctx.User.HasClaim("permission", "write:card") || ctx.User.HasClaim("permission", "write")));

            options.AddPolicy("Admin", policy => policy.RequireRole(SystemRoles.Admin));
            options.AddPolicy("Student", policy => policy.RequireRole(SystemRoles.Student, SystemRoles.Admin));
        });

        builder.Services.AddFluentMigratorCore()
            .ConfigureRunner(rb => rb
                .AddMySql5()
                .WithGlobalConnectionString(builder.Configuration.GetConnectionString("Default"))
                .ScanIn(typeof(Program).Assembly).For.Migrations())
            .AddLogging(lb => lb.AddFluentMigratorConsole());

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseRouting();

        app.UseCors("online_school_api");

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        using (var scope = app.Services.CreateScope())
        {
            var runner = scope.ServiceProvider.GetRequiredService<IMigrationRunner>();
            runner.MigrateUp();
        }

        app.Run();
    }
}
