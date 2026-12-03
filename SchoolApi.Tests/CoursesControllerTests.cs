using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Moq;
using Xunit;

public class CoursesControllerTests {
    private readonly Mock<ICourseRepository> _repo = new();
    private CoursesController Sut() => new(_repo.Object);
    // SqlException has no public constructor, so create an instance via reflection
    private static SqlException MakeSqlException() => (SqlException)RuntimeHelpers.GetUninitializedObject(typeof(SqlException));

    [Fact] public async Task GetAll_ReturnsOk_WithCourses() {
        _repo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Course> { new() { Id = 1, Title = "Math" } });
        var res = await Sut().GetAll();
        var list = Assert.IsType<List<Course>>(Assert.IsType<OkObjectResult>(res).Value);
        Assert.Single(list);
    }
    [Fact] public async Task GetById_Missing_ReturnsNotFound() {
        _repo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Course?)null);
        Assert.IsType<NotFoundResult>(await Sut().GetById(99));
    }
    [Fact] public async Task Create_Valid_ReturnsCreated() {
        _repo.Setup(r => r.CreateAsync(It.IsAny<Course>())).ReturnsAsync(5);
        var created = Assert.IsType<CreatedAtActionResult>(await Sut().Create(new Course { Title = "Physics" }));
        Assert.Equal(5, ((Course)created.Value!).Id);
    }
    [Fact] public async Task Create_Null_ReturnsBadRequest() {
        Assert.IsType<BadRequestObjectResult>(await Sut().Create(null));
        _repo.Verify(r => r.CreateAsync(It.IsAny<Course>()), Times.Never);
    }
    [Theory, InlineData(""), InlineData("   ")]
    public async Task Create_BlankTitle_ReturnsBadRequest(string title) =>
        Assert.IsType<BadRequestObjectResult>(await Sut().Create(new Course { Title = title }));

    [Fact] public async Task Update_NonExisting_ReturnsNotFound() {
        _repo.Setup(r => r.UpdateAsync(It.IsAny<Course>())).ReturnsAsync(false);
        Assert.IsType<NotFoundResult>(await Sut().Update(42, new Course { Title = "X" }));
    }
    [Fact] public async Task Update_Existing_ReturnsNoContent() {
        _repo.Setup(r => r.UpdateAsync(It.Is<Course>(c => c.Id == 1))).ReturnsAsync(true);
        Assert.IsType<NoContentResult>(await Sut().Update(1, new Course { Title = "X" }));
    }
    [Fact] public async Task Delete_Existing_ReturnsNoContent() {
        _repo.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);
        Assert.IsType<NoContentResult>(await Sut().Delete(1));
    }
    [Fact] public async Task GetAll_SqlException_Returns500() {
        _repo.Setup(r => r.GetAllAsync()).ThrowsAsync(MakeSqlException());
        Assert.Equal(500, Assert.IsType<ObjectResult>(await Sut().GetAll()).StatusCode);
    }
    [Fact] public async Task Create_SqlException_Returns500() {
        _repo.Setup(r => r.CreateAsync(It.IsAny<Course>())).ThrowsAsync(MakeSqlException());
        Assert.Equal(500, Assert.IsType<ObjectResult>(await Sut().Create(new Course { Title = "A" })).StatusCode);
    }
    // Role-based access: only Teachers may Create/Update/Delete
    [Theory, InlineData("Create"), InlineData("Update"), InlineData("Delete")]
    public void WriteActions_RequireTeacherRole(string method) =>
        Assert.Equal("Teacher", typeof(CoursesController).GetMethod(method)!.GetCustomAttribute<AuthorizeAttribute>()?.Roles);
    [Theory, InlineData("GetAll"), InlineData("GetById")]
    public void ReadActions_HaveNoRoleRestriction(string method) =>
        Assert.Null(typeof(CoursesController).GetMethod(method)!.GetCustomAttribute<AuthorizeAttribute>());
}
