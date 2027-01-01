# 05 — Contrato de runtime de IA

Como a fábrica conversa com uma IA instalada via CLI na máquina do engenheiro. O contrato é por **perfil de trabalho**, nunca por ferramenta nomeada: cada IA concreta entra como adapter que implementa este contrato.

## Operações

- **discover** — o adapter declara: nome, perfis que atende (ex.: implementar, auditar, documentar), como é invocado, capacidades (edita arquivos? roda testes?) e limites conhecidos.
- **execute** — recebe uma Etapa (objetivo, escopo, exclusões, critério de aceite, baseline) e um workspace/branch próprios; devolve um identificador de execução e transmite logs.
- **status** — estado atual da execução, na mesma máquina de estados do modelo de dados: `disparada`, `rodando`, `concluida`, `cancelada`, `falhou`, `interrompida` — com última atividade.
- **cancel** — para a execução de forma limpa: processo encerrado, workspace preservado para inspeção, estado final `cancelada` com motivo.
- **resume** — retoma execução interrompida quando o runtime suporta; quando não suporta, a fábrica encerra como `interrompida` e oferece nova execução. Nunca finge retomada.

## Regras de execução

- Uma execução = uma etapa = um workspace = uma branch. Nada de duas IAs no mesmo workspace ao mesmo tempo.
- O runtime trabalha dentro do sandbox definido em [06-SEGURANCA.md](06-SEGURANCA.md); fora dele, não escreve.
- Resultado esperado: código na branch + evidências (testes rodados e resultado, resumo do que foi feito, dúvidas). Quem faz `git push` e abre a Draft PR é **sempre a fábrica**, fora do sandbox, depois de inspecionar o diff; o runtime nunca recebe credencial do GitHub. Merge, nunca.
- Falha do runtime é informação, não vergonha: registra-se o erro e a etapa volta para `pronta` ou `bloqueada`, com motivo.

## Cota e consumo

- Cada adapter declara o que consegue medir: tokens, chamadas, créditos, tempo, janela de reset — ou declara que não mede.
- A fábrica registra consumo por execução e agrega por runtime e por projeto (RF-12).
- **Desconhecido explícito:** se o runtime não expõe uso, o painel mostra "desconhecido". Estimativa só aparece rotulada como estimativa, com a base do cálculo.
- Antes de disparar, se a cota conhecida estiver perto do limite, a fábrica avisa o engenheiro — quem decide disparar mesmo assim é ele.

## Homologação de um runtime novo

Um runtime só entra como "suportado" depois de uma execução real de ponta a ponta registrada (disparar → logs → parar ou concluir → evidências). Antes disso, aparece como "experimental". É a regra de honestidade de estado aplicada às IAs.
