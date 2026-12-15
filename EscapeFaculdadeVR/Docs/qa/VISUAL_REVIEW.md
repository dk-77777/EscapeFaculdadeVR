# Revisão visual

## RC2 · 15/12/2026

As três capturas do jogador mostraram objetos vazados, capas cinza e uma pista sem orientação para a próxima ação. O teste monoscópico no Unity reproduz a campanha com uma câmera auxiliar, sem a distorção do Cardboard. As imagens originais do telefone permanecem fora do pacote.

| Área | Comparação no Editor |
|---|---|
| Biblioteca | [RC1 na entrada](evidence/VR2Base_acervo.png) e [RC2 com LAB](evidence/VR2Final_livros.png). O suporte central substitui a prancheta lateral. Páginas, lombadas, ícones em relevo e títulos separam os quatro alvos. As cores deixam de se perder depois do foco. [Um erro mantém o marcador anterior](evidence/VR2Final_ordem.png). |
| Escritório | [Quadro antigo](evidence/VR2Base_escritorio.png) e [novo quadro e monitor](evidence/VR2Final_senha.png). A revisão reduziu a linha que excedia a margem. O retorno do rádio [ainda aparecia ao acertar](evidence/VR2Focus_professor_file.png) e foi [corrigido](evidence/VR2Final_professor_file.png). |
| Gaveta | [Primeira tentativa com texto pequeno](evidence/VR2Fix_puxador.png), [puxador revisado](evidence/VR2Final_puxador.png) e [cartão na bandeja](evidence/VR2Final_gaveta.png). A faixa de altura conferida em mundo vai de 3 a 8,5 cm. A leitura sob as lentes ainda depende de teste em aparelho. |
| Corredor | [Lixeira com lanterna](evidence/VR2Final_lixeira.png). A base fecha e a borda superior fica visível. |

A passagem em luz neutra inspecionou sala inicial, laboratório, corredor, biblioteca, escritório, refeitório e hall. A câmera de inspeção pode mostrar legendas em posição diferente do olhar do jogador. O expositor está no lote de detalhes da biblioteca para limitar o custo de renderização.

## Beta.9 · lanterna e patrulha

Capturas de Play Mode com câmera de verificação mono de 1280 × 720. O fundo do [corredor](evidence/qa9-noturno.png) escurece com a distância. O [interruptor âmbar](evidence/qa9-escuro.png) orienta a primeira ação. Com a [lanterna ligada](evidence/qa9-noite.png), o foco segue a mira. O [cartão do laboratório](evidence/qa9-cartao_lab.png) e o [teclado](evidence/qa9-anel.png) permanecem legíveis ao olhar para eles.

O [professor no alerta](evidence/qa9-ameaca.png) se vira para o jogador. A projeção frontal do [retrato na malha](evidence/qa9-professor_perto.png) mantém os óculos modelados e a textura original nas laterais. A sombra no chão é uma aproximação de contato. O professor ainda pode cobrir visualmente parte do círculo ao passar à frente dele. A malha não bloqueia o raio de seleção. A [vitória](evidence/qa9-fuga.png) remove a confirmação da porta.

## Leitura e consistência na beta.8

| Estado | Antes | Depois |
| --- | --- | --- |
| Coleta no laboratório | [Mensagem em duas linhas](evidence/qa8-antes-coleta.png) sobre a bancada, sem gravação associada | [Confirmação em uma linha](evidence/qa8-coleta.png) abaixo do monitor. A mensagem informa o cartão e a próxima sala e desaparece antes da próxima seleção por olhar. |
| Teclado inicial | [LIM](evidence/qa8-antes-teclado.png) divergia dos outros painéis | [DEL](evidence/qa8-teclado.png) ocupa a mesma posição nos quatro teclados. |

As comparações usam câmeras monoculares de Play Mode, com o mesmo enquadramento por par.

Na [pausa](evidence/qa8-pausa.png), apenas um painel mostra o objetivo e a quantidade de cartões. A [retomada](evidence/qa8-retomada.png) não exibe a legenda interrompida. Os [controles](evidence/qa8-controles.png) usam o mesmo rótulo do teclado.

Ao registrar os três cartões, a [placa de saída](evidence/qa8-porta.png) aparece no vão da porta. O texto permanecia visível [atrás da vitória](evidence/qa8-antes-vitoria.png). A [captura após o ajuste](evidence/qa8-vitoria.png) mostra a mensagem final e a opção de reiniciar sem a placa.

A revisão incluiu a abertura, apagão, sala inicial, corredor, armários, laboratório, biblioteca, [gaveta 03](evidence/qa8-professor.png), refeitório, leitor, vitória e derrota. As câmeras auxiliares de inspeção de ambiente podem mostrar textos do jogador de lado ou à distância. O teste de mira usa a orientação da câmera do jogador.

## Patrulha e coleta na versão 1.0.0-beta.7

As três imagens do teste em Cardboard mostravam o professor de costas no corredor, a bandeja do laboratório e a patrulha vista pelo vidro da sala. O prefab do professor usava materiais de cenário. O cartão ficava atrás da borda frontal da gaveta.

| Captura em Play Mode | O que conferir |
| --- | --- |
| [Corredor](evidence/beta7-corredor.png) e [aproximação](evidence/beta7-professor.png) | Óculos, barba, camiseta oliva, braços e calça. A legenda do interfone deve permanecer legível na frente do modelo. |
| [Alerta](evidence/beta7-alerta.png) | A fala do corredor dá lugar ao aviso de perseguição. |
| [Laboratório](evidence/beta7-cartao.png) e [biblioteca](evidence/beta7-biblioteca.png) | A bandeja sai, o cartão se ergue e a identificação fica acima da borda da gaveta. |

