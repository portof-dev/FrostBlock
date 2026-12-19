# Cria o board Scrumban (GitHub Projects v2) do FrostBlock, com as colunas do projeto.
#
# Pré-requisitos (uma vez só):
#   1. GitHub CLI instalado:  winget install GitHub.cli
#   2. Autenticado com escopo de projeto:  gh auth login -s project
#
# Uso (na raiz do repositório):
#   ./scripts/create-project.ps1
#
# O script cria o Project "FrostBlock - Scrumban", liga ao repositório
# portof-dev/FrostBlock e ajusta o campo Status para:
#   Backlog | Ready | Doing | Review/Test | Done

$ErrorActionPreference = "Stop"

# --- Token -------------------------------------------------------------------
$token = $null
try { $token = gh auth token 2>$null } catch { $token = $null }
if (-not $token) {
    throw "GitHub CLI não autenticado. Rode: gh auth login -s project"
}

$headers = @{ Authorization = "bearer $token"; "User-Agent" = "FrostBlock-Setup" }
$owner = "portof-dev"
$repoName = "FrostBlock"

function Invoke-Gql([string]$query, [hashtable]$variables) {
    $body = @{ query = $query; variables = $variables } | ConvertTo-Json -Depth 10 -Compress
    $bytes = [System.Text.Encoding]::UTF8.GetBytes($body)
    $resp = Invoke-RestMethod -Method Post -Uri "https://api.github.com/graphql" `
        -Headers $headers -ContentType "application/json; charset=utf-8" -Body $bytes
    if ($resp.errors) { throw (($resp.errors | ForEach-Object { $_.message }) -join "; ") }
    return $resp.data
}

# --- Dono do projeto e id do repositório --------------------------------------
$info = Invoke-Gql 'query($owner:String!,$name:String!){ viewer { id login } repository(owner:$owner,name:$name){ id nameWithOwner } }' @{ owner = $owner; name = $repoName }

# --- Cria o Project -----------------------------------------------------------
$project = (Invoke-Gql 'mutation($ownerId:ID!,$title:String!){ createProjectV2(input:{ownerId:$ownerId,title:$title}){ projectV2 { id number url } } }' `
        @{ ownerId = $info.viewer.id; title = "FrostBlock - Scrumban" }).createProjectV2.projectV2

# --- Liga o Project ao repositório ---------------------------------------------
Invoke-Gql 'mutation($projectId:ID!,$repositoryId:ID!){ linkProjectV2ToRepository(input:{projectId:$projectId,repositoryId:$repositoryId}){ repository { id } } }' `
    @{ projectId = $project.id; repositoryId = $info.repository.id } | Out-Null

# --- Ajusta as colunas (campo Status) ------------------------------------------
$fields = (Invoke-Gql 'query($projectId:ID!){ node(id:$projectId){ ... on ProjectV2 { fields(first:50){ nodes { ... on ProjectV2SingleSelectField { id name options { id name } } } } } } }' `
        @{ projectId = $project.id }).node.fields.nodes
$status = $fields | Where-Object { $_.name -eq "Status" }

$existing = @{}
foreach ($o in $status.options) { $existing[$o.name] = $o.id }

# Cada item: nome desejado, cor, descrição e (se houver) o nome antigo a renomear.
$desired = @(
    @{ name = "Backlog";     color = "GRAY";   description = "Ideias e tasks ainda nao detalhadas"; from = "Todo" },
    @{ name = "Ready";       color = "BLUE";   description = "Detalhadas e prontas para comecar" },
    @{ name = "Doing";       color = "YELLOW"; description = "Em execucao agora (WIP 1-2)"; from = "In Progress" },
    @{ name = "Review/Test"; color = "ORANGE"; description = "Codigo pronto, aguardando teste/validacao" },
    @{ name = "Done";        color = "GREEN";  description = "Concluido e fechado"; from = "Done" }
)

$options = @()
foreach ($d in $desired) {
    $opt = @{ name = $d.name; color = $d.color; description = $d.description }
    $src = if ($d.from) { $d.from } else { $d.name }
    if ($existing.ContainsKey($src)) { $opt.id = $existing[$src] }
    $options += $opt
}

Invoke-Gql 'mutation($fieldId:ID!,$options:[ProjectV2SingleSelectFieldOptionInput!]!){ updateProjectV2Field(input:{fieldId:$fieldId, singleSelectOptions:$options}){ projectV2Field { ... on ProjectV2SingleSelectField { name options { name } } } } }' `
    @{ fieldId = $status.id; options = $options } | Out-Null

Write-Host "Board criado e configurado: $($project.url)" -ForegroundColor Green
