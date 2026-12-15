# Resultados de teste

## 1.0.0-rc.2 · 15/12/2026

| Rodada | Resultado | O que foi verificado |
|---|---|---|
| [VR2Base](evidence/VR2Base.xml) | PASS 3/3 | RC1, campanha com erros, 50 pausas e estresse com semente 140726. A cobertura anterior não comparava as cores após perder o foco. |
| [VR2Art](evidence/VR2Art.xml) | FAIL 1/2 | Rota passou. Ler e regravar a cor por componente alterava a precisão. A asserção exata foi mantida e o bloco passou a ser restaurado por inteiro. |
| [VR2Focus](evidence/VR2Focus.xml) | PASS 1/1 | Quatro cores distintas após mudança de mira e pausa, livro fora de ordem, desfazer e rota completa. A inspeção revelou uma legenda de erro após o acerto. |
| [VR2Fix](evidence/VR2Fix.xml) | PASS 2/2 | 430 seguido de 403, fim do áudio e legenda de erro, quatro falas de erro e pausa. O número da gaveta ainda precisava de ajuste visual. |
| [VR2Handle](evidence/VR2Handle.xml) | PASS 1/1 | Dimensões do número em mundo, puxador bloqueado antes da senha, abertura e coleta de PROF. |
| [VR2Final](evidence/VR2Final.xml) | PASS 28/28 | Play Mode em 1.063,53 s. Campanhas por olhar padrão e clássico, cancelamento, entrada, dicas, menus, opções de luz, áudio, pausa, cartões distintos, terminal, vitória, derrota simulada, reinício e recorde. |

[Auditoria de Game.unity](evidence/VR2Scene.json) PASS. Uma câmera, 7.704 objetos, 389 colisores, 108 chamadas persistentes, nenhum script ausente, referência quebrada ou material inválido detectado. Os objetos de atividade criados durante a partida foram conferidos em Play Mode. OpenXR de desktop indisponível. [Limites e Android](QA_AUDIT_REPORT.md).

## [1.0.0-rc.1](../Production/CANDIDATA_1_0_RELATORIO.md) · 15/12/2026

**Verificação posterior do ZIP** · A cópia de 9722105 contém 1.566 arquivos. CRC, extração limpa e SHA-256 individuais conferidos. O Unity 6000.6.7f1 importou o projeto extraído e passou no teste de campanha com erro, cartões, fuga e retorno ao menu, 1/1 em 35,43 s. VRZip.xml e VRZip.json registram o resultado. O log indica OpenXR desktop ausente e mensagens de socket UnwrapCL no encerramento. O processo terminou com código 0. SHA-256 do ZIP `4abe276d682c60292bf8f9670383df83ef817039e835bf388b0c27b79b686fca`.

Primeira rodada VR1RC1, 27/28. A oferta de ajuda ocupava a legenda imediatamente depois da fala. Corrigi o intervalo e suspendi a dica durante a digitação. VR1Fix passou 1/1 incluindo exibição e expiração da dica. VR1Final.xml passou 28/28 em 1.063,18 s. Partidas por olhar, com e sem refeitório, erros, 50 pausas, três finais, 60 s parado depois de cada cartão sem patrulha. Registro de 261 quadros na RTX 3050 do Editor, média 5,70 ms, p95 6,61 ms, 947 MiB alocados no Unity. As capturas VR1Final são do Editor. APK verificado por ferramentas do SDK, nenhum dispositivo ADB.

## [Beta.15](../Production/BETA_15_RELATORIO.md) · 15/12/2026

A rodada VR15A falhou ao instanciar MaterialPropertyBlock no inicializador. A criação foi movida para Awake. VR15B.xml passou 4/4, com pausa na abertura e na porta, campanha com erros, resposta do terminal, repetição dirigida de três finais com as duas iluminações, reinício e retorno ao menu. Sem OnPointerExit perdido no log. Recorde lido após recarregar a cena. A gravação diz “Hum, muito bem”. O prazo é exibido no texto final. Evidência VR15B_victory.png. PENDENTE reabrir o app em Android e verificar o recorde e execução em segundo plano.

## [Beta.14](../Production/BETA_14_RELATORIO.md) · 15/12/2026

