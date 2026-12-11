JsonTeamsRepository teamsRepository = new();
TeamMatchStore<object> teamMatchStore = new();
TeamStoreBootstrapper<object> bootstrapper = new(teamsRepository, teamMatchStore);

try
{
    bootstrapper.Initialize();
}
catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
{
    Console.Error.WriteLine($"Could not restore tracked teams: {exception.Message}");
    return 1;
}

TeamRegistrationService<object> teamRegistrationService = new(teamsRepository, teamMatchStore);

RootCommand rootCommand = new("NBA Hoop Alerts command line interface.");
rootCommand.Subcommands.Add(StatusCommand.Create());
rootCommand.Subcommands.Add(AddTeamCommand.Create(teamRegistrationService));
rootCommand.Subcommands.Add(RemoveTeamCommand.Create(teamRegistrationService));
rootCommand.Subcommands.Add(TeamsCommand.Create(teamMatchStore));

return rootCommand.Parse(args).Invoke();
