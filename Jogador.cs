using System.Collections.Generic;
using System.Text;

namespace Jogo21
{
    // CLASSE JOGADOR
    // Responsabilidade: guardar a mão de cartas e calcular a pontuação,
    // aplicando a regra do Ás (11 ou 1).
    // O atributo é 'protected' para que a classe Banca (que herda de
    // Jogador) também possa usá-lo -> prepara a HERANÇA.
    public class Jogador
    {
        protected List<Carta> mao;

        public Jogador()
        {
            mao = new List<Carta>();
        }

        // Acesso de leitura às cartas da mão (usado pela tela para
        // desenhar as imagens das cartas).
        public List<Carta> Mao { get { return mao; } }

        public void Receber(Carta carta)
        {
            mao.Add(carta);
        }

        // Soma os valores das cartas. Cada Ás começa valendo 11; se a mão
        // estourar e houver Ás, ele passa a valer 1 (subtrai 10).
        public int Pontuacao()
        {
            int total = 0;
            int ases = 0;

            foreach (Carta c in mao)
            {
                total += c.Valor();
                if (c.Nome == "A") ases++;
            }

            while (total > 21 && ases > 0)
            {
                total -= 10; // Ás de 11 vira 1
                ases--;
            }

            return total;
        }

        public bool Estourou()
        {
            return Pontuacao() > 21;
        }

        // Texto da mão (mantido para eventual uso/depuração)
        public string MaoToString()
        {
            StringBuilder sb = new StringBuilder();
            foreach (Carta c in mao)
                sb.AppendLine("- " + c.ToString());
            return sb.ToString();
        }
    }
}
