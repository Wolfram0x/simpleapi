using Microsoft.AspNetCore.Mvc;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private static List<UserData> UserList = new();

    [HttpGet]
    public ActionResult<IEnumerable<UserData>> GetAllUsers()
    {
        return Ok(UserList);
    }

    // Get User by ID
    [HttpGet("{id}")]
    public ActionResult<UserData> GetUserById(int id)
    {
        var user = UserList.FirstOrDefault(u => u.ID == id);
        if (user == null)
            return NotFound($"User with ID {id} not found.");
        
        return Ok(user);
    }

    // Add User to List
    [HttpPost]
    public ActionResult<UserData> CreateUser(UserData user)
    {
        if (string.IsNullOrWhiteSpace(user.Name) || string.IsNullOrWhiteSpace(user.Email))
            return BadRequest("User name and email are required.");

        user.ID = UserList.Count + 1;
        UserList.Add(user);

        return CreatedAtAction(nameof(GetUserById), new { id = user.ID }, user);
    }

    // Update User by ID
    [HttpPut("{id}")]
    public ActionResult<UserData> UpdateUser(int id, UserData updatedUser)
    {
        var user = UserList.FirstOrDefault(u => u.ID == id);
        if (user == null)
            return NotFound($"User with ID {id} not found.");

        if (string.IsNullOrWhiteSpace(updatedUser.Name))
            return BadRequest("User name is required.");

        user.Name = updatedUser.Name;
        user.Email = updatedUser.Email;

        return Ok(user);
    }

    // Delete User by ID
    [HttpDelete("{id}")]
    public IActionResult DeleteUser(int id)
    {
        var user = UserList.FirstOrDefault(u => u.ID == id);
        if (user == null)
            return NotFound($"User with ID {id} not found.");

        UserList.Remove(user);

        return NoContent();
    }

    // Test endpoint that throws to verify exception handling middleware
    [HttpGet("error")]
    public ActionResult TriggerError()
    {
        throw new InvalidOperationException("This is a test exception from /api/users/error");
    }
}
