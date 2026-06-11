using CRUDAppUsingWebApi.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace CRUDAppUsingWebApi.Controllers
{
    public class EmpController : Controller
    {
        private string url = "https://localhost:7136/api/EmpApi/";
        private HttpClient client=new HttpClient();
        
        [HttpGet]
        public IActionResult Index()
        {
            List<Emp> empList = new List<Emp>();
            HttpResponseMessage response = client.GetAsync(url).Result;
            if (response.IsSuccessStatusCode)
            {
                string Result = response.Content.ReadAsStringAsync().Result;
                var data = JsonConvert.DeserializeObject<List<Emp>>(Result);
                if(data !=null)
                {
                    empList = data;
                }
            }
            return View(empList);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Emp emp)
        {
            if (ModelState.IsValid)
            {
                string data = JsonConvert.SerializeObject(emp);
                StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
                HttpResponseMessage response = client.PostAsync(url, content).Result;
                if (response.IsSuccessStatusCode)
                {
                    TempData["insert_message"] = "Student Added Successfully";
                    return RedirectToAction("Index");
                }
            }
            return View(emp);
        }



    }
}
