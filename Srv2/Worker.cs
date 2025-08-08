using System.Diagnostics.Metrics;
using System.Text;
using System.Text.Json;
using Database;
using Domain;
using Microsoft.EntityFrameworkCore;
using uPLibrary.Networking.M2Mqtt;
using uPLibrary.Networking.M2Mqtt.Messages;

namespace Srv2;

public class Worker : BackgroundService
{
 private readonly ILogger<Worker> _logger;
    private readonly IConfiguration _configuration;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private MqttClient _client;

    public Worker(ILogger<Worker> logger, IConfiguration configuration, IServiceScopeFactory serviceScopeFactory)
    {
        _logger = logger;
        _configuration = configuration;
        _serviceScopeFactory = serviceScopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Worker Service iniciado.");

        // Configuração do MQTT
        var mqttServer = _configuration["Mqtt:Server"];
        var mqttPort = int.Parse(_configuration["Mqtt:Port"]);
        var mqttTopicBase = _configuration["Mqtt:Topic"];

        _client = new MqttClient(mqttServer, mqttPort, false, null, null, MqttSslProtocols.None);

        _client.MqttMsgPublishReceived += Client_MqttMsgPublishReceived;
        _client.Connect(Guid.NewGuid().ToString());
        
        // --- Adaptação: Inscrição com curinga para escutar todos os fornos ---
        var mqttSubscriptionTopic = $"{mqttTopicBase}/+/status";
        _client.Subscribe(new string[] { mqttSubscriptionTopic }, new byte[] { MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE });
        // --------------------------------------------------------------------

        _logger.LogInformation(
            $"Conectado ao servidor MQTT em {mqttServer}:{mqttPort}. Assinando o tópico: {mqttSubscriptionTopic}");

        // Mantém o serviço em execução
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async void Client_MqttMsgPublishReceived(object sender, MqttMsgPublishEventArgs e)
    {
        var message = Encoding.UTF8.GetString(e.Message);
        _logger.LogInformation($"Mensagem recebida no tópico {e.Topic}: {message}");

        using var scope = _serviceScopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        try
        {
            var json = JsonSerializer.Deserialize<OvenJson>(message);
            
            // --- Adaptação: Verifica se a deserialização foi bem-sucedida ---
            if (json == null)
            {
                _logger.LogError("Erro: Objeto deserializado é nulo.");
                return;
            }
            // -----------------------------------------------------------------
            
            // --- CORREÇÃO: Buscando a entidade APENAS pelo MacAddress ---
            var oven = await dbContext.Oven
                .Where(p => p.MacAddress == json.MacAddress)
                .FirstOrDefaultAsync(CancellationToken.None)
                .ConfigureAwait(false);
            // -----------------------------------------------------------------

            if (oven == null)
            {
                oven = new OvenEntity
                {
                    Id = default!,
                    TS = json.TS,
                    CreatedAt = DateTime.Now,
                    MacAddress = json.MacAddress,
                    Temperature = json.Temperature,
                };

                dbContext.Oven.Add(oven);
            }
            else
            {
                oven.Temperature = json.Temperature;
                oven.UpdatedAt = DateTime.Now;
                oven.TS = json.TS; // Atualiza o TS com o novo valor
            }

            await dbContext.SaveChangesAsync();
            _logger.LogInformation($"Dados gravados no banco de dados. Valor: {oven.MacAddress}");
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Erro ao desserializar a mensagem MQTT.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ocorreu um erro ao gravar no banco de dados.");
        }
    }
}

