using System;

namespace ServerDevcommands;

public static class Api
{
  /// <summary>Runs a local command and throws on dispatch errors. Delayed or interactive commands require an error callback.</summary>
  public static void RunCommand(string command) => TryRunCommand.RunProgrammatic(command, null);

  /// <summary>Runs a local command and reports dispatch errors, including errors in delayed commands. The callback must not throw.</summary>
  public static void RunCommand(string command, Action<Exception> onError)
  {
    if (onError == null) throw new ArgumentNullException(nameof(onError));
    TryRunCommand.RunProgrammatic(command, onError);
  }
}
