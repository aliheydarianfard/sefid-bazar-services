using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Services.ExportImport.Models
{
    public class ImportProductFromFileModel
    {
        public string Name { get; set; }
        public string Quantity { get; set; }
        public string Sku { get; set; }
        public string Price { get; set; }
        public string OldPrice { get; set; }
    }
    public class ImportProductModel
    {
        public string Name { get; set; }
        public double Quantity { get; set; }
        public string Sku { get; set; }
        public decimal Price { get; set; }
        public decimal OldPrice { get; set; }
    }
}
