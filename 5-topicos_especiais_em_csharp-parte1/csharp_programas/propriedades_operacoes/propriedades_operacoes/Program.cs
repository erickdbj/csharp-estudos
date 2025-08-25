using System;

namespace propriedades_operacoes
{
    internal class Program
    {
        public static void Main(string[] args)
        {

            DateTime d = new DateTime(2001, 8, 15, 13, 45, 58, 275);

            DateTime d2 = d.AddHours(2).AddMinutes(5);

            DateTime d3 = d.AddMinutes(3);

            Console.WriteLine(d);
            Console.WriteLine(d2);
            Console.WriteLine(d3);

            Console.WriteLine();

            DateTime d4 = new DateTime(2004, 3, 5);

            DateTime d5 = new DateTime(2004, 3, 10);

            //O resultado dessa subtraçao das duas datas é uma duraçao(timespan)
            TimeSpan t = d5.Subtract(d4);

            Console.WriteLine(t);

            //Esta convertendo o DateTime para string
            //string s1 = d.ToLongDateString();
            //string s2 = d.ToLongTimeString();
            //string s3 = d.ToShortDateString();
            //string s4 = d.ToShortTimeString();
            //string s5 = d.ToString();

            //string s6 = d.ToString("yyyy-MM-dd HH:mm:ss");
            //string s7 = d.ToString("yyyy-MM-dd HH:mm:ss.fff");

            //Console.WriteLine(s1);
            //Console.WriteLine(s2);
            //Console.WriteLine(s3);
            //Console.WriteLine(s4);
            //Console.WriteLine(s5);
            //Console.WriteLine(s6);
            //Console.WriteLine(s7);

            //Console.WriteLine("1) Date: " + d.Date);

            //Console.WriteLine("2) Day: " + d.Day);

            //Console.WriteLine("3) Month: " + d.Month);

            //Console.WriteLine("4) DayOfWeek: " + d.DayOfWeek);

            //Console.WriteLine("5) DayOfYear: " + d.DayOfYear);

            //Console.WriteLine("6) Hour: " + d.Hour);

            //Console.WriteLine("7) Kind: " + d.Kind);

            //Console.WriteLine("8) Minute: " + d.Minute);

            //Console.WriteLine("9) Ticks: " + d.Ticks);

            //Console.WriteLine("10) Millisecond: " + d.Millisecond);

            //Console.WriteLine("11) TimeOfDay: " + d.TimeOfDay);

            //Console.WriteLine("12) Year: " + d.Year);
        }
    }
}