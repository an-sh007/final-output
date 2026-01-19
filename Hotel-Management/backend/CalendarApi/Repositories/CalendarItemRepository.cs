using Microsoft.EntityFrameworkCore;
using Backend.Models;

namespace Backend.Repositories
{
    public sealed class CalendarItemRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly DbSet<CalendarItem> _set;

        public CalendarItemRepository(ApplicationDbContext db)
        {
            _db = db;
            _set = db.Set<CalendarItem>();
        }

        public void Add(CalendarItem e) => _set.Add(e);
        public void Update(CalendarItem e) => _set.Update(e);
        public void Delete(CalendarItem e) => _set.Remove(e);
        public void Save() => _db.SaveChanges();
    }
}
