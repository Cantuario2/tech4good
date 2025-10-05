# 🌍 Como Buscar Dados Direto das APIs NASA

## 📡 Endpoints Disponíveis para Dados Reais

### 1. **Teste Completo das APIs NASA**
```http
GET http://localhost:5133/api/test/nasa-api-test
```

**Resposta:** Dados reais de todas as 6 APIs NASA para Brasília
- MODIS NDVI (Vegetação)
- MODIS LST (Temperatura) 
- SMAP Soil Moisture (Umidade do Solo)
- GPM Precipitation (Precipitação)
- GLDAS Evapotranspiration (Evapotranspiração)
- VIIRS Night Lights (Luzes Noturnas)

### 2. **Sincronização com APIs NASA Reais**
```http
POST http://localhost:5133/api/datasync/sync-nasa-real
```

**Função:** Força sincronização usando apenas dados reais das APIs NASA (sem simulação)

---

## 🖥️ Exemplos Práticos

### PowerShell (Windows)
```powershell
# Buscar dados NASA para Brasília
$response = Invoke-RestMethod -Uri "http://localhost:5133/api/test/nasa-api-test" -Method GET
$response | ConvertTo-Json -Depth 10

# Sincronizar dados reais
Invoke-RestMethod -Uri "http://localhost:5133/api/datasync/sync-nasa-real" -Method POST
```

### curl (Linux/Mac)
```bash
# Buscar dados NASA
curl -X GET "http://localhost:5133/api/test/nasa-api-test"

# Sincronizar dados reais
curl -X POST "http://localhost:5133/api/datasync/sync-nasa-real"
```

### JavaScript (Frontend)
```javascript
// Buscar dados NASA reais
const response = await fetch('http://localhost:5133/api/test/nasa-api-test');
const nasaData = await response.json();

console.log('Dados NASA:', nasaData.results.data);
console.log('NDVI:', nasaData.results.data.ndvi);
console.log('Temperatura:', nasaData.results.data.landSurfaceTemperature);
```

---

## 🔧 Como as APIs Funcionam

### 1. **Configuração Automática**
- ✅ NASA Earthdata API Key já configurada
- ✅ URLs das APIs NASA CMR configuradas
- ✅ Autenticação JWT automática

### 2. **APIs NASA Integradas**
| API | Fonte | Dados |
|-----|-------|-------|
| **MODIS MOD13Q1** | Terra/Aqua | NDVI (Índice de Vegetação) |
| **MODIS MOD11A1** | Terra/Aqua | LST (Temperatura da Superfície) |
| **SMAP SPL3SMP** | SMAP | Umidade do Solo |
| **GPM IMERG** | GPM | Precipitação |
| **GLDAS NOAH** | GLDAS | Evapotranspiração |
| **VIIRS Black Marble** | VIIRS | Luzes Noturnas |

### 3. **Fallback Inteligente**
- 🌐 **Dados Reais:** Primeiro tenta APIs NASA
- 🤖 **Simulação:** Fallback baseado em biomas brasileiros
- 📊 **Geográfico:** Simulação considera localização real

---

## 📍 Exemplo de Resposta Real

```json
{
  "success": true,
  "message": "NASA APIs tested successfully",
  "results": {
    "location": {
      "name": "Brasília",
      "latitude": -15.7801,
      "longitude": -47.9292
    },
    "date": "2025-10-03",
    "data": {
      "ndvi": 0.72,
      "landSurfaceTemperature": 301.5,
      "soilMoisture": 0.31,
      "precipitation": 2.4,
      "evapotranspiration": 4.1,
      "nightLights": 0.83
    },
    "biome": "Cerrado",
    "dataSource": "NASA_APIs_with_Simulation_Fallback"
  }
}
```

---

## 🚀 Próximos Passos

### Para Usar Só Dados Reais (Sem Simulação):
1. Teste o endpoint: `GET /api/test/nasa-api-test`
2. Use sincronização forçada: `POST /api/datasync/sync-nasa-real`
3. Monitore logs para ver chamadas reais à NASA

### Para Customizar Coordenadas:
- Modifique os parâmetros lat/lon nos serviços
- Use o banco de dados para armazenar novas localizações
- Adicione novos pontos através da API REST

**📱 Dashboard:** O frontend já mostra dados mistos (reais + simulados) no mapa!