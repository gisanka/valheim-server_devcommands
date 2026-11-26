using System;
using System.Collections.Generic;
using System.Linq;

namespace ServerDevcommands;

public class MultiCommands(Terminal terminal, string[] commands)
{
  public static string[] Split(string text) => Settings.MultiCommand ? text.Split(';').Select(s => s.Trim()).ToArray() : [text];
  private static readonly List<MultiCommands> Groups = [];
  public static void Handle(Terminal terminal, string[] commands) => Handle(terminal, commands, null, null);

  internal static void Handle(Terminal terminal, string[] commands, Action<string>? executeCommand, Action<Exception>? reportError)
  {
    MultiCommands cmd = new(terminal, commands) { ExecuteCommand = executeCommand, ReportError = reportError };
    cmd.Run(0);
    if (cmd.IsDone()) return;
    Groups.Add(cmd);
  }
  public static void Execute(float dt)
  {
    for (var i = 0; i < Groups.Count; i++)
    {
      Groups[i].Run(dt);
      if (Groups[i].IsDone())
      {
        Groups.RemoveAt(i);
        i--;
      }
    }
  }


  private readonly Queue<string> Commands = new(commands);
  private readonly Terminal Terminal = terminal;
  private float WaitTimer = 0f;
  private Action<string>? ExecuteCommand;
  private Action<Exception>? ReportError;

  public bool IsDone() => Commands.Count() == 0;

  public void Run(float dt)
  {
    if (WaitTimer > -0.01)
      WaitTimer -= dt;
    // Another check to execute at the same frame as the timer is done.
    if (WaitTimer > -0.01)
      return;
    while (Commands.Count() > 0)
    {
      var command = Commands.Dequeue();
      if (command.StartsWith("wait ", StringComparison.InvariantCultureIgnoreCase))
      {
        var args = command.Split(' ');
        if (args.Length < 2) continue;
        try
        {
          WaitTimer = float.Parse(args[1]) / 1000f;
        }
        catch (Exception e) when (ReportError != null)
        {
          ReportError(new InvalidOperationException($"Invalid wait command '{command}'.", e));
          continue;
        }
        // Might need some tweaks to take in account frame time.
        break;
      }
      if (ExecuteCommand != null)
        ExecuteCommand(command);
      else
        Terminal.TryRunCommand(command);
    }
  }

  public static void ClearGroups() => Groups.Clear();
}