using Application.Contracts.Abstractions;
using Application.Contracts.BackgroundJobs;
using Application.Contracts.ExternalServices.Files;
using Application.Contracts.ExternalServices.Google.Geocoding;
using Application.Contracts.ExternalServices.Google.Places;
using Application.Contracts.ExternalServices.Google.Routes;
using Application.Contracts.ExternalServices.Notification;
using Application.Contracts.ExternalServices.Sms;
using Application.Contracts.Geographic;
using Infrastructure.BackgroundJobs;
using Infrastructure.Seeders;
using Infrastructure.Services;
using Infrastructure.Services.ExternalServices.Files;
using Infrastructure.Services.ExternalServices.Google.Geocoding;
using Infrastructure.Services.ExternalServices.Google.Places;
using Infrastructure.Services.ExternalServices.Google.Routes;
using Infrastructure.Services.ExternalServices.Notification;
using Infrastructure.Services.ExternalServices.Sms;
using Infrastructure.Services.Geographic;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.Text;

namespace Infrastructure.Extensions
{
    public static class InfrastructureService
    {
        public static void AddInfrastructureServices(this WebApplicationBuilder builder, IConfiguration configuration)
        {
            builder.Services.AddDbContextPool<AppDbContext>(options =>
            {
                var connectionString = BuildPostgresConnectionString(configuration);
                var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
                dataSourceBuilder.EnableDynamicJson();
                var dataSource = dataSourceBuilder.Build();
                options.UseNpgsql(dataSource);
            });

            builder.Services.AddHybridCache();
            var redisOptions = BuildRedisOptions(configuration);
            builder.Services.AddStackExchangeRedisCache(o => o.ConfigurationOptions = redisOptions);
            builder.Services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisOptions));

            builder.Services.AddSignalR();

            builder.Services.AddHangfireServer();
            builder.Services.AddHangfire(config =>
            {
                var connectionString = BuildPostgresConnectionString(configuration);
                config.SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                      .UseSimpleAssemblyNameTypeSerializer()
                      .UseRecommendedSerializerSettings()
                      .UsePostgreSqlStorage(options => options.UseNpgsqlConnection(connectionString));
            });

            builder.Services.AddHealthChecks()
                   .AddNpgSql(BuildPostgresConnectionString(configuration))
                   .AddHangfire(options => options.MinimumAvailableServers = 1)
                   .AddRedis(sp => sp.GetRequiredService<IConnectionMultiplexer>());

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = false;
                options.SignIn.RequireConfirmedEmail = false;
                options.SignIn.RequireConfirmedPhoneNumber = true;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

