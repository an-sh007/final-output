using Backend.Models;
using Backend.Repositories;

namespace Backend.Services
{
    public sealed class CalendarItemService
    {
        private readonly CalendarItemRepository _repository;

        public CalendarItemService(CalendarItemRepository repository)
        {
            _repository = repository;
        }

        public void LoadSampleData()
        {
            _repository.Save();
        }

        public void AddBooking(string Guest, DateTime AStart, DateTime AEnd, string AStatus)
        {
            var calendaritem = new CalendarItem();
            calendaritem.GuestName = Guest;
            calendaritem.StartDate = AStart;
            calendaritem.EndDate = AEnd;
            calendaritem.Status = AStatus;
            _repository.Add(calendaritem);
            _repository.Save();
        }

        public void DeleteBooking(int Index)
        {
            _repository.Delete(calendaritem);
            _repository.Save();
        }

        public TObjectList<TCalendarItem> GetItems()
        {
            return Model.Items;
            _repository.Save();
        }

    }
}
