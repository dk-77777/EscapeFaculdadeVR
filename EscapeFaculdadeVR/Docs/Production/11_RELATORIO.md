# Prompt 11 — Interface, narrativa e experiência em VR

Data: 2026-12-04. Estado: VALIDADO EDITOR.

A interface amplia a linguagem das placas do campus que já existe na cena. Os menus usam uma placa escura, texto claro, uma faixa vermelha e um botão principal azul. O cenário continua visível ao redor. Os painéis ficam perto de 1,9 m do ponto de vista sempre que há espaço livre, em vez de acompanhar a rotação da cabeça. Uma placa de objetivo e uma ação de pausa são posicionadas no ambiente a cada teleporte.

A abertura apresenta o contexto do trabalho feito com IA e o objetivo de sair da sala. O menu inicial oferece iniciar, controles, opções e créditos. Durante a partida, pausa oferece continuar, ajuda, opções e reinício. As opções ajustam volume em passos de 20% e a variação de luz. Os valores são apresentados por texto e persistem localmente. A pausa congela a simulação, mantém a interação por olhar ativa e impede captura. Vitória e derrota reutilizam o painel validado na etapa 09.

Os objetivos mostram para onde ir e a quantidade de cartões. Depois do primeiro cartão, duas falas aparecem como legenda temporária. O arquivo no computador, a gaveta 03 e a piada sobre o dia 4 continuam ligados à história. O retículo oficial conserva a confirmação existente. Cor e espessura do anel distinguem neutro, foco, bloqueio e confirmação. Configurações e objetivos também usam texto para comunicar estado.

## Arquivos, design e validação

- Game.unity recebe seis páginas de menu, legenda, objetivo, pausa e integração com eventos. CampusMenus.cs aplica o estado da partida e persiste preferências. ReticleFeedback.cs modifica apenas a aparência do retículo.
- GameManager.cs, VRInteractable.cs e VRGazeInteractor.cs estendem a pausa e o feedback, preservando os defaults das cenas históricas. CampusMenusSetup.cs monta a interface. Os materiais de placa são originais e usam URP Unlit.
- CampusMenusTests.cs cobre o fluxo do menu. As suítes de navegação e da campanha passam pela abertura ao carregar a cena principal. Evidence/11_* guarda a auditoria, as imagens e o XML de testes.
- Skill Impeccable 4.5.1 utilizada como revisão de uma interface dentro de um jogo existente. O comando context foi executado no repositório. Foram consultados new-work e craft-floor para manter a linguagem acadêmica, distinguir ação principal e secundárias e revisar contraste e hierarquia. As diretrizes específicas para DOM, navegador ou redesenho de identidade não se aplicam à interface espacial do Unity.
- Unity 6000.6.7f1 CLI e Unity Test Framework, física/raycast, Direct3D11, PowerShell, apply_patch e Git. Unity MCP não está disponível na sessão. As capturas usam a implementação real, sem comps raster ou recursos acadêmicos privados.

A largura do painel é 1,67 m. A 1,92 m, ela ocupa aproximadamente 47° na horizontal. Os botões principais usam altura de cerca de 0,17 m, aproximadamente 5° nessa distância. São metas geométricas, sem afirmar conforto ou legibilidade medidos em um visor físico. O cenário usa os lightmaps já aprovados. Som de narrativa e perseguição permanecem nas seguintes etapas. O protótipo Android anterior não contém a interface desta etapa.

A primeira revisão encontrou títulos quebrados e textos sobrepostos, além de marcadores que não reapareciam após a introdução. O ajuste reduziu os textos, separou os blocos e passou a atualizar a rede de teleporte ao trocar de estado. A auditoria do Editor terminou com saída 0 e detectou 7.481 objetos, uma câmera, 388 colliders e zero scripts, referências ou materiais inválidos. Arquivos de diagnóstico ficam em Evidence/11_*.

Nove testes Play Mode passaram com zero falhas. A revisão da pausa também verificou as laterais do painel para evitar sobreposição com o cenário e retirou texto redundante. O teste direcionado de menu passou de novo após esse ajuste, com captura revisada. Foram verificados ajuda, créditos, alterações de volume e conforto, retorno dos marcadores, bloqueio de captura na pausa, continuação e reinício por retículo. [Suíte completa](Evidence/11_playmode_results.xml) · [Revisão do painel de pausa](Evidence/11_menu_spacing_results.xml)

Próxima etapa: Prompt 12, áudio e efeitos.
