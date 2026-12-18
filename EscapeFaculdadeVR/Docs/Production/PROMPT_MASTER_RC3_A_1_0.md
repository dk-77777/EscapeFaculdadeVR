# Prompt Master • EscapeFaculdadeVR • RC3 até 1.0

Execute no projeto Unity existente. Comece conferindo a RC2 e implemente a RC3. Avance em ordem até a 1.0 conforme os critérios abaixo. Resolva falhas, produza evidências e entregue arquivos utilizáveis. Se já houver trabalho posterior, identifique a última etapa comprovada e retome dali, preservando as alterações do usuário.

## Direção criativa e limites

O jogador deve reconhecer a própria faculdade depois da última aula e desconfiar do que há depois da próxima porta. Construa tensão com sinais de presença, contraste, silêncio e consequências visíveis das ações. Preserve a arquitetura, os materiais característicos, a sinalização, a escala, o piso tátil, os sete ambientes e as ligações dos 16 pontos de teleporte. Não acrescente mapa, perseguição, combate ou enigma obrigatório.

**Nunca reintroduza o professor 3D.** Proibidos modelo, NPC, patrulha, captura, IA de perseguição ou personagem oculto para projetar sombras. Preserve o retrato aprovado na abertura e as gravações de Gustavo. Use apenas luz, reflexos ambientais, sons e sombras abstratas nos corredores. Mantenha a história do trabalho de ADS, a suspeita de uso de IA e a piada do prazo no final.

A campanha precisa ser concluída sem toque. Preserve a mira padrão, a clássica de três segundos, a opção de reduzir variações de luz e os modos gráficos. Não mova a cabeça ou a câmera do jogador, não use estrobos, sustos de volume extremo, apagões em movimento ou pistas que dependam exclusivamente de som ou cor. Nenhum efeito pode interromper uma seleção, esconder um alvo necessário ou criar uma penalidade por demorar.

## Preparação e ferramentas

1. Leia AGENTS.md. Confira Git, branch, diferenças locais e espaço disponível. Referência histórica da RC2 em 07b71b0, versão 1.0.0-rc.2, código Android 18. Não restaure esse commit por cima do trabalho atual. Salve um ponto de recuperação separado e preserve arquivos .meta, GUIDs, eventos, preferências, recordes e configurações locais. Use commits pequenos na main local. Não publique nem faça push sem autorização.
2. Na raiz Unity EscapeFaculdadeVR/, confira ProjectVersion, manifest, EditorBuildSettings, perfis Android e a cena Assets/_EscapeFaculdade/Scenes/Game.unity. Consulte Docs/PUZZLES.md, DIALOGOS_E_EVENTOS.md e CHECKLIST_DESENVOLVIMENTO.md em Docs, Docs/Production/STATUS.md e Docs/qa/. Confira o plano original, as aulas 06 a 09, os três vídeos e as capturas reais disponíveis. Reuse trechos e comparações já documentados. Identifique o que vem das imagens e o que é interpretação artística. Em caso de conflito, prevalecem as decisões mais recentes deste prompt.
3. Descubra as skills e leia o SKILL.md das aplicáveis. Use unity-game-testing para Play Mode, Console e regressões, impeccable para crítica visual, clareza e acabamento, video-tool:video-understanding para conferir trechos dos vídeos quando necessário, imagegen para arte original como cartazes ou logotipo, humanizer para o texto final e caveman para comunicação econômica. Se houver skill de otimização pertinente, confira seu escopo. Não aplique skills específicas de outros jogos. Registre apenas as realmente utilizadas.
4. Verifique Unity MCP e Blender MCP e confirme a instância correta. Se indisponíveis, use Unity em lote com Test Framework e Blender com bpy. Reaproveite os geradores existentes, inclusive Tools/Production/campus13.py. Crie fontes editáveis. Para arte externa, priorize o acervo local e consulte bibliotecas e Asset Store quando houver lacuna. Confira licença, redistribuição no ZIP, autoria e custo móvel. Não compre recursos nem envie fotos, vozes ou arquivos privados a serviços externos sem autorização.
5. Reaplique o Prompt Master V2 de QA. Primeiro reproduza, investigue a causa, corrija, teste e compare. Registre versão, dispositivo, estado inicial, ação, esperado, observado e evidência. Faça uma partida de referência e capture os sete ambientes a partir das posições reais de teleporte. Compare com os relatórios da RC2, que registraram 28 testes. Esses resultados históricos não validam uma versão nova.

