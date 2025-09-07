using SQLite;

namespace MauiAppMinhasCompras.Models
{
    public class Produto
    {
        string _descricao; // string para validação de produtos

        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Descricao { 
            get => _descricao; // get é só o retorno da descrição
            set
            {
                if(value == null) // se o valor da descrição for nulo dispara uma exceção 
                {
                    throw new Exception("Por favor, preencha a descrição");
                }

                _descricao = value; // se não for disparada a exceção o valor é colocado na descrição
            }
        }
        public double Quantidade {  get; set; }
        public double Preco {  get; set; }
        public double Total { get => Quantidade * Preco; }
    }
}
