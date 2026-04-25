using Microsoft.AspNetCore.Components;
using static EventEase.Pages.Event;

namespace EventEase.Services
{
    public class EventService
    {
        private readonly NavigationManager _nav;
        public List<EventModel> _events = new();

        public EventService(NavigationManager nav)
        {
            _nav = nav;
        }

        public List<EventModel> GetEvents()
        {
            return _events;
        }

        public void AddEvent(EventModel newEvent)
        {
            newEvent.Id = GetNextId();
            _events.Add(newEvent);
        }

        public void EditEvent(int id)
        {
            _nav.NavigateTo($"/event/{id}");
        }

        public void ModifyEvent(EventModel? modifiedEvent)
        {
            if (modifiedEvent is null)
            {
                return;
            }

            var index = _events.FindIndex(e => e.Id == modifiedEvent.Id);
            if (index != -1)
            {
                _events[index] = modifiedEvent;
            }
            _nav.NavigateTo($"/");
        }

        public void SaveEventAndReturnHome(EventModel? modifiedEvent)
        {
            ModifyEvent(modifiedEvent);
            _nav.NavigateTo($"/");
        }

        public void DeleteEvent(EventModel item)
        {
            _events.Remove(item);
        }

        private int GetNextId()
        {
            return _events.Count == 0 ? 1 : _events.Max(e => e.Id) + 1;
        }
    }
}
