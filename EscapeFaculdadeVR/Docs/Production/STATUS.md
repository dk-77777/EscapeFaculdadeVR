# Estado de produção

Atualizado em 2026-12-04 (America/Sao_Paulo).

Fonte oficial: `Planning/00_LEIA_PRIMEIRO.md`, regras globais e prompts numéricos. Mídia acadêmica privada fora do Git; ver REFERENCIAS.md. Base existente recuperada do GitHub, não recriada.

| Etapa | Estado | Evidência / condição |
|---|---|---|
| 01 — Auditoria e backup | VALIDADO EDITOR no escopo de auditoria | Backup completo verificado; 1472 arquivos conferidos; Unity 6000.6.7f1 importou/compilou e executou auditoria com retorno 0; três cenas inspecionadas; captura gerada. Não comprova gameplay ou headset. |
| 02 — Android/Cardboard | VALIDADO EDITOR e APK gerado | Protótipo real, 95.570.602 bytes, ARMv7+ARM64, build Succeeded com zero erros; uma câmera/listener ativos, Project Validation sem erros e captura inspecionada. Sem validação em aparelho. |
| 03 — Retículo/teleporte/porta/cartão | VALIDADO EDITOR e APK gerado | Quatro testes Play Mode aprovados, capturas inspecionadas, APK ARMv7+ARM64 com zero erros e assinatura verificada. Dispositivo não testado. |
| 04 — Referências e graybox | VALIDADO EDITOR | Catálogo privado, planta conceitual, sete áreas e 16 nós; cinco testes Play Mode aprovados; auditoria sem referências/scripts/materiais inválidos. Sem teste de dispositivo. |
| 05 — Arquitetura modular | VALIDADO EDITOR | 16 prefabs + calibração, fonte Blender, FBX com escala/eixos/UV/triângulos conferidos; piloto real e comparação privada; cinco testes aprovados. Materiais provisórios. |
| 06 — Mobiliário e props | VALIDADO EDITOR | 25 modelos, 26 prefabs e piloto mobiliado. Kit de refeitório revisado em montagem temporária. Cinco testes aprovados. |
| 07 — Texturas e materiais | VALIDADO EDITOR | 19 mapas originais e 22 materiais, vidro com collider, comparação privada e cinco testes aprovados. Estimativa ETC2 de 12,3 MiB com mipmaps. |
| 08 — Mapa completo | VALIDADO EDITOR | Game.unity com sete áreas, pátio e navegação aprovada em cinco testes. Colisores, destinos e capturas conferidos. Progressão dos cartões ainda provisória. |
| 09 — Gameplay da campanha | VALIDADO EDITOR | Quatro enigmas, três cartões distintos, terminal, vitória e reinício, com sete testes aprovados. Derrota testada sem IA. |
| 10 — Iluminação | VALIDADO EDITOR | Três lightmaps, estados normal/suspense/alerta, controle de conforto, comparação visual e oito testes aprovados. |
| 11 — Interface e narrativa | VALIDADO EDITOR | Menu inicial, controles, opções, pausa e reinício por retículo. Nove testes aprovados e revisão direcionada de pausa aprovada. |
| 12 — Áudio e efeitos | VALIDADO EDITOR | 20 clipes originais, troca de ambiente, trilha por estado, volume persistente e leitores auditados em dez testes Play Mode. Áudio físico pendente. |
| 13 — Professor provisório | VALIDADO EDITOR | Patrulha, alerta, perseguição, salas seguras e retorno, com 12 testes Play Mode aprovados. Balanceamento físico pendente. |
| 14 — Otimização e QA | VALIDADO EDITOR e APK de QA gerado | 12 testes aprovados após correção de legenda, benchmark local, dupla ABI e assinatura verificada. QA físico NÃO VALIDADO. |
| 15 — Entrega | PENDENTE | Próxima: APK beta da campanha com a correção de legenda e documentação de entrega. |
| 16 — Professor definitivo | ADIADO | Fora do escopo; apenas proxy futuro. |

## Continuidade

Raiz Git: `C:/Users/ohtas/Documents/ChatGPT/EscapeFaculdadeVR`.
Raiz Unity: subpasta `EscapeFaculdadeVR/`.
Branch local: `codex/auditoria-backup-20261204`.
Commit inicial: `4edb9cb59768f4ca5792c16b365cc44fa27cbf1e`.
Backup: `C:/Users/ohtas/Documents/ChatGPT/EscapeFaculdadeVR_Backups/20261204_prompt01/`.

Consultar os relatórios 01–05, TEST_MATRIX.md, MIGRACAO_REVERSIVEL.md e FERRAMENTAS.md antes de retomar. Manter originais, história, enigmas e GUIDs. Base Cardboard operacional no Editor e APK; modelo de smartphone não definido por decisão do usuário. Prosseguir no Editor com compatibilidade ampla e sem alegar validação física.

Pendências herdadas: referências de UI do template (8 no rig inativo do protótipo, 31 na SampleScene) e avisos de serviços/licenciamento. A vertical slice passou em Play Mode na etapa 03; campanha completa, dispositivo e desempenho ainda não validados. Não generalizar o resultado da slice ao jogo completo.
