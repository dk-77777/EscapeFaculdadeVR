# Prompt Master | EscapeFaculdadeVR
## Da beta.11 à versão 1.0.0

Continue o desenvolvimento do EscapeFaculdadeVR na cópia existente do Unity. Comece pela beta.11. Implemente, teste, corrija, documente e avance na ordem abaixo. O jogador deve reconhecer a faculdade que frequenta durante o dia e estranhar o silêncio dela à noite. Preserve o humor do professor, a acusação sobre IA, a entrega no dia 4, os três cartões e a fuga.

**Regra permanente — corredores livres.** O professor aparece no retrato da abertura e existe pelas gravações, interfones e mensagens. Mantenha fora da campanha o professor 3D, qualquer substituto humanoide, silhueta humana, patrulha, perseguição, captura, dano por demora e sustos que bloqueiem o caminho. Não reative o instalador antigo. Preserve os arquivos arquivados. Uma pessoa pode parar para pensar pelo tempo que quiser.

| Ordem | Resultado que o jogador deve perceber |
| --- | --- |
| beta.11 | Mirar, digitar e circular exige menos espera e continua preciso. |
| beta.12 | A voz ganha espaço e o prédio reage à progressão. |
| beta.13 | Cada sala tem mobiliário e materiais reconhecíveis da faculdade. |
| beta.14 | Cada enigma fácil de ADS pede uma ação diferente. |
| beta.15 | A abertura, o final e os créditos formam uma história completa. |
| 1.0.0 | Uma campanha verificável, confortável e empacotada para Android/Cardboard. |

## Antes da primeira alteração

1. Localize a raiz Git e leia `AGENTS.md`. A raiz Unity é a subpasta `EscapeFaculdadeVR/`. Os caminhos abaixo partem dela. Inspecione alterações locais, salve um ponto de recuperação e preserve trabalho alheio, GUIDs, arquivos .meta, campos serializados e eventos. Não limpe o repositório nem recrie o mapa.
2. Confira `ProjectSettings/ProjectVersion.txt`, `Packages/manifest.json`, `ProjectSettings/EditorBuildSettings.asset` e perfis de build. A referência da beta.10 é Unity 6000.6.7f1, URP, Cardboard 3DoF e a cena `Assets/_EscapeFaculdade/Scenes/Game.unity`. Preserve a versão do Editor e a compatibilidade atual, inclusive ARMv7 e ARM64. Não exija toque, controle ou rastreamento de mãos.
3. Leia `Docs/Production/Planning/00_LEIA_PRIMEIRO.md`, `Docs/Production/Planning/01_REGRAS_GLOBAIS.md`, `Docs/Production/STATUS.md`, `Docs/Production/REFERENCIAS.md`, `Docs/CHECKLIST_DESENVOLVIMENTO.md` e a seção mais recente de `Docs/qa/TEST_RESULTS.md`. Resolva divergências pela cena real e pelas decisões recentes deste prompt. Sugestões antigas de perseguição foram descartadas. Preserve as fontes originais do planejamento.
4. Registre a linha de base da beta.10 ou da última versão realmente validada. Reutilize evidências que ainda correspondam aos arquivos. Confira o fluxo do menu até o reinício, os 16 pontos de teleporte, as quatro etapas de enigmas, os três cartões distintos e a ausência de patrulha. Guarde capturas dos mesmos ângulos para comparar. Use os testes de `Assets/Tests/PlayMode/CampaignPlayModeTests.cs`, em especial `FirstCardLeavesCorridorClearEvenWhenStationary` e `UninterruptedCampaignFromStartToVictoryByGazeOnly`, como base de regressão.
5. Em retomadas, consulte o último relatório, o estado Git e a próxima pendência. Continue da primeira etapa incompleta. Não repita builds e importações sem mudança relevante.

## Ferramentas por tarefa

Descubra as skills e conexões disponíveis na sessão. Leia o SKILL.md das aplicáveis antes de usá-las. Registre apenas as efetivamente usadas.

