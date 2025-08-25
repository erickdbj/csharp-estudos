using System;
using System.IO;

namespace directory
{
    internal class Progran
    {
        public static void Main(string[] args)
        {

            string path = @"c:\temp\myfolder";

            try
            {
                IEnumerable<string> folders = Directory.EnumerateDirectories(path, "*.*", SearchOption.AllDirectories);
                Console.WriteLine("FOLDERS: ");
                foreach (string item in folders)
                {
                    Console.WriteLine(item);
                }

                Console.WriteLine();

                var files = Directory.EnumerateFiles(path, "*.*", SearchOption.AllDirectories);
                Console.WriteLine("Files: ");
                foreach (string item in files)
                {
                    Console.WriteLine(item);
                }

                Directory.CreateDirectory(path + "\\newfolder"); //ou @"\newfolder"
            }
            catch (IOException e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}