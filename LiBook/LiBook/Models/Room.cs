using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LiBook.Models
{
    public enum RoomFor
    {
        Student,
        Faculty,
    }

    public enum RoomStatus
    {
        Available,
        Unavailable,
        Maintenance
    }

    public class Room
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RoomId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Room Name")]
        public string RoomName { get; set; }

        [Required]
        [Display(Name = "Room For")]
        public RoomFor RoomFor { get; set; }

        [Required]
        [Display(Name = "Status")]
        public RoomStatus RoomStatus { get; set; }

        public bool IsArchived { get; set; } = false;
    }
}
