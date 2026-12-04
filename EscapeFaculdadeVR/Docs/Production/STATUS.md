# Estado de produção

Atualizado em 2026-12-04 (America/Sao_Paulo).

Fonte oficial: `Planning/00_LEIA_PRIMEIRO.md`, regras globais e prompts numéricos. Mídia acadêmica privada fora do Git; ver REFERENCIAS.md. Base existente recuperada do GitHub, não recriada.

| Etapa | Estado | Evidência / condição |
|---|---|---|
| 01 — Auditoria e backup | VALIDADO EDITOR no escopo de auditoria | Backup completo verificado; 1472 arquivos conferidos; Unity 6000.6.7f1 importou/compilou e executou auditoria com retorno 0; três cenas inspecionadas; captura gerada. Não comprova gameplay ou headset. |
| 02 — Android/Cardboard | VALIDADO EDITOR e APK gerado | Protótipo real, 95.570.602 bytes, ARMv7+ARM64, build Succeeded com zero erros; uma câmera/listener ativos, Project Validation sem erros e captura inspecionada. Sem validação em aparelho. |
| 03 — Retículo/teleporte/porta/cartão | VALIDADO EDITOR e APK gerado | Quatro testes Play Mode aprovados, capturas inspecionadas, APK ARMv7+ARM64 com zero erros e assinatura verificada. Dispositivo não testado. |
| 04–15 | PENDENTE | Dependem da vertical slice e dos gates anteriores. |
| 16 — Professor definitivo | ADIADO | Fora do escopo; apenas proxy futuro. |

## Continuidade

Raiz Git: `C:/Users/ohtas/Documents/ChatGPT/EscapeFaculdadeVR`.
Raiz Unity: subpasta `EscapeFaculdadeVR/`.
Branch local: `codex/auditoria-backup-20261204`.
Commit inicial: `4edb9cb59768f4ca5792c16b365cc44fa27cbf1e`.
Backup: `C:/Users/ohtas/Documents/ChatGPT/EscapeFaculdadeVR_Backups/20261204_prompt01/`.

Consultar 01_RELATORIO.md, TEST_MATRIX.md, MIGRACAO_REVERSIVEL.md e FERRAMENTAS.md antes de retomar. Manter originais, história, enigmas e GUIDs. Não avançar a mapa/modelagem sem base Cardboard operacional.

Pendências herdadas: referências de UI do template (8 no rig inativo do protótipo, 31 na SampleScene) e avisos de serviços/licenciamento. A vertical slice passou em Play Mode na etapa 03; campanha completa, dispositivo e desempenho ainda não validados. Não generalizar o resultado da slice ao jogo completo.
