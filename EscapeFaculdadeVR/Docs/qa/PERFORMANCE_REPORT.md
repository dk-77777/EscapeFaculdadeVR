# Performance e áudio

## RC2 · 15/12/2026

[Profiler no Editor](evidence/VR2Final.xml) em Direct3D 11 e RTX 3050. A rota de 261 amostras registrou 5,03 ms em média e 5,63 ms no percentil 95. Memória alocada pelo Unity de 947 MiB. Os contadores de chamadas de desenho e triângulos retornaram zero e são inconclusivos. O lote de decoração tem 8.348 triângulos medidos diretamente, em sete malhas sem colisores. A RC1 tinha 6.488.

[Atualização dos 16 pontos](evidence/VR2Nav.json) em sete séries de 400 operações, entre 5,1155 e 5,178 ms por série, com zero bytes gerenciados alocados na medição. No estresse, 100 pares de pausa e retomada levaram 11,70 ms com zero bytes alocados na janela medida. A quantidade de controles, legendas, ouvintes, fontes de áudio e eventos permaneceu estável após as 120 ações. Desempenho sustentado e aquecimento no celular seguem sem medição.

## Teste de estresse da beta.8

O [benchmark de navegação](evidence/qa8-navigation.json) alternou os nós start e painel 400 vezes por amostra. Nas sete amostras, a mediana foi 5,48 ms por lote, com faixa de 5,42 a 5,76 ms e 0 bytes alocados na thread medida. Esse ensaio de Editor isola o caminho de atualização dos marcadores. Não representa FPS nem custo de renderização em VR.

No Editor, a raiz da campanha tinha 26 fontes de áudio e 3.510 renderizadores habilitados. Havia 38 clipes da pasta de áudio entre as dependências da cena e três lightmaps. O teste em Play Mode inclui todos os emissores presentes em execução. A quantidade de renderizadores não mede as chamadas de desenho.

Na [rodada focada](evidence/qa8-foco.xml), a sequência de 120 ações com semente 140726 misturou apagar, digitar, trocar de nó, abrir a ajuda e repetir comandos de pausa. Depois, 100 pares de chamadas de pausa e retomada consumiram 8,55 ms no mesmo quadro. O contador de alocações gerenciadas da thread indicou 0 bytes nessa janela. O teste não inclui o custo dos quadros renderizados entre ações.

Antes e depois do ensaio havia 22 controles de ação, 1 legenda do professor, 1 AudioListener, 31 fontes de áudio e nenhum Canvas. O teste encontrou os mesmos 62 campos públicos UnityEvent e 112 vínculos persistentes. A contagem não inclui assinantes privados registrados em tempo de execução.

O Profiler registrou 985.829.206 e 986.101.099 bytes alocados no processo do Editor nos dois extremos da sequência. Duas amostras não permitem diagnosticar ou excluir vazamento. Uma sessão prolongada em dispositivo ainda precisa medir memória, temperatura e tempo de quadro.

## Histórico

Unity 6000.6.7f1, Windows, Direct3D 11. A mediana de sete amostras de 400 atualizações de marcadores entre dois nós adjacentes foi de **5,28 ms**, com **0 bytes** alocados na thread nas sete amostras. Essa medição exclui raycasts de entrada, renderização e rastreamento. A mediana histórica na etapa 14 foi de 5,19 ms, medida em outra execução. [Medição atual](evidence/qa_navigation.json)

A campanha tem 22 AudioSources, 20 clipes de campanha e três lightmaps. O teste de áudio confirmou troca de ambiente, interrupção dos loops na pausa e retomada. Os 50 ciclos conservaram a contagem de controles do menu. Essa contagem cobre a duplicação de objetos de interface. FPS, GPU, memória em sessão prolongada, temperatura e percepção da mixagem no dispositivo continuam pendentes.
