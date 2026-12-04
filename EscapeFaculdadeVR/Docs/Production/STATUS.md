# Estado de produção

Atualizado em 2026-12-04 (America/Sao_Paulo).

Fonte oficial: `Planning/00_LEIA_PRIMEIRO.md`, regras globais e prompts numéricos. Mídia acadêmica privada fora do Git; ver REFERENCIAS.md. Base existente recuperada do GitHub, não recriada.

| Etapa | Estado | Evidência / condição |
|---|---|---|
| 01 — Auditoria e backup | VALIDADO EDITOR no escopo de auditoria | Backup completo verificado; 1472 arquivos conferidos; Unity 6000.6.7f1 importou/compilou e executou auditoria com retorno 0; três cenas inspecionadas; captura gerada. Não comprova gameplay ou headset. |
| 02 — Android/Cardboard | IMPLEMENTADO apenas diagnóstico inicial; gate PENDENTE | Cardboard ausente; SDK/NDK/OpenJDK padrão ausentes. Verificação de ambiente em andamento. Nenhum loader/pacote alterado. |
| 03–15 | PENDENTE | Dependem do APK mínimo e dos gates anteriores. |
| 16 — Professor definitivo | ADIADO | Fora do escopo; apenas proxy futuro. |

## Continuidade

Raiz Git: `C:/Users/ohtas/Documents/ChatGPT/EscapeFaculdadeVR`.
Raiz Unity: subpasta `EscapeFaculdadeVR/`.
Branch local: `codex/auditoria-backup-20261204`.
Commit inicial: `4edb9cb59768f4ca5792c16b365cc44fa27cbf1e`.
Backup: `C:/Users/ohtas/Documents/ChatGPT/EscapeFaculdadeVR_Backups/20261204_prompt01/`.

Consultar 01_RELATORIO.md, TEST_MATRIX.md, MIGRACAO_REVERSIVEL.md e FERRAMENTAS.md antes de retomar. Manter originais, história, enigmas e GUIDs. Não avançar a mapa/modelagem sem base Cardboard operacional.

Pendências herdadas: referências de UI do template detectadas pela auditoria (8 no protótipo, 31 na SampleScene), avisos de serviços/licenciamento no log, validação Play Mode/dispositivo e desempenho. Nenhuma dessas pendências foi marcada como teste aprovado.
