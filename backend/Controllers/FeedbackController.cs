using Microsoft.AspNetCore.Mvc;
using backend.Data;
using backend.DTOs;
using backend.Models;
using backend.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Threading.Tasks;

namespace backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeedbackController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IFormspreeService _formspreeService;

        public FeedbackController(AppDbContext context, IFormspreeService formspreeService)
        {
            _context = context;
            _formspreeService = formspreeService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateFeedback([FromBody] FeedbackRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var feedback = new Feedback
            {
                CustomerName = request.CustomerName,
                CompanyName = request.CompanyName,
                EngineerName = request.EngineerName,
                Rating = request.Rating,
                FeedbackText = request.FeedbackText,
                CreatedDate = DateTime.UtcNow
            };

            _context.Feedbacks.Add(feedback);
            await _context.SaveChangesAsync();

            // Send Email via Formspree
            var emailPayload = new {
                subject = $"New Feedback from {request.CustomerName} ({request.CompanyName})",
                customerName = request.CustomerName,
                companyName = request.CompanyName,
                engineerName = request.EngineerName,
                rating = request.Rating,
                feedback = request.FeedbackText
            };
            
            await _formspreeService.SendEmailAsync(emailPayload);

            return Ok(new { message = "Feedback submitted successfully" });
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetFeedbacks()
        {
            var feedbacks = await _context.Feedbacks.OrderByDescending(f => f.CreatedDate).ToListAsync();
            return Ok(feedbacks);
        }
    }
}
