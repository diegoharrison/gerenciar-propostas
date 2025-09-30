namespace PropostaApp.Core.Entities
{
    public class Proposta
    {
        public int Id { get; set; }
        public string Cliente { get; set; }
        public string Status { get; set; } 
        public decimal Valor { get; set; }
        public DateTime DataCriacao { get; set; }
    }
}
