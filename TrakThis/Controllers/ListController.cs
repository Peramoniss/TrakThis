using System.Security.Claims;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TrakThis.Models;

namespace TrakThis.Controllers;

public class ListController : Controller
{
    private readonly AppDbContext context;
    private readonly IWebHostEnvironment webHostEnvironment;


    public ListController(AppDbContext Context, IWebHostEnvironment webby)
    {
        context = Context;
        webHostEnvironment = webby;
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(ListModel list){
        // var owner = context.SiteUsers.FirstOrDefault(u => u.Username == User.FindFirst(ClaimTypes.Name)?.Value);
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (int.TryParse(userIdString, out int userId))
        {
            list.OwnerId = userId; // Only set OwnerId, don't pass entire UserModel
        }else{
            return Unauthorized();
        }

        var owner = await context.SiteUsers.FindAsync(userId);
        list.Owner = owner;
        
        var existingList = await context.Lists.AnyAsync(l => l.Name == list.Name && l.OwnerId == list.OwnerId);

        if (existingList)
        {
            return Content("<html><body><h1>Error: List with the same name already exists!</h1></body></html>", "text/html");
        }

        //Console.WriteLine($"UserId: {userId}; list save OnerId: {list.OwnerId}, object Id: {list.Owner.Id}");
        if (list.ImageFile != null)
        {
            string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, $"img/List/{list.Owner!.username}/{list.Name}");
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + list.ImageFile.FileName;
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await list.ImageFile.CopyToAsync(fileStream);
            }

            list.ImageFilePath = $"/img/List/{list.Owner!.username}/{list.Name}/{uniqueFileName}";
            Console.WriteLine("Imagem uploadada");
        }

        if (ModelState.IsValid)
        {
            context.Lists.Add(list);
            await context.SaveChangesAsync();
            Console.WriteLine("Lista criada!");
            return RedirectToAction("Index", "Profile");
        }
        
        if (!ModelState.IsValid)
        {
            foreach (var entry in ModelState)
            {
                foreach (var error in entry.Value.Errors)
                {
                    Console.WriteLine($"Field: {entry.Key}, Error: {error.ErrorMessage}");
                }
            }
        }

