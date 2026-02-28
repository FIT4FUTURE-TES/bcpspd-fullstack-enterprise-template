param(
    [Parameter(Mandatory)][string]$AppName,
    [Parameter(Mandatory)][string]$RepoName,
    [string]$TargetParent = "D:\WYLD_TECH",
    [string]$GhOwner = ""
)

$ErrorActionPreference = "Stop"

$AppNameLower = $AppName.ToLower()
$AppNameUpper = $AppName.ToUpper()
$Source       = "D:\WYLD_TECH\EnterpriseApp"
$Dest         = Join-Path $TargetParent $RepoName

$SkipDirs   = @('bin', 'obj', 'node_modules', 'dist', '.angular', '.vs', '.git')
$BinaryExts = @('.dll','.exe','.pdb','.nupkg','.zip','.tar','.gz',
                '.png','.jpg','.jpeg','.gif','.ico',
                '.woff','.woff2','.eot','.ttf',
                '.cache','.lock')

# ---- 1. Guard ----------------------------------------------------------------
if (Test-Path $Dest) {
    Write-Error "Destination already exists: $Dest - delete it first and re-run."
    exit 1
}

# ---- 2. Recursive copy -------------------------------------------------------
function Copy-Tree($src, $dst) {
    New-Item -ItemType Directory -Force -Path $dst | Out-Null
    foreach ($item in Get-ChildItem $src) {
        if ($item.PSIsContainer) {
            if ($item.Name -in $SkipDirs) { continue }
            Copy-Tree $item.FullName (Join-Path $dst $item.Name)
        } else {
            Copy-Item $item.FullName (Join-Path $dst $item.Name)
        }
    }
}

Write-Host "Copying files from $Source ..." -ForegroundColor Cyan
Copy-Tree $Source $Dest

# ---- 3. Rename directories (deepest first) -----------------------------------
Write-Host "Renaming directories ..." -ForegroundColor Cyan
Get-ChildItem $Dest -Recurse -Directory |
    Where-Object { $_.Name -match 'EnterpriseApp' } |
    Sort-Object { $_.FullName.Length } -Descending |
    ForEach-Object {
        $newName = $_.Name -replace 'EnterpriseApp', $AppName
        Rename-Item $_.FullName $newName
    }

# ---- 4. Rename files ---------------------------------------------------------
Write-Host "Renaming files ..." -ForegroundColor Cyan
Get-ChildItem $Dest -Recurse -File |
    Where-Object { $_.Name -match 'EnterpriseApp' } |
    Sort-Object { $_.FullName.Length } -Descending |
    ForEach-Object {
        $newName = $_.Name -replace 'EnterpriseApp', $AppName
        Rename-Item $_.FullName $newName
    }

# ---- 5. Text replacement -----------------------------------------------------
Write-Host "Replacing content in text files ..." -ForegroundColor Cyan
$textFiles = Get-ChildItem $Dest -Recurse -File |
    Where-Object { $BinaryExts -notcontains $_.Extension }

foreach ($file in $textFiles) {
    try {
        $content = Get-Content $file.FullName -Raw -ErrorAction Stop
        if ($null -eq $content) { continue }

        $new = $content `
            -replace 'EnterpriseApp',      $AppName `
            -replace 'EnterpriseApp',       $AppNameLower `
            -replace 'EnterpriseApp', $AppName `
            -replace 'EnterpriseApp', $AppNameLower `
            -replace 'EnterpriseApp',       $AppName `
            -replace 'EnterpriseApp',       $AppNameLower `
            -replace 'ENTERPRISEAPP',                $AppNameUpper `
            -replace 'ENTERPRISEAPP',                $AppNameLower

        if ($new -ne $content) {
            Set-Content $file.FullName -Value $new -NoNewline -Encoding UTF8
        }
    } catch {
        Write-Warning "Skipped (unreadable): $($file.FullName)"
    }
}

