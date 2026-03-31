using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PersonelIzinTakibi.Models
{
    public class IzinTakibi
    {
        public int id { get; set; }
        [Required(ErrorMessage ="boş geçme")]
        [Display(Name ="personel Adı")]
        public string personelAd { get; set; }

        [Required(ErrorMessage ="boş geçme")]
        [Display(Name ="personel Soyadı")]
        public string personelSoyad { get; set; }
        public int izin { get; set; }
        [Display(Name ="Fotoğraf")]
        public string? Foto{get;set;}
    }
}