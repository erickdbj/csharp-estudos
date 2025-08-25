using System;
using System.IO;

namespace arquivos
{
    internal class Program 
    {
        public static void Main(string[] args)
        {
            //Sem @ = c:\\temp\\file1.txt
            string sourcePath = @"c:\temp\file1.txt";
            string targetPath = @"c:\temp\file2.txt";

            try
            {
                //Instancia de objeto que vai estar associado nesse arquivo passado (file1)
                FileInfo fileInfo = new FileInfo(sourcePath);
                fileInfo.CopyTo(targetPath);

                string[] lines = File.ReadAllLines(sourcePath);

                foreach (string line in lines)
                { 
                    Console.WriteLine(line);
                }
            }
            catch (IOException e)
            {
                Console.WriteLine("An error occurred: ");
                Console.WriteLine(e.Message);
            }
        }
    }
}