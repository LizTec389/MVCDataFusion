using System.ComponentModel.DataAnnotations.Schema;

namespace MVCDataFusion.Models

{
    [Table("Productos")]

    public class DataItem
    {

        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public double? Valor { get; set; }

    }
}
