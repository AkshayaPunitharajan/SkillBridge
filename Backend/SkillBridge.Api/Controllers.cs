using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.ComponentModel.DataAnnotations;
namespace SkillBridge;
[ApiController,Route("api/courses"),Authorize(Roles="Student,Teacher")]
public class CoursesController(ICourseRepository repo):ControllerBase {
 [HttpGet] public async Task<IActionResult> All(){try{return Ok(await repo.All());}catch(DbUpdateException){return StatusCode(500,new{message="Database operation failed"});}}
 [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id){var c=await repo.Get(id);return c==null?NotFound():Ok(c);}
 static bool Valid(CourseInput? i)=>i!=null&&!string.IsNullOrWhiteSpace(i.Title)&&i.Title.Length<=120&&!string.IsNullOrWhiteSpace(i.Description)&&i.Description.Length<=500&&i.Credits>=1&&i.Credits<=10&&i.CategoryId>=1;
 [HttpPost,Authorize(Roles="Teacher")] public async Task<IActionResult> Create(CourseInput? i){if(!Valid(i))return BadRequest();try{var c=await repo.Create(i!);return CreatedAtAction(nameof(Get),new{id=c.Id},c);}catch(ArgumentException){return BadRequest(new{message="Unknown category"});}catch(DbUpdateException){return StatusCode(500,new{message="Database operation failed"});}}
 [HttpPut("{id:int}"),Authorize(Roles="Teacher")] public async Task<IActionResult> Update(int id,CourseInput? i){if(!Valid(i))return BadRequest();try{return await repo.Update(id,i!)?NoContent():NotFound();}catch(ArgumentException){return BadRequest(new{message="Unknown category"});}catch(DbUpdateException){return StatusCode(500);}}
 [HttpDelete("{id:int}"),Authorize(Roles="Teacher")] public async Task<IActionResult> Delete(int id){try{return await repo.Delete(id)?NoContent():NotFound();}catch(DbUpdateException){return StatusCode(500);}}
}
public record RegisterInput([Required,StringLength(120)] string Name,DateTime DateOfBirth,[Required,EmailAddress,StringLength(256)] string Email,[Required,MinLength(8)] string Password,[Required] string Role);
public record LoginInput([Required,EmailAddress] string Email,[Required] string Password);
[ApiController,Route("api/auth")]
public class AuthController(SkillBridgeContext db,IConfiguration config):ControllerBase {
 [HttpPost("register")] public async Task<IActionResult> Register(RegisterInput i){if(string.IsNullOrWhiteSpace(i.Name)||i.DateOfBirth.Year<1900||i.DateOfBirth.Date>=DateTime.Today||i.Role is not ("Student" or "Teacher"))return BadRequest(new{message="Invalid registration"});var email=i.Email.Trim().ToLowerInvariant();if(await db.Users.AnyAsync(u=>u.Email==email))return Conflict(new{message="Email already registered"});var u=new User{Name=i.Name.Trim(),Email=email,Role=i.Role,DateOfBirth=i.DateOfBirth};u.PasswordHash=new PasswordHasher<User>().HashPassword(u,i.Password);db.Users.Add(u);try{await db.SaveChangesAsync();}catch(DbUpdateException){return Conflict(new{message="Registration could not be saved"});}return StatusCode(201,new{message="Account created"});}
 [HttpPost("login")] public async Task<IActionResult> Login(LoginInput i){var email=i.Email.Trim().ToLowerInvariant();var u=await db.Users.SingleOrDefaultAsync(x=>x.Email==email);if(u==null||new PasswordHasher<User>().VerifyHashedPassword(u,u.PasswordHash,i.Password)==PasswordVerificationResult.Failed)return Unauthorized(new{message="Invalid credentials"});var token=new JwtSecurityToken("SkillBridge","SkillBridge",new[]{new Claim(ClaimTypes.NameIdentifier,u.Id.ToString()),new Claim(ClaimTypes.Name,u.Name),new Claim(ClaimTypes.Role,u.Role)},expires:DateTime.UtcNow.AddHours(1),signingCredentials:new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!)),SecurityAlgorithms.HmacSha256));return Ok(new{token=new JwtSecurityTokenHandler().WriteToken(token),name=u.Name,role=u.Role});}
}
