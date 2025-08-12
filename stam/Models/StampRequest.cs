using System;
using System.ComponentModel.DataAnnotations;

namespace s.Models
{
    public class StampRequest
    {
        public int Id { get; set; }

        [Required]
        public string StampType { get; set; }

        [Required]
        public string Purpose { get; set; } 

        public string SubmittedBy { get; set; } // اسم المستخدم الذي قدم الطلب

        public DateTime SubmittedAt { get; set; } = DateTime.Now;

        public string Status { get; set; } = "waiting approve";

        public string ReferenceNumber { get; set; }

        public string TargetApprover { get; set; } // الجهة المسؤولة عن الموافقة
        public string? Comments { get; set; }
    }
}
