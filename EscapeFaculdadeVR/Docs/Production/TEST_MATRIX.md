# Baseline de testes

Ambiente: Windows local, Unity 6000.6.7f1, Direct3D11, target ativo StandaloneWindows64. Data 2026-12-04. Resultados são restritos ao ambiente indicado.

| ID | Caso | Resultado | Evidência |
|---|---|---|---|
| B01 | Integridade das fontes/extração | APROVADO, 27 arquivos | 01_planning_manifest.json; 01_preservation_verification.json |
| B02 | Backup Git íntegro | APROVADO | git bundle verify; hash em 01_preservation_verification.json |
| B03 | Arquivo de fontes baseline recuperável | APROVADO, 1472 blobs conferidos | 01_preservation_verification.json |
| B04 | GUIDs meta duplicados em arquivos versionados | APROVADO, zero | 01_repository_inventory.json |
| B05 | Compilação/entrada do método Editor | APROVADO após correção da API do auditor | 01_unity_audit.log; retorno 0 |
| B06 | Abrir Basic/Sample/Prototipo | APROVADO; zero scripts ausentes | 01_editor_audit.json |
| B07 | Referências de UI herdadas | PENDENTE: 31 Sample, 8 protótipo | 01_editor_audit.json, propriedades exatas |
| B08 | Shader/material inválido no escopo varrido | Zero detectados; não é QA visual completo | 01_editor_audit.json |
| B09 | Captura baseline | EXECUTADA e inspecionada; graybox | 01_prototype_baseline.png |
| B10 | Código errado/limpar/correto/repetição em Play Mode | NÃO EXECUTADO | Não usar título de commit antigo como prova |
| B11 | Atravessar porta e colisões em runtime | NÃO EXECUTADO | Exige Play Mode e entrada funcional |
| B12 | Cardboard estéreo/rastreamento/clique | NÃO VALIDADO | Plugin ainda ausente; dispositivo não testado |
| B13 | Build APK | NÃO EXECUTADO | Ferramentas Android incompletas |
| B14 | Conforto/legibilidade/performance smartphone | NÃO VALIDADO | Aparelho/visor não testados |
| B15 | Campanha, 4 puzzles, 3 cartões, IA, vitória/reset | PENDENTE | Não integrados à cena atual |

## Infraestrutura Android/Cardboard — etapa 02

| ID | Caso | Resultado | Evidência |
|---|---|---|---|
| A01 | Instalação de módulos no Editor existente | APROVADO, Hub concluiu | 02_android_module_install.log |
| A02 | Importação Cardboard v1.36.0 e configuração | APROVADO, Editor retorno 0 | 02_cardboard_setup.log; lock com hash da tag |
| A03 | Primeiro APK HelloCardboard ARM64 | GERADO; 1 erro de callback e 360 avisos | 02_build_result.json; log local identificado em 02_RELATORIO.md |
| A04 | Correção do callback incompatível | APROVADO no novo build: zero erros | DECISOES.md; 02_prototype_build_result.json |
| A05 | Project Validation Android | APROVADO, zero erros; um aviso de sample Hands | 02_project_validation.json |
| A06 | Exclusividade de câmera/listener e loaders por plataforma | APROVADO, 1 ativo cada; Cardboard Android/OpenXR Standalone | 02_project_validation.json |
| A07 | APK do protótipo com ARMv7 e ARM64 | APROVADO: Succeeded, zero erros, 351 avisos | 02_apk_badging.txt; 02_apk_manifest.json |
| A08 | Captura técnica/abertura da cópia | EXECUTADO, sem scripts ausentes/material inválido detectado | 02_editor_audit.json; 02_prototype_baseline.png |
| A09 | Originais preservados | APROVADO, git diff baseline nas três cenas sem diferenças | 02_RELATORIO.md |
| A10 | Sensores, estéreo, visor, confirmação física, performance | NÃO VALIDADO; não bloquear trabalho de Editor por modelo indefinido | DECISOES.md, orientação do usuário |

Nenhum teste funcional foi substituído por leitura de código. A auditoria não limpa referências ou corrige gameplay fora do escopo do Prompt 01.

## Vertical slice — etapa 03

Execução real em Play Mode pelo Unity Test Framework, Direct3D11: 4 testes aprovados, 0 falhas, processo encerrado com código 0. Evidências atuais em `03_playmode_results.xml` e `03_playmode.log`. XMLs com falhas anteriores estão identificados como failure e registram defeitos corrigidos, não aprovação.