- **Unity e QA** — use `unity-game-testing`, Unity MCP quando conectado, Unity Test Framework e Profiler. Na ausência de MCP, use o Editor, C# e Unity em lote. Execute uma instância por projeto. Valide a cena após a importação. Compilar C# isoladamente não comprova a integração.
- **Arte e identidade** — use o catálogo privado dos três vídeos, Blender MCP ou Blender com bpy para modelar e conferir escala, UVs e exportação. Use uma skill de modelagem apropriada ao Unity se disponível. Para sinalização e material gráfico original, use `imagegen` quando útil, sem enviar material privado. Mantenha textos das pistas editáveis e nítidos no Unity.
- **Interface** — use `impeccable` ou `emil-design-eng` se disponíveis para revisar hierarquia, contraste e movimento. Aplique os princípios à interface espacial do Cardboard. Valide dentro do visor.
- **Som** — use ferramentas locais de edição, Unity Audio Mixer, análise de WAV e audição comparativa. Para dados privados, mantenha gravações, vídeos e referências fora de serviços externos.
- **Documentação e custo** — siga `Docs/Production/WORKFLOW_ECONOMIA.md`. Use `writing-for-agents` nos relatórios de continuidade e `humanizer` na revisão dos textos para jogadores, quando aplicáveis. Trabalhe em lotes pequenos, use sementes repetíveis e reutilize materiais, prefabs e resultados. Não instale pacotes indiscriminadamente.

## Beta.11 | Ritmo, mira e conforto

Inspecione `Assets/Scripts/VRGazeInteractor.cs`, `ReticleFeedback.cs`, `VRTeleportPoint.cs`, `TeleportNetwork.cs`, `CampusMenus.cs` e `ClassroomOpening.cs`. A beta.10 tem uma duração única de 3 s. Centralize a duração por tipo de alvo. O anel, a confirmação, o tutorial e a legenda do interruptor devem consultar a mesma configuração.

| Alvo | Tempo padrão proposto |
| --- | ---: |
| Teleporte | 1,5 s |
| Dígito e DEL | 1,2 s |
| OK, interruptor, investigar, pegar e usar objeto | 1,5 s |
| Abrir pausa | 2,5 s |
| Confirmar saída | 2,0 s |
| Outras ações de menu e reinício | 3,0 s |

- Ofereça em Opções o perfil padrão e o perfil clássico de 3 s. Persista a escolha e permita restaurar o padrão. Preserve o funcionamento no Editor. A campanha por olhar deve ignorar confirmações duplicadas por toque. Para a beta.11, comece com o perfil padrão selecionado e mantenha as escolhas salvas nas atualizações.
- Um foco contínuo produz uma ação. Para repetir um número, saia da tecla e volte. Ao trocar de alvo, perder a linha de visão, pausar ou perder o foco do aplicativo, cancele o progresso. Revalide distância e disponibilidade na confirmação. Não transporte tempo de um alvo para outro.
- Use um anel discreto, som curto e resposta imediata. Preserve DEL apagando um dígito. Faça transição breve no teleporte, sem girar a cabeça, deslocar a câmera à força ou mudar a altura. Mantenha uma única pausa acessível olhando para baixo. Elimine painéis flutuantes permanentes. Mostre objetivo e cartões na pausa e uma indicação breve do próximo destino após cada coleta.

**Aprovação.** Teste cada tipo de alvo antes e depois do limite, foco prolongado, troca rápida, repetição, obstáculo, pausa e retorno. Verifique os dois perfis após reiniciar. Execute 50 ciclos de pausa, confirme um único botão e nenhum contador residual. Compare a mesma rota com a beta.10, separando o tempo de mira do tempo de raciocínio. Exija zero ativações duplas no roteiro e campanha completa pelos dois perfis. Mantenha um teste específico dos 3 s no perfil clássico.

## Beta.12 | Terror psicológico, iluminação e voz

Leia `Docs/DIALOGOS_E_EVENTOS.md`. Inspecione `CampusSound.cs`, `CampusLighting.cs`, `CampusMenus.cs`, `ClassroomOpening.cs` em `Assets/Scripts/` e `Assets/_EscapeFaculdade/Art/UI/Penumbra.shader`.

### Dar espaço à voz do Gustavo

