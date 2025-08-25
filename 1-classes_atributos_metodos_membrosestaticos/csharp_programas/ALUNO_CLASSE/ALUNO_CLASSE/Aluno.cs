namespace ALUNO_CLASSE
{
    internal class Aluno
    {
        public string? Nome;
        public double n1, n2, n3;
        public string? Resulta, nString;

        public double Nfinal()
        {
            return n1 + n2 + n3;
        }

        public string Resultado()
        {
            if (Nfinal() >= 60)
            {
                Resulta = "APROVADO!";
            }
            else
            {
                double nFalta = 60 - Nfinal();
                Resulta = "REPROVADO!\n FALTARAM " + nFalta.ToString("F2") + " PONTOS!";
            }

            return Resulta;
        }
    }
}
