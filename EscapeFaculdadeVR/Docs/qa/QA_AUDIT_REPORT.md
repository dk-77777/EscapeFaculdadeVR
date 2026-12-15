# Auditoria da campanha

## 1.0.0-rc.2 · 15/12/2026

A revisão das capturas e do jogo encontrou [cinco problemas](BUG_TRACKER.md), um P1 e quatro P2. Os cinco foram corrigidos e passaram pelas verificações do Editor. Nenhum P0 observado nos percursos testados. A aprovação em Cardboard segue pendente.

| Escopo | Resultado |
|---|---|
| Campanha, repetição e pausa | PASS em [28 testes](TEST_RESULTS.md), incluindo os dois perfis de mira e a espera de 60 segundos após cada cartão. Sem retorno da patrulha ou duplicação de controles. |
| Cena e arte | PASS na [auditoria](evidence/VR2Scene.json) e na [revisão visual](VISUAL_REVIEW.md). A planta continua com 16 destinos. O professor aparece na abertura e nos áudios. |
| Desempenho no Editor | PASS no [percurso e estresse](PERFORMANCE_REPORT.md). Os contadores de desenho não produziram medidas úteis. |
| Pacote de avaliação | PASS no [build Android](../Production/Evidence/entrega-1.0.0-rc.2-build.json), zero erros, 350 avisos, incluindo 346 linhas de aviso de shader no log, sobretudo Sentis. A [validação XR](../Production/Evidence/entrega-1.0.0-rc.2-validacao-xr.json) indica Cardboard, uma câmera e um ouvinte. Aviso sobre a amostra de mãos fora da campanha. |
| Android físico | BLOCKED. Nenhum dispositivo listado pelo ADB. Instalação, atualização, duas lentes, leitura sob a lanterna, giroscópio, conforto, áudio e aquecimento no aparelho continuam NOT TESTED nesta candidata. |

O [APK local](evidence/VR2Final-apk.json) usa o código 18 e o mesmo certificado de desenvolvimento e permissões da RC1. AAPT, assinatura v2, zipalign, CRC e SHA-256 da cópia conferidos. O APK fica separado do ZIP. Sem publicação remota.

### Como reproduzir no visor

1. Termine o laboratório e observe a base da lixeira ao passar pelo corredor.
2. Olhe para cada capa, desvie e pause. Confira se as quatro cores permanecem. Acerte Java e erre a próxima posição. Teste Desfazer e conclua a sequência indicada.
3. Recolha BIB e siga até o escritório. Digite 430 e depois 403, confirmando cada tentativa em OK. Confira a indicação à esquerda e mire em 03. Pegue PROF e siga ao leitor do hall.

## Beta.8 · 14 de dezembro de 2026

A reaplicação do Prompt Master V2 encontrou cinco problemas, um P1, três P2 e um P3. Os cinco foram corrigidos no Editor. Nenhum P0 foi observado nos caminhos testados. Os [casos reproduzidos](BUG_TRACKER.md) têm [registro de alterações](CHANGELOG_QA.md).

| Área | Estado | Evidência |
|---|---|---|
| Gameplay e VR simulado | PASS | [22 testes](evidence/qa8-integral.xml). Inclui início, quatro enigmas, três credenciais, patrulha ativa, vitória e reinício só pelo olhar. |
| Pausa e estresse | PASS | [Regressões](evidence/qa8-foco.xml). Cinquenta ciclos por retículo, 120 ações com semente fixa e 100 pares de pausa e retomada por código. A duplicação de balões não reapareceu no Editor. |
| Interface final | PASS | [Dois testes depois do ajuste](evidence/qa8-saida.xml) e [revisão de capturas](VISUAL_REVIEW.md). |
| Integridade da cena | PASS | [7.736 objetos, 389 colisores e uma câmera](evidence/qa8-scene.json). A ferramenta não registrou scripts ausentes, referências quebradas ou materiais inválidos. |
| Custo de navegação | PASS | [Medições locais](PERFORMANCE_REPORT.md) de atualização dos marcadores e da interface. |
| Pacote Android | PASS | [Build final](../Production/Evidence/entrega-1.0.0-beta.8-build.json) e [configuração XR](../Production/Evidence/entrega-1.0.0-beta.8-validacao-xr.json). Código 9, ARMv7 e ARM64, API mínima 26. |
| Android e Cardboard físicos | BLOCKED | Sem dispositivo listado no ADB. Conferir visão nos dois olhos, sensores, leitura do cartão e volume dos efeitos. |
| Sessão prolongada e desempenho gráfico móvel | NOT TESTED | Ainda faltam dados de FPS, GPU, chamadas de desenho, temperatura, memória e conforto no aparelho. |

Ferramentas utilizadas incluem Unity 6000.6.7f1, Unity Test Framework, NUnit, Profiler, PowerShell e as skills unity-game-testing e caveman. O teste orienta a câmera pelo Editor. Consulte os [resultados detalhados](TEST_RESULTS.md) e o [mapa dos sistemas](QA_STATE.md).

O build incremental final registrou 0 erros e 4 avisos. A compilação anterior registrou 351 avisos, incluindo 320 de ConvGeneric. A diferença de contagem não representa 347 correções. A validação XR sinalizou a amostra de mãos. A assinatura v2, o alinhamento de 4 bytes e a integridade do APK passaram. A inspeção encontrou as duas bibliotecas do Cardboard, os 17 áudios da beta.7, a textura Professor_Mint_Base e as instruções de DEL.

Arquivo `EscapeFaculdadeVR-1.0.0-beta.8.apk` de 89.339.775 bytes. SHA-256 `fe2b053d122343692ee48b256cbe01e7cf80e534144e4250df47cce133f95d64`.

## Histórico da beta.2

Foram corrigidos três problemas. A confirmação descartava toques distintos durante 350 ms. A legenda interrompida voltava depois da pausa. O teclado ocultava controles de pausa e reinício no laboratório. O novo posicionamento testa as linhas de visão desde a câmera. [Reprodução e causas](BUG_TRACKER.md)

Os 15 testes de Play Mode passaram. O teste de navegação percorreu os 16 nós. A suíte também confirmou os quatro enigmas, os três cartões, vitória, derrota, reinício, pausa durante abertura de porta e 50 ciclos no mesmo local. [Resultados](TEST_RESULTS.md)

A auditoria técnica da cena encontrou 1 câmera, 388 colisores e zero scripts ausentes, referências ausentes ou materiais inválidos no escopo da ferramenta. [Auditoria da cena](evidence/qa_editor_audit.json)

As comparações visuais da pausa, dos menus e dos ambientes foram feitas no Editor. A medição de navegação também é local. Estéreo, legibilidade, conforto, acionamento e desempenho em Android/Cardboard exigem um aparelho conectado. [Revisão visual](VISUAL_REVIEW.md) · [Métricas](PERFORMANCE_REPORT.md)
