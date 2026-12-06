using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
namespace SkillBridge;
public record CourseInput([Required,StringLength(120)] string Title,[Required,StringLength(500)] string Description,[Range(1,10)] int Credits,[Range(1,int.MaxValue)] int CategoryId);
public interface ICourseRepository { Task<List<Course>> All(); Task<Course?> Get(int id); Task<Course> Create(CourseInput input); Task<bool> Update(int id,CourseInput input); Task<bool> Delete(int id); }
public class CourseRepository(SkillBridgeContext db):ICourseRepository {
 public Task<List<Course>> All()=>db.Courses.AsNoTracking().OrderBy(x=>x.Id).ToListAsync(); public Task<Course?> Get(int id)=>db.Courses.AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id);
 public async Task<Course> Create(CourseInput i){if(!await db.Categories.AnyAsync(x=>x.Id==i.CategoryId))throw new ArgumentException("Unknown category");var c=new Course(); Apply(c,i);db.Courses.Add(c);await db.SaveChangesAsync();return c;}
 public async Task<bool> Update(int id,CourseInput i){var c=await db.Courses.FindAsync(id);if(c==null)return false;if(!await db.Categories.AnyAsync(x=>x.Id==i.CategoryId))throw new ArgumentException("Unknown category");Apply(c,i);await db.SaveChangesAsync();return true;}
 public async Task<bool> Delete(int id){var c=await db.Courses.FindAsync(id);if(c==null)return false;db.Remove(c);await db.SaveChangesAsync();return true;}
 static void Apply(Course c,CourseInput i){c.Title=i.Title.Trim();c.Description=i.Description.Trim();c.Credits=i.Credits;c.CategoryId=i.CategoryId;}
}
