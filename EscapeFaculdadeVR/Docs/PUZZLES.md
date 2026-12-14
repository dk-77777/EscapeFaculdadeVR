# Puzzles planejados

## Puzzle 1 - Sala inicial
Objetivo: abrir a porta da sala.

O quadro pergunta o que o programa Java imprime.

```java
int[] v = { 2, 6, 3, 4 };
for (int i = 3; i >= 0; i--)
    System.out.print(v[i]);
```

A dica na lousa orienta a percorrer o vetor do último valor ao primeiro.

Codigo: 4362

Implementacao: `KeypadController.cs` + `KeypadButton.cs` + `DoorController.cs`.

## Puzzle 2 - Laboratorio
Quatro pistas espalhadas pelo laboratorio:
- Monitor: 8
- Post-it: 2
- Quadro: 1
- Embaixo do teclado: 7

Codigo: 8217

Recompensa: Cartao 1.

Implementacao: keypad. No `onCorrectCode`, abrir gaveta e liberar o Cartao 1.

## Puzzle 3 - Biblioteca/sala de estudos
Objetos/livros:
- JAVA = 7
- REDES = 5
- BANCO DE DADOS = 2
- IA = 9

Pista de ordem: JAVA -> REDES -> BANCO DE DADOS -> IA.

Solucao: 7529.

Consulte as etiquetas das estantes e digite a sequência no balcão do acervo.

Recompensa: Cartao 2.

## Puzzle 4 - Sala do professor
O jogador encontra uma pista que leva ao computador do professor. Depois de resolver uma senha curta, um arquivo informa onde esta o Cartao 3.

A ficha de entrega no quadro indica o dia 4 e o caderno 03. Digite 403 e consulte o monitor para descobrir a gaveta 03.

Recompensa: Cartao 3.

## Refeitório e saída

O notebook na mesa central indica o próximo destino a partir dos cartões coletados. A parada é opcional. O leitor no hall mostra cada credencial e exige os três cartões distintos antes de liberar a passagem.

## Regra de design dos puzzles
Todo puzzle deve ter a resposta dentro do proprio jogo. Nunca obrigar o jogador a adivinhar informacao externa.
