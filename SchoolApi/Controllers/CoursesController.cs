using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

[ApiController, Route("api/[controller]"), Authorize]
public class CoursesController : ControllerBase {
    private readonly ICourseRepository _repo;
    public CoursesController(ICourseRepository repo) => _repo = repo;

    [HttpGet]  // Student + Teacher
    public async Task<IActionResult> GetAll() {
        try { return Ok(await _repo.GetAllAsync()); }
        catch (SqlException) { return StatusCode(500, "Database error."); }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) {
        try { var c = await _repo.GetByIdAsync(id); return c == null ? NotFound() : Ok(c); }
        catch (SqlException) { return StatusCode(500, "Database error."); }
    }

    [HttpPost, Authorize(Roles = "Teacher")]
    public async Task<IActionResult> Create([FromBody] Course? course) {
        if (course == null || string.IsNullOrWhiteSpace(course.Title)) return BadRequest("Title is required.");
        try { course.Id = await _repo.CreateAsync(course); return CreatedAtAction(nameof(GetById), new { id = course.Id }, course); }
        catch (SqlException) { return StatusCode(500, "Database error."); }
    }

    [HttpPut("{id:int}"), Authorize(Roles = "Teacher")]
    public async Task<IActionResult> Update(int id, [FromBody] Course? course) {
        if (course == null || string.IsNullOrWhiteSpace(course.Title)) return BadRequest("Title is required.");
        course.Id = id;
        try { return await _repo.UpdateAsync(course) ? NoContent() : NotFound(); }
        catch (SqlException) { return StatusCode(500, "Database error."); }
    }

    [HttpDelete("{id:int}"), Authorize(Roles = "Teacher")]
    public async Task<IActionResult> Delete(int id) {
        try { return await _repo.DeleteAsync(id) ? NoContent() : NotFound(); }
        catch (SqlException) { return StatusCode(500, "Database error."); }
    }
}
