using System.Diagnostics;
using Serilog;
using Serilog.Formatting.Compact;

namespace BPOR.Rms.Extensions;

public static class SerilogExtensions
{
    public static LoggerConfiguration AddConsoleLogger(this LoggerConfiguration loggerConfiguration)
    {
        return Debugger.IsAttached
            ? loggerConfiguration.WriteTo.Console() 
            : loggerConfiguration.WriteTo.Console(new RenderedCompactJsonFormatter());
    }
}