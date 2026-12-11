namespace NBAHoopAlerts.Cli.Commands;

internal static class StatusCommand
{
    public static Command Create()
    {
        Command command = new(CommandsConstants.StatusCommand, "Show the current application status.");
        command.SetAction(_ => Console.WriteLine("NBA Hoop Alerts CLI is available."));
        
        return command;
    }
}