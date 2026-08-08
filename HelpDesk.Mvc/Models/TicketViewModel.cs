using System.ComponentModel.DataAnnotations;

namespace HelpDesk.Mvc.Models
{
    public class TicketViewModel
    {
        public int Id { get; set; }

        [Required, Display(Name = "Title")]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Priority { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = string.Empty;

        [Required, Display(Name = "Raised By")]
        public string RaisedBy { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }
    }
}