# Prompt 05 — Kit modular e piloto arquitetônico

Data: 2026-12-04. Estado: VALIDADO EDITOR. Gate do piloto arquitetônico atendido no escopo desta etapa. Sem teste em dispositivo.

## Implementado e arquivos

Kit original de 17 FBX (um de calibração), 16 prefabs reutilizáveis e nove materiais URP provisórios. Paredes, janelas, vãos, porta de vidro com dobradiça/puxadores curvos/faixa vermelha, rodapés, piso, forro modular, luminária, coluna, veneziana, viga coberta e piso tátil de barras/pontos. Fonte editável na raiz Git em SourceArt/Environment/ArchitectureKit.blend; gerador Tools/Production/build_architecture.py. Não há .blend em Assets nem dependência de importador Blender na máquina de destino. Ver 05_KIT_ARQUITETONICO.md para dimensões, pivôs e inventário completo.

Na raiz Unity:

- Assets/_EscapeFaculdade/Art/Environment/Architecture/*.fbx, JSON de colisores e metas gerados pelo Editor.
- Assets/_EscapeFaculdade/Art/Environment/Materials/*.mat e metas.
- Assets/_EscapeFaculdade/Prefabs/Environment/Architecture/*.prefab e metas.
- Assets/_EscapeFaculdade/Scenes/Game_ArtPilot.unity: cópia do graybox com sala inicial, laboratório e corredor montados por módulos. Outros ambientes permanecem graybox até etapa 08. Bancadas ainda proxies claros, mobiliário na etapa 06.
- Assets/_EscapeFaculdade/Editor/ArchitecturePilotSetup.cs: importação, calibração, prefabs, montagem, revisão e captura; ProductionBaselineAudit.cs ampliado para auditoria/câmeras de revisão.
- Assets/Tests/PlayMode/ProductionTestScenes.cs e CampusNavigationTests.cs selecionam piloto sem alterar a cena antiga; prefixos de evidência evitam sobrescrever a etapa 04. VerticalSliceTests.cs permite prefixo de regressão por variável de ambiente.
- ProjectSettings/EditorBuildSettings.asset aponta para piloto; documentos e Evidence/05_* registram os resultados.

Preservados cena graybox, vertical slice, três cenas originais, painel 4362, eventos, DoorController e rede de teleporte. Somente malha visual da primeira porta na cópia foi substituída; pivô e componente lógico existentes foram mantidos. Vidro não remove colisão.

## Ferramentas e skills

Blender 5.2.2 LTS via bpy/CLI, FBX exporter e Cycles para render neutro do kit; Unity 6000.6.7f1 CLI/Editor scripts para importação, prefabs, medições e renders; Unity Test Framework para física/fluxo. Python/Pillow para comparação privada, PowerShell/apply_patch e Git. Documentação oficial da API FBX consultada e citada em 05_KIT_ARQUITETONICO.md.

Unity MCP não está exposto; Blender MCP foi diagnosticado sem conexão na auditoria. Alternativas locais efetivamente usadas. Não há skill genérica de Blender/Unity/VR no catálogo; a skill BrainHot restringe-se a outro projeto. Nenhuma skill de interface ou geração de imagens foi usada para simular modelagem. Referências acadêmicas já lidas com PDF/Documents na etapa 01, sem repetir extrações.

## Testes e evidências

- Exportação Blender concluída: 17 módulos, 13.208 triângulos no conjunto incluindo calibração. 13.100 nos 16 módulos de produção. Malhas agrupadas por material. Evidence/05_blender_kit.json e render 05_blender_kit.png.
- Importação Unity mede eixos/tamanho com objeto assimétrico: esperado e obtido centro (0,25; 0,5; 0,75), tamanho (0,5; 1; 1,5), tolerância de 1 mm. Evidence/05_axis_import.json. Nenhuma escala negativa foi aplicada às instâncias para esconder erro.
- Triângulos de cada FBX conferidos contra Blender; UV0 e UV1 presentes em todas as malhas dos prefabs. Bounds/colisores em 05_unity_kit.json. Materiais compartilhados, URP sem shaders externos; vidro transparente com collider independente e sombra desativada.
- Capturas reais 05_initial_lab.png, 05_laboratory.png, 05_corridor.png e 05_door_detail.png inspecionadas. Comparação lado a lado privada com três frames em EscapeFaculdadeVR_Referencias_20261204/analysis/05_comparacao_privada.jpg. Sem mídia acadêmica no Git.
- Suíte final após os ajustes: cinco testes Play Mode aprovados, zero falhas, saída 0. Evidence/05_playmode_results.xml. Inclui percurso completo por todos os 16 nós com ida/volta e quatro regressões de foco, painel, porta, alcance, colisões, coleta única e restart da vertical slice. Navegação carrega efetivamente Game_ArtPilot, não o graybox antigo.
- Auditoria final: 2.755 objetos, uma câmera, 157 colliders, zero scripts ausentes, zero referências quebradas e zero materiais inválidos detectados. Evidence/05_editor_audit.json. Logs completos no backup privado: blender-architecture.log, blender-architecture-errors.log, unity-architecture-final-review.log e unity-architecture-tests.log. Revisão de importação/scene com retorno 0.
- Diff das cinco cenas anteriores vazio: três originais, vertical slice e graybox preservados. Nenhuma gravação/documento acadêmico nos arquivos adicionados. Comparação privada atualizada após ajustes; capturas públicas contêm somente o jogo.
- O Editor alternou automaticamente SENTIS_ANALYTICS_ENABLED nos símbolos Android ao trocar contexto de compilação; preservado o estado final serializado, sem mudar pacotes, APIs mínimas ou ABIs. Não restaurar esse símbolo repetidamente entre execuções: gera recompilações sem alterar o gameplay próprio.

## Problemas e correções

Primeira calibração detectou inversão do eixo de profundidade, apesar do tamanho correto. Conversão corrigida no gerador; resultado inicial preservado em 05_axis_initial_mirrored.json. A montagem agora lança erro se a calibração divergir.

O agrupamento inicial de malhas bpy retinha referências a objetos consumidos pelo join; corrigido agrupando os objetos por material antes de uni-los. Nenhum export incompleto foi usado na cena.

Primeira captura apresentava materiais ainda sem estado SRP estabilizado. Captura agora aquece a câmera antes da leitura e a revisão foi repetida. Fill neutro uniforme permite avaliar geometria; não é iluminação final. Ajustados módulo de forro de 0,6 m, barras táteis em três linhas, bevels de junções discretos e sobreposição do cabeçalho para fechar a junção com o batente. Colisores de teto simples acrescentados à cópia piloto. Avisos de APIs obsoletas/licenciamento/serviços e depreciação use_nodes do Blender continuam nos logs; não são ignorados como prova de funcionalidade.

## Qualidade e limites

Linguagem arquitetônica reconhecível nas comparações: vidro/faixa vermelha/puxador, esquadrias, rodapé, piso ocre, sinalização tátil e forro. Escala estimada, fontes editáveis, prefabs reais e origem/licenças registradas. Sem pessoa real ou professor definitivo. Sem assets de terceiros incorporados ou mídia privada publicada. Ainda faltam mobiliário, mapas PBR, reflexos/iluminação de produção, integração de todas as áreas e otimização final. Instâncias estáticas não equivalem a performance medida em Android.

Não foi gerado APK novo nesta etapa visual. Estéreo, sensores, confirmação física, conforto e desempenho em smartphone continuam NÃO VALIDADOS; desenvolvimento visa compatibilidade ampla, sem aparelho obrigatório.

Próxima etapa após gate: Prompt 06 — mobiliário e props, usando as gravações e preservando áreas de interação e circulação.