            var jwtSettings = builder.Configuration.GetSection(nameof(JwtOptions)).Get<JwtOptions>();
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.SaveToken = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings?.SecretKey!)),
                    ValidIssuer = jwtSettings?.Issuer,
                    ValidAudience = jwtSettings?.Audience,
                };
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];

                        var path = context.HttpContext.Request.Path;

                        if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                            context.Token = accessToken;

                        return Task.CompletedTask;
                    }
                };
            });
            builder.Services.AddAuthorization();

            builder.Services.AddOptions<JwtOptions>()
               .BindConfiguration(nameof(JwtOptions))
               .ValidateDataAnnotations()
               .ValidateOnStart();

            builder.Services.AddOptions<GoogleOptions>()
               .BindConfiguration(nameof(GoogleOptions))
               .ValidateDataAnnotations()
               .ValidateOnStart();

            builder.Services.AddOptions<BunnyOptions>()
               .BindConfiguration(nameof(BunnyOptions))
               .ValidateDataAnnotations()
               .ValidateOnStart();

            builder.Services.AddOptions<Application.Common.Options.FileOptions>()
               .BindConfiguration(nameof(Application.Common.Options.FileOptions))
               .ValidateDataAnnotations()
               .ValidateOnStart();

            builder.Services.AddOptions<DocumentHashOption>()
             .BindConfiguration(nameof(DocumentHashOption))
             .ValidateDataAnnotations()
             .ValidateOnStart();

            builder.Services.AddOptions<NotificationOptions>()
            .BindConfiguration(nameof(NotificationOptions))
            .ValidateDataAnnotations()
            .ValidateOnStart();

            builder.Services.AddSingleton<ISmsService, FakeSmsService>();

            //builder.Services.AddOptions<WhySmsOptions>()
            //  .BindConfiguration(nameof(WhySmsOptions))
            //  .ValidateDataAnnotations()
            //  .ValidateOnStart();

            //builder.Services.AddHttpClient<ISmsService, WhySmsService>((sp, client) =>
            //{
            //    var option = sp.GetRequiredService<IOptions<WhySmsOptions>>().Value;
            //    client.BaseAddress = new Uri(option.BaseUrl);
            //    client.Timeout = TimeSpan.FromSeconds(15);
            //    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", option.ApiToken);
            //    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            //});

            builder.Services.AddHttpClient<IGooglePlacesService, GooglePlacesService>();
            builder.Services.AddHttpClient<IGooglePlacePhotosService, GooglePlacePhotosService>();
            builder.Services.AddHttpClient<IGoogleRoutesService, GoogleRoutesService>();
            builder.Services.AddHttpClient<IGoogleGeocodingService, GoogleGeocodingService>();
            builder.Services.AddHttpClient<ISendNotificationService, SendNotificationService>();

            builder.Services.AddSingleton<IOtpRateLimitService, OtpRateLimitService>();
            builder.Services.AddSingleton<IH3SearchService, H3SearchService>();
            builder.Services.AddSingleton<ICaptainLocationIndexService, CaptainLocationIndexService>();

            builder.Services.AddTransient<OfferExpirationJob>();
            builder.Services.AddTransient<RideOrderDispatchJob>();
            builder.Services.AddScoped<IOfferExpirationScheduler, HangfireOfferExpirationScheduler>();
            builder.Services.AddScoped<IRideOrderDispatchScheduler, HangfireRideOrderDispatchScheduler>();

            builder.Services.AddScoped<IDispatchRetryScheduler, HangfireDispatchRetryScheduler>();

            builder.Services.AddScoped<IOrderDispatchService, OrderDispatchService>();

            builder.Services.AddScoped<IOrderDispatchScheduler, HangfireOrderDispatchScheduler>();

            builder.Services.AddScoped<ISeeder, Seeder>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<ITokenProvider, TokenProvider>();
            builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            builder.Services.AddScoped<IPassengerRepository, PassengerRepository>();
            builder.Services.AddScoped<ICaptainRepository, CaptainRepository>();
            builder.Services.AddScoped<ICaptainVehicleRepository, CaptainVehicleRepository>();
            builder.Services.AddScoped<ICaptainVehiclePhotoRepository, CaptainVehiclePhotoRepository>();
            builder.Services.AddScoped<ICaptainDocumentRepository, CaptainDocumentRepository>();
            builder.Services.AddScoped<IDevicePushTokenRepository, DevicePushTokenRepository>();
            builder.Services.AddScoped<IFareCalculator, FareCalculator>();
            builder.Services.AddScoped<IStoreRepository, StoreRepository>();
            builder.Services.AddScoped<IRideOrderRepository, RideOrderRepository>();
            builder.Services.AddScoped<IVehicleTypeCalculator, VehicleTypeCalculator>();
            builder.Services.AddScoped<IETACalculator, EtaCalculator>();
            builder.Services.AddScoped<IOrderRepository, OrderRepository>();
            builder.Services.AddScoped<IParcelOrderRepository, ParcelOrderRepository>();
            builder.Services.AddScoped<IOrderPaymentRepository, OrderPaymentRepository>();
            builder.Services.AddScoped<IStoreDeliveryOrderRepository, StoreDeliveryOrderRepository>();
            builder.Services.AddScoped<IOrderAttachmentRepository, OrderAttachmentRepository>();
            builder.Services.AddScoped<IFileService, FileService>();
            builder.Services.AddScoped<IFileUploadRepository, FileUploadRepository>();
            builder.Services.AddScoped<IMenuItemRepository, MenuItemRepository>();
            builder.Services.AddScoped<IMenuOptionRepository, MenuOptionRepository>();
            builder.Services.AddScoped<ICartRepository, CartRepository>();
            builder.Services.AddScoped<ICartItemRepository, CartItemRepository>();
            builder.Services.AddScoped<ICartItemOptionRepository, CartItemOptionRepository>();
            builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
            builder.Services.AddScoped<INotificationSettingRepository, NotificationSettingRepository>();
            builder.Services.AddScoped<IOrderFinancialRepository, OrderFinancialRepository>();
            builder.Services.AddScoped<IOrderCaptainOfferRepository, OrderCaptainOfferRepository>();
            builder.Services.AddScoped<IOrderAssignmentRepository, OrderAssignmentRepository>();
            builder.Services.AddScoped<IOrderDispatchAttemptRepository, OrderDispatchAttemptRepository>();
        }
        private static string BuildPostgresConnectionString(IConfiguration configuration)
        {
            var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");

            if (!string.IsNullOrWhiteSpace(databaseUrl))
            {
                var uri = new Uri(databaseUrl);
                var userInfo = uri.UserInfo.Split(':');

                return new NpgsqlConnectionStringBuilder
                {
                    Host = uri.Host,
                    Port = uri.Port,
                    Username = userInfo[0],
                    Password = userInfo[1],
                    Database = uri.AbsolutePath.Trim('/'),
                    SslMode = SslMode.Require
                }.ToString();
            }

            return configuration.GetConnectionString("DefaultConnection")!;
        }
        private static ConfigurationOptions BuildRedisOptions(IConfiguration configuration)
        {
            var url = Environment.GetEnvironmentVariable("REDIS_URL")
                ?? configuration.GetConnectionString("RedisConnection");

            if (string.IsNullOrWhiteSpace(url))
                throw new InvalidOperationException("Redis connection string is missing.");

            ConfigurationOptions options;
            if (url.StartsWith("redis://", StringComparison.OrdinalIgnoreCase))
            {
                var uri = new Uri(url);
                options = new ConfigurationOptions
                {
                    Password = uri.UserInfo.Split(':').LastOrDefault(),
                    Ssl = false
                };
                options.EndPoints.Add(uri.Host, uri.Port);
            }
            else
            {
                options = ConfigurationOptions.Parse(url);
            }

            options.AbortOnConnectFail = false;
            return options;
        }
    }
}