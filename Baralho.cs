using System;
using System.Collections.Generic;

namespace Jogo21
{
    // CLASSE BARALHO
    // Responsabilidade: guardar as 52 cartas, embaralhar e entregar cartas.
    // Mostra ASSOCIAÇÃO: um Baralho é composto por vários objetos Carta.
    public class Baralho
    {
        private List<Carta> cartas;  // o baralho SABE suas cartas
        private Random random;

        public Baralho()
        {
            cartas = new List<Carta>();
            random = new Random();
            Montar();
            Embaralhar();
        }

        // Cria as 52 cartas (4 naipes x 13 nomes)
        private void Montar()
        {
            string[] naipes = { "Copas", "Ouros", "Paus", "Espadas" };
            string[] nomes = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };

            cartas.Clear();
            foreach (string naipe in naipes)
                foreach (string nome in nomes)
                    cartas.Add(new Carta(nome, naipe));
        }

        // Embaralhamento Fisher-Yates
        public void Embaralhar()
        {
            for (int i = cartas.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                Carta tmp = cartas[i];
                cartas[i] = cartas[j];
                cartas[j] = tmp;
            }
        }

        // Retira e devolve a carta do topo
        public Carta Comprar()
        {
            Carta carta = cartas[0];
            cartas.RemoveAt(0);
            return carta;
        }
    }
}
