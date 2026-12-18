namespace NBAHoopAlerts.Cli.Extensions;

public static class CliExtensions
{
    public static async Task<int> RunAsync(string[] args)
    {
        HostApplicationBuilder builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
        {
            Args = args,
            ContentRootPath = AppContext.BaseDirectory
        });

        builder.Services.AddNbaHoopWorkers(builder.Configuration);
        builder.Services.AddSingleton<TeamRegistrationService<MatchInfo>>();
        builder.Services.AddSingleton<TeamStoreBootstrapper<MatchInfo>>();

        using IHost host = builder.Build();

        if (args.Length is 0)
        {
            await host.RunAsync();
            
            return 0;
        }

        try
        {
            host.Services.GetRequiredService<TeamStoreBootstrapper<MatchInfo>>().Initialize();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            await Console.Error.WriteLineAsync($"Could not restore tracked teams: {exception.Message}");
            
            return 1;
        }

        RootCommand rootCommand = CreateRootCommand(host.Services);
        
        return await rootCommand.Parse(args).InvokeAsync();
    }

    private static void AddNbaHoopWorkers(this IServiceCollection services, IConfiguration configuration)
    {
        NbaScheduleOptions scheduleOptions = configuration
            .GetSection(NbaScheduleOptions.SectionName)
            .Get<NbaScheduleOptions>()
            ?? throw new InvalidOperationException($"Configuration section '{NbaScheduleOptions.SectionName}' is missing.");

        services.AddOptions<NbaScheduleOptions>()
            .BindConfiguration(NbaScheduleOptions.SectionName)
            .Validate(options => Uri.TryCreate(options.ApiBaseUrl, UriKind.Absolute, out Uri? apiUri)
                                 && apiUri.Scheme == Uri.UriSchemeHttps
                                 && apiUri.Host.Equals("api.balldontlie.io", StringComparison.OrdinalIgnoreCase),
                "NbaScheduleOptions:ApiBaseUrl must be an HTTPS URL on api.balldontlie.io.")
            .Validate(options => !string.IsNullOrWhiteSpace(options.ApiKey),
                "NbaScheduleOptions:ApiKey is required. Set NbaScheduleOptions__ApiKey as an environment variable.")
            .Validate(options => options.RefreshIntervalHours > 0,
                "NbaScheduleOptions:RefreshIntervalHours must be greater than zero.")
            .Validate(options => options.MatchCleanupIntervalHours > 0,
                "NbaScheduleOptions:MatchCleanupIntervalHours must be greater than zero.")
            .Validate(options => options.RequestTimeoutSeconds > 0,
                "NbaScheduleOptions:RequestTimeoutSeconds must be greater than zero.")
            .ValidateOnStart();

        services.AddOptions<MatchNotificationOptions>()
            .BindConfiguration(MatchNotificationOptions.SectionName)
            .Validate(options => options.NotificationWindowHours > 0,
                "MatchNotificationOptions:NotificationWindowHours must be greater than zero.")
            .Validate(options => options.StartupCatchUpDelayMinutes >= 0,
                "MatchNotificationOptions:StartupCatchUpDelayMinutes cannot be negative.")
            .ValidateOnStart();

        services.AddSingleton<TeamMatchStore<MatchInfo>>();
        services.AddSingleton<IScheduleService, ScheduleService>();
        services.AddSingleton<IMatchNotificationService, MatchNotificationService>();
        services.AddSingleton<IMatchNotificationSender, WindowsAppNotificationSender>();
        services.AddNbaHoopInfrastructure(
            scheduleOptions.ApiBaseUrl,
            scheduleOptions.ApiKey,
            scheduleOptions.RequestTimeoutSeconds);
        services.AddHostedService<AppNotificationHostService>();
        services.AddHostedService<ScheduleStoreInitializationService>();
        services.AddHostedService<NbaScheduleWorker>();
        services.AddHostedService<MatchCleanupWorker>();
        services.AddHostedService<MatchNotificationWorker>();
    }

    private static RootCommand CreateRootCommand(IServiceProvider services)
    {
        RootCommand rootCommand = new("NBA Hoop Alerts command line interface.");
        Type commandContract = typeof(ICliCommand);

        IEnumerable<Type> commandTypes = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } && commandContract.IsAssignableFrom(type))
            .OrderBy(type => type.Name, StringComparer.Ordinal);

        foreach (Type commandType in commandTypes)
        {
            ICliCommand command = (ICliCommand)ActivatorUtilities.CreateInstance(services, commandType);
            
            rootCommand.Subcommands.Add(command.Create());
        }

        return rootCommand;
    }
}