# ---- 6. Write README ---------------------------------------------------------
$readme  = "# $AppName Full-Stack Enterprise Template`n`n"
$readme += "Production-ready enterprise starter: **.NET 8 Clean Architecture** + **Angular 21**`n`n"
$readme += "## Stack`n"
$readme += "| Layer | Technology |`n|---|---|`n"
$readme += "| API | .NET 8, ASP.NET Core, Clean Architecture |`n"
$readme += "| Frontend | Angular 21, Tailwind CSS |`n"
$readme += "| Database | PostgreSQL (EF Core) |`n"
$readme += "| Cache | Redis |`n"
$readme += "| Object Storage | MinIO |`n"
$readme += "| Auth | JWT + MFA (TOTP) |`n"
$readme += "| Observability | Serilog, OpenTelemetry, Jaeger, Prometheus, Grafana |`n"
$readme += "| Email (dev) | MailHog |`n"
$readme += "| CI/CD | GitHub Actions |`n"
$readme += "| Container | Docker Compose |`n`n"
$readme += "## Quick Start`n"
$readme += "1. Run ``docker-compose up -d`` from ``infra/```n"
$readme += "2. Run ``dotnet ef database update`` from ``services/api/```n"
$readme += "3. Run ``npm install && npm start`` from ``web/```n`n"
$readme += "## Rename for your project`n"
$readme += "Find-replace ``$AppName`` / ``$AppNameLower`` throughout, or run ``scripts/New-EnterpriseTemplate.ps1``."

Set-Content (Join-Path $Dest "README.md") -Value $readme -Encoding UTF8

# ---- 7. Init git and push ----------------------------------------------------
Write-Host "Initialising git repo ..." -ForegroundColor Cyan
Set-Location $Dest
git init -b main
git add -A
git commit -m "initial: $AppName full-stack enterprise template"

if (-not $GhOwner) {
    $GhOwner = gh api user --jq '.login'
}

Write-Host "Creating GitHub repo $GhOwner/$RepoName ..." -ForegroundColor Cyan
gh repo create "$GhOwner/$RepoName" --public `
    --description "$AppName Full-Stack Enterprise Template (.NET 8 + Angular 21 + Docker)" `
    --source . --remote origin --push

Write-Host "Marking as GitHub Template Repository ..." -ForegroundColor Cyan
gh repo edit "$GhOwner/$RepoName" --template

Write-Host ""
Write-Host "Done!" -ForegroundColor Green
Write-Host "  Repo : https://github.com/$GhOwner/$RepoName" -ForegroundColor Green
Write-Host "  Local: $Dest" -ForegroundColor Green


$ErrorActionPreference = "Stop"

$AppNameLower  = $AppName.ToLower()
$AppNameUpper  = $AppName.ToUpper()
$Source        = "D:\WYLD_TECH\EnterpriseApp"
$Dest          = Join-Path $TargetParent $RepoName

# Directories to skip entirely (build artifacts, generated output, caches)
$SkipDirs = @('bin', 'obj', 'node_modules', 'dist', '.angular', '.vs', '.git')

# File extensions that are binary â€” skip text-replacement but still copy
$BinaryExts = @(
    '.dll', '.exe', '.pdb', '.nupkg', '.zip', '.tar', '.gz',
    '.png', '.jpg', '.jpeg', '.gif', '.ico', '.svg',
    '.woff', '.woff2', '.eot', '.ttf',
    '.cache', '.lock'
)

# â”€â”€ 1. Guard â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
if (Test-Path $Dest) {
    Write-Error "Destination already exists: $Dest - delete it first and re-run."
    exit 1
}

# â”€â”€ 2. Recursive copy (excluding build artefacts) â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
function Copy-Tree($src, $dst) {
    New-Item -ItemType Directory -Force -Path $dst | Out-Null
    foreach ($item in Get-ChildItem $src) {
        if ($item.PSIsContainer) {
            if ($item.Name -in $SkipDirs) { continue }
            Copy-Tree $item.FullName (Join-Path $dst $item.Name)
        } else {
            Copy-Item $item.FullName (Join-Path $dst $item.Name)
        }
    }
}

Write-Host "â–º Copying files from $Source ..." -ForegroundColor Cyan
Copy-Tree $Source $Dest

# â”€â”€ 3. Rename directories containing EnterpriseApp (deepest first) â”€â”€â”€â”€â”€â”€â”€â”€â”€
Write-Host "â–º Renaming directories ..." -ForegroundColor Cyan
Get-ChildItem $Dest -Recurse -Directory |
    Where-Object { $_.Name -match 'EnterpriseApp' } |
    Sort-Object { $_.FullName.Length } -Descending |
    ForEach-Object {
        $newName = $_.Name -replace 'EnterpriseApp', $AppName
        Rename-Item $_.FullName $newName
    }

