using AgriSense.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AgriSense.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AlertsController : ControllerBase
    {
        private readonly AgriSenseDbContext _context;

        public AlertsController(AgriSenseDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves all alerts for the currently authenticated user.
        /// </summary>
        /// <returns>A list of alerts for the user.</returns>
        [HttpGet]
        public async Task<IActionResult> GetMyAlerts()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdStr, out var userId))
                return Unauthorized();

            var alerts = await _context.Alerts
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new {
                    a.Id,
                    a.Title,
                    a.Message,
                    a.IsRead,
                    a.CreatedAt
                })
                .ToListAsync();

            return Ok(alerts);
        }

        /// <summary>
        /// Marks a specific alert as read.
        /// </summary>
        /// <param name="id">The ID of the alert to mark as read.</param>
        /// <returns>Status indicating success or failure.</returns>
        [HttpPut("{id}/read")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdStr, out var userId))
                return Unauthorized();

            var alert = await _context.Alerts.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);
            if (alert == null)
                return NotFound("Alert not found.");

            alert.IsRead = true;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Alert marked as read." });
        }
    }
}
