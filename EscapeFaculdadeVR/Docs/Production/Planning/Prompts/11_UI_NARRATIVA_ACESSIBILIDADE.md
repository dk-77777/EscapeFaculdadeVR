# PROMPT 11 — Interface, narrativa e experiência do jogador

Leia `01_REGRAS_GLOBAIS.md`, `02_GUIA_DE_REFERENCIAS.md` e o status local de produção. Execute somente esta etapa no projeto existente. Utilize as skills e MCPs pertinentes realmente disponíveis, com alternativas locais e relatório verificável.

### Objetivo
Criar UX adequada à visão estereoscópica, controlável por retículo e um botão.
### Execução
- Crie menu inicial, iniciar, ajuda de controles, pausa/reinício, configurações de áudio/conforto, vitória, derrota e créditos; sem menus que exijam mouse, joystick, gestos de mão ou teclado externo. Use world-space canvas/TMP 3D e alvos de interação adequados; validar distância e tamanho angular no dispositivo. Evitar Screen Space Overlay para mensagens críticas em RV; Aula 09 usa texto 3D a cerca de 2 m como referência.
- Retículo simples com estados neutro/foco/bloqueado/confirmado; foco não executa ação. Mostre objetivos curtos e contador de cartões (0/3), sem HUD excessivo ou inventário no pulso. Use painéis e terminais diegéticos legíveis, teclado com botões suficientemente espaçados. Priorize contraste e informação não dependente de cor.
- Integre narrativa prevista: professor fictício confronta uso de IA; porta tranca; objetivo; mensagem “Você não deveria estar aqui” após cartão 1; aviso “Eu sei onde vocês estão”; arquivo secreto; final bem-humorado sobre trabalho dia 4. Falas e legendas originais, sem imitar voz de pessoa real. Use texto temporário se áudio ainda não existir. Não introduza armas nem violência.
- Controle estados de pausa, leitura, derrota, vitória e reinício. Não capturar durante tutorial ou menus. Defina modo de reduzir flashes e volume; evite deslocamentos forçados, fontes pequenas e animações em tela cheia. Teste interação com cabeça + confirmação, feedback, retorno e fluxo terminal.
### Gate
Interfaces e história integradas ao gameplay; cada menu navegável sem controle 6DoF; objetivos coerentes, legendas e opção de conforto. Capturas e testes de legibilidade em aparelho quando disponível.
