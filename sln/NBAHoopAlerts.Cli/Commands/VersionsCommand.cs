namespace NBAHoopAlerts.Cli.Commands;

internal sealed class VersionsCommand : ICliCommand
{
    public Command Create()
    {
        Command command = new(CommandsConstants.VersionsCommand, "Show the application and .NET runtime versions.");
        
        command.SetAction(_ =>
        {
            string applicationVersion = Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "unknown";

            Console.WriteLine($"NBA Hoop Alerts: {applicationVersion}");
            Console.WriteLine($".NET runtime: {Environment.Version}");
        });

        return command;
    }
}