// AqipActivity.cs
using System;

namespace AQIP_WebAPI.Models
{
    public class AqipActivity
    {
        // Sl. No. (system generated)
        public int Id { get; set; }

        // AQIP Activity planned
        public string? AqipActivityPlanned { get; set; }

        // Target date
        public DateTime TargetDate { get; set; }

        // Responsibility
        public string? Responsibility { get; set; }

        // AQIP Category (A / B / C / D - Others)
        public string? AqipCategory { get; set; }

        // Benefits
        public string? Benefits { get; set; }

        // Status (PENDING_APPROVAL / APPROVED / COMPLETED)
        public string? Status { get; set; }

        // Approved By (blank until approver approves)
        public string? ApprovedBy { get; set; }

        // --- System control fields (not shown to user) ---
        public string? DepartmentName { get; set; }
        public string? CreatedBy { get; set; }
    }
}