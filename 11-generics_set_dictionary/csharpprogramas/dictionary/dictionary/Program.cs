using System;

namespace dictionary
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Dictionary<string, string> cookies = new Dictionary<string, string>();

            cookies["user"] = "maria";
            cookies["email"] = "maria@gmail.com";
            cookies["phone"] = "99712234";
            cookies["phone"] = "83737388";//Nao aceita repetições, sobrescreve o valor de cima e phone assume o ultimo valor.

            Console.WriteLine(cookies["phone"]);

            cookies.Remove("email");

            if (cookies.ContainsKey("email"))
            {
                Console.WriteLine(cookies["email"]);
            }
            else
            {
                Console.WriteLine("There is no 'email' key");
            }

            Console.WriteLine("Size: " + cookies.Count);
            Console.WriteLine("ALL COOKIES: ");
            foreach(KeyValuePair<string, string> item in cookies)//da pra colocar var no lugar de KeyValuePair
            {
                Console.WriteLine(item.Key + ": " + item.Value);//Chave .Key, valor .Value(só olha emcima)
            }
        }
    }
}