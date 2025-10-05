# 📤 Guia para Upload no GitHub

Este guia ajuda você a fazer upload do projeto NASA Food Vulnerability Dashboard no GitHub.

## 🚀 Preparação para Upload

### 1. Verificar Arquivos Sensíveis

Antes de fazer upload, certifique-se de que não há informações sensíveis:

```bash
# Verificar se há chaves de API expostas
grep -r "eyJ" backend/ --exclude-dir=bin --exclude-dir=obj
grep -r "Bearer" backend/ --exclude-dir=bin --exclude-dir=obj
```

### 2. Limpar Arquivos Desnecessários

```bash
# Remover builds e cache
rm -rf backend/*/bin/
rm -rf backend/*/obj/
rm -rf frontend/*/node_modules/
rm -rf frontend/*/build/

# Windows PowerShell
Remove-Item -Recurse -Force backend\*\bin\
Remove-Item -Recurse -Force backend\*\obj\
Remove-Item -Recurse -Force frontend\*\node_modules\
Remove-Item -Recurse -Force frontend\*\build\
```

## 📁 Criar .gitignore

Criar/atualizar `.gitignore` na raiz do projeto:

```gitignore
# Build outputs
**/bin/
**/obj/
**/build/
**/dist/

# Dependencies
**/node_modules/
**/packages/

# OS Files
.DS_Store
Thumbs.db

# IDE Files
.vs/
.vscode/
*.swp
*.swo

# Logs
*.log
npm-debug.log*

# Environment variables
.env.local
.env.production

# Database
*.db
*.sqlite

# API Keys (se houver arquivos específicos)
appsettings.Production.json
secrets.json

# Temporary files
tmp/
temp/
```

## 🌐 Upload para GitHub

### 1. Criar Repositório no GitHub

1. Vá para https://github.com
2. Clique em "New repository"
3. Nome: `nasa-food-vulnerability-dashboard`
4. Descrição: "NASA Food Vulnerability Dashboard - Sistema de mapeamento de vulnerabilidade alimentar usando APIs da NASA"
5. Marque "Public" (para desafio NASA)
6. NÃO marque "Initialize with README" (já temos um)

### 2. Configurar Git Local

```bash
# Inicializar git (se ainda não foi)
git init

# Adicionar origem remota
git remote add origin https://github.com/SEU-USUARIO/nasa-food-vulnerability-dashboard.git

# Verificar status
git status

# Adicionar todos os arquivos
git add .

# Primeiro commit
git commit -m "feat: initial commit - NASA Food Vulnerability Dashboard

- ✅ Complete NASA API integration (MODIS, SMAP, GPM, GLDAS, VIIRS)
- ✅ Real-time satellite data processing
- ✅ Interactive map with 10 Brazilian cities
- ✅ Food vulnerability index calculation
- ✅ Dashboard with statistics and risk analysis
- ✅ REST API with comprehensive endpoints
- ✅ React frontend with TypeScript
- ✅ .NET 9 backend with Entity Framework
- ✅ SQL Server database with geospatial support
- ✅ Automated setup scripts for easy installation"

# Fazer upload
git branch -M main
git push -u origin main
```

## 📋 Checklist Pré-Upload

- [ ] ✅ Arquivo README.md atualizado e completo
- [ ] ✅ Scripts de setup testados (Setup-Project.ps1, setup-project.sh)
- [ ] ✅ .gitignore configurado adequadamente
- [ ] ✅ Arquivos sensíveis removidos ou protegidos
- [ ] ✅ Builds e cache limpos
- [ ] ✅ Documentação das APIs atualizada
- [ ] ✅ Estrutura de pastas organizada
- [ ] ✅ Licença adicionada (MIT)

## 🔧 Configurações Pós-Upload

### 1. Configurar GitHub Pages (Opcional)

Para hospedar a documentação:

1. Vá para Settings > Pages
2. Source: Deploy from a branch
3. Branch: main / docs folder

### 2. Adicionar Badges ao README

```markdown
![.NET](https://img.shields.io/badge/.NET-9.0-blue)
![React](https://img.shields.io/badge/React-18-blue)
![NASA APIs](https://img.shields.io/badge/NASA%20APIs-6%20Active-green)
![License](https://img.shields.io/badge/license-MIT-green)
```

### 3. Configurar Issues Templates

Criar `.github/ISSUE_TEMPLATE/`:

```markdown
---
name: Bug Report
about: Criar um relatório de bug
labels: bug
---

**Descreva o bug**
Uma descrição clara do que é o bug.

**Passos para reproduzir**
1. Vá para '...'
2. Clique em '....'
3. Veja o erro

**Comportamento esperado**
O que você esperava que acontecesse.

**Screenshots**
Se aplicável, adicione screenshots.

**Ambiente:**
 - SO: [ex: Windows 10]
 - Navegador: [ex: Chrome, Safari]
 - Versão: [ex: 22]
```

## 🎯 Considerações Especiais

### Para o Desafio NASA

1. **Documentação clara** sobre uso das APIs NASA
2. **Dados de demonstração** funcionando sem necessidade de chaves
3. **Instruções de instalação** detalhadas
4. **Exemplos de uso** com dados reais
5. **Arquitetura bem documentada**

### Segurança

- ✅ NASA API Key está em configuração (não hardcoded)
- ✅ Fallback com simulação para dados indisponíveis
- ✅ Strings de conexão configuráveis
- ✅ Sem credenciais expostas no código

## 📞 Suporte

Após upload, monitore:

- **Issues** para problemas reportados
- **Pull Requests** para contribuições
- **Discussions** para dúvidas da comunidade
- **Stars** e **Forks** para engagement

---

**🌟 Lembre-se: Este projeto representa uma solução completa para o Desafio NASA 2024!**