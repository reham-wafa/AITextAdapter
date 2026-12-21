using System.Diagnostics;
using AITextAdapter.Core;
using AITextAdapter.Models;
using Microsoft.AspNetCore.Mvc;

namespace AITextAdapter.Controllers
{
    public class HomeController : Controller
    {
        private readonly IEnumerable<IAIService> _aiServices;

        public HomeController(IEnumerable<IAIService> aiServices)
        {
            _aiServices = aiServices;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new AIRequestViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(AIRequestViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Text))
            {
                model.Result = new AIResult
                {
                    IsSuccess = false,
                    ErrorMessage = "«·—Ã«¡ ≈œŒ«· ‰’ ··„⁄«·Ã…."
                };
                return View(model);
            }

            // «·»ÕÀ ⁄‰ «·‹ Adapter «·„‰«”» ⁄»— «·Ê«ÃÂ… «·„ÊÕœ… IAIService ›ﬁÿ
            var selectedService = _aiServices.FirstOrDefault(s =>
                string.Equals(s.ServiceType, model.ServiceType, StringComparison.OrdinalIgnoreCase));

            if (selectedService == null)
            {
                model.Result = new AIResult
                {
                    IsSuccess = false,
                    ErrorMessage = "«·Œœ„… «·„Œ «—… €Ì— „ Ê›—… Õ«·Ì«."
                };
                return View(model);
            }

            var request = new AIRequest
            {
                Text = model.Text.Trim(),
                ServiceType = model.ServiceType,
                TargetLanguage = model.TargetLanguage
            };

            model.Result = await selectedService.ProcessAsync(request);
            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}