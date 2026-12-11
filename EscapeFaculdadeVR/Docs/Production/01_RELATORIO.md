# Prompt 01 — Auditoria e backup

Data: 2026-12-04. Resultado: VALIDADO EDITOR exclusivamente para auditoria/preservação. Gate de baseline e backup atendido; gameplay em Play Mode e Cardboard não certificados.

## Alterações efetivas

- Localizada a base pública `dk-77777/EscapeFaculdadeVR` pelo GitHub MCP e recuperado o commit existente `4edb9cb59768f4ca5792c16b365cc44fa27cbf1e` por fetch. A pasta local continha somente .git sem commits/remote; esse estado foi copiado para backup antes de configurar origin. Nenhum trabalho local do usuário foi encontrado ou descartado.
- Criada branch local `codex/auditoria-backup-20261204`, sem recriar o projeto.
- Criados backup Git completo (`baseline.bundle`) e ZIP exato dos arquivos versionados (`baseline-files.zip`), fora do repositório. O primeiro ZIP usou conversão CRLF do Git no Windows e foi preservado como `baseline-files-windows.zip`; o ZIP exato foi gerado com core.autocrlf=false e validado contra os blobs.
- Extraídos os 27 arquivos do planejamento para pasta privada, conferidos byte a byte. Lidos todos os Markdown, quatro aulas e guias do projeto. Confirmado por comparação textual que o consolidado contém exatamente os 15 prompts individuais.
- Decodificados os três vídeos e inspecionadas 30 amostras locais, com rotação respeitada. Referências catalogadas; não iniciado mapa/modelagem.
- Criado utilitário de auditoria Editor que abre cenas sem salvar, inventaria componentes/referências/material e captura câmera temporária. Criado inventário Python independente de bibliotecas externas.
- Conservadas cópias oficiais dos 20 Markdown em Planning, relatórios e evidências. Não houve alteração intencional de cenas, gameplay, Player Settings, loaders, pacotes ou assets do template.

## Arquivos criados

Relativos à raiz Unity:

- `Assets/_EscapeFaculdade/Editor/ProductionBaselineAudit.cs` e `.meta` gerado pelo Unity.
- `Docs/Production/STATUS.md`, `01_RELATORIO.md`, `REFERENCIAS.md`, `FERRAMENTAS.md`, `MIGRACAO_REVERSIVEL.md`, `TEST_MATRIX.md`.
- `Docs/Production/Planning/`: 20 Markdown oficiais, preservando ordem e fase 16 adiada.
- `Docs/Production/Evidence/`: inventários JSON, hashes, manifesto de referências, verificação de preservação, log de auditoria e PNG monoscópico do protótipo.

Relativo à raiz Git: `Tools/Production/audit_repository.py`.

## Testes e evidências

| Verificação | Resultado |
|---|---|
| ZIP original: integridade e extração | 27 entradas conferidas; SHA-256 registrado em REFERENCIAS.md |
| git bundle verify | Histórico completo, verificação aprovada |
| ZIP baseline × blobs Git | 1472 arquivos aprovados, sem divergência |
| Inventário estático baseline | 1472 arquivos; 6 cenas incluindo amostras; 19 scripts próprios incluindo dois Editor; zero GUIDs meta duplicados |
| Importação inicial | Executada. O utilitário novo usava API obsoleta de SerializedProperty; corrigido para objectReferenceEntityIdValue. O erro pertencia à ferramenta adicionada, não aos scripts originais. Log inicial preservado no backup privado. |
| Importação/compilação + auditoria final | Unity 6000.6.7f1, StandaloneWindows64, Direct3D11, marcador PRODUCTION_BASELINE_AUDIT_COMPLETE e encerramento com retorno 0. O log original está no histórico Git. |
| Captura visual | Evidence/01_prototype_baseline.png, 1280×720, inspecionada: sala graybox, quadro com operações, porta e keypad. Sem certificação de aparência final ou estéreo. |
| Play Mode e dispositivo | NÃO EXECUTADOS; ver matriz |

## Cenas: instâncias efetivamente inspecionadas no Editor

| Cena | GameObjects (inclui prefabs) | Câmeras | Colliders | Scripts ausentes | Referências serializadas nulas com ID retido | Materiais inválidos detectados |
|---|---:|---:|---:|---:|---:|---:|
| BasicScene | 67 | 1 | 2 | 0 | 0 | 0 |
| SampleScene | 681 | 1 | 28 | 0 | 31 | 0 |
| PrototipoInicial | 386 | 1 | 30 | 0 | 8 | 0 |

Referências candidatas são de `UnityEngine.UI.Image` (sprites/materiais) no template herdado; não foram corrigidas sem diagnóstico visual/contextual. O relatório completo lista objetos/propriedades. Zero scripts ausentes não significa todas as referências obrigatórias preenchidas. Material com shader válido não comprova ausência de problemas visuais em cada ângulo/aparelho.

## Matriz existente / integrado / validado / pendente

| Sistema | Existente | Integração observada | Validação real / pendência |
|---|---|---|---|
| Sala inicial/corredor | PrototipoInicial e gerador | Graybox 8×6 m, corredor de 10 m estimados para jogo | Abriu/renderizou; fidelidade aos vídeos ainda não implementada |
| Keypad/porta | Três scripts próprios | Código 4362, 12 botões, métodos Press/Open serializados | Compilação e inspeção; sucesso/erro/repetição em runtime pendentes |
| XR template | Rig com mãos/controladores | OpenXR em Android/Standalone; uma câmera na instância | Importado; não comprova 3DoF/Cardboard |
| Build | EditorBuildSettings | Apenas SampleScene ativa | Não existe APK validado |
| GameManager/cartões/terminal | Scripts em Assets/Scripts | Não presentes no protótipo auditado | Campanha completa pendente |
| Sequência, eventos, áudio e objetivos | Scripts existentes | Integração de campanha não demonstrada | Preservados, sem teste funcional |
| Professor | ProfessorChaseSimple/WaypointMover | Sem professor integrado no protótipo | Sem pathfinding/linha de visão no script direto; fase 13 |
| Arte definitiva | Materiais graybox e template | Não representa faculdade filmada | Fases 04–10 pendentes |

## Ferramentas e limitações

Skills PDF e Documents efetivamente lidas/utilizadas; GitHub MCP, Git, PowerShell, Python empacotado, pypdf/python-docx, PyMuPDF, Pillow, FFmpeg e Unity CLI. Blender MCP consultado, sem conexão e addon desatualizado. Unity MCP não exposto. Detalhes/caminhos em FERRAMENTAS.md.

Avisos de serviços/licenciamento aparecem no log final, mas não impediram compilação/auditoria. Não rotular Console como totalmente limpo. Pastas vazias de CompositionLayers foram recriadas automaticamente pelo importador, sem alteração deliberada de asset. Atualizações automáticas de conteúdo/line endings do Editor foram conferidas via Git; apenas mudanças autorizadas de auditoria devem compor o checkpoint.

## Critérios de qualidade atendidos

Base preservada e recuperável, fontes oficiais identificadas, mídia privada isolada, diagnóstico reproduzível, GUIDs originais conservados, compilação efetivamente executada, captura inspecionada e limitações explícitas. Nenhum resultado de headset, conforto, desempenho ou build foi inventado.

Próxima etapa: Prompt 02, começando pela resolução da cadeia de ferramentas Android, antes de alterar XR e produzir APK HelloCardboard.