VR14A passou 2/2. VR14B passou 3/3 após ampliar a cobertura do terminal e remover a indicação antiga sob o teclado. Um roteiro com pré-requisitos, erros de senha, USB sem pendrive, livro repetido e fora de ordem, desfazer, pausa, dicas, coleta duplicada, terminal com 0/1/2/3 cartões e reinício. As duas partidas completas por foco contínuo chegaram à vitória sem patrulha, com e sem a visita opcional. Os tempos de mira foram 141 s na clássica com desvio e 64,4 s na padrão direta, trajetos diferentes. XML e PNG em Docs/qa/evidence. PENDENTE teste com pessoa sem conhecimento das soluções, reinício isolado de cada estado intermediário e headset.

## [Beta.13](../Production/BETA_13_RELATORIO.md) · 15/12/2026

VR13A.xml passou 3/3. Pausa durante animação, erro, vitória, reinício, 16 destinos e ligações de ida e volta. VR13A_pre/pos em Docs/qa/evidence compara os mesmos ângulos sem a máscara noturna. Sem obstruções observadas. 6.488 triângulos adicionais em sete lotes potenciais. ProfilerRecorder no Editor RTX 3050, 261 amostras, média 5,45 contra 5,32 ms, p95 6,44 contra 6,29 ms, memória 942 contra 939 MiB. Contadores de GPU zerados no modo lote. Custo real no Android PENDENTE.

## [Beta.12](../Production/BETA_12_RELATORIO.md) · 15/12/2026

VR12A.xml passou 7/7. Erros sucessivos, pausa, retomada, abertura, vitória e reinício, corredor seguro, 16 nós, semente igual e diferente. Pico parcial da mistura na abertura 0,09135, sem saturação na amostra. Não cobre a mistura inteira. Capturas VR12A_sala e sem_depth mostram leitura do quadro nas duas configurações. RTX 3050, 261 quadros, média 5,32 ms, p95 6,29 ms, memória Unity 939 MiB. Contadores de desenhos e triângulos retornaram zero em lote e não são válidos. OpenXR desktop indisponível.

## [Beta.11](../Production/BETA_11_RELATORIO.md) · 15/12/2026

VR11A.xml registrou 5/7, incluindo persistência após recarregar, 50 pausas, DEL, foco prolongado e troca de alvo. VR11B.xml passou 4/4 na repetição e nos testes de alcance e obstáculos. Na mesma rota sem atalhos, 47 confirmações até a fuga custaram 68 s no padrão contra 141 s no clássico. Os roteiros duraram 116,37 s e 190,05 s com esperas técnicas e reinício. A referência beta.10 durou 190,85 s. Sem duplicações observadas. Evidências em Docs/qa/evidence/VR11*.

## Beta.10 · campanha sem perseguição

A [rodada no Editor](evidence/qa10-campanha.xml) passou nos quatro testes de Play Mode. A campanha por olhar chegou à [vitória](evidence/qa10-fuga.png) e reiniciou em 190,85 s. O teste de progressão alternativa verificou os pré-requisitos dos cartões. O teste de abertura confirmou o retrato e o áudio. Após corrigir os acentos das legendas, a [repetição da abertura](evidence/qa10-abertura.xml) passou e a [nova captura](evidence/qa10-aparicao.png) confirmou a primeira frase.

Após a primeira coleta, o teste permaneceu 16 s no [corredor de acesso ao hall](evidence/qa10-corredor_livre.png). A cada segundo conferiu a ausência dos componentes de patrulha e do antigo personagem provisório ativo, a continuidade do suspense, o silêncio dos canais de perseguição e a ausência de derrota. O jogador seguiu até o hall e voltou pelo retículo.

O [build Android](../Production/Evidence/entrega-1.0.0-beta.10-build.json) terminou sem erros, com 350 avisos, principalmente de shaders do pacote de inferência. A [configuração XR](../Production/Evidence/entrega-1.0.0-beta.10-validacao-xr.json) usa Cardboard, uma câmera e um ouvinte, com aviso da amostra opcional de mãos. O APK de código 11 contém as bibliotecas ARMv7 e ARM64 e as legendas da abertura com os acentos corrigidos. Assinatura v2, alinhamento, CRC e cópia em Downloads verificados. O ADB não listou aparelho. A renderização estéreo e os sensores ainda precisam de validação no visor.

SHA-256 do APK de 88.172.079 bytes `DDF7F625BC60719103D17E187926D468802B368302839FEBB542439FBA821648`.

## Beta.9 · 14 de dezembro de 2026

Testes direcionados em Play Mode pelo Unity Test Framework, no Unity 6000.6.7f1. O Unity MCP estava indisponível. A campanha foi exercitada em `Game.unity`, com retículo e câmera do Editor. A suíte integral da beta.8 permanece como histórico.

