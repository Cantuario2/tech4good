# 🚀 Setup completo do NASA Food Vulnerability Dashboard
# Execute este script após clonar o projeto do GitHub

Write-Host "🌍 NASA FOOD VULNERABILITY DASHBOARD - SETUP" -ForegroundColor Green
Write-Host "=============================================" -ForegroundColor Green
Write-Host ""

# Verificar se estamos na pasta correta
if (-not (Test-Path "backend\NasaFoodVulnerabilityAPI")) {
    Write-Host "❌ Execute este script na pasta raiz do projeto!" -ForegroundColor Red
    Write-Host "📁 Certifique-se de estar na pasta que contém as pastas 'backend' e 'frontend'" -ForegroundColor Yellow
    exit 1
}

Write-Host "📦 1. CONFIGURANDO BACKEND..." -ForegroundColor Yellow
cd backend\NasaFoodVulnerabilityAPI

# Restaurar pacotes NuGet
Write-Host "   📥 Restaurando pacotes NuGet..." -ForegroundColor White
dotnet restore

# Verificar se EF Core CLI está instalado
Write-Host "   🔧 Verificando Entity Framework CLI..." -ForegroundColor White
$efInstalled = dotnet tool list --global | Select-String "dotnet-ef"
if (-not $efInstalled) {
    Write-Host "   📦 Instalando Entity Framework CLI..." -ForegroundColor White
    dotnet tool install --global dotnet-ef
}

# Criar banco de dados
Write-Host "   🗄️ Criando banco de dados..." -ForegroundColor White
try {
    dotnet ef database update
    Write-Host "   ✅ Banco de dados criado com sucesso!" -ForegroundColor Green
} catch {
    Write-Host "   ⚠️ Erro ao criar banco. Tentando recriar..." -ForegroundColor Yellow
    dotnet ef database drop --force
    dotnet ef database update
}

Write-Host ""
Write-Host "🎨 2. CONFIGURANDO FRONTEND..." -ForegroundColor Yellow
cd ..\..\frontend\nasa-food-vulnerability-dashboard

# Instalar dependências
Write-Host "   📥 Instalando dependências npm..." -ForegroundColor White
npm install

# Criar arquivo .env se não existir
if (-not (Test-Path ".env")) {
    Write-Host "   🔧 Criando arquivo .env..." -ForegroundColor White
    "REACT_APP_API_URL=http://localhost:5133/api" | Out-File -FilePath ".env" -Encoding UTF8
    Write-Host "   ✅ Arquivo .env criado!" -ForegroundColor Green
} else {
    Write-Host "   ✅ Arquivo .env já existe!" -ForegroundColor Green
}

Write-Host ""
Write-Host "🧪 3. TESTANDO CONFIGURAÇÃO..." -ForegroundColor Yellow

# Voltar para pasta do backend
cd ..\..\backend\NasaFoodVulnerabilityAPI

# Iniciar backend em background para teste
Write-Host "   🔄 Iniciando backend para teste..." -ForegroundColor White
$backend = Start-Process -FilePath "dotnet" -ArgumentList "run" -PassThru -WindowStyle Hidden

# Aguardar backend inicializar
Write-Host "   ⏳ Aguardando backend inicializar..." -ForegroundColor White
Start-Sleep 10

# Testar endpoint
try {
    $response = Invoke-RestMethod -Uri "http://localhost:5133/api/vulnerability/dashboard-summary" -TimeoutSec 5
    if ($response.totalCities -eq 10) {
        Write-Host "   ✅ Backend funcionando! $($response.totalCities) cidades carregadas." -ForegroundColor Green
    } else {
        Write-Host "   ⚠️ Backend funcionando, mas dados podem estar incompletos." -ForegroundColor Yellow
    }
} catch {
    Write-Host "   ❌ Erro ao testar backend. Verifique os logs." -ForegroundColor Red
}

# Parar processo de teste
if ($backend -and !$backend.HasExited) {
    Stop-Process -Id $backend.Id -Force
}

Write-Host ""
Write-Host "🎉 SETUP CONCLUÍDO!" -ForegroundColor Green
Write-Host "=================" -ForegroundColor Green
Write-Host ""
Write-Host "📋 PRÓXIMOS PASSOS:" -ForegroundColor Yellow
Write-Host "1. Para iniciar o BACKEND:" -ForegroundColor White
Write-Host "   cd backend\NasaFoodVulnerabilityAPI" -ForegroundColor Cyan
Write-Host "   dotnet run" -ForegroundColor Cyan
Write-Host ""
Write-Host "2. Para iniciar o FRONTEND (em outro terminal):" -ForegroundColor White
Write-Host "   cd frontend\nasa-food-vulnerability-dashboard" -ForegroundColor Cyan
Write-Host "   npm start" -ForegroundColor Cyan
Write-Host ""
Write-Host "🌐 URLs:" -ForegroundColor Yellow
Write-Host "   Frontend: http://localhost:3000" -ForegroundColor Cyan
Write-Host "   Backend:  http://localhost:5133" -ForegroundColor Cyan
Write-Host "   Swagger:  http://localhost:5133/swagger" -ForegroundColor Cyan
Write-Host ""
Write-Host "🛰️ Teste as APIs NASA:" -ForegroundColor Yellow
Write-Host "   Invoke-RestMethod -Uri 'http://localhost:5133/api/test/nasa-api-test'" -ForegroundColor Cyan
Write-Host ""

cd ..\..