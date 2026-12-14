# Problemas de QA

## Regressões da beta.7

| ID | Prioridade | Reprodução no Editor e causa |
|---|---|---|
| QA-04 | P1 | Na pausa, enviar diretamente os eventos do dígito 3 após 4, do nó start e do cartão LAB. O visor recebeu 43, o nó mudou e o cartão entrou no inventário. A mira já recusava esses comandos, mas os métodos públicos ainda permitiam alterar o estado. |
| QA-05 | P2 | Acionar uma tecla e pausar no quadro seguinte. O AudioSource do efeito continuava tocando. Os loops e o rádio respeitavam a pausa, mas PlayOneShot tem relógio próprio. |
| QA-06 | P2 | Coletar LAB e olhar para a parede. O sistema mantinha a contagem antiga em Status e uma frase sem voz sobre a bancada por sete segundos. Dois componentes escreviam confirmações independentes. |
| QA-07 | P3 | A ajuda e a primeira sala indicavam LIM. Os outros três teclados indicavam DEL para a mesma ação. |
| QA-08 | P2 | Confirmar a saída mantendo o olhar para a porta. A placa continuava ativa por trás do texto da vitória. [Captura antes da correção](evidence/qa8-antes-vitoria.png). |

[Resultados de reprodução](evidence/qa8-repro.xml) · [Captura da coleta anterior](evidence/qa8-antes-coleta.png)

## Histórico

| ID | Prioridade | Reprodução e causa |
|---|---|---|
| QA-01 | P1 | Toques legítimos em sequência podiam ser ignorados. A confirmação aplicava um intervalo fixo de 350 ms a todos os toques. A deduplicação agora usa o identificador e o início do toque, além da proteção existente por quadro. |
| QA-02 | P2 | Colete o cartão do laboratório, pause antes de a legenda sumir e retome. O teste anterior à correção recebeu a legenda antiga. A pausa desabilitava a renderização, mas o texto e seu prazo continuavam ativos. A saída do gameplay limpa a legenda e o HUD. |
| QA-03 | P1 | Após retomar no laboratório com a visão orientada para o menu, o teclado podia ocultar o controle de pausa. O teste por retículo encontrou espaço vazio ao tentar pausar novamente. Retomar agora conserva a posição dos controles no mesmo nó. A colocação também testa a linha de visão desde a câmera. |

As capturas de QA-02 e QA-03 registraram mensagens antigas e um controle oculto. O relato de instâncias duplicadas de balões em aparelho ainda requer reprodução física.