| Rodada | Resultado | Observações |
| --- | --- | --- |
| Ajuste inicial | 6/6 | Ronda lateral durante 60 s simulados, abertura, campanha, iluminação, visão e fuga com TP em andamento. |
| [Revisão da patrulha e dos materiais](evidence/qa9-ef9b.xml) | 7/8 | A vitória por olhar gerou um erro de OnPointerExit. A confirmação de saída era desativada antes que o Cardboard encerrasse o foco. |
| [Após retirar a confirmação da camada interativa antes de desativar](evidence/qa9-ef9c.xml) | 3/3 | Vitória por olhar em 190,92 s, derrota com reinício e fuga durante a perseguição. Sem nova ocorrência do erro. |

A partida automatizada percorreu os quatro teclados, coletou os três cartões, esperou sete segundos no hall e concluiu a saída. O teste de perseguição colocou o professor a 60 cm do jogador durante o carregamento de um TP válido. O jogador chegou ao refeitório e escapou. Ao voltar ao corredor e ficar parado, foi capturado. O teste de ronda verificou desvios para ambos os lados sem ultrapassar os limites de 9 a 23 m no eixo Z, com tolerância de 5 cm.

A cena carregou sem erros de shader ou de referências ausentes nos registros da rodada final. O OpenXR do computador não encontrou um runtime ativo. O ADB não listou aparelho. A imagem estéreo, o brilho real, o rastreamento e o desempenho no Cardboard continuam pendentes.

O [build Android](../Production/Evidence/entrega-1.0.0-beta.9-build.json) terminou com zero erros e 350 avisos, principalmente nos shaders de inferência do Unity. O registro não mostrou erros nos shaders Vigia e Penumbra. A [validação XR](../Production/Evidence/entrega-1.0.0-beta.9-validacao-xr.json) confirmou uma câmera, um ouvinte e o carregador Google Cardboard. A amostra opcional HandVisualizer gerou um aviso.

O APK 1.0.0-beta.9 tem código 10, SDK mínimo 26, ARMv7 e ARM64. O Android SDK confirmou a assinatura v2 e o alinhamento de quatro bytes. Tamanho de 89.345.415 bytes. A cópia em Downloads e o original em Builds/Android têm o mesmo SHA-256 `181C46E7AD141BECB03DD4C9E91E6FA95C6875A2EFC7E61D46E2DD50054C7DE2`.

## Prompt Master V2 · 14 de dezembro de 2026

| Rodada | Cenários | Resultado |
| --- | --- | --- |
| [Base](evidence/qa8-base.xml) | 50 pausas, porta em movimento e interrupção do rádio | PASS 3/3. Sem reprodução de balões duplicados. |
| [Reprodução](evidence/qa8-repro.xml) | Eventos tardios e som da tecla na pausa, mensagem do cartão e rótulos | FAIL 2/2 antes da correção. Os logs QA_CARD e QA_PAUSE registram os estados individuais. |
| [Regressão](evidence/qa8-foco.xml) | Mesmos casos corrigidos, 50 ciclos via retículo e estresse determinístico | PASS 4/4. Nenhum cartão entregue e nenhum deslocamento aceito durante a pausa. |
| [Integral](evidence/qa8-integral.xml) | Campanha, protótipo de toque, menus, alertas, navegação, física, portas, derrota, vitória e reinício | PASS 22/22. A revisão visual subsequente identificou QA-08. |
| [Saída](evidence/qa8-saida.xml) | Nova execução dos dois caminhos afetados após QA-08. Confirmação de saída, vitória, derrota e reinício. | PASS 2/2. A placa fica inativa nos dois resultados. |
| [Áudio](evidence/qa8-som.xml) | Regressão depois de substituir FindFirstObjectByType por FindAnyObjectByType na busca do único CampusSound. | PASS 2/2. O efeito de tecla parou e a fala do professor retomou do ponto pausado. |

O teste ActiveHuntFromStartToVictoryByGazeOnly orientou a câmera por script e sustentou a mira por 3,25 segundos por alvo. Com a patrulha habilitada, completou a introdução, o interruptor, os quatro códigos, a gaveta da sala do professor, os três cartões, a saída e o reinício em 183,62 segundos. A partida usa os tempos do jogo. Não simula o tempo que uma pessoa leva para descobrir as pistas.

O teste de percurso alternativo usa confirmação programática do retículo, com a patrulha desligada para isolar os pré-requisitos. Os testes de navegação e perseguição cobrem os 16 nós, salas seguras, colisão, oclusão por parede e porta, alerta e captura.

