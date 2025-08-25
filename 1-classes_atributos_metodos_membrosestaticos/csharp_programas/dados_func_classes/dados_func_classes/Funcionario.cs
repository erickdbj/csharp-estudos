namespace dados_func_classes
{
    internal class Funcionario
    {
        public string? Nome;
        public double SalarioBruto;
        public double Imposto;

        public double SalarioLiquido()
        {
            return SalarioBruto - Imposto;
        }

        public void AumentarSalario(double aumento)
        {
            SalarioBruto = SalarioBruto + SalarioBruto * (aumento / 100);
        }

        public override string ToString()
        {
            return Nome
                + ", $ "
                + SalarioLiquido().ToString("F2");
        }
    }
}
