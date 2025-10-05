// 🌍 NASA Real Data Fetcher - Exemplo Prático
// Use este código no console do navegador ou em um componente React

class NasaDataFetcher {
    constructor(baseUrl = 'http://localhost:5133/api') {
        this.baseUrl = baseUrl;
    }

    // 📡 Buscar dados NASA reais para Brasília
    async getNasaData() {
        try {
            const response = await fetch(`${this.baseUrl}/test/nasa-api-test`);
            const data = await response.json();
            
            if (data.success) {
                console.log('🌍 NASA Data Retrieved Successfully!');
                console.log('📍 Location:', data.results.location);
                console.log('📅 Date:', data.results.date);
                console.log('🌱 NDVI (Vegetation):', data.results.data.ndvi);
                console.log('🌡️ Temperature:', data.results.data.landSurfaceTemperature, 'K');
                console.log('💧 Soil Moisture:', data.results.data.soilMoisture);
                console.log('🌧️ Precipitation:', data.results.data.precipitation, 'mm/day');
                console.log('🌿 Evapotranspiration:', data.results.data.evapotranspiration, 'mm/day');
                console.log('🌃 Night Lights:', data.results.data.nightLights);
                console.log('🌳 Biome:', data.results.biome);
                
                return data.results;
            }
        } catch (error) {
            console.error('❌ Error fetching NASA data:', error);
        }
    }

    // 🗺️ Buscar dados de vulnerabilidade (dados atuais do banco)
    async getVulnerabilityData() {
        try {
            const response = await fetch(`${this.baseUrl}/vulnerability/map-data`);
            const data = await response.json();
            
            console.log('🗺️ Vulnerability Data:', data.length, 'cities');
            data.forEach(city => {
                console.log(`📍 ${city.cityName}: ${city.riskLevel} risk (Index: ${city.vulnerabilityIndex})`);
            });
            
            return data;
        } catch (error) {
            console.error('❌ Error fetching vulnerability data:', error);
        }
    }

    // 📊 Comparar dados NASA com vulnerabilidade calculada
    async compareData() {
        const [nasaData, vulnData] = await Promise.all([
            this.getNasaData(),
            this.getVulnerabilityData()
        ]);

        if (nasaData && vulnData) {
            console.log('\n🔍 DATA COMPARISON:');
            console.log('NASA Real-time Data vs Stored Vulnerability Data');
            console.log('================================================');
            
            // Encontrar Brasília nos dados de vulnerabilidade
            const brasilia = vulnData.find(city => 
                city.cityName.toLowerCase().includes('brasília') || 
                city.cityName.toLowerCase().includes('brasilia')
            );

            if (brasilia) {
                console.log('📍 BRASÍLIA COMPARISON:');
                console.log('  NASA NDVI:', nasaData.data.ndvi, '| Stored NDVI:', brasilia.ndvi);
                console.log('  NASA Temp:', nasaData.data.landSurfaceTemperature, 'K | Stored Temp:', brasilia.lst, 'K');
                console.log('  NASA Soil:', nasaData.data.soilMoisture, '| Stored Soil:', brasilia.soilMoisture);
                console.log('  Vulnerability Index:', brasilia.vulnerabilityIndex);
                console.log('  Risk Level:', brasilia.riskLevel);
            }
        }
    }

    // 🔄 Função para atualizar dados em tempo real
    async startRealTimeUpdates(intervalSeconds = 30) {
        console.log(`🔄 Starting real-time NASA data updates every ${intervalSeconds} seconds...`);
        
        const updateData = async () => {
            const data = await this.getNasaData();
            if (data) {
                // Aqui você pode atualizar seu dashboard/mapa
                this.updateDashboard(data);
            }
        };

        // Primeira atualização imediata
        await updateData();
        
        // Atualizações periódicas
        return setInterval(updateData, intervalSeconds * 1000);
    }

    // 📈 Atualizar dashboard com novos dados
    updateDashboard(nasaData) {
        console.log('📈 Dashboard Update:', new Date().toLocaleTimeString());
        
        // Exemplo: Atualizar elementos DOM
        const elements = {
            ndvi: document.querySelector('#ndvi-value'),
            temperature: document.querySelector('#temp-value'),
            soilMoisture: document.querySelector('#soil-value'),
            precipitation: document.querySelector('#precip-value')
        };

        if (elements.ndvi) elements.ndvi.textContent = nasaData.data.ndvi.toFixed(3);
        if (elements.temperature) elements.temperature.textContent = `${nasaData.data.landSurfaceTemperature.toFixed(1)}K`;
        if (elements.soilMoisture) elements.soilMoisture.textContent = nasaData.data.soilMoisture.toFixed(3);
        if (elements.precipitation) elements.precipitation.textContent = `${nasaData.data.precipitation.toFixed(2)} mm/day`;

        // Disparar evento personalizado para outros componentes
        window.dispatchEvent(new CustomEvent('nasaDataUpdate', { 
            detail: nasaData 
        }));
    }
}

// 🚀 COMO USAR:

// 1. Instanciar o fetcher
const nasaFetcher = new NasaDataFetcher();

// 2. Buscar dados uma vez
// nasaFetcher.getNasaData();

// 3. Comparar dados NASA vs armazenados
// nasaFetcher.compareData();

// 4. Iniciar atualizações em tempo real (a cada 30 segundos)
// const updateInterval = nasaFetcher.startRealTimeUpdates(30);

// 5. Parar atualizações
// clearInterval(updateInterval);

// 💡 EXEMPLO DE USO NO CONSOLE:
console.log('🌍 NASA Data Fetcher carregado!');
console.log('📝 Comandos disponíveis:');
console.log('  nasaFetcher.getNasaData() - Buscar dados NASA');
console.log('  nasaFetcher.getVulnerabilityData() - Buscar dados vulnerabilidade');
console.log('  nasaFetcher.compareData() - Comparar dados');
console.log('  nasaFetcher.startRealTimeUpdates(30) - Iniciar atualizações');

export default NasaDataFetcher;