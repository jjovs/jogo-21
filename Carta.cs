namespace Jogo21
{
    // CLASSE CARTA
    // Responsabilidade: representar uma carta do baralho.
    // Ela SABE seu nome e naipe; ela FAZ o cálculo do próprio valor.
    public class Carta
    {
        // ATRIBUTOS privados -> ENCAPSULAMENTO
        private string nome;   // "A", "2".."10", "J", "Q", "K"
        private string naipe;  // "Copas", "Ouros", "Paus", "Espadas"

        // CONSTRUTOR: garante que toda carta nasce com nome e naipe definidos
        public Carta(string nome, string naipe)
        {
            this.nome = nome;
            this.naipe = naipe;
        }

        // PROPRIEDADES de leitura: acesso controlado ao que é privado
        public string Nome { get { return nome; } }
        public string Naipe { get { return naipe; } }

        // MÉTODO: o que a carta FAZ -> devolve seu valor em pontos.
        // O Ás devolve 11 aqui; a decisão de virar 1 depende do total
        // da mão, então essa regra fica na classe Jogador (cada classe
        // cuida apenas da sua responsabilidade).
        public int Valor()
        {
            if (nome == "A") return 11;
            if (nome == "J" || nome == "Q" || nome == "K") return 10;
            return int.Parse(nome); // "2".."10"
        }

        public override string ToString()
        {
            return nome + " de " + naipe;
        }
    }
}
