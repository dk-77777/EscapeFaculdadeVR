# PROMPT 08 — Montagem do mapa e navegação final

Leia `01_REGRAS_GLOBAIS.md`, `02_GUIA_DE_REFERENCIAS.md` e o status local de produção. Execute somente esta etapa no projeto existente. Utilize as skills e MCPs pertinentes realmente disponíveis, com alternativas locais e relatório verificável.

### Objetivo
Expandir a vertical slice para todos os ambientes, preservando arte e gameplay já validados.
### Execução
- Use o graybox aprovado e módulos/prefabs das fases anteriores. Construa sala inicial inspirada no laboratório, corredor principal, laboratório 2, biblioteca, sala fictícia do professor e hall/saída fictícios. Refeitório e área coberta somente se fizerem sentido na progressão ou exploração opcional e couberem no orçamento. Não representar conexões reais não conhecidas.
- Mantenha identidade visual consistente, com variações por ambiente: janelas internas, forro, piso tátil, bancadas brancas, placas, mobiliário. Nos ambientes sem vídeo, use inferência de linguagem arquitetônica documentada. Priorize legibilidade de interações e passagens.
- Integre as portas e pontos de teleporte da fase 03; configure nós, destinos, validação de espaço, bloqueio por puzzle e retorno. Verifique colisores em todo o mapa, passagem sob portas, paredes/vidros, ausência de regiões fora do cenário. Desative destinos inválidos, não permita pular enigmas. Coloque proxies para pistas, cartões, terminal e antagonista. Garanta visibilidade do próximo ponto a partir de cada posição.
- Estruture hierarquia por Environment, Gameplay, XR, Lighting, Audio, UI e Managers conforme projeto. Prefabs em vez de cópia manual de scripts. Preserve scene list correta. Use cenas adicionais/additive somente se medição justificar; preferir arquitetura simples.
### Gate
Mapa conceitual completo explorável por retículo, todos os ambientes conectados conforme fluxo e sem softlocks. Capturas por ambiente, tabela de teleportes e teste de regressão da primeira porta. Não marcar a sequência completa como funcional antes dos puzzles da fase 09.
