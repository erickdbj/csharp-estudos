namespace retangulo_classes
{
    internal class Retangulo
    {
        public double largura, altura;

        public double Area()
        {
            double area = largura * altura;

            return area;
        }

        public double Perimetro()
        {
            double perimetro = 2 * (largura + altura);

            return perimetro;
        }

        public double Diagonal()
        {
            double diagonal = Math.Sqrt(Math.Pow(largura, 2) + Math.Pow(altura, 2));

            return diagonal;
        }

        public override string ToString()
        {
            return "AREA = "
                + Area().ToString("F2")
                + "\n"
                + "PERIMETRO = "
                + Perimetro().ToString("F2")
                + "\n"
                + "DIAGONAL = "
                + Diagonal().ToString("F2");
        }
    }
}
