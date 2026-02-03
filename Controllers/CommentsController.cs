using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using personal_website.Data;
using personal_website.Models;

namespace personal_website.Controllers
{
    [ApiController]
    [Route("api/comments")]
    public class CommentsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public CommentsController(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] string sort = "dateDesc")
        {
            
            var myUserId = (User.Identity?.IsAuthenticated ?? false)
                ? _userManager.GetUserId(User)
                : null;

            IQueryable<Comment> q = _db.Comments.AsNoTracking();

            q = sort switch
            {
                "dateAsc" => q.OrderBy(c => c.CreatedAtUtc),

                "usernameAsc" or "userAsc" =>
                    q.OrderBy(c => c.UserName).ThenByDescending(c => c.CreatedAtUtc),

                "usernameDesc" or "userDesc" =>
                    q.OrderByDescending(c => c.UserName).ThenByDescending(c => c.CreatedAtUtc),

                _ => q.OrderByDescending(c => c.CreatedAtUtc)
            };

            var items = await q.Select(c => new
            {
                c.Id,
                c.UserName,
                c.Text,
                createdAtUtc = c.CreatedAtUtc,
                updatedAtUtc = c.UpdatedAtUtc,

                isMine = myUserId != null && c.UserId == myUserId
            }).ToListAsync();

            return Ok(items);
        }



        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCommentDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var comment = new Comment
            {
                UserId = user.Id,
                UserName = user.UserName ?? user.Email ?? "user",
                Text = dto.Text.Trim(),
                CreatedAtUtc = DateTime.UtcNow
            };

            _db.Comments.Add(comment);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                comment.Id,
                comment.UserName,
                comment.Text,
                createdAtUtc = comment.CreatedAtUtc,
                updatedAtUtc = comment.UpdatedAtUtc
            });
        }

        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCommentDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var comment = await _db.Comments.FirstOrDefaultAsync(c => c.Id == id);
            if (comment == null) return NotFound();

            if (comment.UserId != user.Id) return Forbid();

            comment.Text = dto.Text.Trim();
            comment.UpdatedAtUtc = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return Ok();
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var comment = await _db.Comments.FirstOrDefaultAsync(c => c.Id == id);
            if (comment == null) return NotFound();

            if (comment.UserId != user.Id) return Forbid();

            _db.Comments.Remove(comment);
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpGet("me")]
        public IActionResult Me()
        {
            if (!(User.Identity?.IsAuthenticated ?? false))
                return Ok(new { isAuthenticated = false });

            return Ok(new { isAuthenticated = true, userName = User.Identity!.Name });
        }
    }
}