O NUnit incluído no projeto não oferecia Assert.Multiple. A execução inicial das novas reproduções parou na compilação do teste. Os casos passaram a registrar as observações antes das asserções individuais.

O log da suíte integral registrou o carregador OpenXR de desktop sem runtime e avisos CS0618 de API antiga em VerticalSliceTests. As capturas usam URP sem estéreo. O teste integral antecede o ajuste da placa final. Os dois testes focados usam a cena atualizada.

## Patrulha, credenciais e som · 1.0.0-beta.7

O Unity 6000.6.7f1 executou [18 testes de Play Mode](evidence/beta7-final07.xml) em 14 de dezembro de 2026. Todos passaram. Veja também as [capturas do corredor e das gavetas](VISUAL_REVIEW.md).

| Verificação | Resultado no Editor |
| --- | --- |
| Rádio do professor | Quatro códigos incorretos seguidos de nova tentativa correta. O primeiro erro acionou o bipe e a gravação “Errado”. A pausa preservou a posição do áudio. A porta e o corredor acionaram as falas seguintes. |
| Patrulha | Os materiais das malhas animadas usam o shader Vigia. A cabeça tem a textura Professor_Mint_Base. O alerta aciona o pulso e interrompe o anúncio do corredor. |
| Credencial | No laboratório, o teste verifica ocultação antes da solução, altura e orientação depois da abertura, sigla LAB e remoção de visuais e colisores após a coleta. |
| Campanha | O teste de foco contínuo chegou ao primeiro cartão sem clicar. A rota com confirmação programática da mira exigiu três cartões distintos para a vitória. A perseguição e a derrota foram testadas separadamente. |

Os 17 arquivos novos são WAV mono de 16 bits a 32 kHz. Os picos individuais medidos ficaram entre 0,44 e 0,73 da escala máxima. A cena tem um evento de erro e um de retrocesso por teclado. O teste não mede o nível da mistura final nos alto-falantes do celular.

O Editor registrou ausência do runtime OpenXR de desktop e o ADB não encontrou dispositivo. Ainda falta conferir no Cardboard os dois olhos, o contraste pelo vidro, a mira sobre a credencial, a direção das batidas e o equilíbrio entre voz e efeitos.

### APK Android de teste

O [build](../Production/Evidence/entrega-1.0.0-beta.7-build.json) terminou com 0 erros e 350 avisos, dos quais 320 em ConvGeneric. A [validação XR](../Production/Evidence/entrega-1.0.0-beta.7-validacao-xr.json) encontrou uma câmera e um ouvinte ativos, o carregador do Cardboard e um aviso da amostra de mãos. O APK de código 8 tem 89.338.479 bytes. O manifesto indica API mínima 26, ARMv7 e ARM64. A assinatura v2, o alinhamento de 4 bytes e a integridade dos arquivos compactados passaram na verificação.

A inspeção de `sharedassets0.assets` e `level0` encontrou a textura Professor_Mint_Base, o shader Vigia, os dois materiais das credenciais, os três setores, os 17 áudios novos e quatro referências a cada um dos eventos OnWrongCode e EraseDigit. A beta.6 não incluía a textura da cabeça nesses dados.

SHA-256 do APK `24c303d9d370b438d322c5a478deee404b59096da7727089bad53f153d03038b`.

## Depois da aula · 14 de dezembro de 2026

Na cena `Game`, o centro do visor controla a mira. O [anel de progresso](evidence/noite-anel.png) fecha em três segundos de foco contínuo. O jogo aceita uma ação por foco. Quem quiser repetir uma tecla precisa desviar a mira e voltar. Os menus usam o relógio real para que a seleção funcione mesmo com o tempo da campanha congelado. O protótipo separado preserva o teste legado de toque.

| Cena no Editor | O que conferir |
|---|---|
| [Menu](evidence/noite-capa.png) | Título, controles e instrução do olhar na ilustração noturna |
| [Aparição](evidence/noite-sombra.png) e [apagão](evidence/noite-escuro.png) | As duas falas do professor, o corte de energia e o interruptor em âmbar |
| [Sala inicial](evidence/noite-sala.png) | Equações em giz na mesma ordem, porta com barra e teclado em relevo |
| [Teleporte](evidence/noite-viagem.png) e [corredor](evidence/noite-corredor.png) | Círculos pulsantes no chão e iluminação de emergência |
| [Laboratório](evidence/noite-lab.png) e [perseguição](evidence/noite-alerta.png) | Contraste das pistas e mudança de luz quando o professor avista o jogador |

