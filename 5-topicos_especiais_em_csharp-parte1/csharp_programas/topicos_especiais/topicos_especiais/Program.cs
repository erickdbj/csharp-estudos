using System;
using System.Globalization;

namespace topicos_especiais
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            //hora, minuto, segundos
            TimeSpan d1 = new TimeSpan(0, 1, 30);
            TimeSpan d2 = new TimeSpan();
            TimeSpan d3 = new TimeSpan(900000000);
            //dia, hora, minuto, segundos
            TimeSpan d4 = new TimeSpan(1, 2, 11, 21);
            //dia, hora, minuto, segundos, milisegundos
            TimeSpan d5 = new TimeSpan(1, 2, 11, 21, 321);

            //Console.WriteLine(d1);
            //Console.WriteLine(d1.Ticks);
            //Console.WriteLine(d3);
            //Console.WriteLine(d4);
            //Console.WriteLine(d5);

            //Imprime em horas (From permite conversar na unidade que quisermos)
            TimeSpan d6 = TimeSpan.FromDays(1.5);
            TimeSpan d7 = TimeSpan.FromHours(1.5);
            TimeSpan d8 = TimeSpan.FromMinutes(1.5);
            TimeSpan d9 = TimeSpan.FromSeconds(1.5);
            TimeSpan d10 = TimeSpan.FromMilliseconds(1.5);
            TimeSpan d11 = TimeSpan.FromTicks(900000000L);

            Console.WriteLine(d6);
            Console.WriteLine(d7);
            Console.WriteLine(d8);
            Console.WriteLine(d9);
            Console.WriteLine(d10);
            Console.WriteLine(d11);

            ////Data (ano, mes, dia)
            //DateTime d1 = new DateTime(2025, 03, 19);
            ////Data (ano, mes, dia, hora, minuto, segundo)
            //DateTime d2 = new DateTime(2025, 03, 19, 20, 45, 03);
            ////Data (ano, mes, dia, hora, minuto, segundo, milisegundo)
            //DateTime d3 = new DateTime(2025, 03, 19, 20, 45, 03, 500);

            ////Data atual de acordo com o pc
            //DateTime d4 = DateTime.Now;

            ////Data atual na meia noite
            //DateTime d5 = DateTime.Today;

            ////Data e horario universal (3h adiantado)
            //DateTime d6 = DateTime.UtcNow;

            //Console.WriteLine(d1);
            //Console.WriteLine(d2);
            //Console.WriteLine(d3);
            //Console.WriteLine(d4);
            //Console.WriteLine(d5);
            //Console.WriteLine(d6);

            ////C# ja preparado para converter esse texto para data (utilizado em alguns DB)
            //DateTime d7 = DateTime.Parse("2000-08-15");
            //DateTime d8 = DateTime.Parse("2000-08-15 13:05:58");

            ////Formato BR (Funciona igual, porém minha maquina esta com padrao usa)
            ////DateTime d9 = DateTime.Parse("15-08-2000");

            //Console.WriteLine(d7);
            //Console.WriteLine(d8);

            //DateTime d9 = DateTime.ParseExact("2000-08-15", "yyyy-MM-dd", CultureInfo.InvariantCulture);

            //Console.WriteLine();
            //Console.WriteLine(d9);

            //DateTime d10 = DateTime.ParseExact("15/08/2000 13:05:58", "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

            //Console.WriteLine(d10);

            //string original = "abcde FGHIJ ABC abc DEFG   ";

            //string s1 = original.ToUpper();
            //string s2 = original.ToLower();
            //string s3 = original.Trim();

            //int n1 = original.IndexOf("bc");
            //int n2 = original.LastIndexOf("bc");

            //string s4 = original.Substring(3);
            //string s5 = original.Substring(3, 5);

            //string s6 = original.Replace('a', 'x');
            //string s7 = original.Replace("abc", "xy");

            //bool b1 = String.IsNullOrEmpty(original);
            //bool b2 = String.IsNullOrWhiteSpace(original);

            //Console.WriteLine("Original - " + original + "-");
            //Console.WriteLine("ToUpper: " + s1);
            //Console.WriteLine("ToLower: " + s2);
            //Console.WriteLine("Trim: -" + s3 + "-");
            //Console.WriteLine("IndexOf -" + n1 + "-");
            //Console.WriteLine("LastIndexOf -" + n2 + "-");
            //Console.WriteLine("Substring(3): " + s4);
            //Console.WriteLine("Substring(3, 5): " + s5);
            //Console.WriteLine("Replace(a, x): " + s6);
            //Console.WriteLine("Replace(abc, xy): " + s7);
            //Console.WriteLine("IsNullOrEmpty: " + b1);
            //Console.WriteLine("IsNullOrWhiteSpace: " + b2);

            //double preco = double.Parse(Console.ReadLine());

            //double desconto = (preco < 20) ? preco * 0.1 : preco * 0.05;

            //if (preco < 20)
            //{
            //    desconto = preco * 0.1;
            //}
            //else
            //{
            //    desconto = preco * 0.05;
            //}

            //Console.WriteLine(desconto);

            //Inferencia de tipos
            //var x = 0;
            //var y = 20.0;
            //var z = "Maria";

            //switch-case (alternativa if-else)
            //int x = int.Parse(Console.ReadLine());

            //string day;

            //switch (x)
            //{
            //    case 1:
            //        day = "domingo";
            //    break;
            //    case 2:
            //        day = "segunda";
            //    break;
            //    case 3:
            //        day = "terça";
            //    break;
            //        case 4:
            //            day = "quarta";
            //        break;
            //    case 5:
            //        day = "quinta";
            //    break;
            //        case 6:
            //        day = "sexta";
            //    break;
            //        case 7:
            //        day = "sabado";
            //    break;
            //    default:
            //        day = "Invalido";
            //        break;
            //}

            //Console.WriteLine(day);

            //if (x == 1)
            //{
            //    day = "sunday";
            //}
            //else if (x == 2)
            //{
            //    day = "monday";
            //}
            //else if (x == 3)
            //{
            //    day = "tuesday";
            //}
            //else if (x == 4)
            //{
            //    day = "wednesday";
            //}
            ////...
            //else
            //{
            //    day = "valor invalido";
            //}

            //Console.WriteLine("Dia: " + day);
        }
    }
}