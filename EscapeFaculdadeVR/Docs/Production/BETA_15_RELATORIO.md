# Beta.15 · EscapeFaculdadeVR

VALIDADO EDITOR. O final espera a gravação, escurece e mostra os dois desenvolvedores, tempo, erros e recorde por perfil.

ClassroomOpening e Presenca.shader mantêm o rosto fixo e variam a luz do retrato com interferência breve. SlidingObjectController, DoorController, VRKeypadTarget e VRKeycardTarget suavizam a resposta mecânica. TerminalReaderFeedback acende três luzes ao liberar a saída. CampaignOutcomePanel e CampusMenus aguardam a voz, oferecem menu ou nova partida e salvam o melhor tempo em PlayerPrefs. O relógio começa no interruptor e para na fuga. VRGazeInteractor retira o foco do alvo final. Sem patrulha. Usei unity-game-testing, humanizer, Unity CLI e Test Framework.

## Verificações

A rodada VR15A falhou ao instanciar MaterialPropertyBlock no inicializador. A criação foi movida para Awake. VR15B.xml passou 4/4, com pausa na abertura e na porta, campanha com erros, resposta do terminal, repetição dirigida de três finais com as duas iluminações, reinício e retorno ao menu. Sem OnPointerExit perdido no log. Recorde lido após recarregar a cena. A gravação diz “Hum, muito bem”. O prazo é exibido no texto final. Evidência VR15B_victory.png. PENDENTE reabrir o app em Android e verificar o recorde e execução em segundo plano.

Próxima etapa — 1.0.0-rc.1 e QA da campanha completa.