| Caso UTF | Verificações efetivas | Resultado |
|---|---|---|
| FocusEmptyClickAndClosedDoorDoNotAct | Foco sem ação; clique no vazio/teto; porta fechada impede rota; contador inalterado | APROVADO |
| KeypadWrongClearCorrectAndRepeat | Mesmo quadro não duplica confirmação; senha errada limpa; LIM limpa; 4362 abre; repetição não desfaz solução | APROVADO |
| RangeLayerSolidBlockerAndTriggerVolume | Alcance próprio, layer incorreta, collider sólido invisível, trigger de evento e coleta válida | APROVADO após correção de ciclo de vida do receiver |
| FullRouteClearanceCollectionAndRestart | Destino ocupado/rota obstruída bloqueiam; orientação preservada; porta abre; teleporte único; cartão soma 1; repetição não soma; texto 1/3; retorno e reset | APROVADO |

Capturas reais de Play Mode `03_door_open.png` e `03_card_collected.png` inspecionadas. Não são teste estéreo nem medição de conforto. Input é confirmado pelo método usado pelo controlador; sensor/botão físico continua NÃO VALIDADO. APK atualizado gerado: Succeeded, zero erros, ARMv7+ARM64 e assinatura v2 verificados; ver 03_build_result.json, 03_apk_manifest.json e 03_apk_signature.txt.

## Graybox — etapa 04

Cinco testes Play Mode aprovados, zero falhas, saída 0: Evidence/04_navigation_tests.xml e log privado unity-campus-tests.log. Quatro regressões anteriores aprovadas, mais EveryAreaHasVisibleSafeRoutesAndReturn: bloqueio inicial, senha 4362, confirmação real por raycast, todos os 16 nós, retorno de todos os ramos, orientação preservada, proxies sem progresso. Mudança de lista de cenas foi movida para IPrebuildSetup; IPostBuildCleanup restaura a lista. A falha inicial de preparação está preservada em 04_navigation_initial_failure.xml.

Auditoria: 161 objetos, uma câmera, 99 colliders, zero scripts/referências/materiais inválidos detectados. Planta JSON conectada com 15 arestas, capturas de cinco ambientes e planta inspecionadas. Placa duplicada da saída corrigida e suíte repetida com aprovação. Nenhum novo APK ou medição de smartphone nesta etapa.

## Arquitetura piloto — etapa 05

Cinco testes Play Mode aprovados, zero falhas, saída 0 após os ajustes finais (Evidence/05_playmode_results.xml; log privado unity-architecture-tests.log). CampusNavigationTests carrega Game_ArtPilot e visita todos os 16 nós com retorno; quatro regressões da vertical slice continuam aprovadas. Capturas usam prefixo próprio, sem sobrescrever evidências da etapa 04.

Calibração FBX assimétrica de eixos/escala aprovada, 16 prefabs com UV0/UV1 e contagem de triângulos conferidas, 13.100 triângulos no kit de produção. Auditoria final do piloto: 2.755 objetos, uma câmera, 157 colliders, zero scripts/referências/materiais inválidos detectados. Render neutro, capturas reais e comparação privada inspecionados. Cinco cenas anteriores sem diferenças. Sem novo APK ou teste físico nesta etapa.

## Mobiliário — etapa 06

25 modelos e 26 prefabs auditados com UV0/UV1, dimensões, triângulos e colisores. Piloto com 3.253 objetos, uma câmera, 198 colliders e zero scripts, referências ou materiais inválidos detectados. Comparação visual privada conferida. Cinco testes Play Mode passaram com saída 0, incluindo o percurso dos 16 nós com o mobiliário instalado. Evidence/06_playmode_results.xml, 06_editor_audit.json e 06_unity_inventory.json.

## Materiais PBR — etapa 07

Importadores ETC2, mipmaps, sRGB e Normal Map conferidos para 19 mapas. O raycast no piloto acertou o collider da folha fechada. A inspeção de 22 materiais e a auditoria da cena não detectaram materiais inválidos. Cinco testes Play Mode passaram, incluindo a rota dos 16 nós e as quatro regressões da vertical slice. Após ajuste somente nos pixels de três mapas de cor, o Editor reimportou e refez as capturas com saída 0. Evidence/07_material_audit.json, 07_editor_audit.json e 07_playmode_results.xml.

## Mapa integrado — etapa 08

O Editor validou 16/16 pisos e 16/16 espaços livres, collider das duas portas fechadas, barreira na janela interna e teto do refeitório. Cinco testes Play Mode passaram com saída 0. O teste do campus resolveu a primeira porta, atravessou cada aresta nos dois sentidos e retornou ao início. Auditoria de 7.140 objetos, uma câmera, 313 colliders e zero referências, scripts ou materiais inválidos. Capturas por área e comparação privada conferidas. Evidence/08_routes_audit.json, 08_editor_audit.json e 08_playmode_results.xml.

## Campanha — etapa 09

