using SESSION.Enums;
using System.ComponentModel.DataAnnotations;

namespace SESSION.ViewModels
{
    public class TodoAddVM   // Single Resp
    {
        [Required(ErrorMessage = "Le libelle est obligatoire")]
        public string Libelle { get; set; }

        [Required]
        public string Description { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateLimite { get; set; }

        [Required]
        public State Statut { get; set; }   // TODO, DOING, DONE
    }
}

