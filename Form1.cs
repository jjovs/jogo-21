using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Jogo21
{
    // Painel com double buffer para as cartas não "piscarem" ao redesenhar
    public class PainelMesa : Panel
    {
        public PainelMesa()
        {
            this.DoubleBuffered = true;
        }
    }

    // CLASSE Form1 (INTERFACE)
    // Exibe a mesa, as cartas (imagens) e os botões. Só chama os métodos
    // do objeto Jogo; nenhuma regra do jogo fica aqui.
    public class Form1 : Form
    {
        private Jogo jogo;

        // Cores da mesa de cassino
        private readonly Color feltro = Color.FromArgb(13, 94, 51);
        private readonly Color feltroEscuro = Color.FromArgb(9, 70, 38);
        private readonly Color dourado = Color.FromArgb(230, 200, 120);

        private Label lblTituloBanca, lblPontosBanca;
        private Label lblTituloJogador, lblPontosJogador;
        private Label lblResultado;
        private PainelMesa painelBanca, painelJogador;
        private Button btnPedir, btnParar, btnReiniciar;

        // Cache das imagens das cartas já carregadas
        private Dictionary<string, Image> cache = new Dictionary<string, Image>();

        public Form1()
        {
            ConstruirInterface();
            jogo = new Jogo();
            AtualizarTela();
        }

        private void ConstruirInterface()
        {
            this.Text = "Jogo de 21 - Blackjack";
            this.Size = new Size(940, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = feltro;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 11);

            // ----- BANCA -----
            lblTituloBanca = Titulo("BANCA", 30, 20);
            lblPontosBanca = Pontos(190, 22);
            painelBanca = NovaMesa(30, 60);

            // ----- JOGADOR -----
            lblTituloJogador = Titulo("JOGADOR", 30, 300);
            lblPontosJogador = Pontos(210, 302);
            painelJogador = NovaMesa(30, 340);

            // ----- RESULTADO -----
            lblResultado = new Label();
            lblResultado.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblResultado.ForeColor = dourado;
            lblResultado.TextAlign = ContentAlignment.MiddleCenter;
            lblResultado.Location = new Point(30, 560);
            lblResultado.Size = new Size(860, 40);
            lblResultado.BackColor = Color.Transparent;

            // ----- BOTÕES -----
            btnPedir = Botao("Pedir Carta", 30, 615, Color.FromArgb(176, 0, 32));
            btnPedir.Click += (s, e) => { jogo.PedirCarta(); AtualizarTela(); };

            btnParar = Botao("Parar", 320, 615, Color.FromArgb(30, 80, 160));
            btnParar.Click += (s, e) => { jogo.Parar(); AtualizarTela(); };

            btnReiniciar = Botao("Reiniciar Jogo", 610, 615, Color.FromArgb(70, 70, 75));
            btnReiniciar.Click += (s, e) => { jogo = new Jogo(); AtualizarTela(); };

            this.Controls.Add(lblTituloBanca);
            this.Controls.Add(lblPontosBanca);
            this.Controls.Add(painelBanca);
            this.Controls.Add(lblTituloJogador);
            this.Controls.Add(lblPontosJogador);
            this.Controls.Add(painelJogador);
            this.Controls.Add(lblResultado);
            this.Controls.Add(btnPedir);
            this.Controls.Add(btnParar);
            this.Controls.Add(btnReiniciar);
        }

        // ---- Fábricas de controles (para não repetir código) ----
        private Label Titulo(string texto, int x, int y)
        {
            Label l = new Label();
            l.Text = texto;
            l.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            l.ForeColor = Color.White;
            l.Location = new Point(x, y);
            l.AutoSize = true;
            l.BackColor = Color.Transparent;
            return l;
        }

        private Label Pontos(int x, int y)
        {
            Label l = new Label();
            l.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            l.ForeColor = dourado;
            l.Location = new Point(x, y);
            l.AutoSize = true;
            l.BackColor = Color.Transparent;
            return l;
        }

        private PainelMesa NovaMesa(int x, int y)
        {
            PainelMesa p = new PainelMesa();
            p.Location = new Point(x, y);
            p.Size = new Size(860, 220);
            p.BackColor = feltroEscuro;
            return p;
        }

        private Button Botao(string texto, int x, int y, Color cor)
        {
            Button b = new Button();
            b.Text = texto;
            b.Location = new Point(x, y);
            b.Size = new Size(270, 55);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderColor = dourado;
            b.FlatAppearance.BorderSize = 2;
            b.BackColor = cor;
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            return b;
        }

        // Desenha uma mão de cartas dentro de um painel.
        // esconderOcultas = true: mostra só a 1ª carta da banca e vira o
        // resto para baixo (verso), como num 21 de verdade.
        private void DesenharMao(PainelMesa painel, List<Carta> cartas, bool esconderOcultas)
        {
            painel.Controls.Clear();

            int largura = 140, altura = 196, topo = 12;
            int n = cartas.Count;
            int passo = largura + 12;

            // espaçamento adaptável: se não couber, aproxima as cartas
            if (largura + (n - 1) * passo > painel.Width && n > 1)
                passo = (painel.Width - largura) / (n - 1);

            for (int i = 0; i < n; i++)
            {
                PictureBox pb = new PictureBox();
                pb.Size = new Size(largura, altura);
                pb.Location = new Point(i * passo, topo);
                pb.SizeMode = PictureBoxSizeMode.Zoom;
                pb.BackColor = Color.Transparent;

                bool mostrar = !(esconderOcultas && i >= 1);
                string arquivo = mostrar
                    ? cartas[i].Nome + "_" + cartas[i].Naipe + ".png"
                    : "verso.png";
                pb.Image = CarregarImagem(arquivo);

                painel.Controls.Add(pb);
                pb.BringToFront();
            }
        }

        // Carrega a imagem da carta (com cache), sem travar o arquivo em disco
        private Image CarregarImagem(string arquivo)
        {
            if (cache.ContainsKey(arquivo)) return cache[arquivo];

            string caminho = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "cartas", arquivo);

            Image img = null;
            if (File.Exists(caminho))
            {
                using (FileStream fs = new FileStream(caminho, FileMode.Open, FileAccess.Read))
                    img = Image.FromStream(fs);
            }
            cache[arquivo] = img;
            return img;
        }

        private void AtualizarTela()
        {
            // Jogador sempre visível; banca esconde a partir da 2ª carta
            // enquanto a partida não terminou.
            DesenharMao(painelJogador, jogo.Jogador.Mao, false);
            DesenharMao(painelBanca, jogo.Banca.Mao, !jogo.Fim);

            lblPontosJogador.Text = "Pontos: " + jogo.Jogador.Pontuacao();

            if (jogo.Fim)
            {
                lblPontosBanca.Text = "Pontos: " + jogo.Banca.Pontuacao();
                lblResultado.Text = jogo.Resultado();
                btnPedir.Enabled = false;
                btnParar.Enabled = false;
            }
            else
            {
                lblPontosBanca.Text = "Pontos: ?";
                lblResultado.Text = "";
                btnPedir.Enabled = true;
                btnParar.Enabled = true;
            }
        }
    }
}
