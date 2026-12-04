# PROMPT 03 — Retículo, teleporte, keypad e cartão de teste

Leia `01_REGRAS_GLOBAIS.md`, `02_GUIA_DE_REFERENCIAS.md` e o status local de produção. Execute somente esta etapa no projeto existente. Utilize as skills e MCPs pertinentes realmente disponíveis, com alternativas locais e relatório verificável.

### Objetivo
Adaptar o protótipo para ser jogável com cabeça + botão, conforme Aulas 08 e 09, sem exigir controle 6DoF.
### Execução
- Crie/adapte `VRGazeInteractor` com origem/direção da câmera, `Api.IsTriggerPressed` da versão Cardboard validada e fallback de mouse apenas em Editor/teste. Separe foco visual de confirmação. Implemente interface/adapter simples para objetos interativos, sem duplicar ação por XR e Cardboard. Alinhe layer Interactive, retículo e máscara física.
- Raycast deve respeitar o primeiro obstáculo (paredes, vidros bloqueadores, portas fechadas), alcance por tipo de interação e Colliders. Use GetComponentInParent quando adequado. Não selecionar objetos através de superfícies nem ativar o que estiver bloqueado. Evite cliques repetidos/duplos, mantenha um único ponto de entrada.
- Implemente `VRTeleportPoint` ou adaptação equivalente: marcador visível, destino independente, posição segura à altura do observador, autorização de rota, validação de espaço livre, teleporte único e fade curto opcional sem rotação forçada. Preserve rastreamento da cabeça. Não usar coordenadas Y=6.6 da aula automaticamente. Não exigir caminhar fisicamente.
- Adapte `KeypadButton`, `KeypadController`, `DoorController` existentes preservando eventos/campos. Configure quadro com operações, código 4362, feedback de erro, limpar, confirmar e desbloqueio apenas após sucesso. Faça a porta realmente liberar a passagem. Teleporte para corredor só após abertura. Adicione cartão de teste com coleta idempotente e contador sem duplicar.
- Crie objetos de teste simples, não texturize ainda. Teste olhar sem clicar, clique no vazio, código incorreto, código correto, reinício, porta fechada, teleporte válido, teleporte bloqueado, coleta repetida e regressões de referência.
### Gate
Editor sem erros, fluxo sala → senha → corredor → cartão demonstrado, APK smoke test atualizado se possível. Registre capturas, limitações do aparelho e comportamento real. Esta é a vertical slice funcional; acabamento visual será produzido nas etapas 04–08.
