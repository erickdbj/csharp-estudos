namespace conta_bancaria
{
    internal class ContaBancaria
    {
        public string Nome { get; set; } //Propriedades autoimplementadas
        public int NumeroConta { get; private set; }
        public double DepositoInicial { get; private set; }


        public ContaBancaria(int numeroConta, string nome)
        {
            NumeroConta = numeroConta;
            Nome = nome;
        }
        public ContaBancaria(int numeroConta, string nome, double deposito) : this(numeroConta, nome)
        {
            //Construtor
            Deposito(deposito);
        }

        public void Deposito(double deposito) //Método
        {
            DepositoInicial += deposito; //DepositoInicial = DepositoInicial + deposito;
        }

        public void Saque(double saque) //Método
        {
            DepositoInicial = DepositoInicial - saque - 5;
        }

        public override string ToString() //Método
        {
            return "Conta: " + NumeroConta + ", "
            + "Titular: " + Nome + ", "
            + "Saldo: " + "$ " + DepositoInicial.ToString("F2");
        }
    }
}
