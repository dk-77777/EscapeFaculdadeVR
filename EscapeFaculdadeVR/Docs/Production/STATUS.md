# Estado de produção

## [1.0.0-rc.2](../qa/QA_AUDIT_REPORT.md) · 15/12/2026

Candidata local para Android, código 18. As 28 verificações do Editor passaram. Falta aprovar em Cardboard a legibilidade das capas e do puxador, a orientação da lixeira, a instalação e o desempenho durante a partida.

## [1.0.0-rc.1](CANDIDATA_1_0_RELATORIO.md) · 15/12/2026

**Verificação posterior do ZIP** · A cópia de 9722105 contém 1.566 arquivos. CRC, extração limpa e SHA-256 individuais conferidos. O Unity 6000.6.7f1 importou o projeto extraído e passou no teste de campanha com erro, cartões, fuga e retorno ao menu, 1/1 em 35,43 s. VRZip.xml e VRZip.json registram o resultado. O log indica OpenXR desktop ausente e mensagens de socket UnwrapCL no encerramento. O processo terminou com código 0. SHA-256 do ZIP `4abe276d682c60292bf8f9670383df83ef817039e835bf388b0c27b79b686fca`.

CANDIDATA LOCAL. VALIDADO EDITOR em 28 testes. APK gerado e verificado, versão 1.0.0-rc.1, código 17. Aprovação no Android PENDENTE. Testar instalação limpa e atualização, giroscópio, dois olhos, áudio em fones e alto-falante, recentralização, segundo plano, conforto, persistência do recorde e fuga completa sem toque no Cardboard. Só então avaliar a aprovação como 1.0.

## [Beta.15](BETA_15_RELATORIO.md) · 15/12/2026

VALIDADO EDITOR. O final espera a gravação, escurece e mostra os dois desenvolvedores, tempo, erros e recorde por perfil. 1.0.0-rc.1 e QA da campanha completa.

## [Beta.14](BETA_14_RELATORIO.md) · 15/12/2026

VALIDADO EDITOR. Mantidos 4362 e 403. Laboratório e biblioteca agora exigem ações físicas pelo olhar. Beta.15, abertura e desfecho.

## [Beta.13](BETA_13_RELATORIO.md) · 15/12/2026

VALIDADO EDITOR nos trajetos, na campanha e na revisão comparativa dos sete ambientes. Beta.14, atividades de ADS.

## [Beta.12](BETA_12_RELATORIO.md) · 15/12/2026

VALIDADO EDITOR nos sete testes. Abertura, rádio e interfones usam as gravações de Gustavo com ambiente incorporado e trava em fonte separada. Beta.13, ambientes. PENDENTE som em fones e alto-falante físico, estéreo e desempenho no celular.

## [Beta.11](BETA_11_RELATORIO.md) · 15/12/2026

VALIDADO EDITOR. A mira padrão usa 1,2 s em dígitos e DEL, 1,5 s em objetos, OK e TP, 2 s na fuga, 2,5 s na pausa e 3 s no menu. A opção clássica conserva 3 s. Beta.12, voz e ambiente. PENDENTE no visor físico, inclusive conforto e atualização com preferências salvas.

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
| 15 — Entrega | APK BETA GERADO E VERIFICADO | `1.0.0-beta.1`, ARMv7 e ARM64, assinatura de debug e pacote local conferidos. Execução em aparelho NÃO VALIDADA. |
| 16 — Professor definitivo | ADIADO | A versão de entrega integra apenas o professor provisório. |

## Continuidade

Raiz Git: `C:/Users/ohtas/Documents/ChatGPT/EscapeFaculdadeVR`.
Raiz Unity: subpasta `EscapeFaculdadeVR/`.
Branch local: `codex/auditoria-backup-20261204`.
Commit inicial: `4edb9cb59768f4ca5792c16b365cc44fa27cbf1e`.
Backup: `C:/Users/ohtas/Documents/ChatGPT/EscapeFaculdadeVR_Backups/20261204_prompt01/`.

Consultar os relatórios 01–15, TEST_MATRIX.md, MIGRACAO_REVERSIVEL.md e FERRAMENTAS.md antes de retomar. O APK beta e as instruções de instalação estão no [manual de entrega](../../README_ENTREGA.md). A campanha e o professor provisório foram testados em Play Mode. O próximo marco é executar a matriz no aparelho Android e visor disponíveis, sem fixar um modelo único.

O protótipo e a SampleScene preservados têm referências antigas do template. A lista Android da campanha contém apenas `Game.unity`. Os avisos de serviços, licenciamento e amostra XR Hands constam dos relatórios. O desempenho no smartphone permanece sem medição.
