using System;
using System.Net.Sockets;
using System.Text;

class Client
{
    static string CaesarShift(string input, int shift)
    {
        StringBuilder result = new StringBuilder();
        foreach (char c in input)
        {
            if (char.IsLetter(c))
            {
                char offset = char.IsUpper(c) ? 'A' : 'a';
                char shifted = (char)(((c - offset + shift) % 26) + offset);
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
        try
        {
            TcpClient client = new TcpClient("127.0.0.1", 9000);

            Console.Write("Enter string to encrypt: ");
            string input = Console.ReadLine();
            string encrypted = CaesarShift(input, 2);

            NetworkStream stream = client.GetStream();
            byte[] data = Encoding.UTF8.GetBytes(encrypted);
            stream.Write(data, 0, data.Length);

            byte[] buffer = new byte[1024];
            int count = stream.Read(buffer, 0, buffer.Length);
            string encryptedResponse = Encoding.UTF8.GetString(buffer, 0, count);
            string decryptedResponse = CaesarShift(encryptedResponse, 2);

            Console.WriteLine("Decrypted: " + decryptedResponse);

            client.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
