# EscapeFaculdadeVR 1.0.0-beta.2

Escape room para Android com Google Cardboard. A campanha começa numa sala da faculdade, usa quatro enigmas para abrir caminho e exige três cartões distintos para liberar a saída. O professor usa um modelo provisório. O projeto inclui o menu, as pistas, as legendas e os sons em português.

## Instalação e requisitos

- Use um smartphone Android 8.0 ou superior, ARM de 32 ou 64 bits, com OpenGL ES 3, câmera e sensores de orientação compatíveis com Cardboard. Use um visor compatível com o aparelho, com acionamento Cardboard. O desempenho depende do modelo.
- Copie `Builds/Android/EscapeFaculdadeVR-1.0.0-beta.2.apk` para o aparelho e abra o arquivo. Se o sistema solicitar permissão para instalar pelo aplicativo de arquivos, conceda-a à origem que está usando. O APK usa assinatura de debug e é destinado à avaliação local.
- Se preferir ADB, conecte um aparelho com depuração USB autorizada e rode `adb install -r EscapeFaculdadeVR-1.0.0-beta.2.apk` a partir da pasta do arquivo. Uma instalação já existente com assinatura diferente exige tratar seus dados antes de substituí-la.
- Abra o jogo, configure o perfil do visor no Cardboard quando solicitado e verifique se as duas imagens ficam alinhadas antes da partida.

## Como jogar

1. Mova a cabeça para posicionar o retículo sobre o alvo e confirme com o botão do visor. Use **Iniciar** e leia os controles.
2. Olhe para os marcadores no piso e confirme para se deslocar. Em um teclado, confirme um dígito por vez e use **OK** para enviar ou **LIM** para apagar o último dígito.
3. Leia as pistas nos ambientes, abra as gavetas e confirme sobre cada cartão para coletá-lo. Ao ouvir ou ver o alerta, use os marcadores para entrar em uma sala lateral.
4. Leve os três cartões ao hall, apresente-os no terminal e confirme a passagem após a abertura da porta.
5. Use **Pausa** para retomar ou reiniciar. Em **Opções**, ajuste o volume e a variação de luz.

## Projeto e validação

### Jogar no Unity sem visor

Abra `Assets/_EscapeFaculdade/Scenes/Game.unity` e inicie o Play Mode. Com a aba **Game** selecionada, mire com as setas ou segure o botão direito e mova o mouse. Use o clique esquerdo para confirmar o alvo sob o retículo. O deslocamento segue os marcadores de teleporte.

O APK foi preparado como beta local. O Unity validou a cena e executou o fluxo em Play Mode. Instalação, sensores, estéreo, conforto, áudio no telefone e desempenho no aparelho dependem de uma sessão física. Parte da planta e dos ambientes foi composta para o jogo porque as referências cobrem trechos da faculdade.

- [Estado e relatórios das etapas](Docs/Production/STATUS.md)
- [Auditoria de gameplay e pausa da beta.2](Docs/qa/QA_AUDIT_REPORT.md)
- [Matriz de testes](Docs/Production/TEST_MATRIX.md)
- [Laboratório](Docs/Production/Evidence/14_laboratorio.png), [biblioteca](Docs/Production/Evidence/14_biblioteca.png), [refeitório](Docs/Production/Evidence/14_refeitorio.png) e [saída](Docs/Production/Evidence/14_exit_open.png)
- [Identidade e SHA-256 do APK](Docs/Production/Evidence/entrega-1.0.0-beta.2-apk.json)
- [Créditos](CREDITOS.md), [histórico](CHANGELOG.md) e [demonstração acadêmica](Docs/Production/ROTEIRO_DEMONSTRACAO.md)

## Reproduzir a compilação

Abra esta pasta no Unity 6000.6.7f1 com Android Build Support, SDK, NDK e JDK configurados. O perfil Android usa Cardboard, OpenGLES3, IL2CPP, ARMv7 e ARM64, SDK mínimo 26, alvo 36 e `Game.unity` como única cena. O identificador é `com.escapefaculdadevr.prototype` e o código desta versão é 3.

Com o Editor fechado, execute no PowerShell, substituindo os caminhos da instalação e do projeto se necessário.

```powershell
& 'C:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Unity.exe' `
  -batchmode -nographics -quit -projectPath 'C:\caminho\EscapeFaculdadeVR\EscapeFaculdadeVR' `
  -executeMethod EscapeFaculdade.EditorTools.CardboardAndroidSetup.BuildCampaignDelivery `
  -logFile 'C:\caminho\unity-entrega.log'
```

A compilação cria o APK em `Builds/Android/`. O hash identifica o arquivo entregue. Uma recompilação pode produzir outro hash por causa da ferramenta, dos metadados de compilação e da chave local de debug.
