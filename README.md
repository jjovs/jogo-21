# Jogo de 21 (Blackjack) — C# / Windows Forms

Trabalho prático de Programação Orientada a Objetos — UNIFESP (BCT, ênfase em Ciência da Computação).

Jogo offline de 21 (Blackjack): o jogador joga contra a banca, que tem lógica
automática de decisão. Interface em Windows Forms com mesa de cassino e cartas
como imagem.

## Como executar
Abra `Jogo21.sln` no Visual Studio 2022 e pressione **F5**.
Requer .NET 8 (`net8.0-windows`). A pasta `cartas/` (imagens das cartas) é
copiada automaticamente no build.

## Regras
- Objetivo: chegar o mais perto possível de 21 sem ultrapassar.
- J, Q, K valem 10; o Ás vale 11 ou 1 (o que não estourar).
- Após o jogador parar, a banca joga sozinha. Empate vai para a banca.

## Classes (POO)
- **Carta** — nome, naipe e valor.
- **Baralho** — as 52 cartas; embaralha e distribui.
- **Jogador** — mão de cartas e cálculo da pontuação (regra do Ás).
- **Banca** — herda de `Jogador` e decide sozinha quando pedir/parar.
- **Jogo** — controla o fluxo; **Form1** é só a interface.

Conceitos aplicados: encapsulamento, construtores, associação, herança.

## Vídeo
Demonstração: https://youtu.be/SZYc2syJlrI
