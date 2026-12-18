if (args is ["--background"])
{
    Console.SetOut(TextWriter.Null);
    Console.SetError(TextWriter.Null);
    WindowsConsole.FreeConsole();
    args = [];
}

return await CliExtensions.RunAsync(args);

internal static class WindowsConsole
{
    [DllImport("kernel32.dll")]
    internal static extern bool FreeConsole();
}
