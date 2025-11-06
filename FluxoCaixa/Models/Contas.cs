namespace FluxoCaixa.Models
{
    public class Contas
    {
        public int ContasId { get; set; }
        public string Nome { get; set; }
        public decimal Valor { get; set; }
        public DateTime? DataVencimento { get; set; }
        public bool Pago { get; set; }

    }
}
