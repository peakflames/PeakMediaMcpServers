using System.Xml.Linq;
using Microsoft.AspNetCore.DataProtection.Repositories;


namespace PeakMediaRemoteMcpServer.Storage;

/// <summary>
/// The ASP.NET Data Protection key ring in the gateway's own database (<c>data_protection_keys</c>,
/// migration 5), in place of the per-machine key folder. Every copy of the gateway that shares the
/// database — and the same copy after a restart on a fresh filesystem — protects and reads the dashboard
/// session, sign-in correlation and antiforgery cookies with the same keys. Key XML is never logged.
/// </summary>
public sealed class DatabaseXmlRepository(IDbConnectionFactory connections, TimeProvider clock) : IXmlRepository
{
    // Data Protection calls the repository synchronously, and rarely: at the first protect or unprotect,
    // when a key is created, and when the cached key ring is refreshed.
    public IReadOnlyCollection<XElement> GetAllElements()
    {
        try
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT xml FROM data_protection_keys ORDER BY id;";
            using var reader = command.ExecuteReader();
            var elements = new List<XElement>();
            while (reader.Read())
            {
                elements.Add(XElement.Parse(reader.GetString(0)));
            }

            return elements;
        }
        catch (DbException ex)
        {
            throw new InvalidOperationException("The Data Protection keys could not be read from the gateway database.", ex);
        }
    }

    public void StoreElement(XElement element, string friendlyName)
    {
        try
        {
            using var connection = Open();
            using var command = connection.CreateCommand();
            // Copies racing to create the first key each store their own; a repeated name is ignored.
            command.CommandText = """
                INSERT INTO data_protection_keys (friendly_name, xml, created_utc)
                VALUES (@name, @xml, @now)
                ON CONFLICT(friendly_name) DO NOTHING;
                """;
            command.AddParameter("@name", string.IsNullOrWhiteSpace(friendlyName) ? Guid.NewGuid().ToString("N") : friendlyName);
            command.AddParameter("@xml", element.ToString(SaveOptions.DisableFormatting));
            command.AddParameter("@now", clock.GetUtcNow().ToUnixTimeMilliseconds());
            command.ExecuteNonQuery();
        }
        catch (DbException ex)
        {
            throw new InvalidOperationException("A Data Protection key could not be stored in the gateway database.", ex);
        }
    }

    private DbConnection Open()
    {
        var opened = connections.OpenAsync().GetAwaiter().GetResult();
        if (opened.IsFailed)
        {
            throw new InvalidOperationException($"The Data Protection keys are unavailable: {opened.Errors[0].Message}.");
        }

        return opened.Value;
    }
}
