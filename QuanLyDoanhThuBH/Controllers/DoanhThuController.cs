using Microsoft.AspNetCore.Mvc;

namespace YourNamespace.Controllers
{
    public class DoanhThuController : Controller
    {
        // GET: /DoanhThu or /DoanhThu/Index
        public IActionResult Index()
        {
            // Không truyền model -> view sẽ dùng fakeData fallback (như bạn đã viết)
            return View();
        }

        // GET: /DoanhThu/BaoCao
        public IActionResult BaoCao()
        {
            return View("BaoCao");
        }

        // GET: /DoanhThu/ChiTiet
        public IActionResult ChiTiet()
        {
            // Nếu muốn test, có thể truyền 1 object vào View: return View("ChiTiet", myModel);
            return View("ChiTiet");
        }
    }
}
