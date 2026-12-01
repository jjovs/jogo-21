namespace Jogo21
{
    // CLASSE BANCA
    // HERANÇA: a Banca É UM Jogador especial. Ela herda Receber(),
    // Pontuacao(), Estourou() e MaoToString() e acrescenta sua própria
    // lógica de decisão.
    public class Banca : Jogador
    {
        // A banca NÃO para aleatoriamente: ela pede cartas enquanto estiver
        // perdendo para o jogador, tentando alcançar ou superar a pontuação
        // dele sem estourar. Como o empate é da banca, basta igualar.
        public void Jogar(int pontuacaoJogador, Baralho baralho)
        {
            while (Pontuacao() < pontuacaoJogador && !Estourou())
            {
                Receber(baralho.Comprar());
            }
        }
    }
}
