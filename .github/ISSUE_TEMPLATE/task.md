---
name: "Task"
about: "Task do quadro Scrumban do FrostBlock (feature, bug, estudo, refactor ou docs)"
title: "[Task] "
labels: ""
assignees: ""
---

<!--
  Como usar: preencha todas as seções antes de mover a task para Ready.
  Se faltar objetivo, critério de aceite ou como testar, a task NÃO está pronta (DoR).
-->

## 🎯 Objetivo
<!-- O que vamos construir e qual problema isso resolve. Seja específico. -->


## 📚 Conceitos envolvidos
<!-- Conceitos que serão estudados/aplicados (POO, HTTP, EF Core, SQL, segurança...). -->


## 🛠️ Escopo / Plano de implementação
<!-- Passos técnicos. Aponte arquivos ou camadas (Controllers → Services → DTOs → Data). -->
- [ ] 
- [ ] 
- [ ] 


## ✅ Critérios de aceite
<!-- O que precisa ser verdade para a task ser considerada concluída? -->
- [ ] 
- [ ] 


## 🧪 Como testar
<!-- Comando, endpoint ou passo a passo para validar. Ex.: dotnet build / dotnet run + GET /api/check?target=instagram.com -->
```bash

```


## 📊 Metadados Scrumban
- **Classe de serviço:** Standard <!-- Standard | Expedite | Intangível -->
- **Coluna:** Backlog <!-- Backlog | Ready | Doing | Review/Test | Done -->
- **Bloqueios:** <!-- descreva ou deixe vazio; se travada, use a label `blocked` e saia do WIP -->
- **Milestone:** <!-- ex.: MVP de bloqueio -->


## 🐙 Git
- **Branch:** `task/<numero>-<descricao-curta>`
- **Commit sugerido:** `tipo(area): descrição (#<numero>)`


## 📝 Notas de aprendizado
<!-- Decisões tomadas, dúvidas, o que aprendi. Atualizar ao fechar a issue (DoD). -->


---

## Definition of Ready (antes de entrar em Doing)
- [ ] Objetivo claro
- [ ] Critérios de aceite definidos
- [ ] Conceitos necessários listados
- [ ] Como testar descrito

## Definition of Done (para mover para Done)
- [ ] Compila (`dotnet build`)
- [ ] Testes passam
- [ ] Commit enviado / PR merged
- [ ] Issue atualizada e fechada
- [ ] Notas de aprendizado preenchidas
