# Revisão visual

## Professor na versão 1.0.0-beta.4

O [retrato em cena](evidence/beta4-professor.png) conserva o rosto e a malha da [beta.3](evidence/beta3-professor.png). O ajuste do PNG dá volume aos braços cruzados e suaviza o reflexo claro no antebraço. A comparação dos pixels RGBA confirmou que a área acima das mangas e a parte inferior do corpo ficaram intactas.

O [teste da abertura](evidence/beta4-professor.xml) passou no Play Mode. O [build Android](../Production/Evidence/entrega-1.0.0-beta.4-build.json) terminou com 347 avisos, dos quais 320 são do shader ConvGeneric. A [validação XR](../Production/Evidence/entrega-1.0.0-beta.4-validacao-xr.json) registrou um aviso da amostra de mãos. A assinatura v2 corresponde à da beta.3. Sem dispositivo Android conectado para testar.

SHA-256 do APK `8c16b069669e912a827ff6ba0f474c2f25fd364c335c9414a4f41f605fbce3c3`.

## Professor na versão 1.0.0-beta.3

Na [captura de Play Mode](evidence/beta3-professor.png), a malha plana do professor mantém o queixo na mesma altura e reduz a largura da cabeça em 11%. A faixa entre a linha do cabelo e as sobrancelhas tem 67% da altura anterior. O ajuste termina na base do pescoço. O PNG, a câmera, a pose e as falas foram preservados.

O [teste da abertura](evidence/beta3-professor.xml) passou com pausa, retomada, apagão, interruptor e reinício. O [build Android](../Production/Evidence/entrega-1.0.0-beta.3-build.json) e a [validação XR](../Production/Evidence/entrega-1.0.0-beta.3-validacao-xr.json) terminaram sem erros. O log inclui avisos de shaders de inferência. O APK inclui a malha ProfessorProporcoes, a textura e as bibliotecas Cardboard para ARMv7 e ARM64. A assinatura v2 tem o mesmo certificado da beta.2. Não houve teste em aparelho físico.

SHA-256 do APK `a5b08a42f8b4c9b2ea1923d8e103b8fc354a6a3ed0ba71c47a11815c84ae9c92`.

## Pausa e mensagens

- Menu principal e pausa foram inspecionados em capturas reais de Play Mode. Os botões têm contraste e os painéis mantêm uma ação principal em destaque.
- A captura de retomada reproduziu a sobreposição do teclado do laboratório com o botão de pausa. A posição do botão passa a depender do nó, com verificação de linha de visão.
- A legenda do primeiro cartão foi revisada como notificação temporária. O objetivo e a contagem de cartões permanecem disponíveis na retomada. [Antes](evidence/QA_Pausa_Antes_resume_after_caption.png) · [Durante a pausa](evidence/QA_Final_pause_during_caption.png) · [Depois](evidence/QA_Final_resume_after_caption.png)
- A revisão por capturas cobriu laboratório, biblioteca, sala do professor, refeitório, saída, opções, controles, alerta e vitória. A suíte de navegação percorreu os 16 nós por retículo. [Visão geral](evidence/campanha-visao-geral.png)

As imagens são monoscópicas. Legibilidade estereoscópica e conforto dependem do teste em visor.

## Aparição e detalhes do campus

A [abertura](evidence/retrato-abertura.png) usa a mesma voz e um recorte 2D de braços cruzados. A posição do recorte avançou 39 cm em direção ao jogador. A mira fica oculta durante a fala enquanto não há alvo disponível. Ela reaparece para a pausa e para o [interruptor no apagão](evidence/retrato-apagao.png). O [anel de foco](evidence/retrato-anel.png) continua indicando os três segundos de interação.

Os [armários vinho](evidence/retrato-armarios.png) seguem o vídeo da circulação do refeitório. A posição e as medidas são estimativas. As [mesas de estudo](evidence/retrato-biblioteca.png) receberam livros e folhas. A [luminária da sala do professor](evidence/retrato-mesa.png) tem um foco quente calculado no shader de penumbra. Esse foco fica fixo no espaço e precisa ser reposicionado se a mesa mudar de lugar. Os sete vasos mantiveram os pontos e colisores anteriores, inclusive no [corredor](evidence/retrato-corredor.png) e no [refeitório](evidence/retrato-refeitorio.png). Os novos objetos são decorativos e não contam como pistas.

O arquivo [Acervo.blend](../../../SourceArt/Environment/Acervo.blend) inclui as seis texturas. O [script do Blender](../../../Tools/Production/campus_cc0.py) usa os glTF 1K listados em [procedência](../Production/ASSET_LICENSES.md). Os cinco prefabs ficam em `Assets/_EscapeFaculdade/Art/Environment/CampusCC0`. As capturas são de uma câmera monoscópica do Play Mode. Não houve medição de desempenho em Android nem avaliação em visor nesta revisão.

Os [quatro testes selecionados](evidence/retrato.xml) passaram no Unity 6000.6.7f1. Eles cobriram a fala com pausa, o apagão e o reinício, a interação por olhar sem cliques, o percurso pelos 16 pontos e a campanha até a vitória. O teste de vitória desativa a perseguição para isolar a progressão. O XML omite os caminhos pessoais.
