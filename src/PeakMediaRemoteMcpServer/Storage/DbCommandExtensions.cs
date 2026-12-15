namespace PeakMediaRemoteMcpServer.Storage;

/// <summary>Provider-neutral parameter binding for the stores' portable SQL.</summary>
public static class DbCommandExtensions
{
    /// <summary>Adds a parameter named <paramref name="name"/> (e.g. <c>@subject</c>); null becomes SQL NULL.</summary>
    public static DbCommand AddParameter(this DbCommand command, string name, object? value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value ?? DBNull.Value;
        command.Parameters.Add(parameter);
        return command;
    }
}
