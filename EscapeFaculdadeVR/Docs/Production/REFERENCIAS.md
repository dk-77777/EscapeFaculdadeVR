# Fontes oficiais e aplicação

Planejamento oficial adotado em 2026-12-04: ZIP `EscapeFaculdadeVR_Prompts_Em_Ordem (1).zip`, SHA-256 `d42eb3426af3ff85583ca424ebc1f9902c574e9781f062b069ab0dab6497962f`. Os 27 arquivos foram extraídos e comparados byte a byte com as entradas do ZIP. `Evidence/01_planning_manifest.json` registra caminhos, tamanhos e hashes. A pasta `Planning/` conserva os 20 Markdown do pacote, sem substituir AGENTS.md nem transformar instruções didáticas em comandos de execução automática.

## Localização privada

Fontes: `C:/Users/ohtas/Documents/ChatGPT/EscapeFaculdadeVR_Referencias_20261204/EscapeFaculdadeVR_Prompts/`.
Extrações de texto, metadados, frames e catálogo visual: pasta irmã `analysis/`.
Vídeos, aulas e frames não foram copiados para Assets ou adicionados ao Git.

## Aulas lidas

| Fonte | Conteúdo analisado | Aplicação ao Escape |
|---|---|---|
| Aula 06, PDF, 30 páginas | Cardboard 1.36.0 no ambiente didático Unity 6.3, HelloCardboard, Android, Gradle, câmera e build | Estéreo e 3DoF; primeiro validar amostra. Altura Y=6.6 e valores didáticos não são universais. Compatibilidade com 6000.6.7f1 ainda depende de teste. |
| Aula 07, PDF, 30 páginas | AR Foundation/ARCore, catálogo, interação, importação de luminária, URP, pivô e prefab | Reaproveitar conversão seletiva de materiais, escala, colliders e organização. Não importar AR Session, AR Transformer ou dependência de câmera real para a campanha. |
| Aula 08, DOCX | Retículo, confirmação, teleporte, destinos, Pickup, partículas e coleta | Uma confirmação por ação, reuso de sistemas. Corrigir limitação do exemplo que filtra apenas Interactive: obstáculos também precisam bloquear o raio. |
| Aula 09, DOCX | Estados contextuais, objeto filho da câmera, física, conclusão e mensagem 3D | Aproveitar estados e legibilidade estereoscópica; arma, projétil e bloqueio de teleporte do exercício não são requisitos do Escape. |

Também lidos os dois DOCX de Docs, PUZZLES.md, DIALOGOS_E_EVENTOS.md, CHECKLIST_DESENVOLVIMENTO.md e HIERARQUIA_CENA.txt. Os guias antigos descrevem criação inicial, OpenXR e cronograma histórico; não autorizam recriar a base nem comprovam implementação. A plataforma atual de referência é Android/Cardboard.

## Vídeos analisados

Decodificação completa local por FFmpeg 9.0.2, autorrotação preservada (-90 graus nos três arquivos); inspeção visual de 30 amostras distribuídas em 1 fps. Durações verificadas: 12,33 s, 4,33 s e 13,73 s. Não houve transcrição do áudio nem inspeção manual de cada frame. Catálogo privado: `analysis/VIDEO_REVIEW.md`.

| Trecho | Elementos confirmados | Uso posterior |
|---|---|---|
| Laboratório, vídeo 21.21.48 | Bancadas claras, monitores escuros com suportes prateados, cadeiras azuis, quadro branco, janela reticulada, ar-condicionado, teto modular, piso ocre refletivo | Kit arquitetônico e mobiliário; materiais estimados sob luz neutra |
| Corredor, vídeo 21.21.50 | Piso tátil longitudinal, janelas internas repetidas, paredes claras, rodapé cinza, porta de vidro e faixa vermelha | Linguagem do corredor; escala ainda estimada |
| Circulação/refeitório, vídeo 21.21.55 | Vaso, vidro, mesas claras, cadeiras metálicas cinza, colunas, janelas horizontais, ventiladores, piso cinza e luminárias retangulares | Expansão coerente; sem presumir conexão física com laboratório |

Não há planta completa ou medidas reais. Biblioteca, sala do professor e saída serão espaços fictícios coerentes. Nenhuma pessoa dos vídeos será reproduzida; professor apenas proxy genérico. Sem quinto puzzle obrigatório.
