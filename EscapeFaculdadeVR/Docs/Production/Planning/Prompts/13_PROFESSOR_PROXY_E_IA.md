# PROMPT 13 — Professor provisório e IA de perseguição

Leia `01_REGRAS_GLOBAIS.md`, `02_GUIA_DE_REFERENCIAS.md` e o status local de produção. Execute somente esta etapa no projeto existente. Utilize as skills e MCPs pertinentes realmente disponíveis, com alternativas locais e relatório verificável.

### Objetivo
Validar a tensão e o fluxo de fuga com personagem temporário fictício, sem iniciar a modelagem realista solicitada para depois.
### Execução
- Use proxy genérico simples (cápsula ou humanoide genérico licenciado já disponível, sem semelhança com pessoa real), com marcador visual discreto. Não recriar rosto, roupas personalizadas, escaneamento, rig próprio ou voz de pessoa real. Organize prefab com referência de modelo substituível para fase futura.
- Inspecione `ProfessorChaseSimple`, `WaypointMover`, `LookAtPlayer`, `OneShotEventTrigger`, `GameManager`. A versão histórica usa MoveTowards direto; substituir/adaptar lógica para respeitar paredes e portas. Use NavMesh/AI Navigation compatível se disponível, ou grafo de waypoints validado se mais simples. Não instalar pacote sem compatibilidade. Trate obstáculos dinâmicos/portas e ausência de caminho.
- Implemente máquina de estados simples: inativo/patrulha, alerta, perseguição, busca/retorno e finalização. Eventos narrativos após cartão 1 e no final. Detecção por distância e linha de visão com obstáculos; não utilizar dados da faculdade real de vigilância/segurança. Defina distância de captura, feedback e intervalos justos, com tolerância pós-teleporte; nunca capturar jogador através de parede ou porta. Não exigir ação física rápida em headset.
- Balanceie velocidade do proxy com nós de teleporte e tempo de leitura. Preveja pontos seguros e janelas de fuga, sem softlocks; pause/interrompa a IA durante menus e estado terminal. Integre vitória/derrota, reinício e áudio. Use animações genéricas se já existentes; não produzir personagem final.
- Teste início/pausa/retorno, obstáculo, porta fechada, teleporte, perda de alvo, captura, vitória, reinício e ausência de caminho. Ajuste dificuldade e mantenha um modo de teste sem perseguição se útil.
### Gate
Perseguição justa, não violenta, funcional e respeitando geometria; proxy substituível; logs/testes e ajustes documentados. Nenhuma modelagem final do professor nesta fase.
