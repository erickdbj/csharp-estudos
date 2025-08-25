namespace conversosdemoeda
{
    internal class ConversorDeMoeda
    {
        public static double IOF = 0.06;

        public static double ConvertMoeda(double cota, double valorCompra)
        {
            double convertido = cota * valorCompra;
            double iof = convertido * IOF;

            return convertido + iof;
        }
    }
}
