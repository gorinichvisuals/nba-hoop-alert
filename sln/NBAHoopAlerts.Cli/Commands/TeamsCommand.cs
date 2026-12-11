namespace NBAHoopAlerts.Cli.Commands;

internal sealed class TeamsCommand(TeamMatchStore<MatchInfo> teamMatchStore) : ICliCommand
{
    public Command Create()
    {
        Command command = new(CommandsConstants.TeamsCommand, "List the tracked NBA teams.");
        
        command.SetAction(_ =>
        {
            IReadOnlyList<string> teams = teamMatchStore.GetTeamNames()
                .OrderBy(team => team, StringComparer.OrdinalIgnoreCase)
                .ToArray();

            if (teams.Count is 0)
            {
                Console.WriteLine("No teams are being tracked.");
                
                return;
            }

            Console.WriteLine(string.Join(", ", teams));
        });

        return command;
    }
}