## Regra de passagem entre etapas

Em cada RC, importe e compile no Unity, examine o Console durante e após Play Mode, execute os testes afetados e percorra a campanha do início à fuga. Verifique sucesso, erro, cancelamento, repetição, pausa e retorno ao menu. Capture antes e depois com a mesma posição, direção e iluminação. Inspecione as imagens, inclusive com a lanterna e no modo econômico. Escute os trechos modificados. Diferencie capturas do Editor, renders de arte e evidências de aparelho.

Classifique cada critério como PASS, FAIL, BLOCKED ou NOT TESTED. P0 impede jogar ou terminar, P1 compromete mecânica, compreensão ou conforto, P2 indica inconsistência e P3 acabamento. Corrija todo P0/P1 e qualquer critério obrigatório que falhe antes de avançar. Repita o caso e as regressões relacionadas. Não enfraqueça testes para obter aprovação. Registre P2/P3 remanescentes com impacto. Não declare uma etapa concluída sem evidência.

RC3 a RC5 permitem validação técnica e visual no Editor. Faça também verificações físicas se disponíveis. Sem aparelho, registre a pendência e avance somente nas tarefas independentes. Na RC6, entregue a candidata instalável para teste mesmo se faltar o visor. A aprovação física é obrigatória para fechar a 1.0.

## RC3 • Arte, materiais e luz

Comece pelos defeitos visíveis no visor. Compare os enquadramentos da RC2 com os vídeos da faculdade. Preserve passagens, áreas de mira e linhas de visão. Aplique pequenos grupos de objetos com função narrativa e espaço livre em volta das pistas.

| Ambiente | Trabalho de acabamento |
|---|---|
| Sala inicial | Mochilas apoiadas, cadernos abertos, projetor e marcas de uso no quadro. Preserve a pergunta e os dois códigos. |
| Corredor | Cartazes acadêmicos plausíveis, iluminação de emergência discreta, reflexos suaves e lixeiras apoiadas no piso. Mantenha livre o piso tátil. |
| Laboratório | Código nos monitores secundários, cabos e periféricos coerentes. Diferencie a estação USB e a bandeja LAB. |
| Biblioteca | Varie altura e lombadas do acervo. Reforce a luz de leitura. Preserve as quatro capas coloridas, os símbolos, os números, a ordem central e Desfazer. |
| Escritório | Provas corrigidas, arquivos, caneca e documentos fictícios. Preserve quadro, monitor, teclado e puxador 03 em destaque. |
| Refeitório | Bandejas, máquina de bebidas e sinais de abandono recente. Deixe o notebook reconhecível da entrada. |
| Saída | Integre o leitor à parede e trate os três estados dos cartões, a trava e a iluminação da porta. |

Revise UVs, normais, faces invertidas, pivôs, escala, contatos, sombras, superfícies sobrepostas, objetos flutuantes e colisores. Reduza a aparência plástica com variação de rugosidade e materiais coerentes. Use luz pré-calculada e detalhes agrupados onde couber. Na lanterna, suavize o feixe, preserve o centro legível, use poeira sutil, som de acionamento e reflexos discretos. Garanta alternativa leve para Android.

**Aceite** • Compare sete pares de capturas e percorra os 16 pontos nos dois sentidos possíveis. Confira as duas faces das portas, os objetos do corredor e os cartões antes e depois da coleta. Passe a mira pelas quatro capas, pause e retorne. As cores devem persistir. Todos os alvos necessários devem permanecer acessíveis e legíveis em ambos os modos gráficos. Nenhum objeto decorativo pode interceptar a mira.

## RC4 • Suspense, som e refeitório

Implemente eventos por área, progresso e semente reproduzível. Use intervalos mínimos, silêncio entre eventos, limites por sala e prioridades. Alterne luz distante, porta batendo, maçaneta, passos atrás de uma porta, cadeira arrastando, monitor acordando, interferência e sombra breve em vidro. Use falhas leves da lanterna apenas em repouso, com versão estável no modo de conforto. Nunca dispare tudo junto.

