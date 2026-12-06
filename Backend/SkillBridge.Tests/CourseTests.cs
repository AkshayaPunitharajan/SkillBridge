using Xunit; using Moq; using SkillBridge; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore; using Microsoft.AspNetCore.Authorization;
public class CourseTests {
 readonly Mock<ICourseRepository> repo=new(); readonly CourseInput input=new("Test","Description",3,1);
 CoursesController Controller()=>new(repo.Object);
 [Fact] public async Task ReadAll(){repo.Setup(x=>x.All()).ReturnsAsync(new List<Course>{new(){Id=1}});Assert.IsType<OkObjectResult>(await Controller().All());}
 [Fact] public async Task ReadMissing(){Assert.IsType<NotFoundResult>(await Controller().Get(99));}
 [Fact] public async Task CreateValid(){repo.Setup(x=>x.Create(input)).ReturnsAsync(new Course{Id=1});Assert.IsType<CreatedAtActionResult>(await Controller().Create(input));repo.Verify(x=>x.Create(input),Times.Once);}
 [Fact] public async Task CreateNull(){Assert.IsType<BadRequestResult>(await Controller().Create(null));repo.Verify(x=>x.Create(It.IsAny<CourseInput>()),Times.Never);}
 [Fact] public async Task InvalidCredits(){Assert.IsType<BadRequestResult>(await Controller().Create(input with{Credits=0}));}
 [Fact] public async Task CreateException(){repo.Setup(x=>x.Create(input)).ThrowsAsync(new DbUpdateException());Assert.Equal(500,Assert.IsType<ObjectResult>(await Controller().Create(input)).StatusCode);}
 [Fact] public async Task UpdateValid(){repo.Setup(x=>x.Update(1,input)).ReturnsAsync(true);Assert.IsType<NoContentResult>(await Controller().Update(1,input));}
 [Fact] public async Task UpdateMissing(){Assert.IsType<NotFoundResult>(await Controller().Update(99,input));}
 [Fact] public async Task DeleteValid(){repo.Setup(x=>x.Delete(1)).ReturnsAsync(true);Assert.IsType<NoContentResult>(await Controller().Delete(1));}
 [Fact] public async Task DeleteMissing(){Assert.IsType<NotFoundResult>(await Controller().Delete(99));}
 [Theory][InlineData("Create")][InlineData("Update")][InlineData("Delete")] public void TeacherOnly(string name){var a=typeof(CoursesController).GetMethod(name)!.GetCustomAttributes(typeof(AuthorizeAttribute),false).Cast<AuthorizeAttribute>().Single();Assert.Equal("Teacher",a.Roles);}
}
