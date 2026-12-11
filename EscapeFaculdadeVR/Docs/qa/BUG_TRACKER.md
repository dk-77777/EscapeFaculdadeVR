# Problemas de QA

| ID | Prioridade | Reprodução e causa |
|---|---|---|
| QA-01 | P1 | Toques legítimos em sequência podiam ser ignorados. A confirmação aplicava um intervalo fixo de 350 ms a todos os toques. A deduplicação agora usa o identificador e o início do toque, além da proteção existente por quadro. |
| QA-02 | P2 | Colete o cartão do laboratório, pause antes de a legenda sumir e retome. O teste anterior à correção recebeu a legenda antiga. A pausa desabilitava a renderização, mas o texto e seu prazo continuavam ativos. A saída do gameplay limpa a legenda e o HUD. |
| QA-03 | P1 | Após retomar no laboratório com a visão orientada para o menu, o teclado podia ocultar o controle de pausa. O teste por retículo encontrou espaço vazio ao tentar pausar novamente. Retomar agora conserva a posição dos controles no mesmo nó. A colocação também testa a linha de visão desde a câmera. |

As capturas de QA-02 e QA-03 registraram mensagens antigas e um controle oculto. O relato de instâncias duplicadas de balões em aparelho ainda requer reprodução física.