Aproveite as gravações já tratadas. Compare com as originais antes de processar novamente. Use efeito de interfone moderado, estática curta, reverberação adequada ao ambiente, volume consistente e redução da música durante a fala. Preserve inteligibilidade, legendas e pausas. Priorize narrativa e confirmações sobre provocações. Ao acertar, encerre a fala e legenda de erro. Use reações contextualizadas a erros, cartões e saída somente quando o áudio combinar. Faça a trilha evoluir com a progressão sem encobrir pistas.

No refeitório, ao consultar o notebook, mostre um e-mail curto e fictício sobre a entrega do trabalho. Preserve a pista do prazo e a indicação do próximo destino. Depois da leitura, uma bandeja cai atrás do jogador e a luz oscila brevemente. Mantenha a fala inteligível e ofereça alternativa sem oscilação. O evento ocorre no máximo uma vez por partida e não trava a saída.

**Aceite** • Reproduza uma mesma semente duas vezes e compare com outra. Teste pausa durante áudio, troca de sala, reinício e retorno ao refeitório. Valide uma fuga com e outra sem o evento. Escute música, fala e efeitos juntos. Confira ausência de saturação audível, loops duplicados, legendas antigas e disparos durante menus. Teste 430 seguido de 403 no escritório e espere 60 segundos após cada coleta. Nenhuma captura ou patrulha.

## RC5 • Interações, abertura, interface e desfecho

- Preserve a sequência da abertura, a porta travando, a aparição breve do retrato, a fala, a escuridão e a ativação da lanterna. Use contraluz, sombra de contato e transição de luz para integrar o PNG ao ambiente. Preserve rosto, proporções e voz. Verifique as bordas nos dois olhos quando disponível.
- Refine o anel de mira, o retorno visual e os sons de teleporte, tecla, DEL, erro, acerto, USB, livro, gaveta, cartão e porta. Anime a pressão da tecla, o deslocamento curto do livro e a bandeja deslizando. Mantenha o alvo estável durante a confirmação. DEL apaga um único dígito. Uma permanência contínua gera uma única ação.
- Integre menu, logotipo original, tipografia, trilha e créditos ao campus. Reduza elementos simultâneos. Mantenha pausa fora do centro, dicas progressivas, volume, conforto e perfis de mira acessíveis. Não recoloque balões, painéis de depuração ou controles espalhados pelas paredes.
- Na saída, mostre o reconhecimento de cada credencial. Depois da terceira e da confirmação de fuga, coordene luz de emergência, redução da música, última transmissão, trava mecânica, abertura gradual e luz externa suave. Preserve o controle do olhar. Mostre tempo, erros, recorde por perfil e créditos após o término da fala. Evite repetir o áudio se o jogador continuar olhando para a saída.
- Credite Gustavo Henrique da Silva Barbosa Pereira e Louize Vinciaqui Garcia. Preserve autoria de terceiros e restrições das gravações.

**Aceite** • Teste os dois perfis. Desvie antes do prazo, mantenha a mira além dele, selecione o mesmo número após sair e voltar, apague e confirme. Pause durante a abertura, uma fala, uma gaveta e uma porta. Faça 50 ciclos de pausa. Verifique contagem estável de controles, fontes e eventos. Termine três vezes, confira recorde, tempo sem pausa, créditos, reinício e menu. Nenhuma duplicação, salto de etapa ou movimento forçado da câmera.

## RC6 • Auditoria completa e candidata Android

Congele novas funcionalidades. Execute a suíte completa do Unity Test Framework com todas as regressões anteriores e novas. Confira hierarquia, referências, materiais, ouvintes, câmera, cena ativa e ausência de professor móvel em runtime. Preserve a cobertura das 28 verificações da RC2. Investigue cada falha e cada novo aviso relevante.

### Roteiro obrigatório de campanha

