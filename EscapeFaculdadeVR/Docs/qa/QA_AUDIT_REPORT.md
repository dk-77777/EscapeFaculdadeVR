# Auditoria da campanha

Foram corrigidos três problemas. A confirmação descartava toques distintos durante 350 ms. A legenda interrompida voltava depois da pausa. O teclado ocultava controles de pausa e reinício no laboratório. O novo posicionamento testa as linhas de visão desde a câmera. [Reprodução e causas](BUG_TRACKER.md)

Os 15 testes de Play Mode passaram. O teste de navegação percorreu os 16 nós. A suíte também confirmou os quatro enigmas, os três cartões, vitória, derrota, reinício, pausa durante abertura de porta e 50 ciclos no mesmo local. [Resultados](TEST_RESULTS.md)

A auditoria técnica da cena encontrou 1 câmera, 388 colisores e zero scripts ausentes, referências ausentes ou materiais inválidos no escopo da ferramenta. [Auditoria da cena](evidence/qa_editor_audit.json)

As comparações visuais da pausa, dos menus e dos ambientes foram feitas no Editor. A medição de navegação também é local. Estéreo, legibilidade, conforto, acionamento e desempenho em Android/Cardboard exigem um aparelho conectado. [Revisão visual](VISUAL_REVIEW.md) · [Métricas](PERFORMANCE_REPORT.md)
