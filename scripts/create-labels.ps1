# Sincroniza as labels do Scrumban (definidas em .github/labels.yml) com o GitHub.
# Uso: rodar na raiz do repositório, com o GitHub CLI instalado e autenticado.
#   gh auth login
#   ./scripts/create-labels.ps1
# O parâmetro --force cria a label ou atualiza cor/descrição se ela já existir.

$ErrorActionPreference = "Stop"

$labels = @(
    @{ Name = "feature"; Color = "1D76DB"; Description = "Nova funcionalidade ou melhoria" },
    @{ Name = "bug";     Color = "D73A4A"; Description = "Comportamento incorreto ou defeito" },
    @{ Name = "estudo";  Color = "5319E7"; Description = "Estudo, pesquisa ou aprendizado (classe de serviço intangível)" },
    @{ Name = "refactor"; Color = "FBCA04"; Description = "Refatoração sem mudança de comportamento externo" },
    @{ Name = "docs";    Color = "0075CA"; Description = "Documentação e material de apoio" },
    @{ Name = "blocked"; Color = "000000"; Description = "Travada por dependência ou dúvida - não ocupa WIP" }
)

foreach ($label in $labels) {
    gh label create $label.Name --color $label.Color --description $label.Description --force
    Write-Host "Label '$($label.Name)' sincronizada." -ForegroundColor Green
}

Write-Host "`nLabels do Scrumban aplicadas com sucesso." -ForegroundColor Cyan
