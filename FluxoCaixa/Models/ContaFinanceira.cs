namespace FluxoCaixa.Models
{
    public class ContaFinanceira
    {
        public int ContaFinanceiraId { get; set; }
        public string Nome { get; set; }
        public decimal Saldo { get; set; }

        public string UsuarioId { get; set; }
    }
}
