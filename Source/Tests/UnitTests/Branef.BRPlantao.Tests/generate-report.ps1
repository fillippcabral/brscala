$ErrorActionPreference = "Stop"

# Caminhos dos projetos de teste
$testProjects = @(
    "..\Branef.BRPlantao.API.Tests\Branef.BRPlantao.API.Tests.csproj",
    "..\Branef.BRPlantao.Application.Tests\Branef.BRPlantao.Application.Tests.csproj",
    "..\Branef.BRPlantao.Domain.Tests\Branef.BRPlantao.Domain.Tests.csproj"
)

Write-Host "🧹 Limpando os projetos de teste..." -ForegroundColor Cyan
foreach ($project in $testProjects) {
    Write-Host "  Limpando $project..." -ForegroundColor Gray
    dotnet clean $project --verbosity quiet
}

Write-Host "`n📦 Restaurando pacotes NuGet..." -ForegroundColor Cyan
foreach ($project in $testProjects) {
    Write-Host "  Restaurando $project..." -ForegroundColor Gray
    dotnet restore $project --verbosity quiet
}

Write-Host "`n🧪 Executando testes com cobertura de código..." -ForegroundColor Cyan
$coverageFiles = @()

foreach ($project in $testProjects) {
    $projectPath = Resolve-Path $project
    $projectDir = Split-Path $projectPath -Parent
    $projectName = Split-Path $projectDir -Leaf
    
    Write-Host "  Executando testes de $projectName..." -ForegroundColor Yellow
    
    # Executar testes e gerar cobertura
    Push-Location $projectDir
    try {
        dotnet test --collect:"XPlat Code Coverage" --verbosity minimal
        
        # Procurar arquivo de cobertura gerado (coverlet salva em TestResults dentro do projeto)
        $coverageFile = Get-ChildItem -Path "$projectDir\TestResults" -Recurse -Filter "coverage.cobertura.xml" -ErrorAction SilentlyContinue | 
            Sort-Object LastWriteTime -Descending | 
            Select-Object -First 1
        
        if ($coverageFile) {
            Write-Host "    ✓ Cobertura encontrada: $($coverageFile.Name)" -ForegroundColor Green
            $coverageFiles += $coverageFile.FullName
        } else {
            Write-Host "    ⚠ Arquivo de cobertura não encontrado para $projectName" -ForegroundColor Yellow
        }
    }
    finally {
        Pop-Location
    }
}

if ($coverageFiles.Count -eq 0) {
    Write-Error "❌ Nenhum arquivo de cobertura encontrado. Verifique se o 'coverlet.collector' está instalado em todos os projetos de teste."
    exit 1
}

Write-Host "`n📊 Gerando relatório HTML com ReportGenerator..." -ForegroundColor Cyan
Write-Host "  Combinando $($coverageFiles.Count) arquivo(s) de cobertura..." -ForegroundColor Gray

# Combinar todos os arquivos de cobertura em um único relatório
$reportsParam = $coverageFiles -join ";"
reportgenerator -reports:$reportsParam -targetdir:"coverage-report" -reporttypes:Html

if ($LASTEXITCODE -ne 0) {
    Write-Error "❌ Erro ao gerar relatório de cobertura."
    exit 1
}

Write-Host "`n✅ Relatório gerado com sucesso!" -ForegroundColor Green
Write-Host "🌐 Abrindo o relatório no navegador..." -ForegroundColor Cyan
Start-Process "coverage-report\index.html"
