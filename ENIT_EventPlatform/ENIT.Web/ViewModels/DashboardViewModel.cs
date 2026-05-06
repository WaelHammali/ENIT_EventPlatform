using ENIT_EventPlatform.Models;
using ENIT_EventPlatform.Enums;

namespace ENIT_EventPlatform.ViewModels
{
    public class DashboardViewModel
    {
        public List<Event> MyDepartmentEvents { get; set; } = new();
        public List<Event> OtherDepartmentsEvents { get; set; } = new();
        public List<EventRegistration> MyRegistrations { get; set; } = new();
    }
}