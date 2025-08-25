namespace aluguel_estudantes
{
    internal class Infos
    {

        public string? Name { get; set; }
        public string? Email { get; set; }


        public Infos(string nome, string email)
        {
            Name = nome;
            Email = email;
        }
    }
}
