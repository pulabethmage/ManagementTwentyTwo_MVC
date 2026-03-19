using Dapper;
using ManagementTwentyTwoApp.Models;
using ManagementTwentyTwoApp.Views.TestTable;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ManagementTwentyTwoApp.Controllers
{
    public class TestTableController : Controller
    {

        private readonly IConfiguration _config;

        public TestTableController(IConfiguration configuration)
        {
            _config = configuration;
        }


        private IDbConnection Connection =>
            new SqlConnection(_config.GetConnectionString("DefaultConnection"));

        public IActionResult Index()
        {
            return View();
        }

        public JsonResult GetTestData() {

            using (var db = Connection)
            {
                var list = db.Query<TestTableViewModel>("sp_getTestData",
                    commandType: CommandType.StoredProcedure).ToList();

                    return Json(list);
            }
        
        }


        [HttpPost]
        public JsonResult Create(TestTable testTable)
        {
                using (var db = Connection)
                {
                   var insertedId =  db.QuerySingle<int>
                   ("sp_InsertTestData",
                   new
                    {
                        testTable.Name,
                        testTable.Age,
                        testTable.department_id
                   },
                    commandType: CommandType.StoredProcedure);

                    return Json(new
                    {
                        success = true,
                        data = new
                        {
                            Id = insertedId,
                            testTable.Name,
                            testTable.Age,
                            testTable.department_id
                        }
                    });

                }
            }

        [HttpPost]
        public JsonResult Update(TestTable testTable)
        {
            using (var db = Connection)
            {
                db.Execute("sp_UpdateData",testTable,
                    commandType:CommandType.StoredProcedure);

                return Json(new { success = true});
            }
        }

        [HttpPost]
        public JsonResult Delete(int id)
        {
            using (var db = Connection)
            {
                db.Execute("sp_deleteData", new { Id = id },
                    commandType: CommandType.StoredProcedure);

                return Json(new { success = true });
            }
        }










    }


}
