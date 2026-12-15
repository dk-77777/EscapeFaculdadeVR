# EscapeFaculdadeVR · 1.0.0-rc.2

O APK e o ZIP do projeto são arquivos separados. Esta candidata é para teste local. O retrato do professor aparece só na abertura. Os corredores ficam livres durante toda a partida.

## Android e Cardboard

Use o APK `EscapeFaculdadeVR-1.0.0-rc.2.apk`. A assinatura é de desenvolvimento. Confira o SHA-256 do relatório antes de instalar. Para atualizar a versão anterior, a assinatura instalada precisa coincidir. Com ADB autorizado, use `adb install -r EscapeFaculdadeVR-1.0.0-rc.2.apk`. Se falhar, preserve os dados da instalação atual.

O alvo é Android 8 ou superior, API mínima 26 e alvo 36, OpenGL ES 3, ARMv7 e ARM64. Pacote `com.escapefaculdadevr.prototype`, código 18. Configure o visor Cardboard e mire pelo centro até o anel fechar. Afaste a mira para cancelar. Para pausar, olhe para baixo. Use Dicas para rever seu próximo objetivo. Para consultar as soluções, veja o [guia dos enigmas](Docs/PUZZLES.md).

## Unity

Abra a pasta que contém Assets, Packages e ProjectSettings no Unity 6000.6.7f1 com Android Build Support, SDK, NDK e OpenJDK. A primeira importação baixa dependências e requer Git. Use `Assets/_EscapeFaculdade/Scenes/Game.unity`. No Play Mode, mova a mira com as setas ou o botão direito do mouse. A confirmação é automática.

Para gerar o APK na pasta Builds/Android, feche o Editor e rode no PowerShell a partir da raiz Unity.

```powershell
& 'C:/Program Files/Unity/Hub/Editor/6000.6.7f1/Editor/Unity.exe' -batchmode -projectPath "$PWD" -buildTarget Android -executeMethod EscapeFaculdade.EditorTools.CardboardAndroidSetup.BuildCampaignDelivery -quit -logFile "$env:TEMP/escape-build.log"
```

Consulte [a validação](Docs/qa/TEST_RESULTS.md) e os [créditos](CREDITOS.md). As gravações tratadas e o retrato são de uso restrito ao jogo. Não publique o pacote.
