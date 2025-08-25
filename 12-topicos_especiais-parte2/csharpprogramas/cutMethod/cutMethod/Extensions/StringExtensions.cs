

namespace System
{
    static class StringExtensions
    {
        public static string Cut(this string thisObj, int count)
        {
            if (thisObj.Length <= count)
            {
                return thisObj;//se for menor ou igual ao count, retorna o string
            }
            else
            {
                return thisObj.Substring(0, count) + "...";//substring pega do valor inicial passado 0 e vai apenas até o valor do count
            }
        }
    }
}
