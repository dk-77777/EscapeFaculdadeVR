# Etapa 15 — Entrega Android

A entrega recebe a versão `1.0.0-beta.1` e o código Android 2. O identificador `com.escapefaculdadevr.prototype` mantém a continuidade da instalação anterior quando a assinatura é compatível. O perfil de produção inclui apenas `Game.unity` com Cardboard Android, IL2CPP e as duas arquiteturas ARM.

## Validação

O Unity 6000.6.7f1 gerou um APK de 83.976.541 bytes, com zero erros e 351 avisos de build. O manifesto confirmou versão, Activity, SDK mínimo 26, alvo 36 e os binários ARMv7 e ARM64. A compilação usa o perfil sem Development e assinatura de debug v2. O apksigner verificou a assinatura e o SHA-256 do APK foi comparado com a cópia dentro do pacote de entrega. A validação XR repetiu o aviso da amostra XR Hands, fora da lista de cenas da campanha. [Build](Evidence/15_build_result.json) · [Validação XR](Evidence/15_project_validation.json) · [APK e SHA-256](Evidence/15_apk_manifest.json) · [Assinatura](Evidence/15_apk_signature.txt)

Os [12 casos de Play Mode](Evidence/14_playmode_results.xml) da última revisão gameplay passaram. O fluxo de vitória foi exercitado com a perseguição desativada no teste. A patrulha, a fuga da perseguição e a captura foram verificadas em casos separados. A [captura da saída](Evidence/14_exit_open.png) mostra a correção da sobreposição da legenda. As capturas do laboratório, da biblioteca e do refeitório pertencem ao Editor.

O ADB não listou um aparelho conectado. Instalação, estéreo, orientação, acionamento físico, áudio, perfil térmico, legibilidade e conforto em Cardboard aguardam validação no aparelho. O professor continua provisório. O nome da beta identifica uma entrega de avaliação local.

## Materiais

- [Manual de instalação e reprodução do build](../../README_ENTREGA.md)
- [Créditos](../../CREDITOS.md) e [histórico](../../CHANGELOG.md)
- [Roteiro para a apresentação acadêmica](ROTEIRO_DEMONSTRACAO.md)
- [Matriz de testes](TEST_MATRIX.md) e [estado das etapas](STATUS.md)

## Arquivos locais

- APK em `Builds/Android/EscapeFaculdadeVR-1.0.0-beta.1.apk`.
- Pacote portátil em `Builds/Entrega/EscapeFaculdadeVR-1.0.0-beta.1.zip`, com APK, instruções, créditos, licenças, roteiro, quatro capturas e resultados de compilação. A [lista de arquivos e os hashes](Evidence/15_delivery_archive.json) documentam a conferência.
- Log em `C:/Users/ohtas/Documents/ChatGPT/EscapeFaculdadeVR_Backups/20261204_prompt01/unity-delivery-build.log`.
- Backup do histórico Git em `C:/Users/ohtas/Documents/ChatGPT/EscapeFaculdadeVR_Backups/20261204_prompt01/entrega_1.0.0-beta.1/EscapeFaculdadeVR-1.0.0-beta.1.bundle`, com verificação e SHA-256 na mesma pasta.

O próximo marco é a validação em Android/Cardboard com aparelho disponível. A modelagem definitiva do professor continua adiada.
