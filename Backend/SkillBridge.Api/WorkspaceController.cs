using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
namespace SkillBridge;
public record CategoryInput(string Name);
[ApiController,Route("api/categories"),Authorize(Roles="Student,Teacher")]
public class CategoriesController(SkillBridgeContext db):ControllerBase {
 [HttpGet] public async Task<IActionResult> All()=>Ok(await db.Categories.AsNoTracking().OrderBy(x=>x.Id).ToListAsync());
 [HttpPost,Authorize(Roles="Teacher")] public async Task<IActionResult> Create(CategoryInput i)=>await Save(null,i);
 [HttpPut("{id:int}"),Authorize(Roles="Teacher")] public async Task<IActionResult> Update(int id,CategoryInput i)=>await Save(id,i);
 async Task<IActionResult> Save(int? id,CategoryInput i){if(string.IsNullOrWhiteSpace(i.Name)||i.Name.Trim().Length>80)return BadRequest(new{message="Enter a category name (1–80 characters)."});var name=i.Name.Trim();if(await db.Categories.AnyAsync(x=>x.Name==name&&x.Id!=id))return Conflict(new{message="Category already exists"});var c=id.HasValue?await db.Categories.FindAsync(id.Value):new Category();if(c==null)return NotFound();c.Name=name;if(!id.HasValue)db.Categories.Add(c);await db.SaveChangesAsync();return Ok(c);}
 [HttpDelete("{id:int}"),Authorize(Roles="Teacher")] public async Task<IActionResult> Delete(int id){var c=await db.Categories.FindAsync(id);if(c==null)return NotFound();if(await db.Courses.AnyAsync(x=>x.CategoryId==id))return Conflict(new{message="Reassign courses before deleting this category"});db.Remove(c);try{await db.SaveChangesAsync();return NoContent();}catch(DbUpdateException){return Conflict(new{message="Category is in use"});}}
}
[ApiController,Route("api/workspace"),Authorize(Roles="Student,Teacher")]
public class WorkspaceController(SkillBridgeContext db):ControllerBase {
 [HttpGet("profile")] public async Task<IActionResult> Profile(){if(!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out var id))return Unauthorized();var u=await db.Users.Where(x=>x.Id==id).Select(x=>new{x.Name,x.Email,x.Role,x.DateOfBirth}).SingleOrDefaultAsync();return u==null?NotFound():Ok(u);}
 [HttpGet("students"),Authorize(Roles="Teacher")] public async Task<IActionResult> Students()=>Ok(await db.Users.Where(x=>x.Role=="Student").OrderBy(x=>x.Name).Select(x=>new{x.Id,x.Name,x.Email}).ToListAsync());
}