# â”€â”€ 4. Rename files containing EnterpriseApp â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
Write-Host "â–º Renaming files ..." -ForegroundColor Cyan
Get-ChildItem $Dest -Recurse -File |
    Where-Object { $_.Name -match 'EnterpriseApp' } |
    Sort-Object { $_.FullName.Length } -Descending |
    ForEach-Object {
        $newName = $_.Name -replace 'EnterpriseApp', $AppName
        Rename-Item $_.FullName $newName
    }

# â”€â”€ 5. Text replacement in all non-binary files â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
Write-Host "â–º Replacing content (this may take a moment) ..." -ForegroundColor Cyan
$textFiles = Get-ChildItem $Dest -Recurse -File |
    Where-Object { $BinaryExts -notcontains $_.Extension }

foreach ($file in $textFiles) {
    try {
        $content = Get-Content $file.FullName -Raw -ErrorAction Stop
        if ($null -eq $content) { continue }

        $new = $content `
            -replace 'EnterpriseApp',       $AppName      `
            -replace 'EnterpriseApp',        $AppNameLower `
            -replace 'EnterpriseApp',  $AppName      `
            -replace 'EnterpriseApp',  $AppNameLower `
            -replace 'EnterpriseApp',        $AppName      `
            -replace 'EnterpriseApp',        $AppNameLower `
            -replace 'ENTERPRISEAPP',                 $AppNameUpper `
            -replace 'ENTERPRISEAPP',                 $AppNameLower

        if ($new -ne $content) {
            Set-Content $file.FullName -Value $new -NoNewline -Encoding UTF8
        }
    } catch {
        Write-Warning "Skipped (unreadable): $($file.FullName)"
    }
}

# â”€â”€ 6. Add a TEMPLATE_README to root â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
$templateReadme = @"
# $AppName Full-Stack Enterprise Template

A production-ready enterprise starter built with **.NET 8 Clean Architecture** + **Angular 21**.

## Stack
| Layer | Technology |
|---|---|
| API | .NET 8, ASP.NET Core, Clean Architecture |
| Frontend | Angular 21, Tailwind CSS |
| Database | PostgreSQL (EF Core) |
| Cache | Redis |
| Object Storage | MinIO |
| Auth | JWT + MFA (TOTP) |
| Observability | Serilog, OpenTelemetry, Jaeger, Prometheus, Grafana |
| Email (dev) | MailHog |
| CI/CD | GitHub Actions |
| Container | Docker Compose |

## Quick Start
1. Copy `.env.example` â†’ `.env` and fill in secrets
2. ``docker-compose up -d`` in `infra/`
3. Run EF migrations: ``dotnet ef database update`` from `services/api/`
4. Start frontend: ``npm install && npm start`` from `web/`

## Rename for your project
Run ``scripts/New-EnterpriseTemplate.ps1`` â€” or find-replace ``$AppName`` / ``$AppNameLower`` throughout.

## Template Includes
- JWT + Refresh Token auth
- MFA (TOTP / Google Authenticator)
- Role-based access control (RBAC)
- File upload/download (MinIO)
- Admin panel (user management, role assignment)
- Email service (MailKit + MailHog)
- Rate limiting, security headers, audit logging
- Full observability stack
- GitHub Actions CI/CD pipelines
- Cypress E2E + xUnit integration tests
"@

Set-Content (Join-Path $Dest "README.md") -Value $templateReadme -Encoding UTF8

# â”€â”€ 7. Initialise git and push â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
Write-Host "â–º Initialising git repo ..." -ForegroundColor Cyan
Set-Location $Dest
git init -b main
git add -A
git commit -m "initial: $AppName full-stack enterprise template"

# Resolve owner
if (-not $GhOwner) {
    $GhOwner = gh api user --jq '.login'
}

Write-Host "â–º Creating GitHub repo $GhOwner/$RepoName ..." -ForegroundColor Cyan
gh repo create "$GhOwner/$RepoName" --public `
    --description "$AppName Full-Stack Enterprise Template (.NET 8 + Angular 21 + Docker)" `
    --source . --remote origin --push

Write-Host "â–º Marking repo as GitHub Template ..." -ForegroundColor Cyan
gh repo edit "$GhOwner/$RepoName" --template

Write-Host ""
Write-Host "âœ… Done!" -ForegroundColor Green
Write-Host "   Repo : https://github.com/$GhOwner/$RepoName" -ForegroundColor Green
Write-Host "   Local: $Dest" -ForegroundColor Green
