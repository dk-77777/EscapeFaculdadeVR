# Revisão visual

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
