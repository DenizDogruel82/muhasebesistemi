using System.ComponentModel.DataAnnotations;

namespace muhasebesistemi.Models
{
    public class Personel
    {
        [Key]
        public int PersonelId { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
    }
}
