using System.ComponentModel.DataAnnotations;

namespace HRSystem.Leaves
{
    public class ApproveLeaveRequestDto
    {
        [StringLength(1000)]
        public string ApprovalNotes { get; set; }
    }
}