As imagens são monoculares. O teste posiciona o professor de frente para a câmera para conferir seus materiais. A luminosidade e a leitura em estéreo pelo vidro ainda precisam de verificação em aparelho Android.

## Informática básica na versão 1.0.0-beta.6

A [lousa inicial](evidence/beta6-informatica.png) apresenta dois equipamentos e um código para cada um. A pergunta pode ser resolvida por quem ainda não estudou programação. O [teste de campanha no Editor](evidence/beta6-efvrFacil06.xml) confirmou que a escolha do monitor mantém a porta fechada e que a tentativa seguinte com o código do teclado permite avançar. O percurso terminou na vitória.

O [build Android](../Production/Evidence/entrega-1.0.0-beta.6-build.json) terminou sem erros e com 347 avisos, 320 deles em ConvGeneric. A [validação XR](../Production/Evidence/entrega-1.0.0-beta.6-validacao-xr.json) registrou um aviso da amostra de mãos. O APK de código 7 contém ARMv7 e ARM64 e usa a mesma assinatura v2 da beta.5. Sem dispositivo conectado para validar a leitura em estéreo.

SHA-256 do APK `0002734cb1a5ffd89ea3b51f1a6d9f6e355a4e685dae7faa059474416a8554b1`.

## Bancadas e iluminação na versão 1.0.0-beta.5

As seis capturas do celular mostram degraus de cor nas regiões escuras, inclusive em objetos. A perda de precisão na renderização em baixa luminosidade é uma hipótese. A câmera dos testes do Editor usa uma textura própria e desativa o XR. Ela não reproduz a conversão de cor e a distorção do visor do aparelho.

No perfil Android, a câmera pede uma textura intermediária HDR quando a GPU permite renderizar e misturar cores em B10G11R11. O MSAA passou de 4 para 2 amostras para limitar o custo. O efeito de noite usa um piso de luz mais neutro e ruído espacial estável, com compensação maior em LDR. As novas sombras de contato usam malhas pequenas, sem luzes dinâmicas adicionais. O comportamento relevante pode ser conferido na [implementação GLES do Cardboard 1.36](https://github.com/googlevr/cardboard/blob/v1.36.0/sdk/unity/xr_unity_plugin/opengl_es3_renderer.cc) e no pacote URP instalado, em `UniversalRenderPipeline.UpdateCameraData` e `UniversalCameraData.requireSrgbConversion`.

Como controle numérico, foram amostrados 2.048 valores lineares equidistantes entre 0,001 e 0,025. Arredondar para UNorm8 antes de converter para sRGB de 8 bits preservou 7 níveis, com salto máximo de 13. Simular a mantissa de 5 e 6 bits do formato flutuante antes da mesma conversão preservou 42 níveis, com salto máximo de 1. Esse ensaio isola a quantização. Ele não mede a tela, o formato efetivamente escolhido pelo driver ou o desempenho do aparelho.

| Local | Conferência no Editor |
| --- | --- |
| [Abertura](evidence/beta5-abertura.png) | Retrato original sobre uma superfície com relevo e movimento sutil de respiração. A profundidade do rosto e do corpo é estimada. |
| [Sala inicial](evidence/beta5-java.png) | Percurso inverso de um vetor em Java, com a dica na lousa e a combinação anterior. |
| [Laboratório](evidence/beta5-bancada.png) | Bilhete no monitor, ordem na lousa, teclado e [pista revelada](evidence/beta5-laboratorio.png) na mesa. |
| [Biblioteca](evidence/beta5-biblioteca.png) | Prancheta e terminal sobre o balcão. As etiquetas ficam acima dos livros. |
| [Sala do professor](evidence/beta5-escritorio.png) | Calendário preso ao quadro, teclado na mesa e mensagem no monitor após acertar a senha. |
| [Refeitório](evidence/beta5-refeitorio.png) | Notebook indica a sala seguinte e o total de cartões. [Carrinho de café](evidence/beta5-cafe.png) e louça nas mesas. |
| [Saída fechada](evidence/beta5-porta.png) | O [leitor de parede](evidence/beta5-leitor.png) sinaliza cada cartão. A [confirmação](evidence/beta5-saida.png) fica visível quando a porta termina de abrir. |

A [suíte de Play Mode](evidence/beta5-efvrFinal05.xml) passou em 17 de 17 testes. Após alinhar os textos da cantina, o contador do leitor e afastar mais a prancheta, a [campanha foi repetida](evidence/beta5-efvrLayout05.xml) até a vitória com uma verificação de foco em todas as teclas da biblioteca.

No celular, repetir a abertura e observar o [corredor](evidence/beta5-corredor.png), as paredes do laboratório e as laterais da biblioteca com a cabeça parada e em movimento. Comparar os dois olhos, a legibilidade no limite do feixe, os degraus azulados, o conforto da aparição e a taxa de quadros após aquecimento. ADB sem aparelho conectado durante esta revisão.

O [build Android](../Production/Evidence/entrega-1.0.0-beta.5-build.json) gerou 88.474.081 bytes, sem erros e com 350 avisos, dos quais 320 em ConvGeneric. Os shaders Presenca, Contato e Penumbra compilaram para GLES3. A [validação XR](../Production/Evidence/entrega-1.0.0-beta.5-validacao-xr.json) registrou um aviso na amostra de mãos. A conferência com aapt, apksigner e zipalign confirmou o código 6, ARMv7 e ARM64, assinatura v2 com o certificado da beta.4 e alinhamento de 4 bytes.

SHA-256 do APK `19bc7f4766413698f34446d085c3388acdde8fa3dc2c92b7caefc4aec5a0c971`.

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
