# PROMPT 09 — Gameplay completa: quatro puzzles, três cartões e saída

Leia `01_REGRAS_GLOBAIS.md`, `02_GUIA_DE_REFERENCIAS.md` e o status local de produção. Execute somente esta etapa no projeto existente. Utilize as skills e MCPs pertinentes realmente disponíveis, com alternativas locais e relatório verificável.

### Objetivo
Transformar o mapa em escape room completo, com progressão consistente, narrativa original e mecânicas compatíveis com Cardboard.
### Execução
- Leia `Docs/PUZZLES.md` e `DIALOGOS_E_EVENTOS.md`. Reuse GameManager, KeypadController/KeypadButton, DoorController, KeycardCollectible, SequencePuzzle/SequenceButton, SlidingObjectController, ObjectiveText, ExitTerminal. Refatore só quando necessário; preserve UnityEvents e referências.
- Puzzle 1: quadro com quatro operações (4362), código incorreto não abre, LIM/OK funcionais, sucesso único. Puzzle 2: monitor 8, post-it 2, quadro 1, pista sob teclado 7 (8217), pistas alcançáveis sem exigir movimento físico; gaveta libera cartão 1. Puzzle 3: Java 7, Redes 5, Banco de Dados 2, IA 9; ordem explícita 7529, seleção física por olhar/click ou keypad. Libera cartão 2. Puzzle 4: senha dedutível dentro do jogo (definir proposta e documentar, não inventar como valor original); computador acessa `Plano_Anti_IA_FINAL_v7`, indica gaveta 03, libera cartão 3.
- Faça coleta única por identificador, contador 0/3 → 3/3, feedback visual e sonoro com placeholders. Terminal valida cartões distintos; negar acesso com menos de três, abrir saída somente ao cumprir requisitos. Vitória ao atravessar/confirmar saída; derrota e reinício preparados para proxy. Impeça ações após estado terminal, preserve possibilidade de reiniciar. Garanta que estados de interação não interrompam teleporte/coleta inadvertidamente (não copiar bloqueio do exercício de projéteis da Aula 09).
- Crie testes de lógica e Play Mode quando viável: senha errada, ordem errada, repetição, cartão duplicado, tentativa de pular etapa, terminal incompleto, conclusão e reset. Sem necessidade de arma, combate ou conhecimento externo.
### Gate
Percurso completo jogável do início à saída sem intervenção do Editor; todos os enigmas com pistas e feedback; testes e evidências documentados. Professor ainda proxy, não modelagem.
