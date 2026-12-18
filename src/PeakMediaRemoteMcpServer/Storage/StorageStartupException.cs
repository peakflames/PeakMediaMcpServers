namespace PeakMediaRemoteMcpServer.Storage;

/// <summary>
/// Stops startup before Kestrel binds when the database cannot be used. The message names the problem
/// and the next action, and never carries a connection string, password or token.
/// </summary>
public sealed class StorageStartupException(string message) : Exception(message);

/// <summary>The resolved <c>Storage:DatabasePath</c>: the SQLite file, and the directory the default audio directory sits beside.</summary>
public sealed record ResolvedDatabasePath(string Path);
