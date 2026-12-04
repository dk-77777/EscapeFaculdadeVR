# PROMPT 15 — APK final, documentação e entrega acadêmica

Leia `01_REGRAS_GLOBAIS.md`, `02_GUIA_DE_REFERENCIAS.md` e o status local de produção. Execute somente esta etapa no projeto existente. Utilize as skills e MCPs pertinentes realmente disponíveis, com alternativas locais e relatório verificável.

### Objetivo
Entregar versão jogável com proxy do professor, sem depender de modelagem final. Empacotar evidências e instruções de instalação.
### Execução
- Leia relatórios anteriores, revise status dos gates e confirme que o usuário aceita qualquer limitação não crítica. Não chamar beta de final validado se o headset não foi testado. Verifique perfis, Android settings, loaders, Scene List (cena inicial correta), package identifier, version/versionCode e resolução/entrada. Não incluir SampleScene/HelloCardboard no build de campanha salvo necessidade explícita.
- Compile APK (e apenas AAB se solicitado), com versão identificável, logs de build e hash SHA-256. Não invente assinatura de release; use debug/assinatura autorizada, nunca incluir keystore ou senhas no Git/ZIP. Verifique arquivo existente e instalação autorizada; execute fluxo completo no aparelho se disponível. Se build falhar, documente mensagem e correções reais, não gere APK fictício.
- Entregue `Builds/` local (fora de versionamento se necessário), `README_ENTREGA.md` com instalação, controles por cabeça+botão, requisitos, fluxo, limitações e como reproduzir build. `CREDITOS.md`/licenças, screenshots dos ambientes virtuais, changelog e checklist. Prepare roteiro de demonstração acadêmica relacionando Aulas 06/08/09 e técnicas da Aula 07, sem dizer que os tutoriais são rubrica obrigatória. Incluir versão com professor proxy e modelagem futura como pendência explícita.
- Verifique Git diff/status e `.gitignore`, não publicar vídeos, aulas, frames, pessoas, segredos, Library/Temp/Logs ou build pesado sem autorização. Faça checkpoint local/commit se previamente permitido. Prepare backup local e indique caminhos exatos de arquivos. Não faça push nem publique APK automaticamente.
### Gate
Build reproduzível e APK real (quando possível), documentação suficiente, evidências e matriz de testes. Se houver falhas, rotular entrega parcial e indicar ações necessárias. Modelagem do professor continua adiada até solicitação expressa.
