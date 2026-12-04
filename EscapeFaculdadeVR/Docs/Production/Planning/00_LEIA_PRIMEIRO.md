# EscapeFaculdadeVR | Pacote de prompts para Codex

**Objetivo:** continuar o projeto Unity existente, entregar uma experiência VR de fuga e enigmas, com ambientes inspirados nos vídeos reais da faculdade, qualidade visual e funcionamento em Android/Cardboard. A modelagem final do professor está adiada.

## Como usar
1. Extraia este ZIP em uma pasta **fora** do repositório público, por exemplo `C:/Projetos/EscapeFaculdadeVR_Referencias/`. Os vídeos podem conter pessoas e informações privadas; não os publique no GitHub nem envie a serviços externos sem autorização. Não importe MP4/PDF/DOCX para `Assets/`.
2. Abra o repositório `https://github.com/dk-77777/EscapeFaculdadeVR` no Codex, usando como raiz Unity a subpasta `EscapeFaculdadeVR/` quando essa estrutura estiver presente. Informe o caminho absoluto deste pacote ao Codex. Use a cópia local atual; não descarte trabalho não commitado.
3. Envie primeiro `01_REGRAS_GLOBAIS.md`. Em seguida execute **um prompt por vez**, na ordem da tabela. Cada prompt é operacional: deve gerar alterações reais no projeto, não apenas sugestões. Releia as regras globais em cada etapa.
4. No fim de cada etapa, revise os arquivos alterados, o Console, o relatório de testes e as evidências visuais. Só avance quando os critérios críticos estiverem satisfeitos. Se um teste no aparelho estiver pendente, registre como NÃO VALIDADO; não simule aprovação. Não faça push, publicação, compras ou upload externo automaticamente.
5. Em novas sessões, informe o mesmo caminho do pacote e mande o agente ler `Docs/Production/STATUS.md` e os relatórios já produzidos, antes de retomar. Se o agente não tiver Unity MCP/Blender MCP, use as alternativas locais descritas nas regras, sem inventar acesso.

## Ordem de execução
| Nº | Prompt | Resultado |
|---|---|---|
| 01 | Auditoria e backup | Baseline reproduzível e diagnóstico |
| 02 | Android e Cardboard | APK mínimo estereoscópico |
| 03 | Retículo, teleporte e primeira porta | Vertical slice funcional sem controle 6DoF |
| 04 | Análise de vídeos e level design | Referências catalogadas e mapa graybox |
| 05 | Arquitetura modular | Kit arquitetônico e laboratório/corredor |
| 06 | Mobiliário e props | Prefabs do laboratório, corredor e refeitório |
| 07 | Texturas e materiais | Kit PBR otimizado e comparação visual |
| 08 | Mapa completo e integração | Ambientes conectados com navegação validada |
| 09 | Enigmas e progressão | Quatro puzzles, três cartões, saída |
| 10 | Iluminação e atmosfera | Estados visuais e conforto |
| 11 | Interface, narrativa e acessibilidade | Menu, objetivos, falas e finais |
| 12 | Áudio e efeitos | Áudio espacial e feedback |
| 13 | Professor provisório e IA | Antagonista fictício em proxy, perseguições e captura |
| 14 | Otimização e QA | Testes de desempenho, conforto e regressão |
| 15 | APK final e entrega | Build, documentação e evidências |

O arquivo `Futuro/16_MODELO_PROFESSOR_ADIADO.md` **não faz parte da execução atual**. Execute apenas se o usuário decidir retomar a modelagem, com referências autorizadas e validadas. O personagem temporário permite testar o jogo sem bloquear a entrega.

## Fontes
- Quatro aulas originais em `Referencias/Aulas/` (Aulas 06, 07, 08 e 09).
- Três vídeos originais em `Referencias/Videos/` (aprox. 30,4 segundos no total).
- `02_GUIA_DE_REFERENCIAS.md`: observações, limites e decisões de design.
- Documentação do repositório: `AGENTS.md`, `Docs/PUZZLES.md`, `Docs/DIALOGOS_E_EVENTOS.md`, `Docs/HIERARQUIA_CENA.txt`, `Docs/CHECKLIST_DESENVOLVIMENTO.md` e demais guias disponíveis.

O pacote é um plano executável, não uma implementação já concluída. Não houve alteração no Unity/GitHub nem teste em headset na criação deste ZIP.
