#!/bin/bash

# 🚀 Setup completo do NASA Food Vulnerability Dashboard
# Execute este script após clonar o projeto do GitHub

echo "🌍 NASA FOOD VULNERABILITY DASHBOARD - SETUP"
echo "============================================="
echo ""

# Verificar se estamos na pasta correta
if [ ! -d "backend/NasaFoodVulnerabilityAPI" ]; then
    echo "❌ Execute este script na pasta raiz do projeto!"
    echo "📁 Certifique-se de estar na pasta que contém as pastas 'backend' e 'frontend'"
    exit 1
fi

echo "📦 1. CONFIGURANDO BACKEND..."
cd backend/NasaFoodVulnerabilityAPI

# Restaurar pacotes NuGet
echo "   📥 Restaurando pacotes NuGet..."
dotnet restore

# Verificar se EF Core CLI está instalado
echo "   🔧 Verificando Entity Framework CLI..."
if ! dotnet tool list --global | grep -q "dotnet-ef"; then
    echo "   📦 Instalando Entity Framework CLI..."
    dotnet tool install --global dotnet-ef
fi

# Criar banco de dados
echo "   🗄️ Criando banco de dados..."
if ! dotnet ef database update 2>/dev/null; then
    echo "   ⚠️ Erro ao criar banco. Tentando recriar..."
    dotnet ef database drop --force 2>/dev/null
    dotnet ef database update
fi

echo ""
echo "🎨 2. CONFIGURANDO FRONTEND..."
cd ../../frontend/nasa-food-vulnerability-dashboard

# Verificar se Node.js está instalado
if ! command -v npm &> /dev/null; then
    echo "   ❌ Node.js não encontrado! Instale o Node.js 18+ primeiro."
    echo "   📥 Download: https://nodejs.org/"
    exit 1
fi

# Instalar dependências
echo "   📥 Instalando dependências npm..."
npm install

# Criar arquivo .env se não existir
if [ ! -f ".env" ]; then
    echo "   🔧 Criando arquivo .env..."
    echo "REACT_APP_API_URL=http://localhost:5133/api" > .env
    echo "   ✅ Arquivo .env criado!"
else
    echo "   ✅ Arquivo .env já existe!"
fi

echo ""
echo "🧪 3. TESTANDO CONFIGURAÇÃO..."

# Voltar para pasta do backend
cd ../../backend/NasaFoodVulnerabilityAPI

# Iniciar backend em background para teste
echo "   🔄 Iniciando backend para teste..."
dotnet run &
BACKEND_PID=$!

# Aguardar backend inicializar
echo "   ⏳ Aguardando backend inicializar..."
sleep 15

# Testar endpoint
echo "   🧪 Testando endpoint..."
if curl -s -f "http://localhost:5133/api/vulnerability/dashboard-summary" > /dev/null; then
    RESPONSE=$(curl -s "http://localhost:5133/api/vulnerability/dashboard-summary")
    echo "   ✅ Backend funcionando! Dados carregados."
else
    echo "   ❌ Erro ao testar backend. Verifique os logs."
fi

# Parar processo de teste
kill $BACKEND_PID 2>/dev/null

echo ""
echo "🎉 SETUP CONCLUÍDO!"
echo "================="
echo ""
echo "📋 PRÓXIMOS PASSOS:"
echo "1. Para iniciar o BACKEND:"
echo "   cd backend/NasaFoodVulnerabilityAPI"
echo "   dotnet run"
echo ""
echo "2. Para iniciar o FRONTEND (em outro terminal):"
echo "   cd frontend/nasa-food-vulnerability-dashboard"
echo "   npm start"
echo ""
echo "🌐 URLs:"
echo "   Frontend: http://localhost:3000"
echo "   Backend:  http://localhost:5133"
echo "   Swagger:  http://localhost:5133/swagger"
echo ""
echo "🛰️ Teste as APIs NASA:"
echo "   curl http://localhost:5133/api/test/nasa-api-test"
echo ""

cd ../..