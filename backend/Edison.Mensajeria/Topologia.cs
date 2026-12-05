using RabbitMQ.Client;

namespace Edison.Mensajeria;

public static class Topologia
{
    public static async Task DeclararAsync(IChannel canal, CancellationToken ct = default)
    {
        await canal.ExchangeDeclareAsync(NombresMensajeria.Exchange, ExchangeType.Topic,
            durable: true, autoDelete: false, cancellationToken: ct);

        await canal.ExchangeDeclareAsync(NombresMensajeria.ExchangeMuertos, ExchangeType.Fanout,
            durable: true, autoDelete: false, cancellationToken: ct);

        await canal.QueueDeclareAsync(NombresMensajeria.ColaMuertos, durable: true, exclusive: false,
            autoDelete: false, cancellationToken: ct);
        await canal.QueueBindAsync(NombresMensajeria.ColaMuertos, NombresMensajeria.ExchangeMuertos,
            routingKey: string.Empty, cancellationToken: ct);

        Dictionary<string, object?> argumentos = new()
        {
            ["x-dead-letter-exchange"] = NombresMensajeria.ExchangeMuertos
        };

        foreach ((string cola, string[] routingKeys) in NombresMensajeria.Suscripciones)
        {
            await canal.QueueDeclareAsync(cola, durable: true, exclusive: false, autoDelete: false,
                arguments: argumentos, cancellationToken: ct);

            foreach (string routingKey in routingKeys)
            {
                await canal.QueueBindAsync(cola, NombresMensajeria.Exchange, routingKey, cancellationToken: ct);
            }
        }
    }
}
