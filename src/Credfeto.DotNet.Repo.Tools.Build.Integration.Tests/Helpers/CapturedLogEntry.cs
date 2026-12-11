using System.Diagnostics;
using Microsoft.Extensions.Logging;

namespace Credfeto.DotNet.Repo.Tools.Build.Integration.Tests.Helpers;

[DebuggerDisplay("{Level}: {Message}")]
internal readonly record struct CapturedLogEntry(LogLevel Level, string Message);
