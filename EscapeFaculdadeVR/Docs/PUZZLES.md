# Enigmas da campanha · beta.14

## Interação na campanha Game a partir da beta.11

Mantenha a mira por 1,2 s para digitar ou apagar e 1,5 s para confirmar. A mira clássica usa 3 s em tudo. O visor pisca ao registrar um dígito e fica âmbar ao apagar um dígito com DEL. Uma resposta errada limpa a entrada, acende o visor em vermelho e toca um bipe. O professor pode comentar pelo interfone. Acertar deixa o OK verde e aciona a porta ou a gaveta.

Nas três gavetas, aguarde a bandeja deslizar e a credencial se levantar. Olhe para o cartão de faixa dourada até o anel completar. Os rótulos 01 LAB, 02 BIB e 03 PROF identificam o setor de origem. O som de coleta confirma que o cartão foi registrado.

## Puzzle 1 - Sala inicial
Objetivo: abrir a porta da sala.

O quadro pergunta **“O que usamos para digitar?”** e apresenta duas opções de informática básica.

| Equipamento | Código |
| --- | --- |
| Monitor | 8157 |
| Teclado | 4362 |

O jogador digita o código do teclado e confirma em OK. Se escolher o monitor, a porta fica fechada e ele pode tentar novamente.

Codigo: 4362

Implementacao: `KeypadController.cs` + `KeypadButton.cs` + `DoorController.cs`.

## Puzzle 2 · Laboratório

Leia o quadro. Olhe para o teclado da bancada até ele subir. Pegue o pendrive e olhe para a entrada USB à esquerda do monitor. Sem o pendrive, o monitor indica o próximo passo. Ao conectar, a gaveta abre e libera LAB.

## Puzzle 3 · Biblioteca

O cartão LAB libera a atividade. No balcão, olhe para os livros na ordem da ficha, Java, Redes, Banco de Dados e IA. O suporte mostra cada posição preenchida. Um erro preserva os acertos. Desfazer remove o último livro enquanto houver uma posição livre. A sequência completa abre a gaveta de BIB.

## Puzzle 4 - Sala do professor
O jogador encontra uma pista que leva ao computador do professor. Depois de resolver uma senha curta, um arquivo informa onde esta o Cartao 3.

A ficha de entrega no quadro indica o dia 4 e o caderno 03. Digite 403 e consulte o monitor para descobrir a gaveta 03.

Recompensa: Cartao 3.

## Refeitório e saída

O notebook na mesa central indica o próximo destino a partir dos cartões coletados. O recado sobre o prazo antecipa a piada final. A parada é opcional. O leitor no hall mostra cada credencial e exige os três cartões distintos antes de liberar a passagem.

## Ajuda na pausa

Abra Dicas uma vez para saber onde procurar. Volte para saber o que fazer. A sugestão de ajuda após erros ou demora não interrompe o jogo.

## Regra de design dos puzzles
Todo puzzle deve ter a resposta dentro do proprio jogo. Nunca obrigar o jogador a adivinhar informacao externa.
