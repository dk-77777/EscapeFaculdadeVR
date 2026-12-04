# PROMPT 04 — Análise dos vídeos e graybox da faculdade fictícia

Leia `01_REGRAS_GLOBAIS.md`, `02_GUIA_DE_REFERENCIAS.md` e o status local de produção. Execute somente esta etapa no projeto existente. Utilize as skills e MCPs pertinentes realmente disponíveis, com alternativas locais e relatório verificável.

### Objetivo
Transformar as referências reais em um cenário jogável coerente, sem fingir que conhecemos a planta real completa.
### Execução
- Use FFmpeg/ffprobe localmente, respeitando rotação do vídeo. Extraia frames representativos das três gravações (por exemplo a cada 1–2 s, evitando duplicatas) para pasta privada fora de Assets/Git. Catalogue timestamp, ambiente, objeto, material, proporção e nível de confiança. Não identifique nem modele as pessoas. Não envie gravações a terceiros.
- Use `02_GUIA_DE_REFERENCIAS.md` como ponto de partida, conferindo cada observação nos frames. Separe fato visível, estimativa e decisão artística. Crie moodboard local com detalhes de portas de vidro, faixa vermelha, piso tátil, janelas internas, bancadas, forro modular, ventiladores e refeitório. Não copie sinalizações sensíveis nem rotas/acessos reais; invente o percurso do jogo.
- Projete topologia conceitual: sala inicial/laboratório inspirado na gravação, corredor, laboratório do cartão 1, biblioteca fictícia, sala fictícia do professor, área final de saída e refeitório/área coberta opcional. Mantenha quatro enigmas e três cartões; não crie um quinto puzzle obrigatório. Se necessário, refeitório é cenário lateral ou transição. Distinga ambientes observados e não observados.
- Defina módulos aproximados em metros (1 Unity unit = 1 m) e alturas de visão, passagens, áreas de aproximação para retículo, pontos de teleporte, rotas bloqueadas e retorno. Ajuste por conforto e gameplay, não por medidas inventadas. Faça planta conceitual e tabela de nós/arestas, com pré-requisitos de acesso e linha de visão.
- Crie graybox em cena de trabalho com paredes/piso/teto, vãos e colisores, preservando cena anterior. Valide conexões e acessos; mantenha jogador sem softlock e com visibilidade confortável dos objetos. Use proxies para móveis e antagonista.
### Gate
Catálogo privado de referências, planta conceitual (não levantamento real), cena graybox explorável com teleporte, tabela de dependências e checklist de ambientes. Todos os espaços precisam ter função; sem art pass final ainda. Documentar escolhas de layout inferidas.
