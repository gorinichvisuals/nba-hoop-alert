namespace NBAHoopAlerts.Cli.Commands;

internal sealed class StatusCommand : ICliCommand
{
    public Command Create()
    {
        Command command = new(CommandsConstants.StatusCommand, "Show the current application status.");
        command.SetAction(_ => Console.WriteLine("NBA Hoop Alerts CLI is available."));
        
        return command;
    }
}