Preserve interpretação, tom natural, palavras e sincronismo. Não clone a voz. Escute o original e a versão atual antes de processar. Compare com a prévia local em `Downloads/EFVR_Voz_Previa/`, se existir. O arquivo `Professor_AB.wav` alterna atual e proposta na abertura, laboratório e saída. Há 12 WAVs de referência em `Assets/_EscapeFaculdade/Audio/Campus/`. Se precisar voltar às tomadas originais, procure `Downloads/Audios - Gustavo/`. Não importe a pasta inteira.

**Atenção à cadeia existente.** Na beta.10, `Voz_Abertura` já tem AudioReverbFilter, e `../Tools/Production/feedback_campus.py` grava reflexos em algumas falas. Meça o resultado no jogo. Use um único tratamento de ambiente por fala. Ao usar arquivos com reverberação gravada, faça a comparação sem o efeito duplicado do Unity. Separe o som da trava, que compartilha a fonte da abertura, para ele não receber o processamento vocal.

| Origem | Direção de som e ponto de partida para ajuste |
| --- | --- |
| Abertura | Voz próxima e firme. Compressão leve de aproximadamente 2 para 1, ambiente de sala com pré-atraso de 20–25 ms e cauda de 0,6–0,9 s. Conserve a fala direta dominante. |
| Interfones do laboratório e da biblioteca | Posicione cada emissor no alto-falante físico. Experimente corte suave abaixo de 150 Hz e acima de 5 kHz, saturação discreta e reflexos de corredor de 0,8–1,1 s. |
| Rádio, espera e senha errada | Estalo suave de conexão, espaço curto, fala legível. Deixe o bipe terminar antes da provocação. Evite caudas sobre a próxima tecla. |
| Saída | Deixe a última frase clara e próxima, com uma cauda discreta que se desfaz antes dos créditos. Teste até 1,2 s de ambiente se o clipe permitir. |

São valores iniciais. Ajuste pela escuta. Mantenha uma fala por vez, com prioridade para história e conclusão. Reduza a música gradualmente em cerca de 4–6 dB durante falas e restaure ao final. Confira o abaixamento de volume já feito por CampusSound antes de somar outra redução. Preserve volume geral, silêncio, pausa e retomada. Se trocar WAVs, mantenha nomes e .meta, confira duração e sincronize as legendas em português. Para celulares modestos, prefira processamento pré-calculado quando a comparação sonora justificar.

### Fazer o prédio reagir

- Componha uma trilha contínua de suspense com camadas graduais por cartão. Use silêncio entre eventos. Distribua passos no piso superior, porta distante, cadeira arrastando, monitor ligando, interferência no interfone, sombra de persiana no vidro e um objeto decorativo deslocado ao retornar. Nenhum evento pode sugerir um inimigo que exige fuga ou alterar a solução de um enigma.
- Faça os momentos principais dependerem do progresso. Varie os secundários com uma semente registrada. Defina intervalo mínimo entre eventos e impeça repetição no mesmo local. Suspenda eventos na pausa, durante falas importantes, leitura de pistas e digitação. Cancele eventos pendentes na vitória e no reinício.
- Depois do apagão, somente o interruptor âmbar orienta a primeira ação. A lanterna acompanha o olhar. Dê ao feixe uma borda orgânica estável, queda com a distância e reflexos discretos. Use sombras de contato, poeira esparsa, luz indireta nas janelas e poucas luzes de emergência. Preserve a escuridão e a leitura das pistas. Mantenha a opção de variação reduzida, sem flashes agressivos ou diferenças desconfortáveis entre os olhos.

**Aprovação.** Compare as 12 falas com volume percebido equivalente, em mono, fones e no alto-falante do celular quando disponível. Registre amostras de abertura, erro, corredor e saída. Verifique clipping na mistura, palavras finais, legendas, pausas, mudança de sala e erros sucessivos. Exija fala inteligível sem duplicação, sem corte da história e sem som de caçada. Repita um percurso com a mesma semente e outro com semente diferente. Capture sala, corredor, teclado e cartão. Teste a lanterna com e sem profundidade disponível. Confira que esperar no corredor continua seguro.

## Beta.13 | Identidade da faculdade e modelagem

