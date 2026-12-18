global using Microsoft.Extensions.Hosting;
global using Microsoft.Extensions.Logging;
global using Microsoft.Extensions.Options;
global using Microsoft.Extensions.Configuration;
global using Microsoft.Extensions.DependencyInjection;

global using Microsoft.Windows.AppNotifications;
global using Microsoft.Windows.AppNotifications.Builder;

global using System.Text.Json;
global using System.Reflection;
global using System.CommandLine;
global using System.Globalization;
global using System.Runtime.InteropServices;

global using NBAHoopAlerts.Cli.Workers;
global using NBAHoopAlerts.Cli.Notifications;
global using NBAHoopAlerts.Cli.Extensions;
global using NBAHoopAlerts.Cli.Commands.Abstractions;

global using NBAHoopAlerts.Contracts.Options;
global using NBAHoopAlerts.Contracts.Constants;
global using NBAHoopAlerts.Contracts.Scheduling;

global using NBAHoopAlerts.Core.Teams;
global using NBAHoopAlerts.Core.Scheduling;
global using NBAHoopAlerts.Core.Notifications;
global using NBAHoopAlerts.Core.Services.Abstractions;
global using NBAHoopAlerts.Core.Services.Implementations;

global using NBAHoopAlerts.Infrastructure.Extensions;