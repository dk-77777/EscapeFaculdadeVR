# Etapa 14 — Otimização e QA Android

## Alteração

A atualização dos destinos de teleporte reutiliza as listas de renderizadores e colisores. A consulta percorre a hierarquia atual e inclui os filhos inativos, como antes. A troca de nó, a pausa e as mudanças das portas continuam atualizando os destinos. O contato de saída do retículo conserva o mesmo objeto receptor.

O benchmark do Unity abre a mesma `Game.unity` e alterna `start` e `painel` 400 vezes por amostra, após aquecimento, em sete amostras. Mede CPU local do caminho de atualização, sem renderização, ações do retículo ou sensores. Os JSONs incluem contagem de nós, renderizadores ativos no Editor, fontes e clipes e três lightmaps. O contador de alocações retornou zero já no baseline. Ele não sustenta uma comparação de bytes alocados neste ambiente. Os bytes atribuídos aos objetos AudioClip no Editor não representam buffers ou decodificação do Android.

A mediana passou de 5,5908 ms para 5,1859 ms por 400 alternâncias, cerca de 7,2% na rotina medida. As duas sessões usaram Direct3D11 no Editor. A série depois da alteração inclui uma amostra de 7,484 ms, acima da faixa da série original. [Antes](Evidence/14_navigation_before.json) · [Depois](Evidence/14_navigation_after.json)

## APK de QA

`Builds/Android/EscapeFaculdadeVR-QA.apk` foi gerado em modo Development, com 113.668.099 bytes e zero erros. O relatório contou 351 avisos de compilação, o mesmo total do build da vertical slice. O Unity também registrou depreciações de APIs de Editor e avisos do pacote de cobertura. A assinatura de debug v2 foi verificada pelo apksigner.

A inspeção do arquivo confirmou SDK mínimo 26, SDK-alvo 36, Activity do Unity, Cardboard e IL2CPP em `arm64-v8a` e `armeabi-v7a`. A busca pelas entradas do ZIP interno não encontrou vídeos, DOCX, PDFs, chaves ou arquivos de planejamento privado. O relatório de assets indicou 80,7 MiB de dados de usuário antes da compressão, com 49,7 MiB em meshes, 15,5 MiB em texturas e 154 KiB em áudio. Esses números descrevem dados do build. [Resultado](Evidence/14_build_result.json) · [Manifesto e SHA-256](Evidence/14_apk_manifest.json) · [Assinatura](Evidence/14_apk_signature.txt)

A revisão visual do percurso rápido encontrou a legenda do primeiro cartão sobre a placa de confirmar a fuga. A interface agora encerra a legenda ao coletar o segundo cartão e ao entrar no resultado. O APK de QA foi gerado antes desse ajuste de legenda. O ajuste será incluído no APK de entrega.

As duas execuções completas da suíte Play Mode passaram, antes e após a correção de legenda. A segunda registrou 12 testes aprovados, com a legenda presente no primeiro cartão e removida após o segundo. A [captura da saída](Evidence/14_exit_open.png) confirma a placa legível. [Play Mode após a correção](Evidence/14_playmode_results.xml)

## Dispositivo

O alvo é a maior variedade possível de smartphones compatíveis com Cardboard, sem um modelo fixado. O ADB não listou aparelhos. A auditoria de Android verificou um loader Cardboard e um único par câmera/listener; o loader OpenXR permanece no perfil Standalone. O aviso XR Hands é de uma amostra fora da lista de cenas da campanha.

Para validar em aparelho, registrar modelo, versão do Android, tipo de visor, método de acionamento e taxa de atualização. Instalar o APK, configurar o visor e conferir estéreo, rastreio de cabeça e botão. Testar do tutorial até a saída, incluindo código errado, todos os enigmas, pausa, três cartões, derrota, reinício e volume com fones e alto-falante. Repetir com rede desligada após a configuração inicial do visor. Usar a compilação QA para capturar frame time CPU/GPU, memória, draw calls, áudio, carregamento e estabilidade térmica no percurso. Realizar uma sessão com novo jogador e registrar conforto e duração. Esses casos permanecem como **NÃO VALIDADO** na matriz.
