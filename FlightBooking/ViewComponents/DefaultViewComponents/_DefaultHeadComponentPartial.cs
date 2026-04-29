using Microsoft.AspNetCore.Mvc;

namespace FlightBooking.ViewComponenets.DefaultViewComponents
{
    public class _DefaultHeadComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
