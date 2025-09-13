using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen_T3.Entity
{
    public class Herramienta
    {
    public string idHer { get; set; }           
    public string desHer { get; set; }
    public string medHer { get; set; }
    public int idcategoria { get; set; }
    public decimal preUni { get; set; }
    public int stock { get; set; }

    public string NombreCategoria { get; set; }
    }
}
