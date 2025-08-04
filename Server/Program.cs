using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Server
{
    static string CaesarShift(string input, int shift)
    {
        StringBuilder result = new StringBuilder();
        foreach (char c in input)
        {
            if (char.IsLetter(c))
            {
                char offset = char.IsUpper(c) ? 'A' : 'a';
                char shifted = (char)(((c - offset - shift + 26) % 26) + offset);
                result.Append(shifted);
            }
            else
            {
                result.Append(c);
            }
        }
        return result.ToString();
    }

    static void Main()
    {
        TcpListener server = new TcpListener(IPAddress.Any, 9000);
        server.Start();
        Console.WriteLine("Server started. Waiting for client...");

        while (true)
        {
            TcpClient client = server.AcceptTcpClient();
            Console.WriteLine("Client connected!");

            NetworkStream stream = client.GetStream();

            byte[] buffer = new byte[1024];
            int count = stream.Read(buffer, 0, buffer.Length);
            string encrypted = Encoding.UTF8.GetString(buffer, 0, count);
            string decrypted = CaesarShift(encrypted, 2);

            Console.WriteLine($"Encrypt: {encrypted}");
            Console.WriteLine($"Decrypted: {decrypted}");

            string response = decrypted.ToUpper();
            string encryptedResponse = CaesarShift(response, 2);

            byte[] responseBytes = Encoding.UTF8.GetBytes(encryptedResponse);
            stream.Write(responseBytes, 0, responseBytes.Length);

            client.Close();
        }
    }
}
