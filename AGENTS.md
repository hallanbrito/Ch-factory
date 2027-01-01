# AGENTS.md — instruções para IAs neste repositório

Você está trabalhando no Ch-factory, uma fábrica de apps local-first. Antes de qualquer tarefa, leia [README.md](README.md), [STATUS.md](STATUS.md) e [docs/07-FLUXO-DE-TRABALHO.md](docs/07-FLUXO-DE-TRABALHO.md).

## Regras

1. **Trabalhe só na etapa/issue indicada.** Escopo, exclusões e critério de aceite dela são o contrato. Achou algo fora do escopo? Registre em [docs/backlog.md](docs/backlog.md), não implemente.
2. **Honestidade de estado.** Não declare funcionalidade, medição ou integração que não exista e não tenha sido provada. Cota não mensurável é "desconhecido".
3. **Nunca faça merge nem deploy.** Abra PR com evidências e pare no gate humano. Não commite direto na `main` nem use `push --force`.
4. **STATUS.md na mesma PR** de qualquer entrega, descrevendo o que foi integrado e os limites reais; checkboxes do ROADMAP também são atualizados na PR que fecha um marco.
5. **Documentação viva enxuta.** Não crie documento novo sem necessidade clara; prefira atualizar o documento dono do assunto. Decisão estrutural vira ADR curto em `docs/adr/`.
6. **Testes pequenos, um runner.** Runtime de IA e GitHub são fakes na suíte padrão; nada de teste que gasta cota ou depende de rede.
7. **Sem segredos** no código, nos testes ou nos documentos. Credencial nunca é registrada, só o fato do uso.
8. **Dados de cliente** só os necessários para a etapa; nada de dado pessoal real em fixture ou exemplo.
9. **Português** em documentos, issues e mensagens voltadas ao engenheiro/cliente; código segue as convenções da stack adotada.
10. **Na dúvida entre governança e produto, produto** — desde que os gates humanos e o isolamento de execução sejam respeitados.
