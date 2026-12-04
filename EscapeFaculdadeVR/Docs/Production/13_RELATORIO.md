# Etapa 13 — Professor provisório

`Game.unity` usa o prefab `ProfessorProvisorio.prefab`, uma cápsula azul com marcador âmbar. O filho `ModeloSubstituivel` isola a representação visual. A cápsula não bloqueia o jogador, os retículos ou destinos de teleporte. O controle legado continua disponível às cenas que o utilizavam.

`CampusProfessor.cs` inicia a patrulha após a coleta do primeiro cartão. O agente passa por patrulha, alerta, perseguição e retorno. A visão verifica até 7,5 m e usa os colisores da arquitetura. O deslocamento percorre cinco segmentos entre a entrada e o hall, com varredura de cápsula contra obstáculos. As salas laterais e a sala inicial permanecem seguras. O hall fica protegido na confirmação da saída com os três cartões.

O aviso sonoro e visual antecede a perseguição em 1,8 s. O jogador tem 3,5 s de tolerância a cada teleporte e 5 s após a primeira coleta. A patrulha move a 0,9 m/s e a perseguição a 1,55 m/s. A captura requer linha de visão e distância de até 0,88 m. Pausa congela a patrulha. Vitória ou derrota encerram a IA. O reinício recarrega o estado inativo.

Os dois passos sintetizados na etapa 12 tocam alternadamente a cada 0,64 m de movimento. Uma oscilação de 1,8 cm no filho visual indica a marcha, sem mover a câmera nem adicionar esqueleto. O aspecto definitivo e quaisquer semelhanças pessoais ficam fora deste marco.

O Unity 6000.6.7f1 criou e vinculou o prefab, verificou os cinco segmentos com os colliders reais e registrou 7.504 objetos, uma câmera, 388 colisores e zero scripts ausentes na [auditoria](Evidence/13_editor_audit.json). O proxy usa primitivas do próprio Unity. Nenhum pacote adicional foi instalado.

Os [12 testes de Play Mode](Evidence/13_playmode_results.xml) passaram, com saída 0. Foram verificados o primeiro cartão, a espera após teleporte, pausa, entrada em sala segura, retorno à patrulha, captura, vitória e reinício. O teste de linha de visão verificou a porta final fechada e aberta e um obstáculo inserido em execução. A [captura de alerta](Evidence/13_professor_proxy_alert.png) foi revisada. O balanceamento permanece por verificar com headset e participantes.

Próxima etapa: medir o custo da navegação, otimizar o gargalo comprovado e gerar o APK de QA.
