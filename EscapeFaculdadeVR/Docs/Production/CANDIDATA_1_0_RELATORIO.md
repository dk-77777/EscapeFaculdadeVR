# 1.0.0-rc.1 · EscapeFaculdadeVR

CANDIDATA LOCAL. VALIDADO EDITOR em 28 testes. APK gerado e verificado, versão 1.0.0-rc.1, código 17. Aprovação no Android PENDENTE.

A campanha usa a planta de 16 pontos e não inclui perseguição ou professor 3D. Em Opções, Padrão ou Econômico regulam partículas da lanterna, reflexo do monitor, iluminação de saída e descarte de detalhes a mais de seis metros. CampusMenus, ClassroomOpening, CampusDetails, CampusAtmosphere, TerminalReaderFeedback e CampaignPlayModeTests. README, README_ENTREGA, CHANGELOG, CREDITOS e pack_candidate.py acompanham a versão. A fonte técnica do código é c4ef6d3. Os três ajustes locais preexistentes do Unity foram preservados fora dos commits.

## Rastreabilidade

| Etapa | Revisão local | Evidência em Docs/qa/evidence |
| --- | --- | --- |
| [Beta.11](BETA_11_RELATORIO.md) | a0efcdf | VR11A e VR11B |
| [Beta.12](BETA_12_RELATORIO.md) | 81a3b64 | VR12A |
| [Beta.13](BETA_13_RELATORIO.md) | ae8015a | VR13A |
| [Beta.14](BETA_14_RELATORIO.md) | 5c30ee6 | VR14A e VR14B |
| [Beta.15](BETA_15_RELATORIO.md) | de0be55 | VR15B |
| Candidata | c4ef6d3 | VR1RC1, VR1Fix e VR1Final |

As skills usadas no ciclo foram unity-game-testing, impeccable, writing-for-agents e humanizer. Unity em lote com Test Framework e ProfilerRecorder, Blender 5.2 com bpy, Python e NumPy para áudio e verificações locais. Sem publicação. Não há medição de créditos.

## Android

O [build](Evidence/entrega-1.0.0-rc.1-build.json) teve zero erros e 350 avisos, concentrados em shaders de inferência ConvGeneric e Sentis e uma diretiva obsoleta de texto. [XR](Evidence/entrega-1.0.0-rc.1-validacao-xr.json) confirmou somente Game.unity na compilação, Cardboard, uma câmera e um ouvinte. Aviso de amostra de mãos fora da campanha. A ausência de runtime OpenXR desktop não impediu as simulações em tela. O [APK](../qa/evidence/VR1Final-apk.json) tem 88.437.501 bytes. AAPT confirmou com.escapefaculdadevr.prototype, SDK mínimo 26 e alvo 36, ARMv7 e ARM64. Assinatura de avaliação v2 pelo apksigner, mesmo certificado e permissões da beta.10, zipalign -c 4, CRC e hash da cópia em Downloads conferidos.

SHA-256 do APK `a0af825b63f9198ed1bcbfb4c5bb418f12ba90b7354798f85f1ec5208375c3db`.

## Limites

A suíte cria várias partidas. Sua duração total não mede aquecimento em sessão contínua. Sem visor nem teste de instalação. PENDENTE a sessão de 15 minutos e telemetria CPU, GPU, resolução, taxa de atualização e temperatura em celulares de capacidades diferentes. Desenhos e triângulos do ProfilerRecorder zeraram no Editor em lote e não servem como medidas. Falta validar com jogador que não conhece as respostas. A tela de opções foi revisada pela câmera do menu, pois uma das câmeras auxiliares ficou fora do eixo.

## Verificações

Primeira rodada VR1RC1, 27/28. A oferta de ajuda ocupava a legenda imediatamente depois da fala. Corrigi o intervalo e suspendi a dica durante a digitação. VR1Fix passou 1/1 incluindo exibição e expiração da dica. VR1Final.xml passou 28/28 em 1.063,18 s. Partidas por olhar, com e sem refeitório, erros, 50 pausas, três finais, 60 s parado depois de cada cartão sem patrulha. Registro de 261 quadros na RTX 3050 do Editor, média 5,70 ms, p95 6,61 ms, 947 MiB alocados no Unity. As capturas VR1Final são do Editor. APK verificado por ferramentas do SDK, nenhum dispositivo ADB.

Próxima etapa — Testar instalação limpa e atualização, giroscópio, dois olhos, áudio em fones e alto-falante, recentralização, segundo plano, conforto, persistência do recorde e fuga completa sem toque no Cardboard. Só então avaliar a aprovação como 1.0.

**Verificação posterior do ZIP** · A cópia de 9722105 contém 1.566 arquivos. CRC, extração limpa e SHA-256 individuais conferidos. O Unity 6000.6.7f1 importou o projeto extraído e passou no teste de campanha com erro, cartões, fuga e retorno ao menu, 1/1 em 35,43 s. VRZip.xml e VRZip.json registram o resultado. O log indica OpenXR desktop ausente e mensagens de socket UnwrapCL no encerramento. O processo terminou com código 0. SHA-256 do ZIP `4abe276d682c60292bf8f9670383df83ef817039e835bf388b0c27b79b686fca`.
