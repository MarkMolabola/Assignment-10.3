using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_10._3.Models
{
    //master table
    public class Make
    {
        [Key]
        public int MakeId { get; set; }
        public string Name { get; set; }

        public virtual ObservableCollectionListSource<Cars> Cars { get; set; } = new();
    }
}
