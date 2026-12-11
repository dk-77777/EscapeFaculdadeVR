# Performance e áudio

Unity 6000.6.7f1, Windows, Direct3D 11. A mediana de sete amostras de 400 atualizações de marcadores entre dois nós adjacentes foi de **5,28 ms**, com **0 bytes** alocados na thread nas sete amostras. Essa medição exclui raycasts de entrada, renderização e rastreamento. A mediana histórica na etapa 14 foi de 5,19 ms, medida em outra execução. [Medição atual](evidence/qa_navigation.json)

A campanha tem 22 AudioSources, 20 clipes de campanha e três lightmaps. O teste de áudio confirmou troca de ambiente, interrupção dos loops na pausa e retomada. Os 50 ciclos conservaram a contagem de controles do menu. Essa contagem cobre a duplicação de objetos de interface. FPS, GPU, memória em sessão prolongada, temperatura e percepção da mixagem no dispositivo continuam pendentes.
