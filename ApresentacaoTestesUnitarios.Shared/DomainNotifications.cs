namespace ApresentacaoTestesUnitarios.Shared
{
    public class DomainNotifications
    {
        private readonly List<string> _notificacoes = [];
        public bool TemNotificacao => _notificacoes.Count != 0;
        public IReadOnlyCollection<string> Notificacoes => _notificacoes.AsReadOnly();

        public void AdicionarNotificacao(string notificacao)
        {
            _notificacoes.Add(notificacao);
        }

        public void AdicionarNotificacao(IEnumerable<string> notificacao)
        {
            _notificacoes.AddRange(notificacao);
        }
    }
}