1. Inicie pelo menu, veja a abertura e ligue a lanterna. Teste 8157 e depois 4362 com OK.
2. Tente a biblioteca sem LAB. Volte ao laboratório, levante o teclado, pegue o pendrive, conecte à esquerda e colete LAB.
3. Faça uma seleção incorreta, pause e use Desfazer. Complete Java, Redes, Banco de Dados e IA. Pegue BIB à direita.
4. Tente abrir a gaveta antes da senha. Digite 430 e corrija com 403 e OK. Confira o monitor. Mire no puxador 03 à esquerda, aguarde a bandeja e pegue PROF.
5. Tente sair com cartões faltando. Confirme que cartões repetidos não contam. Complete a fuga com os três distintos. Repita nos perfis padrão e clássico, alternando a visita ao refeitório.
6. Repita a sequência de estresse da RC2, incluindo 120 ações com semente 140726 e 100 pares de pausa e retorno. Verifique áudio, memória, reinício, foco e progresso.

### Desempenho e aparelho

Registre hardware, modo gráfico, resolução, duração, tempo de quadro mediano e p95, memória, alocações, chamadas de desenho, triângulos, tamanho do APK e aquecimento quando mensuráveis. Compare com a RC2 no mesmo ambiente. Contador indisponível ou zerado sem explicação é inconclusivo. Otimize gargalos medidos com compressão, mipmaps, reaproveitamento de materiais, visibilidade por distância e redução de efeitos. Não converta métricas do PC em promessa de FPS no celular.

Gere APK RC6 com versionCode crescente. Confira AAPT, apksigner, zipalign, CRC, SHA-256, versão, permissões, Cardboard, ARMv7 e ARM64 e compatibilidade de atualização. Preserve o pacote e os dados instalados. Nunca desinstale ou limpe dados sem autorização. Teste instalação limpa em ambiente separado quando disponível.

Use ao menos um Android real com Cardboard para uma partida completa e uma sessão contínua de 15 minutos ou mais. Registre modelo e condições. Avalie os dois olhos, giroscópio, deriva, recentralização, retorno do segundo plano, áudio em fones e alto-falante, leitura, conforto, aquecimento, recorde após reabrir e estabilidade. Se possível, repita em aparelho de outra faixa. Aceite evidência documentada do teste do usuário quando não houver ADB. Não exija um modelo específico nem prometa compatibilidade universal.

**Aceite** • Suíte verde, nenhuma regressão crítica, sem P0/P1, sem objetos quebrados ou texto essencial cortado, build íntegro e campanha física concluída com conforto. Se faltar aparelho, entregue RC6, relatório e roteiro curto ao jogador. Mantenha a 1.0 pendente. Corrija problemas relatados e revalide antes de promover.

## 1.0 • Fechamento

Depois da aprovação da RC6, promova o conteúdo validado. Atualize versão para 1.0.0 e incremente o código Android. Não introduza novidades nesta fase. Recompile, confira assinatura e integridade, repita o teste de instalação e a fuga no artefato final. Se houver regressão, reabra a candidata.

Atualize README, manual, créditos, licenças, histórico, guia dos enigmas e roteiro acadêmico em português natural. Inclua capturas reais identificadas e limitações. Gere APK e ZIP separados a partir da revisão correta. Preserve fontes Blender redistribuíveis, assets, scripts, .meta, Packages e ProjectSettings. Exclua caches, credenciais, chaves, fotos privadas, gravações brutas e material sem permissão. Confira CRC, hashes, extração em pasta limpa, importação Unity e Play Mode da cópia. Prepare as notas da release e mantenha a publicação remota condicionada à autorização.

## Registro obrigatório ao terminar cada etapa

Atualize Docs/qa/QA_STATE.md, BUG_TRACKER.md, TEST_RESULTS.md, VISUAL_REVIEW.md, PERFORMANCE_REPORT.md, CHANGELOG_QA.md e QA_AUDIT_REPORT.md com referências cruzadas. Guarde capturas, XML, métricas e hashes em Docs/qa/evidence/ por versão. Não duplique resultados nem exponha caminhos pessoais nos relatórios compartilháveis.

Informe em português, de forma breve, o que mudou, arquivos e commit, skills usadas, testes com contagens e evidências, problemas encontrados e corrigidos, pendências, critérios atendidos e próxima etapa. Separe trabalho no repositório, Blender, Unity Editor, APK verificado e aparelho físico. Nunca trate um build gerado como uma partida testada.

Comece agora pela comparação da RC2 com as referências e execute a RC3. Continue automaticamente após cada aprovação. Se houver bloqueio real, conclua o trabalho independente e indique exatamente a evidência ou intervenção necessária para prosseguir.