        Console.WriteLine("ModelState is not valid!");
        return View(new ListModel());
    }

    public async Task<IActionResult> Edit(int id)
    {
        var list = await context.Lists.FindAsync(id);
        if (list == null)
        {
            return NotFound();
        }

        var ownerId = list.OwnerId;
        var currentUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        int.TryParse(currentUser, out int userId);
        if (ownerId != userId) return Unauthorized();

        return View("Create", list); // Reuse the creation form view
        // return RedirectToAction("Edit", list);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(ListModel list)
    {
        var existingList = await context.Lists.Include(l => l.Owner).FirstOrDefaultAsync(l => l.Id == list.Id);

        var ownerId = existingList.OwnerId;
        var currentUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        int.TryParse(currentUser, out int userId);
        if (ownerId != userId) return Unauthorized();

        if (!ModelState.IsValid)
        {
            return View("Create", new ListModel());
        }

        
        if (list.ImageFile != null)
        {
            if (existingList.ImageFilePath != null)
            {    
                string oldImagePath = Path.Combine(webHostEnvironment.WebRootPath, existingList.ImageFilePath);
                if (System.IO.File.Exists(oldImagePath))
                {
                    System.IO.File.Delete(oldImagePath);
                }
            }

            string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, $"img/List/{existingList.Owner!.username}/{list.Name}");
            // Ensure the directory exists
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            string uniqueFileName = Guid.NewGuid().ToString() + "_" + list.ImageFile.FileName;
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // Save the new file
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await list.ImageFile.CopyToAsync(fileStream);
            }

            // Update the image path
            existingList.ImageFilePath = $"/img/List/{existingList.Owner!.username}/{list.Name}/{uniqueFileName}";
        }

        if (existingList.Name != list.Name)
        {
            var oldPath = Path.Combine(webHostEnvironment.WebRootPath, $"img/List/{existingList.Owner!.username}/{existingList.Name}");
            var newPath = Path.Combine(webHostEnvironment.WebRootPath, $"img/List/{existingList.Owner!.username}/{list.Name}");

            if (Directory.Exists(oldPath))
            {
                Directory.Move(oldPath, newPath);
            }

            var items = context.ListItems.Where(i => i.OwningListId == list.Id);
            var baseNewDir = $"/img/List/{existingList.Owner.username}/{list.Name}";

            string? curr_file = Path.GetFileName(existingList.ImageFilePath);

            if (curr_file != null)
                existingList.ImageFilePath = Path.Combine(baseNewDir, curr_file);

            foreach (var i in items)
            {
                var filename = Path.GetFileName(i.ImageFilePath);
                var newRelativePath = Path.Combine(baseNewDir, filename!);

                i.ImageFilePath = newRelativePath;
                context.ListItems.Update(i);
            }

            existingList.Name = list.Name;
        }
        existingList.Description = list.Description;
        await context.SaveChangesAsync();

        return RedirectToAction("Index", "Profile");
    }

    public async Task<IActionResult> Delete(int id){

        var list = await context.Lists.Include(l => l.Owner).FirstOrDefaultAsync(l => l.Id == id);
        if (list == null)
        {
            return NotFound(); // Handle case where list doesn't exist
        }

        var ownerId = list.OwnerId;
        var currentUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        int.TryParse(currentUser, out int userId);
        if (ownerId != userId) return Unauthorized();

        string folderPath = Path.Combine(webHostEnvironment.WebRootPath, $"img/List/{list.Owner!.username}/{list.Name}");

        if (Directory.Exists(folderPath))
        {
            try
            {
                Directory.Delete(folderPath, recursive: true); // Delete folder and all its contents
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error deleting the image folder: " + ex.Message);
            }
        }


        context.Lists.Remove(list);
        await context.SaveChangesAsync();
    
        return RedirectToAction("Index", "Profile");
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteItem(int id){
        var item = await context.ListItems.FindAsync(id);
        if (item == null)
        {
            return NotFound(); // Handle case where list doesn't exist
        }
        
        var ownerId = item.OwningList!.OwnerId;
        var currentUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        int.TryParse(currentUser, out int userId);
        if (ownerId != userId) return Unauthorized();

        if (!string.IsNullOrEmpty(item.ImageFilePath))
        {

            // string filePath = Path.Combine(webHostEnvironment.WebRootPath, item.ImageFilePath);
            var filePath = Path.Combine(webHostEnvironment.WebRootPath, item.ImageFilePath.TrimStart('/'));

            if (System.IO.File.Exists(filePath))
            {
                try
                {
                    System.IO.File.Delete(filePath);
                }
                catch (Exception ex)
                {
                    // Optionally log this
                    return StatusCode(500, "Error deleting the image file: " + ex.Message);
                }
            }
        }

        context.ListItems.Remove(item);
        await context.SaveChangesAsync();
    
        return Ok();
    }

    [HttpGet]
    public IActionResult AddItem(int listId){
        var list = context.Lists.FirstOrDefault(l => l.Id == listId);
        var ownerId = list!.OwnerId;
        var currentUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        int.TryParse(currentUser, out int userId);
        if (ownerId != userId) return Unauthorized();
        ViewBag.MaxItems = context.ListItems.Where(li => li.OwningListId == listId).Count() + 1;
        return View(list);
    }

    [HttpPost]
    public async Task<IActionResult> CreateItem(int ListId, ListItemModel new_item){

        Console.WriteLine($"NOME VINDO DO VIEW: {new_item.Name}");
        new_item.OwningListId = ListId;
        new_item.OwningList = await context.Lists.Include(l => l.Owner).FirstOrDefaultAsync(l => l.Id == ListId);

        var ownerId = new_item.OwningList!.OwnerId;
        var currentUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        int.TryParse(currentUser, out int userId);
        if (ownerId != userId) return Unauthorized();
        
        //Console.WriteLine($"UserId: {userId}; list save OnerId: {list.OwnerId}, object Id: {list.Owner.Id}");
        if (new_item.ImageFile != null)
        {
            string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, $"img/List/{new_item.OwningList!.Owner!.username}/{new_item.OwningList!.Name}");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + new_item.ImageFile.FileName;
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await new_item.ImageFile.CopyToAsync(fileStream);
            }
            new_item.ImageFilePath = $"/img/List/{new_item.OwningList!.Owner!.username}/{new_item.OwningList!.Name}/{uniqueFileName}";
            Console.WriteLine("Imagem uploadada");
        }

        new_item.DateAdded = DateTime.Now.ToUniversalTime();

        if (ModelState.IsValid)
        {
            context.ListItems.Add(new_item);
            await context.SaveChangesAsync();
            Console.WriteLine("Lista criada!");
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user = await context.SiteUsers.FindAsync(int.Parse(userIdString));
            return RedirectToAction("Details", "List", new { username = user.username, listname = new_item.OwningList.Name });
        }else
        {
            foreach (var entry in ModelState)
            {
                foreach (var error in entry.Value.Errors)
                {
                    Console.WriteLine($"Field: {entry.Key}, Error: {error.ErrorMessage}");
                }
            }
        }

        Console.WriteLine("ModelState is not valid!");
        return RedirectToAction("AddItem");
    }

    [HttpGet]
    public async Task<IActionResult> EditItemPage(int id)
    {
        var item = await context.ListItems.FindAsync(id);
        if (item == null)
        {
            return NotFound(); // Handle case where item doesn't exist
        }

        // Pass the item to the view for editing
        return View(item);
    }

    [HttpPost]
    public async Task<IActionResult> EditItem(int itemId, ListItemModel updated_item)
    {
        // Find the item to be updated
        var itemToUpdate = await context.ListItems.Include(i => i.OwningList).ThenInclude(l => l.Owner).FirstOrDefaultAsync(i => i.Id == itemId);
        
        if (itemToUpdate == null)
        {
            return NotFound(); // Handle case where item doesn't exist
        }

        var ownerId = itemToUpdate.OwningList!.OwnerId;
        var currentUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        int.TryParse(currentUser, out int userId);
        if (ownerId != userId) return Unauthorized();

        // If the user uploaded a new image
        if (updated_item.ImageFilePath != null)
        {
            string oldImagePath = Path.Combine(webHostEnvironment.WebRootPath, itemToUpdate!.ImageFilePath);
            if (System.IO.File.Exists(oldImagePath))
            {
                System.IO.File.Delete(oldImagePath);
            }

            string uploadsFolder = Path.Combine(webHostEnvironment.WebRootPath, $"img/List/{itemToUpdate.OwningList!.Owner!.username}/{itemToUpdate.OwningList!.Name}");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + updated_item.ImageFile.FileName;
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await updated_item.ImageFile.CopyToAsync(fileStream);
            }
            itemToUpdate.ImageFilePath = $"/img/List/{itemToUpdate.OwningList!.Owner!.username}/{itemToUpdate.OwningList!.Name}/{uniqueFileName}";
        }
        
        // Update properties (except the ones that are unique for new items)
        itemToUpdate.Name = updated_item.Name;
        itemToUpdate.Description = updated_item.Description;
        itemToUpdate.BackgroundColor = updated_item.BackgroundColor;
        itemToUpdate.Rating = updated_item.Rating;
        itemToUpdate.OwningList = await context.Lists.FindAsync(itemToUpdate.OwningListId); 
        itemToUpdate.Timestamp = updated_item.Timestamp;

        // If the model state is valid, update the item
        if (ModelState.IsValid)
        {
            context.ListItems.Update(itemToUpdate);  // Use the Update method here instead of Add
            await context.SaveChangesAsync();
            Console.WriteLine("Item updated!");

            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user = await context.SiteUsers.FindAsync(int.Parse(userIdString));

            // Redirect to the details page for the updated item
            return RedirectToAction("Details", "List", new { username = user.username, listname = itemToUpdate.OwningList.Name });
        }
        
        // If the model is invalid, log errors (for debugging)
        foreach (var entry in ModelState)
        {
            foreach (var error in entry.Value.Errors)
            {
                Console.WriteLine($"Field: {entry.Key}, Error: {error.ErrorMessage}");
            }
        }

        // Return to the AddItem page if the model is invalid
        Console.WriteLine("ModelState is not valid!");
        return RedirectToAction("EditItem", new { itemId = itemId });  // Redirect back to the edit page
    }

    /*---------------------------------------------------------------------------------------------------*/

    string TrimPrefix(string name)
    {
        string[] prefixes = { "The ", "A ", "An " };

        foreach (var prefix in prefixes)
        {
            if (name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return name.Substring(prefix.Length);
            }
        }
        return name;
    }

    // Action for showing the list details
    [HttpGet("lists/{username}/{listname}")]
    public async Task<IActionResult> Details(string username, string listname, string? sortOrder, int pageNumber = 1)
    {  
        // Find the user by username
        var user = await context.SiteUsers.FirstOrDefaultAsync(u => u.username == username);
        
        if (user == null)
        {
            return NotFound(); // User not found
        }

        var ownerId = user.Id;
        var currentUser = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        int.TryParse(currentUser, out int userId);
        if (ownerId != userId){
            return Unauthorized("Usuário não possui permissão para acessar essa lista.");
        } 

        // Find the list by name for the given user
        var list = await context.Lists.Include(l => l.Owner) // To ensure the Owner is loaded
        .Include(l => l.ListItems)
        .Where(l => l.Owner.username == username && l.Name == listname).FirstOrDefaultAsync();

        if (list == null)
        {
            return NotFound(); // List not found
        }

        ViewBag.SortOrder = sortOrder;

        switch( sortOrder ){
            case "name_asc":
                list.ListItems = list.ListItems.OrderBy(l => TrimPrefix(l.Name)).ToList();;
                break;
            case "name_desc":
                list.ListItems = list.ListItems.OrderByDescending(l => TrimPrefix(l.Name)).ToList();;
                break;
            case "date_newest":
                list.ListItems = list.ListItems.OrderByDescending(l => l.Timestamp).ToList();;
                break;
            case "date_oldest":
                list.ListItems = list.ListItems.OrderBy(l => l.Timestamp).ToList();;
                break;
            case "rating_high":
                list.ListItems = list.ListItems.OrderByDescending(l => l.Rating).ToList();;
                break;
            case "rating_low":
                list.ListItems = list.ListItems.OrderBy(l => l.Rating).ToList();;
                break;
            case "added_newest":
                list.ListItems = list.ListItems.OrderByDescending(l => l.DateAdded).ToList();;
                break;
            case "added_oldest":
                list.ListItems = list.ListItems.OrderBy(l => l.DateAdded).ToList();;
                break;
            default:
                list.ListItems = list.ListItems.OrderBy(l => TrimPrefix(l.Name)).ToList();;
                break;
        }

        // Apply pagination
        int pageSize = 100;

        // Ensure related entities are loaded before pagination
        var listItems = list.ListItems;

        // Count the total items in the ordered list
        int totalItems = listItems.Count();

        // Apply pagination to the ordered list
        var paginatedItems = listItems
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        // Pass pagination info to the view using ViewBag
        ViewBag.PageNumber = pageNumber;
        ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);
        ViewBag.paginatedItems = paginatedItems;
        return View(list); // Return the view with the list details
    }


/*
if (sortOrder != null){

            switch (sortOrder)
            {
                case "name_asc":
                    items = items.OrderBy(i => i.Name);
                    break;
                case "name_desc":
                    items = items.OrderByDescending(i => i.Name);
                    break;
                case "date_newest":
                    items = items.OrderByDescending(i => i.DateAdded);
                    break;
                case "date_oldest":
                    items = items.OrderBy(i => i.DateAdded);
                    break;
                case "rating_high":
                    items = items.OrderByDescending(i => i.Rating);
                    break;
                case "rating_low":
                    items = items.OrderBy(i => i.Rating);
                    break;
            }
        }
*/

}