namespace Jogo21
{
    // CLASSE JOGO
    // Responsabilidade: é o "maestro" da partida. Faz a ASSOCIAÇÃO entre
    // Baralho, Jogador e Banca e controla todo o fluxo do jogo.
    // A tela (Form) só chama os métodos desta classe; nenhuma regra de
    // jogo fica na interface.
    public class Jogo
    {
        private Baralho baralho;
        private Jogador jogador;
        private Banca banca;
        private bool jogadorParou;
        private bool fim;

        public Jogo()
        {
            Reiniciar();
        }

        // Propriedades para a tela ler o estado atual
        public Jogador Jogador { get { return jogador; } }
        public Banca Banca { get { return banca; } }
        public bool Fim { get { return fim; } }

        // Reinicia completamente a partida
        public void Reiniciar()
        {
            baralho = new Baralho();
            jogador = new Jogador();
            banca = new Banca();
            jogadorParou = false;
            fim = false;

            // Distribuição inicial: 2 cartas para cada um
            jogador.Receber(baralho.Comprar());
            jogador.Receber(baralho.Comprar());
            banca.Receber(baralho.Comprar());
            banca.Receber(baralho.Comprar());
        }

        // Botão "Pedir Carta"
        public void PedirCarta()
        {
            if (fim || jogadorParou) return;

            jogador.Receber(baralho.Comprar());

            // Se passar de 21, perde na hora
            if (jogador.Estourou())
                fim = true;
        }

        // Botão "Parar": encerra a jogada e a banca joga automaticamente
        public void Parar()
        {
            if (fim) return;

            jogadorParou = true;
            banca.Jogar(jogador.Pontuacao(), baralho);
            fim = true;
        }

        // Decide o vencedor segundo as regras do enunciado
        public string Resultado()
        {
            if (!fim) return "Em andamento";

            if (jogador.Estourou())
                return "Você estourou! Banca venceu.";

            if (banca.Estourou())
                return "Banca estourou! Você venceu!";

            if (jogador.Pontuacao() > banca.Pontuacao())
                return "Você venceu!";

            // Pontuação da banca maior OU empate -> banca vence
            return "Banca venceu!";
        }
    }
}