A música original `DepoisDaAula.wav` tem 64 segundos e foi importada em Vorbis estéreo. A abertura usa as gravações de Gustavo com reverberação. O som do apagão tem um canal separado, para que a pausa funcione tanto durante a fala quanto durante o efeito. A análise das amostras de áudio não encontrou saturação nos arquivos da trilha, do apagão ou das duas falas.

As peças editáveis estão em [Noturno.blend](../../../SourceArt/Environment/Noturno.blend). O [script do Blender](../../../Tools/Production/night_props.py) gera as cinco malhas. O [script da trilha](../../../Tools/Production/night_score.py) reproduz a composição e o efeito sonoro com Python e NumPy.

### Resultado no Editor

O Unity 6000.6.7f1 aprovou os [17 testes em Play Mode](evidence/noite.xml). O cenário `ThreeSecondsWithoutClicksMovesTypesAndPauses` orienta a câmera para os alvos e espera o tempo real de seleção. Cobre o início, o interruptor, o cancelamento, a troca de alvo, uma tecla sob foco por mais de seis segundos, a correção do último dígito, pausa e retomada, a abertura da porta, os deslocamentos até o laboratório, a pista escondida, o segundo teclado e a coleta do primeiro cartão.

O restante da campanha foi verificado com a confirmação programática da mira. A rota até a vitória desliga a caça para isolar os enigmas. Testes separados cobrem o alerta, a perseguição, a derrota e o reinício. A regressão da abertura verifica que a voz parou ao fim da fala e que o efeito sonoro do apagão pausa e retoma separadamente.

As capturas são monoculares. O runtime OpenXR do PC não iniciou e não havia celular conectado ao ADB. Faltam medições de desempenho do efeito de profundidade no Android e avaliação de legibilidade em estéreo, mira por movimento da cabeça e volume no visor. O APK da beta.2 continua sendo a versão anterior.

## Histórico da abertura com confirmação por toque · 14 de dezembro de 2026

A cena `Game` começa no [menu inicial](evidence/abertura-inicio.png). Ao confirmar **Iniciar**, a [sala fica iluminada](evidence/abertura-luzes.png) por um instante. [O professor aparece](evidence/abertura-aparicao.png) diante da porta. A figura é um PNG transparente fixo no espaço da sala. As falas usam as gravações `Professor_01_Intro.wav.mp3` e `Professor_05_IntroPorta.wav.mp3` da pasta Audios - Gustavo. A perseguição continua usando a silhueta da campanha.

Após a segunda fala, o professor some. No [apagão](evidence/abertura-apagao.png), o jogador precisa mirar no interruptor à direita do teclado e confirmar. A cena mantém a iluminação pré-calculada e usa o shader `EscapeFaculdade/Penumbra` para escurecer o ambiente e destacar a chave em âmbar. Só depois de [acender a luz](evidence/abertura-sala.png) ficam disponíveis os pontos de teleporte e os enigmas.

Para pausar, [olhe para baixo](evidence/abertura-olhar_baixo.png) e confirme em **Pausa** ou pressione **Esc** no Editor. O [menu de pausa](evidence/abertura-menu_pause.png) reúne o objetivo e a contagem de cartões. Os ajustes de áudio e luz ficam em [Opções](evidence/abertura-menu_options.png). As telas de [vitória](evidence/abertura-victory.png) e [derrota](evidence/abertura-derrota.png) oferecem o reinício da campanha.

### Verificações no Unity 6000.6.7f1

Os [16 testes em Play Mode](evidence/abertura.xml) passaram. A campanha completa foi testada com a caça desligada. Testes separados cobriram perseguição, derrota e reinício. O teste da abertura conferiu a pausa durante a fala, a retomada do áudio, a troca de legenda, o interruptor, o bloqueio de teleporte e a abertura da porta pelo teclado.

Depois do ajuste final no tamanho da mira, [três testes foram repetidos](evidence/abertura-mira.xml). Eles verificaram a abertura, os controles, as preferências e 50 ciclos de pausa e retomada. A verificação da pausa também mede o tamanho do retículo em relação à distância e confere que o texto do botão não aparece na parede.

As capturas são de uma câmera mono no Editor. O runtime OpenXR do PC não inicializou e o ADB não encontrou aparelho conectado. A leitura em estéreo, a posição da mira, o conforto ao olhar para baixo e o desempenho no Cardboard ainda precisam de teste físico.

