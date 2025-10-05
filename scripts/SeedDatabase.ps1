# Script PowerShell para popular o banco de dados com dados de exemplo
# Execute este script após executar as migrations do Entity Framework

param(
    [string]$ConnectionString = "Server=(localdb)\mssqlLocalDB;Database=NasaFoodVulnerabilityDB;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true;"
)

Write-Host "🌍 NASA Food Vulnerability Database Seeder" -ForegroundColor Green
Write-Host "==========================================" -ForegroundColor Green

# Verificar se o SqlServer module está instalado
if (!(Get-Module -ListAvailable -Name SqlServer)) {
    Write-Host "⚠️  Instalando módulo SqlServer..." -ForegroundColor Yellow
    Install-Module -Name SqlServer -Force -AllowClobber
}

Import-Module SqlServer

# Dados de exemplo para cidades brasileiras
$cities = @(
    @{Name="São Paulo"; State="SP"; Lat=-23.5505; Lon=-46.6333; Pop=12325232},
    @{Name="Rio de Janeiro"; State="RJ"; Lat=-22.9068; Lon=-43.1729; Pop=6747815},
    @{Name="Brasília"; State="DF"; Lat=-15.7939; Lon=-47.8828; Pop=3055149},
    @{Name="Salvador"; State="BA"; Lat=-12.9714; Lon=-38.5014; Pop=2886698},
    @{Name="Fortaleza"; State="CE"; Lat=-3.7319; Lon=-38.5267; Pop=2686612},
    @{Name="Belo Horizonte"; State="MG"; Lat=-19.9191; Lon=-43.9386; Pop=2512070},
    @{Name="Manaus"; State="AM"; Lat=-3.1190; Lon=-60.0217; Pop=2219580},
    @{Name="Curitiba"; State="PR"; Lat=-25.4244; Lon=-49.2654; Pop=1948626},
    @{Name="Recife"; State="PE"; Lat=-8.0476; Lon=-34.8770; Pop=1653461},
    @{Name="Goiânia"; State="GO"; Lat=-16.6899; Lon=-49.2648; Pop=1536097},
    @{Name="Belém"; State="PA"; Lat=-1.4554; Lon=-48.5044; Pop=1499641},
    @{Name="Porto Alegre"; State="RS"; Lat=-30.0346; Lon=-51.2177; Pop=1488252},
    @{Name="Guarulhos"; State="SP"; Lat=-23.4627; Lon=-46.5333; Pop=1392121},
    @{Name="Campinas"; State="SP"; Lat=-22.9099; Lon=-47.0626; Pop=1213792},
    @{Name="São Luís"; State="MA"; Lat=-2.5307; Lon=-44.3068; Pop=1108975},
    @{Name="São Gonçalo"; State="RJ"; Lat=-22.8267; Lon=-43.0535; Pop=1091737},
    @{Name="Maceió"; State="AL"; Lat=-9.6476; Lon=-35.7084; Pop=1025360},
    @{Name="Duque de Caxias"; State="RJ"; Lat=-22.7858; Lon=-43.3116; Pop=924624},
    @{Name="Teresina"; State="PI"; Lat=-5.0892; Lon=-42.8019; Pop=868075},
    @{Name="Natal"; State="RN"; Lat=-5.7945; Lon=-35.2110; Pop=890480}
)

try {
    Write-Host "🔗 Conectando ao banco de dados..." -ForegroundColor Cyan
    
    foreach ($city in $cities) {
        # Gerar dados simulados da NASA
        $ndvi = [math]::Round((Get-Random -Minimum 0.2 -Maximum 0.9), 3)
        $lst = [math]::Round((Get-Random -Minimum 18.0 -Maximum 42.0), 2)
        $soilMoisture = [math]::Round((Get-Random -Minimum 0.1 -Maximum 0.8), 3)
        $precipitation = [math]::Round((Get-Random -Minimum 20.0 -Maximum 250.0), 1)
        $evapotranspiration = [math]::Round((Get-Random -Minimum 40.0 -Maximum 180.0), 1)
        $nightLights = [math]::Round((Get-Random -Minimum 0.1 -Maximum 0.9), 3)
        
        # Calcular índice de vulnerabilidade
        $ndviNorm = $ndvi
        $soilMoistureNorm = $soilMoisture
        $lstNorm = ($lst - 18.0) / (42.0 - 18.0)
        $nightLightsNorm = $nightLights
        $precipitationNorm = $precipitation / 250.0
        $evapotranspirationNorm = ($evapotranspiration - 40.0) / (180.0 - 40.0)
        
        $vulnerabilityIndex = [math]::Round(
            ((1 - $ndviNorm) * 0.25 + 
             (1 - $soilMoistureNorm) * 0.20 + 
             $lstNorm * 0.15 + 
             (1 - $nightLightsNorm) * 0.15 + 
             (1 - $precipitationNorm) * 0.15 + 
             $evapotranspirationNorm * 0.10), 3)
        
        $riskLevel = if ($vulnerabilityIndex -ge 0.7) { "High" } 
                    elseif ($vulnerabilityIndex -ge 0.4) { "Medium" } 
                    else { "Low" }
        
        # Dados socioeconômicos simulados
        $hdi = [math]::Round((Get-Random -Minimum 0.6 -Maximum 0.85), 3)
        $unemploymentRate = [math]::Round((Get-Random -Minimum 5.0 -Maximum 18.0), 1)
        $beneficiaryFamilies = [math]::Floor($city.Pop * (Get-Random -Minimum 0.05 -Maximum 0.25))
        
        $sql = @"
INSERT INTO VulnerabilityData 
(CityName, StateCode, CountryCode, Location, NDVI, LST, SoilMoisture, 
 Precipitation, Evapotranspiration, NightLights, VulnerabilityIndex, RiskLevel, 
 HDI, UnemploymentRate, Population, BeneficiaryFamilies, LastUpdated, DataCollectionDate)
VALUES 
('$($city.Name)', '$($city.State)', 'BR', 
 geography::Point($($city.Lat), $($city.Lon), 4326),
 $ndvi, $lst, $soilMoisture, $precipitation, $evapotranspiration, $nightLights,
 $vulnerabilityIndex, '$riskLevel', $hdi, $unemploymentRate, $($city.Pop), 
 $beneficiaryFamilies, GETUTCDATE(), GETUTCDATE())
"@
        
        Invoke-Sqlcmd -ConnectionString $ConnectionString -Query $sql
        Write-Host "✅ Dados inseridos para $($city.Name), $($city.State) - Risco: $riskLevel" -ForegroundColor Green
    }
    
    Write-Host "🎉 Banco de dados populado com sucesso!" -ForegroundColor Green
    Write-Host "📊 Total de cidades inseridas: $($cities.Count)" -ForegroundColor Cyan
}
catch {
    Write-Host "❌ Erro ao popular o banco de dados: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}