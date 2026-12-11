namespace NBAHoopAlerts.Cli.Commands;

internal sealed class AddTeamCommand(TeamRegistrationService<MatchInfo> teamRegistrationService) : ICliCommand
{
    public Command Create()
    {
        Argument<string> teamNameArgument = new("team-name")
        {
            Description = "The NBA team name to add."
        };

        Command command = new(CommandsConstants.AddTeamCommand, "Add an NBA team to the tracked teams.");
        command.Arguments.Add(teamNameArgument);
        
        command.SetAction(parseResult =>
        {
            string? teamName = parseResult.GetValue(teamNameArgument);

            if (string.IsNullOrWhiteSpace(teamName))
            {
                Console.Error.WriteLine("Team name cannot be empty.");
                
                return;
            }

            try
            {
                bool added = teamRegistrationService.AddTeam(teamName);
                
                Console.WriteLine(added
                    ? $"Added team: {teamName.Trim()}"
                    : $"Team is already tracked: {teamName.Trim()}");
            }
            catch (IOException exception)
            {
                Console.Error.WriteLine($"Could not update the teams file: {exception.Message}");
            }
            catch (UnauthorizedAccessException exception)
            {
                Console.Error.WriteLine($"Could not access the teams file: {exception.Message}");
            }
            catch (JsonException exception)
            {
                Console.Error.WriteLine($"The teams file contains invalid JSON: {exception.Message}");
            }
        });

        return command;
    }
}