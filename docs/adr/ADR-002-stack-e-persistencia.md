# ADR-002 — Stack e persistência: monólito modular, SQLite desde o dia 1

**Estado:** aceito em 29/12/2026. A escolha fina de linguagem/framework é confirmada na Fatia 1; a forma (monólito modular + SQLite) já está decidida.

## Contexto

O CHDevFlow espalhou estado entre GitHub Project, JSONs, snapshots e locks em arquivo, sem banco — inviável para cliente → requisitos → etapas → execuções → cotas com histórico consultável. A própria `factory/v2` já propunha monólito modular + SQLite; a decisão só não foi executada.

## Decisão

- **Monólito modular**: uma aplicação, módulos com fronteiras explícitas (ver [03-ARQUITETURA.md](../03-ARQUITETURA.md)), sem microsserviços.
- **SQLite** como persistência desde a primeira fatia, com migrações versionadas e backup por cópia de arquivo.
- **Interface web local** para o engenheiro e formulário público por link para o cliente, servidos pela mesma aplicação.
- Linguagem/framework escolhidos na Fatia 1 por critério escrito: produtividade do engenheiro, ecossistema de adapters (GitHub, subprocessos de CLI), testes rápidos e um comando para subir. A escolha e o critério ficam registrados em ADR complementar (ADR-005) — antes do primeiro código, não depois. ADR aceito não se edita.

## Consequências

Estado consultável e histórico de verdade desde o início; operação trivial (um processo, um arquivo de banco). Se um dia houver multiusuário real, a migração de banco é uma fatia própria — não um pré-requisito especulativo.
