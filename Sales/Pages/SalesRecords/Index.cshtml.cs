using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Sales.Data;
using Sales.Models;

namespace Sales.Pages.SalesRecords
{
    public class IndexModel : PageModel
    {
        private readonly SalesContext _context;

        public IndexModel(SalesContext context)
        {
            _context = context;
        }

        public IList<SalesRecord> Records { get; set; } = new List<SalesRecord>();

        public async Task OnGetAsync()
        {
            Records = await _context.SalesRecord.ToListAsync();
        }
    }
}
