using System.ComponentModel.DataAnnotations;

namespace HRSystem.Leaves
{
    public class RejectLeaveRequestDto
    {
        [Required]
        [StringLength(1000)]
        public string ApprovalNotes { get; set; }
    }
}
