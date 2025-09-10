using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_10._3.Models
{
    public class Cars
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string CarId { get; set; }
        public string VIN { get; set; }
        public int MakeID { get; set; }
        public string Model { get; set; }
        public double Price { get; set; }

        public virtual Make Make { get; set; }
    }
}
