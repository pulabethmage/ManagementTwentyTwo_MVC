using Dapper;
using ManagementTwentyTwoApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ManagementTwentyTwoApp.Controllers
{
    public class DepartmentController : Controller
    {

        private readonly IConfiguration _config;

        public DepartmentController(IConfiguration configuration)
        {
            _config = configuration;
        }

        private IDbConnection Connection =>
            new SqlConnection(_config.GetConnectionString("DefaultConnection"));


        public IActionResult Index()
        {
            return View();
        }


        public JsonResult GetDepartments()
        {
            using (var db = Connection)
            {
                var departmentList = db.Query<Departments>("sp_getDepartments",
                    commandType: CommandType.StoredProcedure).ToList();

                return Json(departmentList);
            }
        }



    }
}
