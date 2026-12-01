# Command execution API

Mods can call `ServerDevcommands.Api.RunCommand(string command)` on the game thread to execute a local console command. Unknown commands and denied commands throw an exception instead of only printing a console message. Aliases, logic and multi-command syntax use the SDC dispatcher. Commands that need a remote response are not supported by this API.

For commands that may use `wait` or interactive input, use `RunCommand(string command, Action<Exception> onError)`. The callback receives errors during immediate or deferred execution and must not throw. Other commands in a multi-command group can continue after an error. Interactive input requires an available input UI. Cancelling input or leaving the world cancels pending work.

The API reports dispatch failures and exceptions that propagate from command actions; it cannot detect errors that a command action handles internally or reports only as text. It does not change interactive console or remote RPC behavior. The programmatic path uses the dispatcher directly, not other Harmony patches on `Terminal.TryRunCommand`.