Consulte as aulas 06 a 09, os três vídeos oficiais e o catálogo privado indicado em `Docs/Production/REFERENCIAS.md`. Confira também `Docs/Production/04_LEVEL_DESIGN.md` e `Docs/Production/05_KIT_ARQUITETONICO.md`. Preserve a planta jogável, as conexões, portas, janelas, pontos de teleporte, cores e proporções. Marque como estimados os detalhes sem referência. Não apresente a biblioteca, a sala do professor ou a saída como cópias documentadas de locais que os vídeos não mostram.

| Ambiente | Trabalho de arte |
| --- | --- |
| Sala inicial | Mochila, cadernos, apagador, cabos e material pessoal, mantendo quadro e interruptor livres. |
| Laboratório | Bancadas claras, cadeiras azuis, monitores escuros com bases prateadas, quadro branco, teto modular, piso ocre e ar-condicionado. Acrescente periféricos, cabos, LEDs e uma porta USB legível. |
| Corredores | Preserve piso tátil, janelas internas repetidas, paredes claras, rodapé cinza, vidro e faixa vermelha. Organize avisos acadêmicos, lixeiras e sinalização. |
| Biblioteca | Varie lombadas, alturas dos livros e mesas de estudo. Integre as pistas às estantes sem confundir objetos interativos com decoração. |
| Sala do professor | Mantenha a bancada funcional. Organize caneca, pastas, provas fictícias e calendário. Garanta espaço para abrir a gaveta. Evite dados pessoais reais. |
| Refeitório | Preserve mesas claras, cadeiras metálicas cinza, colunas, ventiladores, janelas horizontais e luminárias retangulares. Adicione bandejas, alimentos, embalagens, café e o notebook de consulta. |
| Saída | Integre o leitor de acesso junto à porta, com identificação dos três cartões, sinal de confirmação e ferragens. Só use catraca se couber sem mudar a passagem. |

Procure primeiro no projeto. Se precisar, pesquise Unity Asset Store, Poly Haven, ambientCG e outras bibliotecas com licença adequada. Registre origem, autor, licença, adaptações e permissão de redistribuição em `Docs/Production/ASSET_LICENSES.md`. Um asset gratuito pode ter restrições de distribuição do arquivo-fonte. Evite pacotes com scripts dispensáveis. Não faça compras nem publique mídia privada. Modele o que for específico do campus e guarde o arquivo editável fora dos assets de execução.

**Aprovação.** Para cada sala, compare antes e depois a partir do TP e em iluminação neutra. Nos três ambientes documentados, inclua o ângulo equivalente ao vídeo na revisão privada. Verifique escala, pivôs, normais, UVs, materiais, colisores e custo. Nenhum objeto flutuando, entrando na mesa, escondendo cartão ou bloqueando a mira. Percorra todas as ligações nos dois sentidos permitidos. Compare tempo de quadro, memória, triângulos e chamadas de desenho com a etapa anterior e corrija regressões importantes.

## Beta.14 | Quatro enigmas fáceis de ADS

Leia `Docs/PUZZLES.md` antes de alterar pistas. Confira `GameManager.cs`, `CampusCardDirectory.cs`, `ExitTerminal.cs`, `VRKeycardTarget.cs`, `VRKeypadTarget.cs` e `Assets/_EscapeFaculdade/Scripts/KeypadController.cs`. Preserve os IDs LAB, BIB e PROF, as condições de acesso e a ordem. Reaproveite os eventos de portas, bandejas e cartões. A resposta sempre deve estar dentro da sala. Evite sintaxe de programação, cálculo difícil e conhecimento externo.

1. **Sala inicial.** Conserve a pergunta “O que usamos para digitar?”, as alternativas monitor e teclado, o código correto 4362 e a confirmação em OK. Explique o primeiro uso do retículo discretamente. Uma resposta errada permite nova tentativa.
2. **Laboratório.** Reaproveite o teclado levantável para revelar um pendrive identificado. Olhar nele coleta. Olhar para a entrada USB destacada conecta. O monitor indica que a gaveta do cartão LAB foi liberada. Dê pistas visuais de onde procurar e onde conectar. A interação substitui a digitação de 8217. Não exija mãos, arrastar nem uma segunda senha.
3. **Biblioteca.** Mantenha a ordem visível Java → Redes → Banco de Dados → IA. O jogador seleciona os quatro livros pelo olhar. Cada livro correto ocupa uma posição identificada no suporte. Em erro, indique a posição a corrigir com som, texto e forma. Mantenha o progresso correto e ofereça desfazer. Ao completar, libere BIB. A sequência substitui a digitação de 7529.
4. **Sala do professor.** Use o calendário da entrega do dia 4 e o caderno 03 para a senha curta 403. A tela do computador revela a gaveta 03. O jogador abre a gaveta e recolhe PROF. Evite mostrar a resposta antes da interação.
5. **Refeitório opcional.** Preserve o notebook que indica o próximo destino. Acrescente uma mensagem opcional sobre o professor que faça sentido com o final. Não introduza um quarto cartão, uma quinta prova obrigatória ou um atalho que pule etapas.

