using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EnityFrameworkCore.Data;
using EntityFrameworkCore.Domain;
using EntityFrameworkCore.Api.Controllers.Models;

namespace EntityFrameworkCore.Api.Controllers;

// Route template for this controller
//
// [controller] is automatically replaced with: Teams
// Final route: api/Teams
// Example: GET api/Teams
[Route("api/[controller]")]

// Marks this class as an API Controller
//
// Adds automatic API behavior:
// - automatic model validation
// - automatic bad request responses
// - parameter binding improvements
[ApiController]
public class TeamsController : ControllerBase
{
    // DbContext field: Used to communicate with the database
    // Dependency Injection creates and injects this automatically.
    private readonly FootballLeagueDbContext _context;

    // Constructor Injection
    //
    // ASP.NET Core automatically creates:
    // - FootballLeagueDbContext object
    // - TeamsController object
    //
    // when an HTTP request arrives.
    //
    // Important:
    // Controllers and DbContext are SHORT-LIVED.
    //
    // Per request:
    // 1. HTTP request arrives
    // 2. Controller instance created
    // 3. DbContext instance created
    // 4. Request processed
    // 5. Response returned
    // 6. Controller + DbContext destroyed/disposed
    //
    // This is called:
    // Scoped lifetime

    public TeamsController(FootballLeagueDbContext context)
    {
        _context = context;
    }

    // GET: api/Teams -> Returns all teams from database.

    // GET requests usually DO NOT modify data,
    // therefore tracking is often unnecessary.
    //
    // EF Core tracking:
    // - monitors entity changes
    // - consumes additional memory
    //
    // Better for read-only queries: .AsNoTracking()
    // 
    // Example:
    // return await _context.Teams
    //     .AsNoTracking()
    //     .ToListAsync();
    //
    // Tracking becomes useful only if:
    // - entities will later be modified
    // - SaveChanges() will be called
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TeamDto>>> GetTeams()
    {
        // OLD APPROACH:
        // return entire Team entities directly from database
        //
        // Problems:
        // - exposes full database entity
        // - transfers unnecessary data
        // - tightly couples API to database structure
        //
        // return await _context.Teams.ToListAsync();

        // Projection
        //
        // Convert Domain Model (Entity)
        // into DTO objects directly inside SQL query
        // EF Core translates this Select() into SQL SELECT statement
        //
        // Only requested columns are fetched from database.
        //
        // Better performance:
        // Instead of: SELECT *
        //
        // EF Core generates something similar to:
        // SELECT Id, Name FROM Teams
        //
        // DTOs are commonly used in APIs to:
        // - hide internal database structure
        // - reduce payload size
        // - improve security
        // - prevent overposting
        var teams = await _context.Teams

            // Projection:
            // Transform Team entity -> TeamDto object
            .Select(q => new TeamDto
            {
                // Copy only required properties
                Name = q.Name,
                Id = q.Id,
                CoachName = q.Coach.Name
            })

            // Execute SQL query and load results into memory
            .ToListAsync();

            // Return: HTTP 200 OK + list of TeamDto objects
            return teams;
    }

    // GET: api/Teams/5 -> Returns one team by Id
    // {id} in route becomes method parameter.
    //
    // Example: GET api/Teams/5 -> id = 5
    [HttpGet("{id}")]
    public async Task<ActionResult<Team>> GetTeam(int id)
    {
        // FindAsync searches by Primary Key
        
        // EF Core first checks Change Tracker memory,
        // then database if entity is not already loaded.
        //var team = await _context.Teams.FindAsync(id);

        if (_context.Teams == null)
        {
            return NotFound();
        }

        var team = await _context.Teams
            .Include(q => q.Coach)
            .Include(q => q.League)
            .FirstOrDefaultAsync(q => q.Id == id);

        // Return HTTP 200 + team object
        return team;
    }

    // PUT: api/Teams/5
    // Updates an existing team.
    // PUT requests ARE modifying data, therefore tracking IS useful here
    // HTTP PUT usually means: "Replace/update existing resource"
    // Example: PUT api/Teams/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutTeam(int id, Team team)
    {
        // Validate route Id vs body Id
        // Prevents updating wrong record accidentally.
        // Example: URL says Id = 5 but request body says Id = 8
        if (id != team.Id)
        {
            return BadRequest();
        }

        // Mark entity as modified
        // EF Core will generate UPDATE statement during SaveChangesAsync()
        // Useful in disconnected scenarios: APIs/Web apps
        // because entity comes from HTTP request,
        // not from existing tracked DbContext query
        _context.Entry(team).State = EntityState.Modified;

        try
        {
            // Execute SQL UPDATE
            await _context.SaveChangesAsync();
        }

        // Concurrency exception: record changed/deleted while updating
        catch (DbUpdateConcurrencyException)
        {
            // Check if record still exists
            if (!TeamExists(id))
            {
                // HTTP 404
                return NotFound();
            }
            else
            {
                // Re-throw unexpected concurrency issues
                throw;
            }
        }

        // HTTP 204
        // Success with no response body
        return NoContent();
    }

    // POST: api/Teams
    // Creates a NEW team.
    // Example: POST api/Teams
    // Request body contains JSON team data.
    [HttpPost]
    public async Task<ActionResult<Team>> PostTeam(Team team)
    {
        // Add entity to Change Tracker
        // Entity state becomes: Added
        _context.Teams.Add(team);

        // Execute SQL INSERT
        await _context.SaveChangesAsync();

        // Returns: HTTP 201 Created
        // Also returns location of newly created resource.
        // Example: api/Teams/5
        return CreatedAtAction(
            "GetTeam",
            new { id = team.Id },
            team);
    }

    // DELETE: api/Teams/5
    // Deletes a team by Id.
    // Example: DELETE api/Teams/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTeam(int id)
    {
        // Safety check -> usually unnecessary because DbSet exists
        // if DbContext is configured correctly.
        if (_context.Teams == null)
        {
            return NotFound();
        }

        // ExecuteDeleteAsync()
        // Executes SQL DELETE directly in database.
        //
        // IMPORTANT:
        // - no entity tracking
        // - no entity loading into memory
        // - more efficient for APIs
        //
        // Traditional delete:
        // 1. Load entity
        // 2. Track entity
        // 3. Delete entity
        //
        // ExecuteDeleteAsync:
        // Direct SQL DELETE only
        await _context.Teams
            .Where(q => q.Id == id)
            .ExecuteDeleteAsync();

        // HTTP 204
        return NoContent();
    }

    // Helper method
    // Checks whether Team exists in database.
    // Any() translates into efficient SQL EXISTS query.
    private bool TeamExists(int id)
    {
        return _context.Teams.Any(e => e.Id == id);
    }
}