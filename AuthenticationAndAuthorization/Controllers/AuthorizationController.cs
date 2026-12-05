using AuthenticationAndAuthorization.AppModel;
using AuthenticationAndAuthorization.DbContextClass;
using AuthenticationAndAuthorization.DBModels;
using Azure.Core;
using LiveExController.API.APIMODELS;
using LiveExController.API.Models.DbContextClass;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Swashbuckle.AspNetCore.Annotations;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Reflection.Emit;
using System.Security.Claims;
using System.Text;
using static AuthenticationAndAuthorization.DbContextClass.log;
using System.Text.RegularExpressions;
using System.Xml.Schema;

namespace AuthenticationAndAuthorization.Controllers
{



    [ApiController]
    public class AuthorizationController : ControllerBase
    {
        private readonly ProductDataContext _context;

        IConfiguration _configuration;

        public AuthorizationController(IConfiguration configuration, ProductDataContext context)
        {
            _configuration = configuration;
            _context = context;
        }


        /// <summary>
        /// User  Account Integration Get Authorization
        /// </summary>



        [Route("api/Authorization")]
        [HttpPost]
        public async Task<IActionResult> Authorization(User _userData)
        {
            if (_userData != null)
            {

                string status = "";

                string StoredProc = "exec SP_GET_AUTHORIZATION_KEY " +
                "@Comp_code = '" + _userData.Code + "'," +

                "@API_KEY='" + _userData.API_Key + "' ";


                DataSet ds = new DataSet();
                DataTable objDataTable = new DataTable();

                SqlDataAdapter objSQLDataAdapter = new SqlDataAdapter();
                SqlCommand sqlCommand = new SqlCommand();
                var cnn = (SqlConnection)_context.Database.GetDbConnection();

                cnn.Open();
                sqlCommand = new SqlCommand(StoredProc, cnn);
                using (sqlCommand = new SqlCommand(StoredProc, cnn))
                {
                    SqlDataAdapter da = new SqlDataAdapter(sqlCommand);
                    da.Fill(objDataTable);
                }
                cnn.Close();


                foreach (DataRow data in objDataTable.Rows)
                {
                    status = data["Authrization_code"].ToString();
                }




                if (status.Length != 4)
                {
                    return BadRequest("Invalid Credentials");
                }
                else
                {
                    string UserMessage = "Login Success";

                    var claims = new[] {
                        new Claim(JwtRegisteredClaimNames.Sub, _configuration["Jwt:Subject"]),
                        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                        new Claim(JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToString()),
                        new Claim("UserId", _userData.Code.ToString()),

                        new Claim("API_key", _userData.API_Key)
                    };


                    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
                    var signIn = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                    var token = new JwtSecurityToken(
                        _configuration["Jwt:Issuer"],
                        _configuration["Jwt:Audience"],
                        claims,
                        expires: DateTime.UtcNow.AddMinutes(10),
                        signingCredentials: signIn);


                    string AccessToken = new JwtSecurityTokenHandler().WriteToken(token);


           

                    var response = new
                    {
                        access_token = AccessToken,
                        token_type = "bearer"
                    };
                    var jsonResponse = JsonConvert.SerializeObject(response);


                    string StoredProcS = "exec SP_SAVE_Authorization " +
                    "@COMP_CODE = '" + _userData.Code + "'," +
                    "@Authorization_id='" + AccessToken + "' ";


                    DataTable AuDataTable = new DataTable();

                    SqlDataAdapter objSQLDataAdapters = new SqlDataAdapter();
                    SqlCommand sqlCommands = new SqlCommand();
                    var aucnn = (SqlConnection)_context.Database.GetDbConnection();

                    aucnn.Open();
                    sqlCommands = new SqlCommand(StoredProcS, aucnn);
                    using (sqlCommands = new SqlCommand(StoredProcS, aucnn))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(sqlCommands);
                        da.Fill(AuDataTable);
                    }
                    aucnn.Close();

                    return Content(jsonResponse, "application/json");
                }
            }
            else
            {
                return BadRequest("No Data Posted");
            }
        }







    }












   


    [Authorize]

    [ApiController]
    [ProducesResponseType(typeof(Individual_Response), 200)]
    public class Get_Individual_Search : ControllerBase
    {

      

        private readonly DbContextMain _context;

        public Get_Individual_Search(DbContextMain context)
        {
            _context = context;
        }

        /// <summary>
        /// for Individual Search
        /// </summary>


    

        [HttpPost]
        [Route("api/Individual_search")]

    
        public IActionResult Individual_search(Individual_Search Individual_call)
        {
            string status, CASE_ID = "";
            try
            {

                string Kyc6_API_SEARCH_KEY = "YOUR_KYC_SEARCH_API_KEY";


                AppModel.ErrorResponse errorResponse = new AppModel.ErrorResponse();

                string authorizationToken = HttpContext.Request.Headers["Authorization"];
                string token = authorizationToken.Substring("Bearer ".Length);


                string StoredProcS = "exec GET_Authorization_TO_Code " +
                "@Authorization_id='" + token + "' ";


                DataTable AuDataTable = new DataTable();

                SqlDataAdapter objSQLDataAdapters = new SqlDataAdapter();
                SqlCommand sqlCommands = new SqlCommand();
                var aucnn = (SqlConnection)_context.Database.GetDbConnection();

                aucnn.Open();
                sqlCommands = new SqlCommand(StoredProcS, aucnn);
                using (sqlCommands = new SqlCommand(StoredProcS, aucnn))
                {
                    SqlDataAdapter da = new SqlDataAdapter(sqlCommands);
                    da.Fill(AuDataTable);
                }
                aucnn.Close();
               
                
                string Api_result_response = "";
                string comp_code = "";
                string Expire_status = "";
                foreach (DataRow data in AuDataTable.Rows)
                {
                    comp_code = data["COMP_CODE"].ToString();

                    Expire_status = data["status"].ToString();
                }




                if (Expire_status == "True")
                {

                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

                    string apiUrl = "";







                    string jsonData = JsonConvert.SerializeObject(Individual_call);
                    string countries = "";
                    string DATASET = "";




                    //  string responseString = log.Make_KYC6_Request(1, jsonData);

                    log.ErrorResponse erroResponse = new log.ErrorResponse();
                    errorResponse = null;
                    (string Sanction_Detail, System.Data.DataTable dt, log.ErrorResponse erroreponse, string json_re, string Request, string avidence_list) = log.I_KYC6_API_FULL_CASE(Individual_call.threshold, 1, jsonData);

                    if (Sanction_Detail == null)
                    {
                        Sanction_Detail="";
                    }
                    Api_result_response = json_re;
                    int Total = 0;
                    bool hit = false;
                    string MatchStatus = "Matched";
                    bool case_create = false;
                    foreach (DataRow data in dt.Rows)
                    {
                        int score = Convert.ToInt32(data["Score"]); // Assuming "Score" is an integer column

                        if (score >= 90)
                        {
                            case_create = true;
                            break;
                        }


                    }

                    if (dt != null)
                    {
                        hit = true;
                        Total = dt.Rows.Count;
                        MatchStatus = "Matched";
                    }
                    else
                    {
                        MatchStatus = "Not Matched";
                    }







                    JObject jObject = JObject.Parse(json_re);

                    if (Individual_call.countries != null)
                    {
                        countries = string.Join(",", Individual_call.countries);

                    }


                    if (Individual_call.datasets != null)
                    {
                        DATASET = string.Join(",", Individual_call.datasets);

                    }

                    if (jObject["status"] != null)
                    {

                        errorResponse = null;

                        errorResponse = jObject.ToObject<AppModel.ErrorResponse>();






                        string StoredProc = "exec SP_INSERT_TBL_SCREENING_LOGS_APP " +
                         "@COMP_CODE = '" + comp_code + "'," +
                         "@SEARCH_NAME = '" + Individual_call.name + "'," +
                         "@Precentage='" + Individual_call.threshold + "'," +
                         "@Date_of_Birth=''," +
                         "@Countries='" + countries + "'," +
                         "@Search_list='" + DATASET + "'," +
                         "@Search_Type='Individual'," +
                         "@Source='API'," +
                         "@MatchStatus='" + MatchStatus + "'," + // Assuming "matchStatus" is the correct variable
                         "@TotalMatchRecord='" + Total + "'," + // Assuming "totalMatchRec" is the correct variable
                         "@Gender=''," +
                         "@jsonString=''," +
                         "@Screen='API Individual'," +
                         "@ERROR='" + errorResponse.ErrorDetails.ToString() + "'," +
                         "@Avidance='" + avidence_list.ToString() + "'," +
                         "@SCANTION_DETAILS='" + Sanction_Detail.ToString() + "'," +
                         "@Send_Request='" + log.encrypt(jsonData) + "'";

                        DataSet ds = new DataSet();
                        DataTable objDataTable = new DataTable();

                        SqlDataAdapter objSQLDataAdapter = new SqlDataAdapter();
                        SqlCommand sqlCommand = new SqlCommand();
                        var cnn = (SqlConnection)_context.Database.GetDbConnection();

                        cnn.Open();
                        sqlCommand = new SqlCommand(StoredProc, cnn);
                        using (sqlCommand = new SqlCommand(StoredProc, cnn))
                        {
                            SqlDataAdapter da = new SqlDataAdapter(sqlCommand);
                            da.Fill(objDataTable);
                        }
                        cnn.Close();
                    }
                    else
                    {



                        if (Sanction_Detail != null)
                        {










                            //string StoredProc = "exec SP_INSERT_TBL_SCREENING_LOGS " +
                            //"@COMP_CODE = '" + comp_code + "'," +
                            //"@SEARCH_NAME = '" + Individual_call.name + "'," +
                            //"@Precentage='" + Individual_call.threshold + "'," +
                            //"@Date_of_Birth='" + Individual_call.dob + "'," +
                            //"@Countries='" + countries + "'," +
                            //"@Search_list='" + DATASET + "'," +
                            //"@Search_Type='Individual'," +
                            //"@Source='API'," +
                            //"@MatchStatus='" + MatchStatus + "'," + // Assuming "matchStatus" is the correct variable
                            //"@TotalMatchRecord='" + Total + "'," + // Assuming "totalMatchRec" is the correct variable
                            //"@Gender='" + Individual_call.gender + "'," +
                            //"@jsonString=''," +
                            // "@Screen='API Individual'," +
                            //"@ERROR = 'Not Error'," +
                            //"@Send_Request='" + log.encrypt(jsonData) + "'";



                            string StoredProc = "exec SP_INSERT_TBL_SCREENING_LOGS_APP " +
                            "@COMP_CODE = '" + comp_code + "'," +
                            "@SEARCH_NAME = '" + Individual_call.name + "'," +
                            "@Precentage='" + Individual_call.threshold + "'," +
                            "@Date_of_Birth=''," +
                            "@Countries='" + countries + "'," +
                            "@Search_list='" + DATASET + "'," +
                            "@Search_Type='Individual'," +
                            "@Source='API'," +
                            "@MatchStatus='" + MatchStatus + "'," + // Assuming "matchStatus" is the correct variable
                            "@TotalMatchRecord='" + Total + "'," + // Assuming "totalMatchRec" is the correct variable
                            "@Gender=''," +
                            "@jsonString=''," +
                            "@Screen='API Individual'," +
                            "@ERROR = 'Not Error'," +
                            "@Avidance='" + avidence_list.ToString() + "'," +
                            "@SCANTION_DETAILS='" + Sanction_Detail.ToString() + "'," +
                            "@Send_Request='" + log.encrypt(jsonData) + "'";


                            DataSet ds = new DataSet();
                            DataTable objDataTable = new DataTable();

                            SqlDataAdapter objSQLDataAdapter = new SqlDataAdapter();
                            SqlCommand sqlCommand = new SqlCommand();
                            var cnn = (SqlConnection)_context.Database.GetDbConnection();

                            cnn.Open();
                            sqlCommand = new SqlCommand(StoredProc, cnn);
                            using (sqlCommand = new SqlCommand(StoredProc, cnn))
                            {
                                SqlDataAdapter da = new SqlDataAdapter(sqlCommand);
                                da.Fill(objDataTable);
                            }
                            cnn.Close();

                            string Send_resultr = log.encrypt(jsonData);
                            ////Create Case
                            ///

                            if (case_create == true)
                            {
                                CASE_ID = log.CASE_CREATER(comp_code, "", Individual_call.threshold, "", Individual_call.name, countries, "1", _context, "", log.encrypt(jsonData), DATASET, "1", avidence_list, Sanction_Detail, dt);

                            }

                        }


                    }


                  







                }
                else
                {
                    Api_result_response = "Api Limit Expired!";

                }






                JObject jsonObject = JObject.Parse(Api_result_response);

                // Convert JObject to beautified JSON string
                string result_response = JsonConvert.SerializeObject(jsonObject, Formatting.Indented);




                return Ok(new { result_response, Case_id = CASE_ID });

                //return Ok(responseString);



            }
            catch (Exception ex)
            {
                // Handle exceptions and return an error response
                return StatusCode(500, new { message = "An error occurred: " + ex.Message });
            }
        }

    }







    [Authorize]

    [ApiController]
    [ProducesResponseType(typeof(Business_Respones), 200)]
    public class Get_Business_Search : ControllerBase
    {

        private readonly DbContextMain _context;

        public Get_Business_Search(DbContextMain context)
        {
            _context = context;
        }

        /// <summary>
        /// for Business Search
        /// </summary>
 
        /// <returns>The headers of the resource.</returns>


        [HttpPost]
        [Route("api/businesses_search")]

        public IActionResult _businesses_search(Business_Search Individual_call)
        {
            string case_id = "";
            string status = "";
            try
            {

                string Kyc6_API_SEARCH_KEY = "YOUR_KYC_SEARCH_API_KEY";


                AppModel.ErrorResponse errorResponse = new AppModel.ErrorResponse();

                string authorizationToken = HttpContext.Request.Headers["Authorization"];
                string token = authorizationToken.Substring("Bearer ".Length);


                string StoredProcS = "exec GET_Authorization_TO_Code " +
                "@Authorization_id='" + token + "' ";


                DataTable AuDataTable = new DataTable();

                SqlDataAdapter objSQLDataAdapters = new SqlDataAdapter();
                SqlCommand sqlCommands = new SqlCommand();
                var aucnn = (SqlConnection)_context.Database.GetDbConnection();

                aucnn.Open();
                sqlCommands = new SqlCommand(StoredProcS, aucnn);
                using (sqlCommands = new SqlCommand(StoredProcS, aucnn))
                {
                    SqlDataAdapter da = new SqlDataAdapter(sqlCommands);
                    da.Fill(AuDataTable);
                }
                aucnn.Close();
                string Api_result_response = "";

                string comp_code = "";
                string Expire_status = "";
                foreach (DataRow data in AuDataTable.Rows)
                {
                    comp_code = data["COMP_CODE"].ToString();
                    Expire_status = data["status"].ToString();

                }




                if (Expire_status == "True")
                {


                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

                    string apiUrl = "";







                    string jsonData = JsonConvert.SerializeObject(Individual_call);
                    string countries = "";
                    string DATASET = "";


                    //    string responseString = log.Make_KYC6_Request(2, jsonData);
                    log.ErrorResponse erroResponse = new log.ErrorResponse();
                    errorResponse = null;
                    (string Sanction_Detail, System.Data.DataTable dt, log.ErrorResponse erroreponse, string json_re, string Request, string avidence_list) = log.I_KYC6_API_FULL_CASE(Individual_call.threshold, 2, jsonData);

                    Api_result_response = json_re;
                    int Total = 0;
                    bool hit = false;
                    string MatchStatus = "Matched";
                    bool case_create = false;
                    foreach (DataRow data in dt.Rows)
                    {
                        int score = Convert.ToInt32(data["Score"]); // Assuming "Score" is an integer column

                        if (score >= 90)
                        {
                            case_create = true;
                            break;
                        }


                    }

                    if (dt != null)
                    {
                        hit = true;
                        Total = dt.Rows.Count;
                        MatchStatus = "Matched";
                    }
                    else
                    {
                        MatchStatus = "Not Matched";
                    }

                    erroResponse = erroreponse;

                    JObject jObject = JObject.Parse(json_re);

                    if (Individual_call.countries != null)
                    {
                        countries = string.Join(",", Individual_call.countries);

                    }


                    if (Individual_call.datasets != null)
                    {
                        DATASET = string.Join(",", Individual_call.datasets);

                    }

                    if (jObject["status"] != null)
                    {

                        errorResponse = null;

                        errorResponse = jObject.ToObject<AppModel.ErrorResponse>();




                        string StoredProc = "exec SP_INSERT_TBL_SCREENING_LOGS_APP " +
                        "@COMP_CODE = '" + comp_code + "'," +
                        "@SEARCH_NAME = '" + Individual_call.name + "'," +
                        "@Precentage='" + Individual_call.threshold + "'," +
                        "@Date_of_Birth=''," +
                        "@Countries='" + countries + "'," +
                        "@Search_list='" + DATASET + "'," +
                        "@Search_Type='Business'," +
                        "@Source='API'," +
                        "@MatchStatus='Not Matched'," + // Assuming "matchStatus" is the correct variable
                        "@TotalMatchRecord='" + Total + "'," + // Assuming "totalMatchRec" is the correct variable
                        "@Gender=''," +
                        "@jsonString=''," +
                        "@Screen='API Business'," +
                        "@ERROR='" + errorResponse.ErrorDetails.ToString() + "'," +
                        "@Avidance='" + avidence_list.ToString() + "'," +
                        "@SCANTION_DETAILS=''," +
                        "@Send_Request='" + log.encrypt(jsonData) + "'";
                        DataSet ds = new DataSet();
                        DataTable objDataTable = new DataTable();

                        SqlDataAdapter objSQLDataAdapter = new SqlDataAdapter();
                        SqlCommand sqlCommand = new SqlCommand();
                        var cnn = (SqlConnection)_context.Database.GetDbConnection();

                        cnn.Open();
                        sqlCommand = new SqlCommand(StoredProc, cnn);
                        using (sqlCommand = new SqlCommand(StoredProc, cnn))
                        {
                            SqlDataAdapter da = new SqlDataAdapter(sqlCommand);
                            da.Fill(objDataTable);
                        }
                        cnn.Close();
                    }
                    else
                    {



                        if (Sanction_Detail != null)
                        {











                            string StoredProc = "exec SP_INSERT_TBL_SCREENING_LOGS_APP " +
                            "@COMP_CODE = '" + comp_code + "'," +
                            "@SEARCH_NAME = '" + Individual_call.name + "'," +
                            "@Precentage='" + Individual_call.threshold + "'," +
                            "@Date_of_Birth=''," +
                            "@Countries='" + countries + "'," +
                            "@Search_list='" + DATASET + "'," +
                            "@Search_Type='Business'," +
                            "@Source='API'," +
                            "@MatchStatus='" + MatchStatus + "'," + // Assuming "matchStatus" is the correct variable
                            "@TotalMatchRecord='" + Total + "'," + // Assuming "totalMatchRec" is the correct variable
                            "@Gender=''," +
                            "@jsonString=''," +
                             "@Screen='API Business'," +
                            "@ERROR = 'Not Error'," +
                            "@Avidance='" + avidence_list.ToString() + "'," +
                           "@SCANTION_DETAILS='" + Sanction_Detail.ToString() + "'," +
                           "@Send_Request='" + log.encrypt(jsonData) + "'";
                            DataSet ds = new DataSet();
                            DataTable objDataTable = new DataTable();

                            SqlDataAdapter objSQLDataAdapter = new SqlDataAdapter();
                            SqlCommand sqlCommand = new SqlCommand();
                            var cnn = (SqlConnection)_context.Database.GetDbConnection();

                            cnn.Open();
                            sqlCommand = new SqlCommand(StoredProc, cnn);
                            using (sqlCommand = new SqlCommand(StoredProc, cnn))
                            {
                                SqlDataAdapter da = new SqlDataAdapter(sqlCommand);
                                da.Fill(objDataTable);
                            }
                            cnn.Close();
                        }


                        if (case_create == true)
                        {
                            case_id = log.CASE_CREATER(comp_code, "", Individual_call.threshold, "", Individual_call.name, countries, "2", _context, "", log.encrypt(jsonData), DATASET, "2", avidence_list, Sanction_Detail, dt);

                        }

                    }






                }
                else
                {
                    Api_result_response = "Api Limit Expired!";
                }





                JObject jsonObject = JObject.Parse(Api_result_response);

                // Convert JObject to beautified JSON string
                string result_response = JsonConvert.SerializeObject(jsonObject, Formatting.Indented);






                return Ok(new { result_response = Api_result_response, case_id = case_id });


                //return Ok(responseString,"ahmad");



            }
            catch (Exception ex)
            {
                // Handle exceptions and return an error response
                return StatusCode(500, new { message = "An error occurred: " + ex.Message });
            }
        }

    }




    [Authorize]

    [ApiController]

    [ProducesResponseType(typeof(Individual_Profile), 200)]

    public class View_Profile : ControllerBase
    {

        private readonly DbContextMain _context;

        public View_Profile(DbContextMain context)
        {
            _context = context;
        }



        /// <summary>
        /// Get View Detail for Resource ID.
        /// </summary>
        /// <returns>The headers of the resource.</returns>
      
        [HttpPost]
        [Route("api/View_Profile")]

        public IActionResult GEt_View_Profile(string resourceId)
        {
            string status = "";
            try
            {
                string Kyc6_API_SEARCH_KEY = "YOUR_KYC_SEARCH_API_KEY";


                AppModel.ErrorResponse errorResponse = new AppModel.ErrorResponse();

                string authorizationToken = HttpContext.Request.Headers["Authorization"];
                string token = authorizationToken.Substring("Bearer ".Length);



                string StoredProcS = "exec GET_Authorization_TO_Code " +
                "@Authorization_id='" + token + "' ";


                DataTable AuDataTable = new DataTable();

                SqlDataAdapter objSQLDataAdapters = new SqlDataAdapter();
                SqlCommand sqlCommands = new SqlCommand();
                var aucnn = (SqlConnection)_context.Database.GetDbConnection();

                aucnn.Open();
                sqlCommands = new SqlCommand(StoredProcS, aucnn);
                using (sqlCommands = new SqlCommand(StoredProcS, aucnn))
                {
                    SqlDataAdapter da = new SqlDataAdapter(sqlCommands);
                    da.Fill(AuDataTable);
                }
                aucnn.Close();

                string comp_code = "";
                foreach (DataRow data in AuDataTable.Rows)
                {
                    comp_code = data["COMP_CODE"].ToString();
                }




                //  string apiUrl = "https://api.acuris.com/compliance" + resourceId;

                string apiUrl  = "https://lexamlhelpapi.amlhlep.com/kycrs-profile" + resourceId;


                WebClient client = new WebClient();

                client.Headers.Add("accept", "application/json");
                client.Headers.Add("Content-Type", "application/json");
                client.Headers["x-api-key"] = Kyc6_API_SEARCH_KEY;
                client.Encoding = Encoding.UTF8;
                string responseJson = client.DownloadString(apiUrl);



                JObject jsonObject = JObject.Parse(responseJson);

                // Convert JObject to beautified JSON string
                string result_response = JsonConvert.SerializeObject(jsonObject, Formatting.Indented);


                return Ok(result_response);


            }
            catch (Exception ex)
            {
                // Handle exceptions and return an error response
                return StatusCode(500, new { message = "An error occurred: " + ex.Message });
            }
        }

    }






    [Authorize]

    [ApiController]
    public class Case_status : ControllerBase
    {
        private readonly ProductDataContext _context;

        IConfiguration _configuration;

        public Case_status(IConfiguration configuration, ProductDataContext context)
        {
            _configuration = configuration;
            _context = context;
        }


        /// <summary>
        /// User  Account Integration Get Authorization
        /// </summary>



        [Route("api/Case_detail")]
        [HttpPost]
        public async Task<IActionResult> CASE_STATUS_CHECK(string Case_id)
        {
            if (Case_id != null)
            {


                string authorizationToken = HttpContext.Request.Headers["Authorization"];
                string token = authorizationToken.Substring("Bearer ".Length);


                string StoredProcS = "exec GET_Authorization_TO_Code " +
                "@Authorization_id='" + token + "' ";


                DataTable AuDataTable = new DataTable();

                SqlDataAdapter objSQLDataAdapters = new SqlDataAdapter();
                SqlCommand sqlCommands = new SqlCommand();
                var aucnn = (SqlConnection)_context.Database.GetDbConnection();

                aucnn.Open();
                sqlCommands = new SqlCommand(StoredProcS, aucnn);
                using (sqlCommands = new SqlCommand(StoredProcS, aucnn))
                {
                    SqlDataAdapter da = new SqlDataAdapter(sqlCommands);
                    da.Fill(AuDataTable);
                }
                aucnn.Close();

                string comp_code = "";
                foreach (DataRow data in AuDataTable.Rows)
                {
                    comp_code = data["COMP_CODE"].ToString();
                }



                CASE_DETAILS Case_detail = new CASE_DETAILS();
                string status = "";

                string StoredProc = "exec SP_GET_CASE_DETAILS " +
                "@comp_code='" + comp_code + "'," +
                "@Case_ID='" + Case_id + "' ";


                DataSet ds = new DataSet();
                DataTable objDataTable = new DataTable();

                SqlDataAdapter objSQLDataAdapter = new SqlDataAdapter();
                SqlCommand sqlCommand = new SqlCommand();
                var cnn = (SqlConnection)_context.Database.GetDbConnection();

                cnn.Open();
                sqlCommand = new SqlCommand(StoredProc, cnn);
                using (sqlCommand = new SqlCommand(StoredProc, cnn))
                {
                    SqlDataAdapter da = new SqlDataAdapter(sqlCommand);
                    da.Fill(objDataTable);
                }
                cnn.Close();


                foreach (DataRow data in objDataTable.Rows)
                {
                    Case_detail.Creation_Date = data["Screen_date"].ToString();
                    Case_detail.Name = Regex.Replace(data["Screening_Name"].ToString(), @"[\r\n\t]+|\s{2}", " ").Trim().ToUpper(); 
                    Case_detail.threshold = data["threshold"].ToString();

                    Case_detail.DOB = data["date_of_Birth"].ToString();

                    Case_detail.Countries = data["Countries"].ToString();
                    Case_detail.Status = data["Status"].ToString();

                }



                string jsonData = JsonConvert.SerializeObject(Case_detail);


                return Content(jsonData, "application/json");
                

            }
            else
            {
                return BadRequest("No Data Posted");
            }
        }







    }










}
