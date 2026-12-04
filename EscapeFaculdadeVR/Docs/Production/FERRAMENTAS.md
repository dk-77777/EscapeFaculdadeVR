# Ferramentas, skills e limites reais

Inventário em 2026-12-04. Ferramentas disponíveis não significam conectividade validada.

Atualização na etapa 02: os componentes ausentes foram instalados com sucesso pelo CLI do Unity Hub, sem trocar o Editor. Verificados Java Temurin 17.0.18+8, NDK r27c (27.2.12479018), plataformas SDK 34/36/37.0 e ADB operacional. `adb devices -l` retornou lista vazia. A ausência registrada na tabela abaixo corresponde ao início da auditoria, não ao estado após a instalação.

| Recurso | Capacidade e resultado | Etapas |
|---|---|---|
| Git  / GitHub MCP | Repositório existente localizado pelo conector; fetch real por Git. Branch local `codex/auditoria-backup-20261204`. Sem push automático conforme Planning/00_LEIA_PRIMEIRO.md. | Todas |
| Unity Editor CLI | `C:/Program Files/Unity/Hub/Editor/6000.6.7f1/Editor/Unity.exe`; importação e auditoria batch executadas, resultados em Evidence e relatório. | 01 e seguintes |
| Unity MCP | Nenhuma ferramenta Unity exposta nesta sessão. Alternativa real: Editor script + CLI. | Conforme necessidade |
| Unity Hub | Instalado em `C:/Program Files/Unity Hub/`. Android Build Support existe, SDK/NDK/OpenJDK não presentes nos caminhos padrão; modules.json os lista como não selecionados. | 01–02 |
| Blender MCP | get_addon_status executado: sem conexão em localhost:9876; addon em disco desatualizado, protocolo esperado 17. Nenhuma cena modificada. | Modelagem 05–07; não necessária em 01 |
| Blender CLI | Executável em `C:/Program Files/Blender Foundation/Blender 5.2/blender.exe`. Pode substituir MCP com bpy quando chegar a modelagem. | 05–07 |
| FFmpeg | 9.0.2 em pasta privada tools/imageio_ffmpeg/binaries; decodificação e frames locais. ffprobe não localizado. Metadados lidos com FFmpeg. | Referências, 04 |
| Python / Pillow / pypdf / python-docx / PyMuPDF | Runtime empacotado Codex 26.1204.10027. Extração de conteúdo acadêmico, hashes e revisão visual. Dependências adicionais isoladas fora do repositório. | 01 e referências |
| PowerShell / execução local / apply_patch | Inventário, backups e escrita verificável. Sem exclusões destrutivas. | Todas |

## Skills efetivamente utilizadas

- `pdf:pdf`: `C:/Users/ohtas/.codex/plugins/cache/openai-primary-runtime/pdf/26.1204.10027/skills/pdf/SKILL.md`. Extração integral dos dois PDFs e inspeção visual de páginas relevantes renderizadas. Caminho 26.1130.11929 do catálogo estava desatualizado; instalação atual localizada antes de usar.
- `documents:documents`: `C:/Users/ohtas/.codex/plugins/cache/openai-primary-runtime/documents/26.1204.10027/skills/documents/SKILL.md`, mais `tasks/read_review.md`. Leitura dos quatro DOCX (duas aulas e dois guias do repositório), incluindo tabelas. Nenhum DOCX editado ou entregue.

## Skills catalogadas para etapas futuras

UI: impeccable, emil-design-eng e frontend-design, sob `C:/Users/ohtas/.agents/skills/` ou `C:/Users/ohtas/.codex/skills/` conforme catálogo, a selecionar/ler apenas na etapa de interface. Não foram utilizadas para afirmar uma revisão do jogo que ainda não ocorreu. A skill brainhot-3d-efficient-production restringe-se a BrainHot/Roblox e não se aplica a este projeto. imagegen não é necessário para auditoria nem substitui os vídeos oficiais. Não há skill Unity/C#/VR específica listada. Não instalar skills indiscriminadamente.

## Como repetir a auditoria

Na raiz Git, executar `Tools/Production/audit_repository.py` com Python 3. Ele gera inventário estático e hashes; não testa runtime.

Na raiz Unity, executar o Editor com `-batchmode -quit -projectPath <raiz-Unity> -executeMethod EscapeFaculdade.EditorTools.ProductionBaselineAudit.Run -logFile <log-local>`. Sem `-nographics` para permitir captura. O utilitário abre as três cenas sem salvá-las, registra componentes/referências/material e tenta capturar o protótipo com câmera temporária. Captura monoscópica não valida estéreo nem conforto no aparelho. A lista de métodos de eventos é inventário, não prova de execução dos listeners.

## Uso durante a produção e a entrega

- Blender CLI com bpy produziu os kits de arquitetura e mobiliário. Python gerou as texturas PBR e, com NumPy, o áudio original. Os assets foram importados, integrados e revisados no Unity.
- Impeccable orientou a interface da etapa 11. O Unity Test Framework verificou o fluxo por retículo e as regressões. As capturas de Play Mode mostram a saída monoscópica do Editor.
- A avaliação do ECC, apoiada pela descoberta de skills existentes, orientou os checkpoints e a comparação controlada da etapa 14. O [registro das práticas adotadas](WORKFLOW_ECONOMIA.md) identifica as recomendações usadas e a lacuna de medição de créditos.
- Unity CLI, ADB, aapt e apksigner foram usados para compilar e verificar os APKs. O ADB não listou smartphone durante as verificações. Blender e Unity MCP só seriam necessários para operações interativas compatíveis com cada etapa.

## Atualizações das etapas 02–05

Os módulos Android SDK/NDK/OpenJDK ausentes no inventário inicial foram instalados pelo Unity Hub na etapa 02 e usados nos APKs reais. Ver 02_RELATORIO.md; não continuam ausentes. `adb` não encontrou aparelho conectado; o usuário definiu compatibilidade ampla sem smartphone obrigatório.

Etapa 05: Blender CLI efetivamente executado, versão 5.2.2 LTS; bpy para malhas, bevel, UV, FBX e render Cycles neutro. Unity CLI importou/exportou prefabs e mediu eixos/escala/UV/triângulos. Unity MCP continua não exposto e Blender MCP estava sem conexão; nenhuma operação de modelagem foi atribuída a esses MCPs. Skill BrainHot permanece inaplicável por sua restrição a outro projeto. Não há skill genérica de modelagem Unity/VR no catálogo; não foram instaladas skills indiscriminadamente.
