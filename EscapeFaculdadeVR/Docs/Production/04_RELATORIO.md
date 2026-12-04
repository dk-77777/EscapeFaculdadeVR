# Prompt 04 — Referências e graybox

Data: 2026-12-04. Estado: VALIDADO EDITOR. Não é art pass final ou validação em dispositivo.

## Implementado

Catálogo privado das 30 amostras dos três vídeos e moodboard de seis detalhes, reutilizando a decodificação integral e os frames da auditoria. Cada amostra registra ambiente, objetos, aparência de material, proporções qualitativas, confiança e tempo aproximado. Separados fato visível, material estimado e planta inventada. Pessoas não foram identificadas ou modeladas; nenhuma mídia acadêmica foi importada/publicada.

Planta conceitual exportada da cena, sete áreas, 16 nós e 15 ligações bidirecionais. Medidas estimadas, altura de olhos 1,6 m, retorno por todos os ambientes, sala inicial bloqueada pelo painel 4362. Refeitório opcional, sem quinto puzzle. Biblioteca, sala do professor e saída são fictícias. Ver 04_LEVEL_DESIGN.md.

Cena Game_Graybox com paredes, tetos, pisos, vãos, colisores e proxies; as três cenas originais e a vertical slice não foram alteradas. TeleportNetwork limita vizinhança e atualiza apenas renderers/colliders dos marcadores, preservando receivers vivos. VRTeleportPoint aceita rede opcional; os pontos antigos continuam funcionando sem ela. Cartões/terminal/professor ainda são proxies sem progressão/IA.

## Arquivos

Relativos à raiz Unity:

- Novos Assets/Scripts/TeleportNetwork.cs e meta; alterado VRTeleportPoint.cs.
- Novo Assets/_EscapeFaculdade/Editor/CampusGrayboxBuilder.cs; ampliado ProductionBaselineAudit.cs com RunCampus.
- Nova Assets/_EscapeFaculdade/Scenes/Game_Graybox.unity e meta; cinco materiais Campus em Materials/Graybox.
- Novos Assets/Tests/PlayMode/CampusNavigationTests.cs e ProductionTestScenes.cs, metas; VerticalSliceTests.cs ampliado para preparação de cenas e captura reutilizável.
- EditorBuildSettings aponta para graybox; a lista anterior é preservada/restaurada durante testes.
- Docs/Production/04_LEVEL_DESIGN.md, este relatório e Evidence/04_* (JSON, XML, planta SVG/PNG e capturas).
- Na raiz Git: Tools/Production/render_floorplan.py, gera diagramas a partir do JSON da cena.
- Catálogo/moodboard privados fora do Git em EscapeFaculdadeVR_Referencias_20261204/analysis.

## Ferramentas e skills

Unity 6000.6.7f1 CLI/Editor scripts, Unity Test Framework, física e render Direct3D11, Python/Pillow, PowerShell, apply_patch e Git. Reutilizados os frames FFmpeg com rotação respeitada; sem decodificação redundante ou upload. Não há skill de level design/Unity instalada no catálogo. As skills PDF e Documents já aplicadas na auditoria fundamentam as referências acadêmicas; não houve nova edição de documentos. Unity MCP não exposto; Blender não é necessário para graybox.

## Validação efetiva

- Suíte Play Mode: cinco testes aprovados, zero falhas. CampusNavigationTests percorre todos os 16 nós, testa impedimento inicial, resolve 4362 por raycast real, visita todos os ramos e retorna ao início. Cada salto verifica foco, alcance/oclusão, collider ativo, confirmação, posição, estado da rede e orientação preservada. Proxies não somam cartões.
- Quatro regressões da vertical slice aprovadas: foco, clique vazio, senha errada/correta/limpar/repetir, dupla confirmação, layers, alcance, bloqueios sólidos/triggers, clearance, coleta única, retorno e restart. Resultado atual: Evidence/04_navigation_tests.xml. Log completo privado: backup/unity-campus-tests.log.
- Auditoria Unity com retorno 0: 161 objetos, uma câmera, 99 colliders, zero scripts ausentes, zero referências quebradas e zero materiais inválidos detectados. Evidence/04_editor_audit.json; log privado unity-campus-audit.log.
- Consistência estrutural da planta: 7 áreas/16 nós/15 arestas, IDs únicos e grafo conectado. Evidence/04_plan_consistency.json. Esta checagem não substitui a navegação física.
- Planta, moodboard privado e capturas reais inspecionados visualmente. Capturas monoscópicas, sem teste de conforto/estéreo. Móveis e arquitetura continuam graybox intencionalmente nesta etapa.
- Diff das quatro cenas anteriores vazio. Nenhum APK novo exigido para este gate de layout; o APK da etapa 03 continua disponível, sem alegar conter o graybox.

## Problemas e correções

A primeira execução passou navegação, mas quatro regressões não carregaram a cena anterior: mudar Build Settings já em Play Mode não atualiza a tabela de cenas do runtime. Corrigido com IPrebuildSetup/IPostBuildCleanup, antes do Play Mode e com restauração da lista; XML inicial preservado em 04_navigation_initial_failure.xml. Não foi mascarada falha de gameplay.

A revisão de captura encontrou placas sobrepostas na saída. FinalizeScene remove o rótulo duplicado; câmeras de evidência dos ambientes foram afastadas para mostrar mais contexto. Avisos de APIs obsoletas e serviços/licenciamento herdados continuam nos logs; não causaram falha da execução.

## Gate e próxima etapa

Atendidos no Editor: catálogo privado, planta conceitual, tabela de dependências, checklist dos ambientes, graybox explorável com ida/volta, primeiro enigma preservado e validações registradas. Smartphones não têm modelo obrigatório: busca-se ampla compatibilidade. Sensores, botão físico, estéreo, conforto e desempenho real continuam NÃO VALIDADOS e não impedem as próximas etapas de Editor.

Próxima etapa: Prompt 05, kit modular arquitetônico com Blender/bpy CLI, fontes editáveis, exportação e piloto laboratório/corredor comparado privadamente aos vídeos. Sem professor definitivo.
