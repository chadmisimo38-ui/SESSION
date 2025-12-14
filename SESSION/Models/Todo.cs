using SESSION.Enums;
using System.ComponentModel.DataAnnotations;

namespace SESSION.Models
{
    public class Todo

    {

        public string Libelle { get; set; }


        public string Description { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateLimite { get; set; }


        public State Statut { get; set; }
        public DateTime date { get; set; }
    }
}

