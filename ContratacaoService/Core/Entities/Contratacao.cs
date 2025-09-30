namespace ContratacaoApp.Core.Entities
{
    public class Contratacao
    {
        public int Id { get; set; }
        public int PropostaId { get; set; }
        public string Cliente { get; set; }
        public DateTime DataContratacao { get; set; }
        public decimal Valor { get; set; }
    }
}