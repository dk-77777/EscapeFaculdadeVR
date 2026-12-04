# Etapa 12 — Áudio e feedback

A cena `Game.unity` usa 20 clipes originais mono de 24 kHz gerados por `Tools/Production/build_campus_audio.py`. Os tons do protótipo foram substituídos nas três referências de campanha. A cena e os arquivos antigos do protótipo continuam disponíveis para regressão.

| Evento ou local | Som e comportamento |
|---|---|
| Sala inicial e laboratório | Ventilação contínua com modulação baixa |
| Corredor e hall | Rumor abafado das áreas adjacentes |
| Biblioteca e sala do professor | Fundo baixo com perfis distintos de ventilação e rede elétrica |
| Refeitório | Ventilação mais aberta com ruído modulado |
| Pátio | Fundo externo preparado. A confirmação de fuga ainda acontece por retículo a partir do hall, sem nó no pátio |
| Dígito aceito | Clique 3D no teclado. Dígito bloqueado por pré-requisito usa sinal de negação |
| Acerto e erro | Tons distintos, ligados aos eventos de resultado existentes |
| Portas e gavetas | Fricção espacial no início do movimento |
| Teclado levantado | Ruído de papel ligado à revelação da pista |
| Cartão | Tom curto no evento de coleta válida |
| Terminal | Tons de acesso e leitor em âmbar ou verde, com mudança gradual |
| Primeiro cartão e alerta | Trilha muda com o estado de luz; o alerta também tem um aviso curto |
| Vitória e derrota | Os fundos param e toca uma frase de encerramento por resultado |
| Passos do professor | Duas variações preparadas para a etapa 13 |

As áreas fazem transição entre duas fontes de fundo. A trilha é distribuída em outras duas fontes. A pausa e o encerramento param os loops. Ao retomar, as fontes entram gradualmente. O volume persistente do menu atua sobre todo o áudio. As fontes que acusam movimento são mono em 3D, com atenuação linear até 7 m e prioridade superior à dos fundos. O feedback do leitor usa um bloco de propriedades, sem luz dinâmica extra.

## Custo e verificação

- 20 fontes serializadas na cena, das quais quatro podem reproduzir loops durante transições. As fontes com volume zero são paradas. Não há mixer, efeitos DSP adicionais ou downloads.
- WAVs de origem totalizam 3.310.960 bytes. Os oito loops de oito segundos importam como Vorbis em memória. Os doze efeitos curtos importam como ADPCM com descompressão na carga, totalizando 238.080 bytes de amostras PCM de origem. O número descreve os dados de origem e exclui o custo de objetos, decodificadores e buffers do Unity.
- Os loops apresentam pico entre −10,5 e −8,6 dBFS e RMS entre −25,7 e −18,5 dBFS, antes do ganho das fontes. O maior salto de amostra na emenda foi 0,00681 da escala inteira, dentro da faixa das diferenças internas de cada sinal. A CPU, a memória de execução no Android e a percepção com fone ou alto-falante continuam pendentes.
- O Unity 6000.6.7f1 rejeitou inicialmente uma propriedade inexistente de importação. A correção manteve os WAVs mono de origem e a importação terminou com sucesso. A [auditoria da cena](Evidence/12_editor_audit.json) registra uma câmera, 388 colisores e zero scripts ausentes.
- Os [10 testes de Play Mode](Evidence/12_playmode_results.xml) passaram. A suíte percorreu a campanha por retículo, verificou o fundo correto ao viajar, pausa e retomada, encerramento dos loops, além da reação do leitor à [negação](Evidence/12_reader_denied.png) e ao [acesso liberado](Evidence/12_reader_granted.png). As duas capturas foram revisadas visualmente.

Próxima etapa: integrar os passos e o alerta ao professor provisório.
