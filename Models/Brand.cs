using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MobileStoreMangement.Models { 
    public class Brand
    {
    //khóa chính tự tăng
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

        //brandname la bat buoc va toi da 100 ky tu
        [Required]
        [MaxLength(100)]
        public string BrandName { get; set; } = default!;

    [MaxLength(100)]
    public string Country {  get; set; }
    
    public bool IsActive { get; set; }

        //navigation
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }   
}
