// ZusiBereitschaft.cs - Version: 8.8.7-osm.248 (2027-01-01) - neu: erkennt, wann ein frisch gestartetes Zusi Verbindungen dauerhaft annimmt
using System;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace ZusiStart.Connection
{
  /// <summary>
  /// Zusi nimmt schon etwa eine Sekunde nach dem Start Verbindungen an, trennt sie aber kurz darauf wieder (Log vom 01.01.2027).
  /// Erst eine Verbindung, die eine Weile haelt, zeigt, dass Zusi einen Zugstart annimmt.
  /// </summary>
  public static class ZusiBereitschaft
  {
    public const int TcpPort = 1436;
    private const int PauseMs = 200;

    /// <summary>Wartet, bis eine Verbindung zum Port so lange gehalten hat und die Zusatzbedingung gilt. false: bis zum Ende der Frist nicht erreicht.</summary>
    public static bool Warte(int port, TimeSpan haltezeit, TimeSpan frist, Func<bool> zusatzbedingung)
    {
      var uhr = Stopwatch.StartNew();
      while (uhr.Elapsed < frist)
      {
        using (var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp))
        {
          try
          {
            socket.Connect(IPAddress.Loopback, port);
            var verbunden = Stopwatch.StartNew();
            while (uhr.Elapsed < frist && !Getrennt(socket))
            {
              if (verbunden.Elapsed >= haltezeit && zusatzbedingung())
                return true;
              Thread.Sleep(PauseMs);
            }
          }
          catch (SocketException)
          {
            // Port noch zu oder Verbindung abgebrochen: weiter versuchen
          }
        }
        Thread.Sleep(PauseMs);
      }
      return false;
    }

    private static bool Getrennt(Socket socket) => socket.Poll(0, SelectMode.SelectRead) && socket.Available == 0;
  }
}
