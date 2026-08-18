namespace AutoCheck.ConsoleApp.Models
{
    public class ItemVistoria
    {
        public string Nome { get; set; }

        private string _status;
        public string Status
        {
            get { return _status; }
            set
            {
                if (value != "Bom" && value != "Regular" && value != "Ruim")
                {
                    throw new ArgumentException("Status dever ser 'Bom', 'Regular' ou 'Ruim'");
                }
                _status = value;
            }
        }

    public ItemVistoria(string nome, string status)
        {
            Nome = nome;
            Status = status;
        }
    }
}