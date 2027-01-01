// ZusiBereitschaftTests.cs - Version: 8.8.7-osm.248 (2027-01-01) - neu: Warten auf eine dauerhafte Verbindung zu Zusi
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using Xunit;
using ZusiStart.Connection;

namespace ZusiStart.Tests
{
  public class ZusiBereitschaftTests
  {
    private static TimeSpan Ms(int ms) => TimeSpan.FromMilliseconds(ms);

    // Nimmt Verbindungen an und trennt die ersten sofort wieder, wie Zusi beim Hochfahren
    private static (TcpListener Server, int Port, List<TcpClient> Gehalten) Server(int trennen)
    {
      var server = new TcpListener(IPAddress.Loopback, 0);
      server.Start();
      var gehalten = new List<TcpClient>();
      _ = Task.Run(async () =>
      {
        try
        {
          for (int i = 0; ; i++)
          {
            var client = await server.AcceptTcpClientAsync();
            if (i < trennen)
              client.Dispose();
            else
              gehalten.Add(client);
          }
        }
        catch (Exception) { } // Server beendet
      });
      return (server, ((IPEndPoint)server.LocalEndpoint).Port, gehalten);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public void WartetAufEineVerbindungDieHaelt(int trennen)
    {
      var (server, port, gehalten) = Server(trennen);
      try
      {
        var uhr = Stopwatch.StartNew();
        Assert.True(ZusiBereitschaft.Warte(port, Ms(500), Ms(10000), () => true));
        Assert.True(uhr.ElapsedMilliseconds >= 500);
        Assert.Single(gehalten);
      }
      finally { server.Stop(); }
    }

    [Fact]
    public void GibtNachDerFristAuf()
    {
      var (server, port, _) = Server(0);
      try
      {
        Assert.False(ZusiBereitschaft.Warte(port, Ms(0), Ms(600), () => false)); // kein Fenster
      }
      finally { server.Stop(); }
      Assert.False(ZusiBereitschaft.Warte(port, Ms(0), Ms(600), () => true)); // niemand nimmt Verbindungen an
    }
  }
}
