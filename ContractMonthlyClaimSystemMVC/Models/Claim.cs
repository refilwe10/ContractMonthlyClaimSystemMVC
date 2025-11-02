using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContractMonthlyClaimSystemMVC.Models
{
    public enum ClaimStatus
    {
        Pending,
        Approved,
        Rejected
    }
    public class Claim
    {
        [Required]
        public int ClaimId { get; set; }

        [Required]
        public string LecturerId{ get; set; }

        [Required]
        [Range(1,300)]
        public decimal HoursWorked { get; set; }

        [Required]
        [Range(50, 2000)]
        public decimal HourlyRate { get; set; }

        [MaxLength(500)]

        public string? Notes{ get; set; }
        public string? SupportingDocumentPath { get; set; }
        public ClaimStatus Status { get; set; } = ClaimStatus.Pending;
        public DateTime SubmittedAt { get; set; } = DateTime.Now;
    }
}

