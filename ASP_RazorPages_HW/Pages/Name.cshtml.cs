using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel;

namespace ASP_RazorPages_HW.Pages
{
    public class NameModel : PageModel
    {
        [BindProperty]
        public string Name { get; set; }

        [BindProperty]
        public List<string> Names { get; set; } = new List<string>();

        public void OnGet()
        {
        }

        public IActionResult OnPost(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                ModelState.AddModelError(string.Empty, "Name cannot be empty.");
                return RedirectToPage("./Index");
                
            }

            //Name = name;
            Names.Add(name);
            return Page();
        }

    }
}
