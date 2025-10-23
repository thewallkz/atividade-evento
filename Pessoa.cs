namespace atividade_evento
{
    public class Pessoa
    {
        public string nome { get; private set; }
        public string endereco { get; private set; }
        public int idade { get; private set; }
        
        public Pessoa(string nome, string endereco, int idade)
        {
            this.nome = nome;
            this.endereco = endereco;
            this.idade = idade;
        }
    }
}