namespace FluxoCaixa.Models
{
    public class Movimentacao
    {
        public int MovimentacaoId { get; set; }
        public DateTime DataMovimentacao { get; set; }
        public int ContaId { get; set; }
        public int ContaFinanceiraId { get; set; }
        public ContaFinanceira ContaFinanceira { get; set; }
        public string UsuarioId { get; set; }

    }
}
