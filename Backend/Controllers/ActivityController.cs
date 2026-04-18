//ActivityController.cs
using Microsoft.AspNetCore.Mvc;
using AQIP_WebAPI.Models;
using System;
using System.Linq;

namespace AQIP_WebAPI.Controllers
{
    [ApiController]
    [Route("api/activity")]
    public class ActivityController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ActivityController(AppDbContext context)
        {
            _context = context;
        }

        // =====================================================
        // USER - CREATE ACTIVITY
        // =====================================================
        [HttpPost("create")]
public IActionResult CreateActivity([FromBody] CreateActivityDto dto)
{
    if (dto == null)
        return BadRequest("Invalid activity data");

    if (string.IsNullOrWhiteSpace(dto.AqipActivityPlanned) ||
        string.IsNullOrWhiteSpace(dto.Responsibility) ||
        string.IsNullOrWhiteSpace(dto.DepartmentName) ||
        string.IsNullOrWhiteSpace(dto.CreatedBy))
        return BadRequest("Required fields missing");

    if (dto.TargetDate == default)
        return BadRequest("Target date required");

    var activity = new AqipActivity
    {
        AqipActivityPlanned = dto.AqipActivityPlanned,
        TargetDate = dto.TargetDate,
        Responsibility = dto.Responsibility,
        AqipCategory = dto.AqipCategory,
        Benefits = dto.Benefits,
        DepartmentName = dto.DepartmentName,
        CreatedBy = dto.CreatedBy,
        Status = "PENDING_APPROVAL",
        ApprovedBy = null
    };

    _context.AqipActivities.Add(activity);
    _context.SaveChanges();

    return Ok(new
    {
        message = "Activity submitted successfully",
        id = activity.Id
    });
}
        // =====================================================
        // USER - VIEW OWN ACTIVITIES
        // =====================================================
        [HttpGet("user")]
        public IActionResult GetUserActivities([FromQuery] string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return BadRequest("Username required");

            var data = _context.AqipActivities
                .Where(a => a.CreatedBy != null &&
                            a.CreatedBy.ToLower() == username.ToLower())
                .OrderByDescending(a => a.Id)
                .ToList();

            return Ok(data);
        }

        [HttpPut("user-update/{id}")]
        public IActionResult UserUpdateActivity(int id, [FromBody] UserUpdateDto dto)
        {
            var activity = _context.AqipActivities.FirstOrDefault(a => a.Id == id);

            if (activity == null)
                return NotFound("Activity not found");

            if (!string.IsNullOrWhiteSpace(dto.Benefits))
                activity.Benefits = dto.Benefits;

            _context.SaveChanges();

            return Ok(new { message = "Activity updated successfully" });
        }

        // =====================================================
        // APPROVER - VIEW PENDING BY DEPARTMENT
        // =====================================================
        [HttpGet("pending")]
public IActionResult GetPendingActivities()
{
    var pending = _context.AqipActivities
        .Where(a => a.Status == "PENDING_APPROVAL")
        .OrderByDescending(a => a.Id)
        .ToList();

    return Ok(pending);
}

        // =====================================================
        // APPROVER - APPROVE
        // =====================================================
        [HttpPost("approve/{id}")]
        public IActionResult ApproveActivity(int id, [FromBody] ApproveDto dto)
        {
            var activity = _context.AqipActivities.FirstOrDefault(a => a.Id == id);

            if (activity == null)
                return NotFound("Activity not found");

            activity.Status = "APPROVED";
            activity.ApprovedBy = dto?.ApprovedBy ?? "Approver";

            _context.SaveChanges();

            return Ok(new { message = "Activity approved" });
        }

        // =====================================================
        // APPROVER - REJECT
        // =====================================================
        [HttpPost("reject/{id}")]
        public IActionResult RejectActivity(int id, [FromBody] ApproveDto dto)
        {
            var activity = _context.AqipActivities.FirstOrDefault(a => a.Id == id);

            if (activity == null)
                return NotFound("Activity not found");

            activity.Status = "REJECTED";
            activity.ApprovedBy = dto?.ApprovedBy ?? "Approver";

            _context.SaveChanges();

            return Ok(new { message = "Activity rejected" });
        }

        // =====================================================
        // MASTER - VIEW ALL
        // =====================================================
        [HttpGet("all")]
        public IActionResult GetAllActivities()
        {
            var all = _context.AqipActivities
                .OrderByDescending(a => a.Id)
                .ToList();

            return Ok(all);
        }

        // =====================================================
        // MASTER - EDIT PENDING ONLY
        // =====================================================
        [HttpPut("master-update/{id}")]
        public IActionResult MasterUpdateActivity(int id, [FromBody] MasterUpdateDto dto)
        {
            var activity = _context.AqipActivities.FirstOrDefault(a => a.Id == id);

            if (activity == null)
                return NotFound("Activity not found");

            if (activity.Status != "PENDING_APPROVAL")
                return BadRequest("Only pending activities can be edited");

            if (!string.IsNullOrWhiteSpace(dto.AqipActivityPlanned))
                activity.AqipActivityPlanned = dto.AqipActivityPlanned;

            if (!string.IsNullOrWhiteSpace(dto.TargetDate) &&
                DateTime.TryParse(dto.TargetDate, out DateTime parsedDate))
                activity.TargetDate = parsedDate;

            if (!string.IsNullOrWhiteSpace(dto.Responsibility))
                activity.Responsibility = dto.Responsibility;

            if (!string.IsNullOrWhiteSpace(dto.AqipCategory))
                activity.AqipCategory = dto.AqipCategory;

            if (!string.IsNullOrWhiteSpace(dto.Benefits))
                activity.Benefits = dto.Benefits;

            if (!string.IsNullOrWhiteSpace(dto.DepartmentName))
                activity.DepartmentName = dto.DepartmentName;

            _context.SaveChanges();

            return Ok(new { message = "Activity updated by Master" });
        }

        // =====================================================
        // DTO CLASSES
        // =====================================================
        public class ApproveDto
        {
            public string ApprovedBy { get; set; }
        }

        public class MasterUpdateDto
        {
            public string AqipActivityPlanned { get; set; }
            public string TargetDate { get; set; }
            public string Responsibility { get; set; }
            public string AqipCategory { get; set; }
            public string Benefits { get; set; }
            public string DepartmentName { get; set; }
        }

        // Add this class at the bottom of ActivityController.cs with other DTOs
public class CreateActivityDto
{
    public string AqipActivityPlanned { get; set; }
    public DateTime TargetDate { get; set; }
    public string Responsibility { get; set; }
    public string AqipCategory { get; set; }
    public string Benefits { get; set; }
    public string DepartmentName { get; set; }
    public string CreatedBy { get; set; }
}

public class UserUpdateDto
{
    public string Benefits { get; set; }
}
    }
}
