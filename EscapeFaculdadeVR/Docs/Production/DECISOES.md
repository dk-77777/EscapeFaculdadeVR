# Decisões de desenvolvimento

## 2026-12-04 — Fontes e preservação

O ZIP fornecido é o planejamento oficial; a implementação parte do repositório existente. Referências privadas ficam fora de Assets/Git. Professor final adiado. Não fazer push automático conforme Planning/00_LEIA_PRIMEIRO.md.

## 2026-12-04 — Compatibilidade ampla de smartphones

Orientação explícita do usuário: não existe smartphone definido; o jogo deve atender ao máximo possível. Não exigir modelo específico nem bloquear o desenvolvimento por ausência de um aparelho de teste. Testes físicos permanecem NÃO VALIDADOS até serem executados.

Manter alvo Android/Cardboard do planejamento, Android 8/API 26 como ponto de partida, OpenGLES3, configurações econômicas e input de confirmação por toque/acionamento suportado. Examinar suporte ARMv7 além de ARM64 no plugin e no Editor antes de ampliar o APK; não prometer compatibilidade universal. Suporte de instalação, sensores de orientação, desempenho e conforto são verificações distintas. Ausência de giroscópio pode impedir rastreamento Cardboard adequado.

Fontes oficiais consultadas: [Unity 6000.6 Android Player settings](https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/getting-started/class-player-settings), [Cardboard quickstart](https://developers.google.com/cardboard/develop/unity/quickstart), [Google Cardboard: configuração e giroscópio](https://support.google.com/cardboard/answer/6295046?hl=en).

O primeiro smoke test foi iniciado com ARM64 conforme baseline acadêmica; eventual expansão de arquiteturas será registrada como alteração posterior e precisará de novo build. Não introduzir ARCore Required nem dependência de Quest/controles 6DoF na campanha.

ARMv7 e ARM64 foram confirmados no binário AAR do plugin e nas opções do Editor. A cópia do protótipo foi configurada com ambas as arquiteturas; seu resultado de build precisa ser verificado separadamente do primeiro APK ARM64.

## 2026-12-04 — Erro do pacote experimental Pipeline no Android

O primeiro APK HelloCardboard foi gerado, mas o relatório registrou uma exceção no callback `Unity.Pipeline.Editor.BuildProcessors.PipelineRuntimeBuildProcessor.OnPreprocessBuild`, linha 64: tentativa de obter `StandaloneBuildSubtarget` para Android. O pacote `com.unity.pipeline` 0.9.0-exp.1 era dependência direta de desenvolvimento. Buscas em scripts/asmdefs/assets próprios e no pacote AI Assistant não encontraram referências a ele; o lock não o indica como dependência de outro pacote.

Removida apenas essa entrada opcional do manifest para eliminar o callback incompatível e repetir o build. Não houve edição de Library/PackageCache nem alteração de bibliotecas binárias. Reversão: restaurar a entrada `com.unity.pipeline: 0.9.0-exp.1` registrada no commit baseline e resolver UPM. Não confundir a ferramenta de desenvolvimento Pipeline com URP; o render pipeline URP 17.6.0 foi preservado.
