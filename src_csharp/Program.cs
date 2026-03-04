using System;
using System.Runtime.InteropServices;
using System.Text;
using System.IO;

class Program
{
    [DllImport("Encoder.dll", CallingConvention = CallingConvention.Cdecl)]
    public static extern void Encode(byte[] buffer, int length, StringBuilder outKey);

    static void Main(string[] args)
    {
        try 
        {
            string inputPath = "input.txt";
            string outputPath = "encoded.data";
            string keyPath = "key.txt";

            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "This is secret message for testing the encoder!");
            }

            byte[] fileData = File.ReadAllBytes(inputPath);
            int dataLength = fileData.Length;

            StringBuilder generatedKey = new StringBuilder(17);

            Console.WriteLine("Launch C++ encoder...");

            Encode(fileData, dataLength, generatedKey);

            string secretKey = generatedKey.ToString();

            File.WriteAllBytes(outputPath, fileData);
            File.WriteAllText(keyPath, secretKey);

            Console.WriteLine("--- Success! ---");
            Console.WriteLine($"File has been encoded and save in: {outputPath}");
            Console.WriteLine($"Unique key: {secretKey}");
            Console.WriteLine($"The key also saved in: {keyPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        Console.WriteLine("\nEnter any button to escape...");
        Console.ReadKey();
    }
}