## Histórico da versão com monitor · 14 de dezembro de 2026

Antes da abertura com o apagão, o monitor mostrava o personagem com o indicador “AO VIVO” por até 12 segundos ou até abrir a porta. Os interfones do corredor e do hall continuam na campanha.

Após a troca da arte, o teste da abertura passou novamente em Play Mode. As capturas da sala e do monitor abaixo são dessa rodada. [Teste da abertura](evidence/professor-monitor.xml)

| Evento | Arquivo em Audios - Gustavo | Evidência no Editor |
|---|---|---|
| Entrar na sala | `Professor_05_IntroPorta.wav.mp3` | [Sala](evidence/professor-sala.png) e [monitor](evidence/professor-monitor.png) |
| Voltar ao corredor com o cartão do laboratório | `Professor_14_Corredor.wav.mp3` | [Laboratório](evidence/professor-laboratorio.png) |
| Voltar ao corredor com o segundo cartão | `Professor_16_CorredorAviso.wav.mp3` | [Biblioteca](evidence/professor-biblioteca.png) |
| Confirmar a fuga | `Professor_12_CodigoCerto.wav.mp3` | [Vitória](evidence/professor-vitoria.png) |

As quatro falas foram convertidas para WAV mono a 22,05 kHz e niveladas. A fala final começa após o sinal de vitória. O teste de abertura acompanha a posição de reprodução ao pausar e retomar, a troca de legenda, a reentrada na sala, o teclado e o reinício. A rota completa testa os dois retornos ao corredor e a vitória com a caça desativada. O alerta interrompe a fala do corredor para dar prioridade ao aviso de perseguição. Um teste separado cobre [alerta, perseguição e captura](evidence/professor-alerta.png).

O Unity 6000.6.7f1 aprovou os 16 testes de Play Mode. O Editor registrou a indisponibilidade do runtime OpenXR no PC. A leitura em estéreo, a direção percebida das falas e o conforto no Cardboard aguardam um aparelho conectado via ADB. [Relatório do Unity](evidence/professor-interfones.xml)

## Histórico da beta.2

| Cenário | Estado antes da correção | Evidência |
|---|---|---|
| Linha de base da campanha | PASS, 12 testes de Play Mode | Logs locais da retomada |
| Toque repetido e dois toques distintos em sequência | PASS em Play Mode após a mudança | [Rodada inicial da beta.2](evidence/qa-toques-13.xml) |
| Pausa durante legenda, retomada | FAIL. A legenda retornava após retomar | [Reprodução](evidence/qa-pausa-antes.xml) |
| Pausar novamente no mesmo local | FAIL. O teclado interceptava a mira | [Reprodução](evidence/qa-pausa-depois.xml) |
| Reiniciar durante a pausa no laboratório | FAIL. O teclado interceptava a mira do botão Reiniciar | [Reprodução](evidence/qa-final.xml) |
| Suíte final após a correção | PASS. 15 aprovados, 0 falhas | [Resultado final](evidence/qa-validado.xml) |
| APK Android beta.2 | PASS no build, manifesto e assinatura v2. ARMv7 e ARM64, SDK mínimo 26 | [Build](../Production/Evidence/entrega-1.0.0-beta.2-build.json) · [Manifesto e SHA-256](../Production/Evidence/entrega-1.0.0-beta.2-apk.json) |
| 50 ciclos, legenda, áudio ambiente e reinício | PASS. Um controle compartilhado, total de objetos do painel estável, cartão e nó preservados até reiniciar | [Resultado final](evidence/qa-validado.xml) |
| Pausa com código parcial e porta animando | PASS. Dígitos preservados, interação bloqueada na pausa e abertura retomada | [Resultado final](evidence/qa-validado.xml) |
| Rotas alternativas, oclusão, limites de alcance, cartão repetido e tentativa de saída antecipada | PASS nos casos automatizados | [Resultado final](evidence/qa-validado.xml) |
| Sessão longa com ações aleatórias e medição de memória | NOT TESTED. O teste de estresse disponível usa uma sequência fixa de 50 ciclos | [Performance](PERFORMANCE_REPORT.md) |
| Acionamento físico, estéreo, sensores, áudio e conforto | BLOCKED. O ADB não detectou um aparelho pareado | ADB local |

Os testes miram os colisores e confirmam pelo ponto de entrada do retículo. O teste de identidade do toque fornece identificadores simulados ao mesmo método usado no Android. A execução de áudio no Editor verifica estados dos loops.
