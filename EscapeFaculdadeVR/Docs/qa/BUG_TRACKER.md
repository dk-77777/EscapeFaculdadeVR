# Problemas de QA

## RC2 · 15/12/2026

| ID | Grau | Reprodução e causa | Correção |
|---|---|---|---|
| QA-09 | P2 | Ao olhar para as quatro capas em sequência, a saída do foco restaurava o cinza do teclado compartilhado. | Guardar e restaurar o bloco original de propriedades de cada renderizador. |
| QA-10 | P2 | A lixeira parecia cortada vista de cima. O exportador invertia a ordem dos vértices após uma rotação que já conservava a orientação. Havia 6.488 faces em desacordo com suas normais. | Corrigir a exportação no Blender e verificar cada triângulo, inclusive os novos, por produto escalar. |
| QA-11 | P2 | Capas encostadas, folha lateral pequena e rótulos duplicados dificultavam associar a sequência aos alvos. | Centralizar a ordem, separar as áreas de mira e identificar a posição aceita na própria capa. |
| QA-12 | P1 | No escritório, acertar a senha revelava uma referência a uma gaveta fora do enquadramento. Antes do acerto o monitor ficava em branco. | Mostrar o pré-requisito, a composição da senha, o lado do puxador e a ação de coleta por etapa. Ampliar a área de mira do puxador. |
| QA-13 | P2 | Corrigir 430 para 403 imediatamente deixava a voz e a legenda de erro sobre a confirmação. | Encerrar a provocação do teclado ao acertar. O ajuste preserva as falas de história. |

A [revisão visual](VISUAL_REVIEW.md) e os [testes](TEST_RESULTS.md) registram a cobertura e as limitações.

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
