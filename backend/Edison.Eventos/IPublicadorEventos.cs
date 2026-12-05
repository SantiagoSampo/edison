namespace Edison.Eventos;

public interface IPublicadorEventos
{
    void Publicar(string routingKey, Evento evento);
}