Crie dicas progressivas em português, acessíveis pela pausa. Primeiro indique onde olhar, depois a ação a realizar. Ofereça ajuda após erros repetidos ou tempo sem progresso, sem abrir janelas automaticamente. Registre erros por tentativa confirmada, sem contar cancelamentos de mira. Atualize as pistas, objetos, falas compatíveis, objetivos e testes na mesma versão. Desative apenas os teclados substituídos na campanha.

**Aprovação.** Teste tentar conectar sem pendrive, selecionar livro errado ou repetido, abrir sala antes da hora, errar a senha, coletar em duplicidade e acessar o terminal com zero, um, dois e três cartões. Exija uma única recompensa por sala. Verifique pausa, retomada e reinício em cada estado intermediário. Complete pelo olhar com e sem refeitório, sem ajuda externa. Atualize os testes de rotas antigas para exercitar as ações reais. Preserve os testes de teclado onde ele permanece. Peça a alguém que desconheça as soluções para jogar quando disponível e registre onde precisou de ajuda.

## Beta.15 | Abertura, acabamento e final

- Preserve o retrato aprovado, a proporção do rosto e a voz original. Dê vida à abertura com respiração mínima no tronco, pequenas mudanças de luz e interferência curta ao desaparecer. Mantenha olhos, boca e óculos estáveis. Use camadas de luz ou material no retrato existente. Sem modelo humano, deformação facial ou aproximação automática da câmera.
- Refine as animações de portas, gavetas, teclas e cartões. Sincronize cada som com o instante da ação. Na pausa, mantenha apenas objetivo, cartões, dicas, configurações e comandos essenciais. Verifique contraste, acentos, alinhamento, distância confortável e retomada sem ações involuntárias.
- No hall, o jogador apresenta os três cartões ao leitor. Confirme os três nomes, mostre o sinal verde, acenda suavemente as luzes do corredor em sequência, destrave e abra a porta. Mantenha a confirmação de fuga pelo olhar. Depois dela, reproduza uma única vez a gravação de saída. Confira o texto com o áudio. Preserve a provocação “Hum, muito bem... O trabalho ainda é pra dia 4.” Deixe a frase terminar antes do escurecimento. Não mova a câmera.
- Mostre tempo de conclusão, erros, melhor tempo local e créditos de **Gustavo Henrique da Silva Barbosa Pereira** e **Louize Vinciaqui Garcia**. Conte o tempo desde a liberação da primeira interação jogável até a confirmação da fuga. Desconte pausas e tempo em segundo plano. Grave recorde somente em vitória e identifique o perfil de mira. Ofereça reinício e retorno ao menu.

**Aprovação.** Teste a abertura com pausa no meio da fala, o corte de energia e o uso do interruptor. Confirme que o terminal recusa cartões incompletos. Revise o final com variação de luz normal e reduzida. Repita vitória e reinício três vezes. Exija uma fala e um registro por vitória, recorde preservado após fechar o jogo, cronômetro parado durante pausa e contadores limpos no reinício. Remova o foco do alvo antes de desativar seu receptor. Verifique ausência de erros de OnPointerExit.

## Versão 1.0.0 | Desempenho, QA e entrega

