using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyBudgetMaui.Data.Dto
{
    public class KisiBakiyeDto
    {
        public int KisiId { get; set; }
        public string Ad { get; set; }
        public decimal Harcama { get; set; }
        public decimal Odeme { get; set; }
        public decimal Bakiye => Odeme - Harcama;
    }
}
