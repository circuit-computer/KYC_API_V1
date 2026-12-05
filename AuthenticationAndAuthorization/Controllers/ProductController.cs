using AuthenticationAndAuthorization.AppModel;
using AuthenticationAndAuthorization.DBModels;
using LiveExController.API.APIMODELS;
using LiveExController.API.Models.DbContextClass;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System.Data;
using System.Net;
using System.Text;

namespace AuthenticationAndAuthorization.Controllers
{




    //[Authorize]
    //[Route("api/[controller]")]
    //[ApiController]
    //public class Get_Individual_search : ControllerBase
    //{

    //    private readonly DbContextMain _context;

    //    public Get_Individual_search(DbContextMain context)
    //    {
    //        _context = context;
    //    }


    //    // GET: api/TableMenu/0
    //    [HttpPost]
    //    [Route("api/Individual_search")]


    //    public IActionResult Individual_search(Individual_Search Individual_call)
    //    {
    //        string status = "";
    //        try
    //        {

    //            string Kyc6_API_SEARCH_KEY = "YOUR_KYC_SEARCH_API_KEY";



    //            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

    //            string apiUrl = "";


    //            apiUrl = "https://api.acuris.com/compliance/individuals";


    //            WebClient client = new WebClient();
    //            client.Headers.Add("accept", "application/json");
    //            client.Headers.Add("Content-Type", "application/json; charset=utf-8");
    //            client.Headers["x-api-key"] = Kyc6_API_SEARCH_KEY;
    //            client.Encoding = Encoding.UTF8;

    //            // Serialize the Individual_call parameter to JSON
    //            string jsonData = JsonConvert.SerializeObject(Individual_call);

    //            // Make the HTTP request
    //            string responseString = client.UploadString(apiUrl, jsonData);

    //            return Ok(responseString);


    //        }
    //        catch (Exception ex)
    //        {
    //            // Handle exceptions and return an error response
    //            return StatusCode(500, new { message = "An error occurred: " + ex.Message });
    //        }
    //    }

    //}




    //[Authorize]
    //[Route("api/[controller]")]
    //[ApiController]
    //public class Get_Business_search : ControllerBase
    //{

    //    private readonly DbContextMain _context;

    //    public Get_Business_search(DbContextMain context)
    //    {
    //        _context = context;
    //    }


    //    // GET: api/TableMenu/0
    //    [HttpPost]
    //    [Route("api/businesses_search")]

    //    public IActionResult _businesses_search(Individual_call Individual_call)
    //    {
    //        string status = "";
    //        try
    //        {

    //            string Kyc6_API_SEARCH_KEY = "YOUR_KYC_SEARCH_API_KEY";



    //            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

    //            string apiUrl = "";

    //            apiUrl = "https://api.acuris.com/compliance/businesses";


    //            WebClient client = new WebClient();
    //            client.Headers.Add("accept", "application/json");
    //            client.Headers.Add("Content-Type", "application/json; charset=utf-8");
    //            client.Headers["x-api-key"] = Kyc6_API_SEARCH_KEY;
    //            client.Encoding = Encoding.UTF8;

    //            // Serialize the Individual_call parameter to JSON
    //            string jsonData = JsonConvert.SerializeObject(Individual_call);

    //            // Make the HTTP request
    //            string responseString = client.UploadString(apiUrl, jsonData);

    //            return Ok(responseString);


    //        }
    //        catch (Exception ex)
    //        {
    //            // Handle exceptions and return an error response
    //            return StatusCode(500, new { message = "An error occurred: " + ex.Message });
    //        }
    //    }

    //}
}
