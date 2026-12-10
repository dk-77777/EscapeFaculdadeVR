# Professor low poly

Na revisão da cabeça da Mint, o contorno inferior da barba foi encurtado na malha e recebeu um tom castanho. As mechas do topo ganharam formas irregulares na própria geometria.

A cabeça usada no jogo vem do asset [Bearded Man Head, da Mint](https://mint.gg/free-3d-models/bearded-man-head), publicado sob CC0 1.0. A adaptação reduz a malha, ajusta o encaixe no pescoço e reaproveita os óculos do professor. O arquivo editável é `ArteProfessor/LowPoly/ProfessorReferencia/Professor_Cabeca_Mint.blend`. Na mesma pasta estão o GLB original da Mint e `adaptar_cabeca_mint.py`, que aplica a adaptação a partir de `Professor_Modelagem.blend`. O exportador `exportar.py` gera o FBX de jogo a partir da versão aberta.

O visual do antagonista fica em `Assets/_EscapeFaculdade/Art/Professor/Referencia/Professor_Referencia.fbx`. O prefab `Assets/_EscapeFaculdade/Prefabs/ProfessorProvisorio.prefab` mantém a ligação com o agente da campanha. O modelo no Unity usa uma pose de descanso com os braços baixos e o componente `ProfessorGait` acompanha a distância percorrida pelo agente.

Na versão anterior, construída no Blender em pose T a partir da folha aprovada, olhos, pálpebras e barba foram modelados sobre a cabeça original. Essa versão está em `Professor_Modelagem.blend`.

Na revisão dos olhos e da barba, a comparação dos arquivos Blender confirmou a igualdade das quatro malhas do corpo, de seus materiais e pesos e dos 18 ossos. O FBX do jogo tem cinco malhas. As vistas do rosto ficam em `ArteProfessor/LowPoly/ProfessorReferencia/`, na raiz do repositório.

Na primeira comparação ortográfica em pose T, a área de interseção dividida pela união dos contornos ficou em 90,9% na frente e 91,8% no perfil. As imagens foram alinhadas pela escala e pelos pontos de origem usados na modelagem. A métrica cobre apenas a silhueta e antecede a revisão facial.
