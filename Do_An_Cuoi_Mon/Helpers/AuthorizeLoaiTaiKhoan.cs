using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Do_An_Cuoi_Mon.Helpers
{
    public class AuthorizeLoaiTaiKhoanAttribute : ActionFilterAttribute
    {
        private readonly int[] _allowRoles;

        public AuthorizeLoaiTaiKhoanAttribute(params int[] allowRoles)
        {
            _allowRoles = allowRoles;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var loaiTK = context.HttpContext.Session.GetInt32("LoaiTaiKhoan");

            if (loaiTK == null || !_allowRoles.Contains(loaiTK.Value))
            {
                context.Result = new RedirectToActionResult(
                    "DangNhap",
                    "TaiKhoanND",
                    null
                );
            }
        }
    }
}
