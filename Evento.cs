using System.Net;
using Microsoft.VisualBasic;

namespace atividade_evento
{
    // eventos que serão criados podem ter várias pessoas, mas não mais que 20
    // eventos serão cadastrados com nome, local e valor
    // Perguntar no momento do cadastro se o evento sera pago, caso não, o valor vai ser
    //  automaticamente atribuído a 0.
    public class Evento
    {
        private string nome { get; set; }
        private string local { get; set; }
        private double valor { get; set; }
        private List<Pessoa> listaPessoas { get; set; }

        public Evento()
        {
            this.valor = 0;
            this.listaPessoas = new List<Pessoa>();
        }

        public Evento(string nome, string local, double valor)
        {
            this.nome = nome;
            this.local = local;
            this.valor = valor;
            this.listaPessoas = new List<Pessoa>();
        }

        public Evento cadastrarEvento()
        {
            System.Console.WriteLine("Digite o nome do evento:");
            this.nome = Console.ReadLine();
            System.Console.WriteLine("Digite o local do evento:");
            this.local = Console.ReadLine();

            System.Console.WriteLine("O evento sera pago?\n[S] SIM\t[N] NAO");
            var modalidade = Console.ReadLine().ToLower();

            if (modalidade == "s")
            {
                System.Console.WriteLine("Digite o valor do evento:");
                this.valor = double.Parse(Console.ReadLine());
            }
            Evento evento = new Evento(nome, local, valor);
            return evento;
        }

        public void registrarPessoa(Pessoa pessoa)
        {
            if (this.listaPessoas.Count <= 20)
            {
                this.listaPessoas.Add(pessoa);
            }
            else
            {
                System.Console.WriteLine("Lotacao maxima do evento atingida!");
            }
        }

        public void imprimirLista()
        {
            foreach (Pessoa pessoa in this.listaPessoas)
            {
                System.Console.WriteLine(this.listaPessoas.IndexOf(pessoa) + "." + pessoa.nome + " - " + pessoa.idade + " | " + pessoa.endereco);
            }
        }

        public void dados()
        {
            System.Console.WriteLine($"Dados do evento\nNome: {this.nome} | Local: {this.local} | Valor: R${this.valor}");
        }
    }
}