Sete testes Play Mode passaram. Dois novos casos confirmam campanha completa por olhar e confirmação, travas de progressão, identidade dos cartões, mensagens locais, derrota e reinícios. Regressões do mapa e da vertical slice continuam aprovadas. A auditoria da cena registrou 7.326 objetos, uma câmera, 371 colliders e zero referências, scripts ou materiais inválidos detectados. Capturas de pistas, arquivo, porta aberta e vitória. Evidence/09_playmode_results.xml e 09_editor_audit.json. Sem APK novo ou teste físico nesta etapa.

## Iluminação — etapa 10

Bake concluído com três lightmaps, 48 probes de luz e dois probes de reflexão. Revisão de sete áreas em luz normal e suspense, mais alerta no hall. O teste novo acionou conforto por raycast, confirmou carregamento de lightmaps e verificou alerta estável sem girar a câmera. A campanha verificou suspense após o cartão inicial. Oito testes passaram com saída 0. Evidence/10_playmode_results.xml e 10_cost_*.json. Tempo comparativo é de render e leitura no Editor, sem FPS de smartphone.

## Interface — etapa 11

Nove testes passaram. A suíte de menu percorreu ajuda, opções, créditos, introdução, pausa, retomada e reinício. Os testes anteriores iniciaram a campanha pelo próprio menu. A revisão direcionada passou após ajuste de espaço nas laterais da pausa. As capturas e os XMLs ficam em Evidence/11_*. O teste não mede legibilidade estereoscópica em aparelho.

## Áudio e feedback — etapa 12

Dez testes passaram no Editor. A suíte verificou troca de ambiente, pausa, retomada e desligamento dos loops no encerramento. Nas tentativas de saída, confirmou mudança de cor, texto e contagem 2/3 e 3/3 no leitor. As capturas foram conferidas. A escuta em fones e alto-falante de smartphone segue pendente. [Play Mode](Evidence/12_playmode_results.xml)

## Professor provisório — etapa 13

Doze testes passaram no Editor. A suíte verificou alerta, tolerância após teleporte, pausa, retorno a partir de sala segura, captura, finalização e reinício. Porta fechada e obstáculo dinâmico bloquearam a linha de visão. Os cinco trechos da patrulha passaram na varredura de cápsula. [Play Mode](Evidence/13_playmode_results.xml) · [Auditoria](Evidence/13_editor_audit.json)

## QA da campanha em Android — etapa 14

| Caso | Resultado | Ambiente e evidência |
|---|---|---|
| Progressão, retículo, todas as rotas, menus, áudio, perseguição e finais | 12 testes APROVADOS, repetidos após correção de legenda | Editor Direct3D11; [Play Mode](Evidence/14_playmode_results.xml) |
| Legenda em percurso rápido e placa de saída | APROVADO após correção; legenda inicial encerra no segundo cartão | Editor Direct3D11; [captura](Evidence/14_exit_open.png) |
| Cena inicial, configuração XR, câmera e áudio | APROVADO, zero erros de validação | Unity 6000.6.7f1, target Android; [Project Validation](Evidence/14_project_validation.json) |
| CPU da atualização de navegação | 5,59 → 5,19 ms por 400 alternâncias, mediana | Editor Direct3D11; [antes](Evidence/14_navigation_before.json) e [depois](Evidence/14_navigation_after.json) |
| APK, SDK, arquiteturas, assinatura e entradas privadas conhecidas | APROVADO, zero erros de build, assinatura debug v2 verificada | [Resultado](Evidence/14_build_result.json), [manifesto SHA-256](Evidence/14_apk_manifest.json) e [assinatura](Evidence/14_apk_signature.txt) |
| Instalação, estéreo, orientação, acionamento e modo offline | NÃO VALIDADO | ADB sem aparelho |
| CPU/GPU, FPS, térmica, memória e mistura de áudio no smartphone | NÃO VALIDADO | ADB sem aparelho |
| Legibilidade no visor, conforto, duração e primeira partida de um novo usuário | NÃO VALIDADO | Sem sessão física de usuário |

## APK beta de entrega — etapa 15

| Caso | Resultado | Evidência |
|---|---|---|
| Android 1.0.0-beta.1, código 2, ARMv7 e ARM64 | APROVADO no build, 0 erros, 351 avisos | [Resultado](Evidence/15_build_result.json) e [manifesto do Android](Evidence/15_apk_badging.txt) |
| Assinatura local de debug e SHA-256 | APROVADO, APK sem modo Development | [Assinatura](Evidence/15_apk_signature.txt) e [manifesto](Evidence/15_apk_manifest.json) |
| Pacote com APK idêntico, capturas e documentação | APROVADO, 16 entradas, hash do APK conferido dentro do ZIP | [Inventário](Evidence/15_delivery_archive.json) |
| Instalação e execução em aparelho | NÃO VALIDADO | ADB sem aparelho conectado durante a verificação |
