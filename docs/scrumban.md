# 📊 Scrumban no FrostBlock

Guia de processo do projeto FrostBlock. Combina o fluxo contínuo do Kanban com a cadência do Scrum.

## O que é
Scrumban é a combinação de **Scrum** (ritmo, papéis leves, cadência, revisão e retrospectiva) com
**Kanban** (fluxo contínuo, quadro visual, limite de trabalho em andamento). Não se trabalha por
"sprints fechados": as tasks fluem continuamente pelo quadro, respeitando a capacidade de quem executa.

## Princípios
- Visualizar todo o trabalho (features, bugs, estudos, refatorações, documentação).
- Limitar o trabalho em andamento (WIP): menos tasks abertas ao mesmo tempo = mais coisas terminadas.
- Puxar, não empurrar: uma task só entra em execução quando há espaço na coluna.
- Fluxo contínuo com cadência: o trabalho anda todos os dias; as reuniões acontecem em intervalos fixos.
- Melhoria contínua: métricas e retrospectivas ajustam o processo, não as pessoas.

## O quadro
| Coluna | Limite | Significado |
|---|---|---|
| 📚 Backlog | sem limite | ideias e tasks ainda não detalhadas |
| 📝 Ready | 4–6 | detalhadas e prontas para começar |
| 🚧 Doing | 1–2 (WIP) | em execução agora |
| 🧪 Review/Test | 2 | código pronto, aguardando teste/validação |
| ✅ Done | sem limite | concluído e fechado |

## Regras de fluxo
- Só puxar da Ready se Doing tiver espaço.
- Task travada ganha label `blocked` e sai do WIP (não ocupa espaço com trabalho parado).
- Task grande demais é dividida antes de entrar em Doing.
- O quadro é a fonte da verdade: se não está no quadro, não existe.
- **Definition of Ready (DoR):** objetivo claro, critérios de aceite, conceitos necessários, como testar.
- **Definition of Done (DoD):** compila, testes passam, commit enviado, PR revisado/merged, issue fechada,
  notas de aprendizado atualizadas.

## Classes de serviço
- **Expedite:** bug crítico (fura a fila, mas com registro).
- **Standard:** features e melhorias normais.
- **Intangível:** estudo, pesquisa, documentação (importante no FrostBlock, que também é projeto de aprendizagem).

## Cadência
- **Planejamento semanal (segunda):** priorizar Backlog → Ready; revisar o WIP.
- **Atualização diária (assíncrona):** o que fiz, o que farei, algo travado?
- **Revisão (sexta):** demonstrar o que terminou.
- **Retrospectiva (sexta):** o que funcionou, o que travou, 1 ação concreta para a próxima semana.
- **Fim de fase/marco:** atualizar roadmap e README.

## Como o progresso é medido
Não se mede por "quanto código foi escrito", mas por fluxo:
- **Throughput:** tasks concluídas por semana.
- **Lead time:** do Ready ao Done (quanto o usuário espera).
- **Cycle time:** do Doing ao Done (quanto custa executar).
- **Taxa de bloqueio:** percentual de tasks travadas.
- **Cumulative Flow:** quantas tasks estão em cada coluna ao longo do tempo
  (acúmulo no Doing = WIP alto).
- **Burnup de marco:** tasks concluídas vs. total do marco (ex.: "MVP de bloqueio").

**Sinais de alerta:** Doing cheio por semanas, tasks envelhecendo na mesma coluna, muitas tasks abertas e
poucas fechadas. A resposta é limitar WIP e terminar antes de iniciar, não trabalhar mais por vez.

Em projetos pessoais, o "velocity" do Scrum clássico importa menos. O objetivo é previsibilidade e
aprendizado: saber quanto se entrega por semana e melhorar aos poucos.

## No GitHub
- **Issues = tasks**, com template (objetivo, conceitos, checklist, critérios de aceite).
- **Labels:** `feature`, `bug`, `estudo`, `refactor`, `docs`, `blocked`.
- **Projects (board):** Kanban com automações (issue fecha → vai para Done).
- **Milestones = fases/marcos.**
- **Branches:** `task/123-descricao`; commits `tipo(area): descrição (#123)`; PR para você mesmo com
  "o que aprendi / dúvidas / como testar".

## Instruções para o agente de IA (FrostBlock)
1. Antes de implementar, verificar se a task existe como issue e está em Ready.
2. Respeitar o WIP: no máximo uma task em execução por vez, salvo pedido explícito.
3. Explicar o conceito antes do código; código em C#/ASP.NET Core seguindo o padrão existente
   (Controllers → Services → DTOs → Data).
4. Ao concluir: rodar testes/build, sugerir mensagem de commit, atualizar a issue e mover o card para Done.
5. Se a task crescer demais, propor a divisão em tasks menores.
6. Registrar decisões e aprendizados na própria issue (ou em docs/).

## Anti-padrões
- Abrir cinco tasks ao mesmo tempo.
- Board desatualizado ("faço depois").
- Task sem critério de aceite.
- Trocar a métrica por meta e esquecer o fluxo.
- Refatorar sem issue (se não está no quadro, não existe).
