# Prompt 08 — Mapa integrado e navegação

Data: 2026-12-04. Estado: VALIDADO EDITOR no escopo de integração e navegação.

A cena `Game.unity` parte do piloto com arquitetura, mobiliário e materiais aprovados. Foram integrados biblioteca com estantes e mesas de estudo, sala do professor com mesa, computador e gaveteiro, refeitório opcional com mesas claras, cadeiras metálicas, ventiladores e venezianas, e hall com terminal e pátio coberto. Sala inicial, laboratório, corredor e acesso inicial por 4362 vieram do piloto. O piso cinza do refeitório passou de um bloco provisório a módulos com UV métrico. Forro, luminárias, esquadrias e sinalização reaproveitam os kits anteriores.

O mapa conserva a topologia fictícia de sete áreas, 16 pontos de teleporte e 15 ligações bidirecionais. A tabela de coordenadas e a planta estão no [level design da etapa 04](04_LEVEL_DESIGN.md) e em [04_campus_plan.json](Evidence/04_campus_plan.json). Da sala inicial, o jogador precisa resolver o painel antes de alcançar o corredor. Cada ambiente acessível tem caminho de retorno. O pátio ao fundo da saída é uma extensão visual ainda sem destino de teleporte. O refeitório é lateral e não exige enigma próprio.

A hierarquia reúne Environment, Gameplay, XR, Lighting, Audio, UI e Managers sob a raiz da cena existente. Apenas `Game.unity` é habilitada para o build do jogo. Os testes registram temporariamente a vertical slice para regressão e restauram a lista. As cenas originais, graybox, vertical slice e piloto foram preservados.

## Arquivos, ferramentas e limites

- `Assets/_EscapeFaculdade/Scenes/Game.unity` e meta, `CampusIntegrationSetup.cs` e meta. O utilitário reutiliza instâncias dos prefabs de arquitetura e mobiliário.
- `ArchitecturePilotSetup.cs` expõe helpers para reaproveitar módulos com acabamento de piso por sala. `ProductionBaselineAudit.cs` inspeciona a nova cena. `ProjectSettings/EditorBuildSettings.asset` aponta para a cena principal.
- `Docs/Production/Evidence/08_*` guarda auditoria, rota, suíte de testes e capturas por ambiente. Referências privadas continuam fora do Git.
- Unity 6000.6.7f1 via CLI, Editor scripts, física, Unity Test Framework, captura Direct3D11, PowerShell, apply_patch e Git. Modelos Blender anteriores foram reutilizados. Unity MCP não está disponível nesta sessão. Não foi necessário modificar arquivos Blender nem acionar uma skill adicional para montagem por prefab e auditoria.

Biblioteca, sala do professor, hall e topologia são interpretações para o jogo. Laboratório, corredor e refeitório usam os vídeos como referência de aparência. Mantivemos os proxies de cartões e professor, espaços para as pistas e terminal sem progressão. Enigmas adicionais, coleta real, terminação, IA, luz, som e QA em aparelho ainda são etapas posteriores.

## Colisores e revisão visual

A auditoria verificou piso e clearance de cápsula nos 16 destinos. Os raycasts acertaram os colliders das folhas fechadas e confirmaram barreiras na janela lateral e no teto do refeitório. O grafo mantém as 15 ligações bidirecionais da [tabela de dependências](04_LEVEL_DESIGN.md#nós-e-dependências), com a primeira porta aberta pela solução 4362. Nenhum nó acessa a área além da porta final nesta etapa. O pátio tem piso, cobertura e limites físicos.

O Editor concluiu a auditoria da cena com saída 0 e contou 7.140 objetos, uma câmera e 313 colliders. Não detectou scripts ausentes, referências quebradas ou materiais inválidos. Inspecionei capturas das sete áreas e comparei as mesas, cadeiras, venezianas, ventiladores e piso cinza do refeitório com o vídeo em `EscapeFaculdadeVR_Referencias_20261204/analysis/08_refeitorio_privado.jpg`. Os renders usam luz neutra e são monoscópicos. A quantidade de objetos é a contagem da hierarquia, incluindo instâncias internas dos prefabs. Otimização e profiling permanecem na etapa 14.

Na revisão, ajustei os ventiladores até o contato com a parede, virei o monitor da sala do professor para o ponto de aproximação e apoiei os cartões provisórios em superfícies. A segunda auditoria aprovou os destinos e colisores após esses ajustes. Logs em `unity-campus-integration.log` e `unity-campus-integration-final.log` no backup local.

Cinco testes passaram em Play Mode com saída 0. O teste do campus carregou `Game.unity`, verificou que não há salto direto à saída, abriu a primeira porta pelo retículo, percorreu todas as ligações nos dois sentidos e voltou ao início. A cada destino conferiu foco por raycast, posição, orientação e confirmação. Nenhum cartão foi concedido pelos proxies. As quatro regressões da vertical slice também passaram. Evidências em [resultados Play Mode](Evidence/08_playmode_results.xml), [auditoria das rotas](Evidence/08_routes_audit.json) e [auditoria da cena](Evidence/08_editor_audit.json). Sem novo APK ou teste em smartphone nesta etapa.

Próxima etapa: Prompt 09, quatro enigmas, três cartões e fuga.
