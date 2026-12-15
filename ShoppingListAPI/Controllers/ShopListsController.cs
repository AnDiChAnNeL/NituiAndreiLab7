using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ShoppingListAPI.Data;
using ShoppingListAPI.Models;

namespace ShoppingListAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ShopListsController : ControllerBase
{
    private const int DuplicateIndexKeyError = 2601;
    private const string DuplicateDescriptionMessage =
        "Există deja o listă cu această descriere.";

    private readonly ShoppingListContext _context;

    public ShopListsController(ShoppingListContext context)
    {
        _context = context;
    }

    // GET: api/ShopLists
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ShopList>>> GetShopLists()
    {
        return await _context.ShopList.ToListAsync();
    }

    // GET: api/ShopLists/search?text=lapte
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<ShopList>>> SearchShopLists(string text)
    {
        return await _context.ShopList
            .Where(list => list.Description.Contains(text))
            .ToListAsync();
    }

    // GET: api/ShopLists/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ShopList>> GetShopList(int id)
    {
        var shopList = await _context.ShopList.FindAsync(id);

        if (shopList == null)
        {
            return NotFound();
        }

        return shopList;
    }

    // PUT: api/ShopLists/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutShopList(int id, ShopList shopList)
    {
        if (id != shopList.ID)
        {
            return BadRequest();
        }

        _context.Entry(shopList).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ShopListExists(id))
            {
                return NotFound();
            }

            throw;
        }
        catch (DbUpdateException ex) when (IsDuplicateDescription(ex))
        {
            return Conflict(DuplicateDescriptionMessage);
        }

        return NoContent();
    }

    // POST: api/ShopLists
    [HttpPost]
    public async Task<ActionResult<ShopList>> PostShopList(ShopList shopList)
    {
        _context.ShopList.Add(shopList);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsDuplicateDescription(ex))
        {
            return Conflict(DuplicateDescriptionMessage);
        }

        return CreatedAtAction(nameof(GetShopList), new { id = shopList.ID }, shopList);
    }

    // DELETE: api/ShopLists/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteShopList(int id)
    {
        var shopList = await _context.ShopList.FindAsync(id);

        if (shopList == null)
        {
            return NotFound();
        }

        _context.ShopList.Remove(shopList);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ShopListExists(int id)
    {
        return _context.ShopList.Any(list => list.ID == id);
    }

    private static bool IsDuplicateDescription(DbUpdateException exception)
    {
        return exception.InnerException is SqlException { Number: DuplicateIndexKeyError };
    }
}