1. Congele o conteúdo. Execute a suíte completa pelo Unity Test Framework, inclusive a cena real em Play Mode. Revise Console, shaders, referências, materiais, colisores, ações duplicadas, permissões e áudio. Faça uma partida inteira sem atalhos pelo olhar, uma com erros e dicas e outra com pausas e reinícios. Inclua o teste de permanecer parado 60 s no corredor após cada coleta, sem professor, alerta de perseguição ou derrota.
2. Execute o Profiler em trajetos iguais e registre o aparelho, versão Android, GPU, resolução, modo gráfico, taxa do visor, média e percentil 95 do tempo de quadro, CPU, GPU quando disponível, memória e aquecimento. Para 60 Hz, use 16,7 ms por quadro como alvo. Ajuste ao visor real. Faça uma sessão contínua de pelo menos 15 minutos. Compare início e fim. Não atribua medições do computador ao celular.
3. Crie perfis Econômico e Padrão. Reduza primeiro partículas, reflexos, sombras e objetos fora de vista. Revise texturas, atlas, materiais compartilhados, instanciamento, LOD e carregamento. Preserve leitura das pistas, retículo, lanterna, voz e identidade nos dois perfis. Teste o máximo de aparelhos disponíveis, buscando um intermediário e um mais limitado. Documente exatamente a cobertura.
4. No Android/Cardboard, confira instalação limpa e atualização da versão anterior, dois olhos, orientação, giroscópio, recentralização, conforto, mira estável, áudio em fones e alto-falante, perda de foco, volta do segundo plano e retomada. A campanha precisa terminar pelo olhar em aparelho real para receber a aprovação final.
5. Confira a cena de build, loaders, identificador, assinatura, versionCode crescente e arquiteturas. Preserve a chave existente, sem expor segredos. Valide o APK com aapt, apksigner, zipalign e SHA-256. Prepare APK, ZIP do projeto reproduzível, README, créditos, licenças, notas da versão e relatório de QA. Verifique o ZIP em uma pasta limpa, sem Library, Temp, Logs, caches, chaves, mídia privada ou fontes sem permissão de redistribuição. Não sobrescreva entregas anteriores. Não publique externamente sem autorização.

**Aprovação.** Exija zero falhas de compilação, zero testes críticos reprovados, zero defeitos que impeçam interação, progresso ou conforto básico e nenhuma regressão de patrulha. Classifique avisos e informe as limitações remanescentes. Sem teste físico completo, entregue a candidata local identificada como pendente de dispositivo. Não declare 1.0 validada.

## Regra de avanço e relatório obrigatório

Ao final de cada etapa, importe o projeto, revise o Console, teste sucesso, erro, repetição, pausa e reinício e inspecione as capturas relevantes. Para áudio, faça também uma escuta. Se algo falhar, registre reprodução, corrija a causa e repita os testes afetados. Não remova verificações para fazer a suíte passar. Compare a cada versão a rota sem patrulha e a presença do professor apenas na abertura e no som.

Atualize `Docs/Production/STATUS.md`, `Docs/qa/TEST_RESULTS.md` e o relatório específico da versão em `Docs/Production/`, com nomes novos como `BETA_11_RELATORIO.md`. Preserve os relatórios históricos 01 a 15. Guarde evidências com nome de versão, incluindo XML, capturas, áudio permitido, métricas e registros de build. Use commits locais separados por mudança coerente na main, sem incluir alterações alheias ou arquivos privados.

Atribua estado por verificação — **PENDENTE**, **IMPLEMENTADO**, **VALIDADO EDITOR**, **VALIDADO DISPOSITIVO** ou **BLOQUEADO**. Não confunda build, instalação e teste físico. Com os critérios críticos do Editor atendidos, avance automaticamente nas tarefas que independem de aparelho e transporte as pendências identificadas. Se faltar um recurso essencial, prossiga com o trabalho independente e explique o bloqueio concreto. Jamais presuma que a falta de resposta do usuário aprova uma alteração de escopo.

Em cada entrega, informe em português o que mudou, os arquivos alterados, as skills e ferramentas usadas, os testes e resultados com evidências, os defeitos e correções, os critérios atendidos, o que ficou pendente e a etapa seguinte. Dê links para os arquivos realmente gerados.

**Comece agora pela beta.11.** O primeiro resultado verificável deve ser uma comparação entre o perfil clássico e o novo perfil de mira na mesma sequência de teleporte e digitação, com cancelamento, repetição e uma ação por foco.
