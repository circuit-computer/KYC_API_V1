using AuthenticationAndAuthorization.AppModel;
using LiveExController.API.Models.DbContextClass;
using Microsoft.AspNetCore.Components;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Data;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Reflection;

namespace AuthenticationAndAuthorization.DbContextClass
{
    public static class log
    {
        // KYC6 search provider API key: sirf yahan badlein, poora project yahi use karta hai
        public static readonly string Kyc6_API_SEARCH_KEY = "YOUR_KYC_SEARCH_API_KEY";


        public static string encrypt(string encryptString)
        {
            string EncryptionKey = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            byte[] clearBytes = Encoding.Unicode.GetBytes(encryptString);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] {
            0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76
        });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    encryptString = Convert.ToBase64String(ms.ToArray());
                }
            }
            return encryptString;
        }


        public static string Decrypt(string cipherText)
        {
            string EncryptionKey = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            cipherText = cipherText.Replace(" ", "+");
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] {
            0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76
        });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }
        public static string EncryptPSWD(string passwordstring)
        {
            try
            {
                string textToEncrypt = passwordstring;
                string ToReturn = "";
                string publickey = "12345678";
                string secretkey = "96325875";
                byte[] secretkeyByte = { };
                secretkeyByte = System.Text.Encoding.UTF8.GetBytes(secretkey);
                byte[] publickeybyte = { };
                publickeybyte = System.Text.Encoding.UTF8.GetBytes(publickey);
                MemoryStream ms = null;
                CryptoStream cs = null;
                byte[] inputbyteArray = System.Text.Encoding.UTF8.GetBytes(textToEncrypt);
                using (DESCryptoServiceProvider des = new DESCryptoServiceProvider())
                {
                    ms = new MemoryStream();
                    cs = new CryptoStream(ms, des.CreateEncryptor(publickeybyte, secretkeyByte), CryptoStreamMode.Write);
                    cs.Write(inputbyteArray, 0, inputbyteArray.Length);
                    cs.FlushFinalBlock();
                    ToReturn = Convert.ToBase64String(ms.ToArray());
                }
                return ToReturn;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex.InnerException);
            }
        }
       
        public static string DecryptPSWD(string EncryptedPassword)
        {
            try
            {
                string textToDecrypt = EncryptedPassword;
                string ToReturn = "";
                string publickey = "12345678";
                string secretkey = "96325875";
                byte[] privatekeyByte = { };
                privatekeyByte = System.Text.Encoding.UTF8.GetBytes(secretkey);
                byte[] publickeybyte = { };
                publickeybyte = System.Text.Encoding.UTF8.GetBytes(publickey);
                MemoryStream ms = null;
                CryptoStream cs = null;
                byte[] inputbyteArray = new byte[textToDecrypt.Replace(" ", "+").Length];
                inputbyteArray = Convert.FromBase64String(textToDecrypt.Replace(" ", "+"));
                using (DESCryptoServiceProvider des = new DESCryptoServiceProvider())
                {
                    ms = new MemoryStream();
                    cs = new CryptoStream(ms, des.CreateDecryptor(publickeybyte, privatekeyByte), CryptoStreamMode.Write);
                    cs.Write(inputbyteArray, 0, inputbyteArray.Length);
                    cs.FlushFinalBlock();
                    Encoding encoding = Encoding.UTF8;
                    ToReturn = encoding.GetString(ms.ToArray());
                }
                return ToReturn;
            }
            catch (Exception ae)
            {
                throw new Exception(ae.Message, ae.InnerException);
            }
        }



      

        static string Get_KYC6_Profile_EvidenceLists(string resourceUrl)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Ssl3;
            WebClient webClient = new WebClient();
            string EvidenceLists = "";

            try
            {
                string apiUrl = "https://api.acuris.com/compliance" + resourceUrl;

                webClient.Headers.Add("accept", "application/json");
                webClient.Headers.Add("Content-Type", "application/json");
                webClient.Headers["x-api-key"] = Kyc6_API_SEARCH_KEY; // Assuming Kyc6_API_SEARCH_KEY is defined elsewhere

                Encoding encoding = Encoding.UTF8;
                byte[] responseBytes = webClient.DownloadData(apiUrl);
                string responseJson = encoding.GetString(responseBytes);

                JObject responseObj = JObject.Parse(responseJson);

                List<JToken> evidenceUrls = new List<JToken>();

                foreach (JObject evidence in responseObj["evidences"])
                {
                    if (evidence["originalUrl"] != null)
                    {
                        evidenceUrls.Add(evidence["originalUrl"]);
                    }

                    if (evidence["assetUrl"] != null)
                    {
                        evidenceUrls.Add(evidence["assetUrl"]);
                    }
                }

                foreach (JToken url in evidenceUrls)
                {
                    EvidenceLists += GetJsonValue(url) + Environment.NewLine;
                }

                return EvidenceLists;
            }
            catch (WebException ex)
            {
                HttpWebResponse response = ex.Response as HttpWebResponse;
                if (response != null)
                {
                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        throw new Exception(reader.ReadToEnd());
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                webClient.Dispose();
            }

            return EvidenceLists;
        }

        public static string GetJsonValue(JToken jToken)
        {
            try
            {
                if (jToken is JValue)
                {
                    return GetJValue((JValue)jToken, 0);
                }
                else if (jToken is JArray)
                {
                    return GetJArray((JArray)jToken, 0);
                }
                else if (jToken is JProperty)
                {
                    return GetJProperty((JProperty)jToken, 0);
                }
                else if (jToken is JObject)
                {
                    return GetJObject((JObject)jToken, 0);
                }
                else
                {
                    return "";
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        public static string GetJObject(JObject jObject, int nLevel)
        {
            try
            {
                string temp = "";
                string tempRow = "";
                string strTab = "";
                int nCount = jObject.Properties().Count();

                if (nCount > 1)
                {
                    for (int j = 0; j < nLevel; j++)
                    {
                        strTab += "\t";
                    }
                    strTab = Environment.NewLine + strTab;
                }

                foreach (var column in jObject.Properties())
                {
                    nLevel += 1;
                    if (column.Value is JValue)
                    {
                        temp = GetJValue((JValue)column.Value, nLevel);
                    }
                    else if (column.Value is JArray)
                    {
                        temp = GetJArray((JArray)column.Value, nLevel);
                    }
                    else if (column.Value is JProperty)
                    {
                        temp = GetJProperty((JProperty)column.Value, nLevel);
                    }
                    else if (column.Value is JObject)
                    {
                        temp = GetJObject((JObject)column.Value, nLevel);
                    }
                    nLevel -= 1;
                    if (temp.Length > 0)
                    {
                        tempRow += strTab + (nCount > 1 ? column.Name.Trim() + " : " + temp : temp) + ",";
                    }
                }

                tempRow = tempRow.TrimEnd(',').Replace("'", "");
                return tempRow;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static string GetJProperty(JProperty jProperty, int nLevel)
        {
            try
            {
                string temp = "";
                string tempRow = "";
                string strTab = "";
                int nCount = jProperty.Value.Count();

                if (nCount > 1)
                {
                    for (int j = 0; j < nLevel; j++)
                    {
                        strTab += "\t";
                    }
                    strTab = Environment.NewLine + strTab;
                }

                foreach (var item in jProperty.Value)
                {
                    nLevel += 1;
                    if (item is JValue)
                    {
                        temp = GetJValue((JValue)item, nLevel);
                    }
                    else if (item is JArray)
                    {
                        temp = GetJArray((JArray)item, nLevel);
                    }
                    else if (item is JProperty)
                    {
                        temp = GetJProperty((JProperty)item, nLevel);
                    }
                    else if (item is JObject)
                    {
                        temp = GetJObject((JObject)item, nLevel);
                    }
                    if (temp.Length > 0)
                    {
                        tempRow += strTab + temp + ",";
                    }
                    nLevel -= 1;
                }

                if (tempRow.Length > 0)
                {
                    tempRow = jProperty.Name.Replace("'", "") + ":(" + tempRow.TrimEnd(',').Replace("'", "") + ")";
                }
                return tempRow;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public static string GetJValue(JValue jValue, int nLevel)
        {
            try
            {
                return jValue.Value.ToString().Trim().Replace("'", "");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static string GetJArray(JArray jArray, int nLevel)
        {
            try
            {
                string temp = "";
                string tempRow = "";
                string strTab = "";
                int nCount = jArray.Count;

                if (nCount > 1)
                {
                    for (int j = 0; j < nLevel; j++)
                    {
                        strTab += "\t";
                    }
                    strTab = Environment.NewLine + strTab;
                }

                foreach (var item in jArray)
                {
                    if (item is JValue)
                    {
                        temp = GetJValue((JValue)item, nLevel);
                    }
                    else if (item is JArray)
                    {
                        temp = GetJArray((JArray)item, nLevel);
                    }
                    else if (item is JProperty)
                    {
                        temp = GetJProperty((JProperty)item, nLevel);
                    }
                    else if (item is JObject)
                    {
                        temp = GetJObject((JObject)item, nLevel);
                    }
                    if (temp.Length > 0)
                    {
                        tempRow += strTab + temp + ",";
                    }
                }

                tempRow = tempRow.TrimEnd(',').Replace("'", "");
                return tempRow;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        public static (string, DataTable, ErrorResponse, string, string, string) I_KYC6_API_FULL_CASE(int Percentage, int CustomerType, string JONS)
        {
            try
            {
                ErrorResponse errorResponse = new ErrorResponse();
                List<string> datasets_P = new List<string> { "PEP", "SAN", "RRE", "REL", "POI", "DD", "INS" };
                List<string> datasets_B = new List<string> { "PEP", "SAN", "RRE", "REL", "POI", "INS", "SOE" };
                string jsonRequest = "", responsejson = "", jsonrequest = "";
                string evidenceList = "";
                KYC6_API_MODEL Obj_Model = new KYC6_API_MODEL();



                string strSearchType = "Broad";




                if (Percentage >= 98)
                {
                    Percentage = 98;
                    strSearchType = "Precise";
                }
                if (Percentage >= 90)
                {
                    Percentage = 90;
                    strSearchType = "Near";
                }
                if (Percentage >= 75)
                {
                    Percentage = 75;
                    strSearchType = "Broad";
                }

                DataTable dtTB = new DataTable();
                dtTB.Columns.Add("Id");
                dtTB.Columns.Add("Record Type");
                dtTB.Columns.Add("Matched Name");
                dtTB.Columns.Add("Search Type");
                dtTB.Columns.Add("Name");
                dtTB.Columns.Add("Score");
                dtTB.Columns.Add("Search List");
                dtTB.Columns.Add("Countries");
                dtTB.Columns.Add("Gender");
                dtTB.Columns.Add("Date Of Birth");
                dtTB.Columns.Add("Profile");
                dtTB.Columns.Add("Image");
                dtTB.Columns.Add("EvidenceList");




                string jsonResponse = Make_KYC6_Request(CustomerType, JONS);
                errorResponse = null;
                responsejson = jsonResponse;
                jsonrequest = jsonRequest;
                JObject jObject = JObject.Parse(jsonResponse);

                string strEntity = (CustomerType == 1) ? "Person" : "Entity";
                bool isHit = false;
                StringBuilder sb = new StringBuilder();

                if (jObject["results"] != null)
                {
                    Results results = jObject["results"].ToObject<Results>();

                    int nCount = 0;
                    foreach (Match match in results.matches)
                    {
                        if (!string.IsNullOrEmpty(match.resourceId))
                        {
                            isHit = true;


                            if (!string.IsNullOrEmpty(match.qrCode))
                            {
                                sb.AppendLine("Id : " + match.qrCode);
                            }
                            sb.AppendLine("Record Type : " + strEntity);

                            if (!string.IsNullOrEmpty(match.match))
                            {
                                sb.AppendLine("Name Matched: " + match.match.Replace("'", ""));
                            }
                            sb.AppendLine("Search Type : Percentage");

                            if (!string.IsNullOrEmpty(match.name))
                            {
                                sb.AppendLine("Name : " + match.name.Replace("'", ""));
                            }
                            sb.AppendLine("Score : " + match.score);

                            if (match.datasets != null)
                            {
                                sb.AppendLine("Search List : " + string.Join(", ", match.datasets));
                            }

                            //if (match.countries != null)
                            //{
                            //    sb.AppendLine("Countries : " + string.Join(", ", match.countries));
                            //}

                            if (match.Addresses != null)
                            {

                                var geographies = match.Addresses
                                .Where(a => !string.IsNullOrEmpty(a.geography)) // Optional: Exclude null or empty geography
                                .Select(a => a.geography);

                                sb.AppendLine("Countries : " + string.Join(", ", geographies));


                                if (match.Addresses.Count() != 0)
                                {
                                    sb.AppendLine("Countries : " + string.Join(", ", geographies));
                                }
                                else
                                {
                                    sb.AppendLine("Countries : " + string.Join(", ", "-"));

                                }

                                //sb.AppendLine("Countries : " + string.Join(", ", match.countries));
                            }

                            if (match.datesOfBirth != null)
                            {
                                if (match.datesOfBirth.Count() != 0)
                                {
                                    sb.AppendLine("Date Of Birth : " + string.Join(", ", match.datesOfBirth));
                                }
                                else
                                {
                                    sb.AppendLine("Date Of Birth : " + string.Join(", ", "-"));

                                }
                            }


                            if (!string.IsNullOrEmpty(match.gender))
                            {
                                sb.AppendLine("Gender : " + match.gender);
                            }

                            if (!string.IsNullOrEmpty(match.profileImage))
                            {
                                sb.AppendLine("Image : " + match.profileImage);
                            }

                            if (!string.IsNullOrEmpty(match.pepTier))
                            {
                                sb.AppendLine("PepTier : " + match.pepTier.Replace("'", ""));
                            }

                            sb.AppendLine("\n------------------------------------------\n");
                            nCount++;

                            if (nCount >= Obj_Model.Limit)
                            {
                                break;
                            }
                        }
                    }

                    if (isHit)
                    {
                        Obj_Model.apiResult = "Total Count : " + results.matches.Count + Environment.NewLine;
                        Obj_Model.apiResult += "Count : " + nCount + Environment.NewLine + Environment.NewLine;
                        Obj_Model.apiResult += sb.ToString();
                    }

                    //////////////////////////////////////for datatable////////////////////////////////////////////////////////
                    if (jObject["results"] != null)
                    {
                        // Results results = jObject["results"].ToObject<Results>();

                        //HttpContext currentHttpContext =HttpContext;
                        //string baseUrl = currentHttpContext.Request.Url.GetLeftPart(UriPartial.Authority);
                        string imageUrl = @"\KYC_RIGHTSOURCE\img\dumyuser.jpg";
                        string noImageUrl = imageUrl;

                        //int nCount = 0;
                        if (Obj_Model.CustomerType == 1)
                        {
                            foreach (Match match in results.matches)
                            {
                                string countries = "";
                                string datasets = "";
                                string dob = "";
                                if (match.countries != null)
                                {
                                    countries = string.Join(", ", match.countries);
                                }
                                if (match.datasets != null)
                                {
                                    datasets = string.Join(", ", match.datasets);
                                }
                                if (match.datesOfBirth != null)
                                {
                                    dob = string.Join(", ", match.datesOfBirth);
                                }

                                string profileImage = (match.profileImage)?.ToString() ?? "";
                                if (profileImage.Length == 0)
                                {
                                    profileImage = noImageUrl;
                                }

                                evidenceList = Get_KYC6_Profile_EvidenceLists(match.resourceUri);

                                dtTB.Rows.Add(match.qrCode, strEntity, match.match, strSearchType, match.name, match.score, datasets, countries, match.gender, dob, match.resourceUri, profileImage, evidenceList);

                                nCount++;
                                if (nCount >= Obj_Model.Limit)
                                {
                                    break;
                                }
                            }
                        }
                        else
                        {
                            foreach (Match match in results.matches)
                            {
                                string countries = "";
                                string datasets = "";
                                string dob = "";
                                if (match.countries != null)
                                {
                                    countries = string.Join(", ", match.countries);
                                }
                                if (match.datasets != null)
                                {
                                    datasets = string.Join(", ", match.datasets);
                                }

                                string profileImage = noImageUrl;

                                evidenceList = Get_KYC6_Profile_EvidenceLists(match.resourceUri);

                                dtTB.Rows.Add(match.qrCode, strEntity, match.match, strSearchType, match.name, match.score, datasets, countries, "", "", match.resourceUri, profileImage, evidenceList);

                                nCount++;
                                if (nCount >= Obj_Model.Limit)
                                {
                                    break;
                                }
                            }
                        }
                    }
                    else if (jObject["status"] != null)
                    {
                        errorResponse = null;
                        errorResponse = jObject.ToObject<ErrorResponse>();
                        throw new Exception("Status: " + errorResponse.Status + ", Message: " + errorResponse.Message);
                        if (!string.IsNullOrEmpty(errorResponse.ErrorDetails))
                        {
                            // throw new Exception("Error Details: " + errorResponse.ErrorDetails);
                        }
                    }
                    else if (jObject["Message"] != null)
                    {
                        //throw new Exception(jObject["Message"].ToString());

                    }
                    else
                    {
                        //throw new Exception("Unknown response format");
                    }




                }
                else if (jObject["status"] != null)
                {
                    errorResponse = null;
                    errorResponse = jObject.ToObject<ErrorResponse>();
                    //throw new Exception("Status: " + errorResponse.Status + ", Message: " + errorResponse.Message);

                    if (!string.IsNullOrEmpty(errorResponse.ErrorDetails))
                    {
                        //throw new Exception("Error Details: " + errorResponse.ErrorDetails);
                    }
                }
                else if (jObject["Message"] != null)
                {
                    Obj_Model.apiResult = "Api Failed.." + jObject["Message"].ToString();

                    // throw new Exception(jObject["Message"]);
                }
                else
                {
                    //    throw new Exception("Unknown response format");
                }
                return (Obj_Model.apiResult, dtTB, errorResponse, responsejson, jsonrequest, evidenceList);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static string Make_KYC6_Request(int nCustType, string jsonRequest)
        {
            //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Ssl3;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            string responseString = "";
            WebClient client = new WebClient();
            string apiUrl = "";
            try 
            {


                //if (nCustType == 1)
                //{
                //     apiUrl = "https://api.acuris.com/compliance/individuals";


                //}
                //else
                //{
                    
                //      apiUrl = "https://api.acuris.com/compliance/businesses";

                  


                //}





                if (nCustType == 2)// KYC RS 
                {
                    apiUrl = "https://lexamlhelpapi.amlhlep.com/kycrs/search/" + (nCustType == nCustType ? "businesses" : "individuals");
                }
                else
                {
                    apiUrl = "https://lexamlhelpapi.amlhlep.com/kycrs/search/" + (nCustType == nCustType ? "individuals" : "businesses");

                }




                client.Headers.Add("accept", "application/json");
                client.Headers.Add("Content-Type", "application/json; charset=utf-8");
                client.Headers["x-api-key"] = Kyc6_API_SEARCH_KEY;
                client.Encoding = Encoding.UTF8;
                responseString = client.UploadString(apiUrl, jsonRequest);
            }
            catch (WebException ex)
            {
                HttpWebResponse response = ex.Response as HttpWebResponse;
                if (response != null)
                {
                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        responseString = reader.ReadToEnd();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                client.Dispose();
            }

            return responseString;
        }



     
        public static string CASE_CREATER(string comp_code, string dob,int threshold,string responseString,string name,string countries, string entity, DbContextMain _context, string Gender, string send, 
            string dataset, string search_type, string advidance,string Sanction_detail,DataTable dt)
        {
           string  case_Row_ID = "";
            //(DataTable dt, ErrorResponse errorResponse) = I_KYC6_API_CASE(Convert.ToInt32(entity), responseString, Convert.ToInt32(threshold));
            string status = "false";
            int Total_record = 0;
            string List_count = "";
            int PEP_COUNT = 0;
            int SAN_COUNT = 0;
            int RRE_COUNT = 0;
            int REL_COUNT = 0;
            int POI_COUNT = 0;
            int DD_COUNT = 0;
            int INS_COUNT = 0;
            int SOE_COUNT = 0;
            if (dt != null)
            {
                Total_record=dt.Rows.Count;
                status = "true";
                if (dob == null)
                {
                    dob = "";
                }

                string IDS = "";
                foreach (DataRow item in dt.Rows)
                {
                    IDS += item["Id"];


                    if (item["Search List"].ToString().Contains("PEP"))
                    {
                        PEP_COUNT += 1;
                    }
                    
                    if (item["Search List"].ToString().Contains("SAN"))

                    {
                            SAN_COUNT += 1;
                    }
                    if (item["Search List"].ToString().Contains("RRE"))
                    {
                        RRE_COUNT += 1;
                    }
                    if (item["Search List"].ToString().Contains("REL"))
                    {
                        REL_COUNT += 1;
                    }
                    if (item["Search List"].ToString().Contains("POI"))
                    {
                        POI_COUNT += 1;
                    }
                    if (item["Search List"].ToString().Contains("DD"))
                    {
                        DD_COUNT += 1;
                    }
                    if (item["Search List"].ToString().Contains("INS"))
                    {
                        INS_COUNT += 1;
                    }
                    if (item["Search List"].ToString().Contains("SOE"))
                    {
                        SOE_COUNT += 1;
                    }

                }
            
                if (PEP_COUNT != 0)
                {
                    List_count += "PEP :" + PEP_COUNT + Environment.NewLine;
                }

                if (SAN_COUNT != 0)
                {
                    List_count += "SAN :" + SAN_COUNT + Environment.NewLine;
                }
                if (RRE_COUNT != 0)
                {
                    List_count += "RRE :" + RRE_COUNT + Environment.NewLine;
                }
                if (REL_COUNT != 0)
                {
                    List_count += "REL :" + REL_COUNT + Environment.NewLine;
                }
                if (POI_COUNT != 0)
                {
                    List_count += "POI :" + POI_COUNT + Environment.NewLine;
                }
                if (DD_COUNT != 0)
                {
                    List_count += "DD :" + DD_COUNT + Environment.NewLine;
                }
                if (INS_COUNT != 0)
                {
                    List_count += "INS :" + INS_COUNT + Environment.NewLine;
                }
                // SP_CREATE_CASE_REPORTS
                string StoredProcCase = "exec SP_CREATE_CASE_REPORTS_NEW " +
                        "@comp_code = '" + comp_code + "'," +
                        "@date_of_Birth = '" + dob + "'," +
                        "@threshold='" + threshold + "'," +
                        "@Screening_Remarks=''," +
                        "@json_string=''," +
                        "@source='API'," +
                        "@Screening_Name= '" + name + "'," +
                        "@Countries='" + countries + "'," +
                        "@Scan_status='" + status + "'," +
                        "@Total_record='" + Total_record + "'," +
                        "@Gender='" + Gender + "'," +
                        "@Send_Request='" + send + "'," +
                        "@search_List='" + dataset + "'," +
                        "@Resultes_ID='" + IDS + "'," +
                        "@SANCTION_DETAILS='" + Sanction_detail + "'," +
                        "@AVIDANCE_LIST='" + advidance + "'," +
                        "@Canda_LIST=''," +
                        "@List='" + List_count + "'," +
                        "@search_type='" + search_type + "'";

             
                DataSet case_ = new DataSet();
                DataTable objDataTable_Case = new DataTable();

                SqlDataAdapter objSQLDataAdapter_Case = new SqlDataAdapter();
                SqlCommand sqlCommand_case = new SqlCommand();
                var cnns = (SqlConnection)_context.Database.GetDbConnection();

                cnns.Open();
                sqlCommand_case = new SqlCommand(StoredProcCase, cnns);
                using (sqlCommand_case = new SqlCommand(StoredProcCase, cnns))
                {
                    SqlDataAdapter da = new SqlDataAdapter(sqlCommand_case);
                    da.Fill(objDataTable_Case);

                    if (objDataTable_Case != null)
                    {
                        foreach(DataRow item in objDataTable_Case.Rows)
                        {

                            case_Row_ID = (string)item["spDescription"];
                        }
                    }
                    
                }
                cnns.Close();

            }







            return case_Row_ID;





        }



        static  (DataTable, ErrorResponse) I_KYC6_API_CASE(int Customer_type, string responsejson, int precentage)
        {
            try
            {
                ErrorResponse errorResponse = new ErrorResponse();
                List<string> datasets_P = new List<string> { "PEP", "SAN", "RRE", "REL", "POI", "DD", "INS" };
                List<string> datasets_B = new List<string> { "PEP", "SAN", "RRE", "REL", "POI", "INS", "SOE" };



                DataTable dtTB = new DataTable();
                dtTB.Columns.Add("Id");
                dtTB.Columns.Add("RecordType");
                dtTB.Columns.Add("MatchedName");
                dtTB.Columns.Add("SearchType");
                dtTB.Columns.Add("Name");
                dtTB.Columns.Add("Score");
                dtTB.Columns.Add("SearchList");
                dtTB.Columns.Add("Countries");
                dtTB.Columns.Add("Gender");
                dtTB.Columns.Add("DateOfBirth");
                dtTB.Columns.Add("Profile");
                dtTB.Columns.Add("Image");
                dtTB.Columns.Add("EvidenceList");
                int Percentage = 75;
                string strSearchType = "Broad";




                if (precentage >= 98)
                {
                    Percentage = 98;
                    strSearchType = "Precise";
                }
                else if (precentage >= 90)
                {
                    Percentage = 90;
                    strSearchType = "Near";
                }
                else if (precentage >= 75)
                {
                    Percentage = 75;
                    strSearchType = "Broad";
                }
                if (Customer_type == 1)
                {



                    var settings = new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore
                    };
                    //    jsonRequest = JsonConvert.SerializeObject(responsejson, Newtonsoft.Json.Formatting.Indented, settings);

                }
                else if (Customer_type == 2)
                {



                    var settings = new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore
                    };
                    // jsonRequest = JsonConvert.SerializeObject(responsejson, Newtonsoft.Json.Formatting.Indented, settings);

                }

                //  string jsonResponse = Make_KYC6_Request(Customer_type, responsejson);
                errorResponse = null;
                responsejson = responsejson;
                JObject jObject = JObject.Parse(responsejson);

                string strEntity = (Customer_type == 1) ? "Person" : "Entity";
                bool isHit = false;
                StringBuilder sb = new StringBuilder();

                if (jObject["results"] != null)
                {
                    Results results = jObject["results"].ToObject<Results>();

                    int nCount = 0;



                    //////////////////////////////////////for datatable////////////////////////////////////////////////////////
                    if (jObject["results"] != null)
                    {
                        // Results results = jObject["results"].ToObject<Results>();

                        //HttpContext currentHttpContext =HttpContext;
                        //string baseUrl = currentHttpContext.Request.Url.GetLeftPart(UriPartial.Authority);
                        string imageUrl = @"\KYC_RIGHTSOURCE\img\dumyuser.jpg";
                        string noImageUrl = imageUrl;

                        //int nCount = 0;
                        if (Customer_type == 1)
                        {
                            foreach (Match match in results.matches)
                            {
                                string countries = "";
                                string datasets = "";
                                string dob = "";
                                if (match.countries != null)
                                {
                                    countries = string.Join(", ", match.countries);
                                }
                                if (match.datasets != null)
                                {
                                    datasets = string.Join(", ", match.datasets);
                                }
                                if (match.datesOfBirth != null)
                                {
                                    dob = string.Join(", ", match.datesOfBirth);
                                }

                                string profileImage = (match.profileImage)?.ToString() ?? "";
                                if (profileImage.Length == 0)
                                {
                                    profileImage = noImageUrl;
                                }

                          

                                dtTB.Rows.Add(match.qrCode, strEntity, match.match, strSearchType, match.name, match.score, datasets, countries, match.gender, dob, match.resourceUri, profileImage);

                                nCount++;
                                if (nCount >= 50)
                                {
                                    break;
                                }
                            }
                        }
                        else
                        {
                            foreach (Match match in results.matches)
                            {
                                string countries = "";
                                string datasets = "";
                                string dob = "";
                                if (match.countries != null)
                                {
                                    countries = string.Join(", ", match.countries);
                                }
                                if (match.datasets != null)
                                {
                                    datasets = string.Join(", ", match.datasets);
                                }

                                string profileImage = noImageUrl;

                                

                                dtTB.Rows.Add(match.qrCode, strEntity, match.match, strSearchType, match.name, match.score, datasets, countries, "", "", match.resourceUri, profileImage);

                                nCount++;
                                if (nCount >= 50)
                                {
                                    break;
                                }
                            }
                        }
                    }
                    else if (jObject["status"] != null)
                    {
                        errorResponse = null;
                        errorResponse = jObject.ToObject<ErrorResponse>();
                        throw new Exception("Status: " + errorResponse.Status + ", Message: " + errorResponse.Message);

                    }
                    else if (jObject["Message"] != null)
                    {
                        //throw new Exception(jObject["Message"].ToString());

                    }
                    else
                    {
                        //throw new Exception("Unknown response format");
                    }




                }
                else if (jObject["status"] != null)
                {
                    errorResponse = null;
                    errorResponse = jObject.ToObject<ErrorResponse>();
                    //throw new Exception("Status: " + errorResponse.Status + ", Message: " + errorResponse.Message);

                    if (!string.IsNullOrEmpty(errorResponse.ErrorDetails))
                    {
                        //throw new Exception("Error Details: " + errorResponse.ErrorDetails);
                    }
                }
                else if (jObject["Message"] != null)
                {
                    string apiResult = "";
                    apiResult = "Api Failed.." + jObject["Message"].ToString();

                    // throw new Exception(jObject["Message"]);
                }
                else
                {
                    //    throw new Exception("Unknown response format");
                }
                return (dtTB, errorResponse);
            }
            catch (Exception)
            {
                throw;
            }
        }











        public class Kyc6_Request_Ind
        {
            public string name { get; set; }
            public List<string> datasets { get; set; }
            public int threshold { get; set; }
            public List<string> countries { get; set; }
            public string dob { get; set; }
            public string dobMatching { get; set; }
            public string gender { get; set; }
            public bool dobRequired { get; set; }
            public bool countryRequired { get; set; }
            public string matching { get; set; }
            public List<string> pepTiers { get; set; }
        }
        public class KYC6_API_MODEL
        {
            public int CustomerType { get; set; }
            public string SearchName { get; set; }
            public int SearchType { get; set; }
            public bool isHit { get; set; }
            public string apiResult { get; set; }
            public int Percentage { get; set; }
            public int Limit { get; set; }
            public string DOB { get; set; }
            public string geograplical { get; set; }
            public string dobRequired { get; set; }
            public string matched_policy { get; set; }
            public string Gender { get; set; }
            public string Nationality { get; set; }
            public List<string> strDataset { get; set; }
            public List<string> Countries { get; set; }
            public object MAT_CHIPS { get; internal set; }
        }


        public class Kyc6_Request_Legal
        {
            public string name { get; set; }
            public List<string> datasets { get; set; }
            public int threshold { get; set; }
            public List<string> countries { get; set; }
            public string countryRequired { get; set; }
            public string matching { get; set; }
        }

        public class Match
        {
            public string qrCode { get; set; }
            public string resourceId { get; set; }
            public int score { get; set; }
            public string match { get; set; }
            public string name { get; set; }
            public List<string> countries { get; set; }
            public List<string> datasets { get; set; }
            public List<Addresss> Addresses { get; set; }

            public long version { get; set; }
            public string resourceUri { get; set; }
            public List<string> datesOfBirth { get; set; }
            public string gender { get; set; }
            public string profileImage { get; set; }
            public string pepTier { get; set; }
        }
        public class Addresss
        {
            public string geography { get; set; }
            public string City { get; set; }

        }
        public class Results
        {
            public int matchCount { get; set; }
            public List<Match> matches { get; set; }
        }

        public class ErrorResponse
        {
            public int Status { get; set; }
            public string Code { get; set; }
            public string Message { get; set; }
            public string ErrorDetails { get; set; }
        }
        //for profile response
        public class KYC6Profile
        {
            public string QrCode { get; set; }
            public string Version { get; set; }
            public string ResourceUri { get; set; }
            public string ResourceId { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public string IsDeleted { get; set; }
            public DeletionReason DeletionReason { get; set; }
            public List<Alias> Aliases { get; set; }
            public List<Address> Addresses { get; set; }
            public List<string> ProfileImages { get; set; }
            public List<Note> Notes { get; set; }
            public List<ContactEntry> ContactEntries { get; set; }
            public List<string> BusinessTypes { get; set; }
            public List<string> Activities { get; set; }
            public List<Identifier> Identifiers { get; set; }
            public List<Evidence> Evidences { get; set; }
            public SanEntries SanEntries { get; set; }
            public List<RelEntry> RelEntries { get; set; }
            public List<RreEntry> RreEntries { get; set; }
            public List<PoiEntry> PoiEntries { get; set; }
            public List<InsEntry> InsEntries { get; set; }
            public List<IndividualLink> IndividualLinks { get; set; }
            public List<BusinessLink> BusinessLinks { get; set; }
            public List<GriEntry> GriEntries { get; set; }
            public SoeEntry SoeEntry { get; set; }
            public List<string> Datasets { get; set; }
            public string FirstName { get; set; }
            public string MiddleName { get; set; }
            public string LastName { get; set; }
            public string Gender { get; set; }
            public string IsDeceased { get; set; }
            public List<string> DatesOfBirthIso { get; set; }
            public List<string> DatesOfDeathIso { get; set; }
            public List<string> NationalitiesIsoCodes { get; set; }
            public List<DdEntry> DdEntries { get; set; }
            public PepEntries PepEntries { get; set; }
            public List<PepByAssociationEntry> PepByAssociationEntries { get; set; }
        }

        public class SanEntries
        {
            public List<SanEntry> Current { get; set; }
            public List<SanEntry> Former { get; set; }
        }

        public class BusinessLink
        {
            public string QrCode { get; set; }
            public string Name { get; set; }
            public string ResourceUri { get; set; }
            public string ResourceId { get; set; }
            public string Relationship { get; set; }
            public string OwnershipPercentage { get; set; }
            public List<string> Datasets { get; set; }
            public List<IndividualLink> IndividualLinks { get; set; }
        }

        public class IndividualLink
        {
            public string QrCode { get; set; }
            public string FirstName { get; set; }
            public string MiddleName { get; set; }
            public string LastName { get; set; }
            public string Relationship { get; set; }
            public string OwnershipPercentage { get; set; }
            public string ResourceUri { get; set; }
            public string ResourceId { get; set; }
            public List<string> Datasets { get; set; }
        }

        public class GriEntry
        {
            public string EvidenceId { get; set; }
            public string Title { get; set; }
            public string Summary { get; set; }
            public string Keywords { get; set; }
        }

        public class Period
        {
            public string Days { get; set; }
            public string Years { get; set; }
            public string Months { get; set; }
        }

        public class DdEntry
        {
            public string CaseReference { get; set; }
            public string Reason { get; set; }
            public string Conduct { get; set; }
            public string DateFromIso { get; set; }
            public string DateToIso { get; set; }
            public List<string> EvidenceIds { get; set; }
        }

        public class DeletionReason
        {
            public string Reason { get; set; }
            public string OtherReason { get; set; }
        }

        public class Alias
        {
            public string Aliass { get; set; }
            public string Type { get; set; }
            public string FirstName { get; set; }
            public string MiddleName { get; set; }
            public string LastName { get; set; }
        }

        public class Address
        {
            public string AddressType { get; set; }
            public string Line1 { get; set; }
            public string Line2 { get; set; }
            public string Postcode { get; set; }
            public string City { get; set; }
            public string County { get; set; }
            public string CountyAbbrev { get; set; }
            public string CountryIsoCode { get; set; }
        }

        public class Note
        {
            public string Value { get; set; }
        }

        public class ContactEntry
        {
            public string Category { get; set; }
            public string Value { get; set; }
        }

        public class Identifier
        {
            public string Category { get; set; }
            public string Value { get; set; }
        }

        public class Evidence
        {
            public List<string> Datasets { get; set; }
            public string EvidenceId { get; set; }
            public string OriginalUrl { get; set; }
            public string IsCopyrighted { get; set; }
            public string Title { get; set; }
            public string Credibility { get; set; }
            public string Language { get; set; }
            public string Summary { get; set; }
            public string Keywords { get; set; }
            public string CaptureDateIso { get; set; }
            public string PublicationDateIso { get; set; }
            public string AssetUrl { get; set; }
        }

        public class Regime
        {
            public string Body { get; set; }
            public string Name { get; set; }
            public string Origin { get; set; }
            public List<string> Types { get; set; }
        }

        public class EventInfo
        {
            public string Type { get; set; }
            public string CurrencyCode { get; set; }
            public string Amount { get; set; }
            public Period Period { get; set; }
            public string DateIso { get; set; }
            public List<string> EvidenceIds { get; set; }
        }

        public class PepEntries
        {
            public string PepTier { get; set; }
            public List<PepEntry> Current { get; set; }
            public List<PepEntry> Former { get; set; }
        }

        public class PepEntry
        {
            public string CountryIsoCode { get; set; }
            public string Segment { get; set; }
            public string Position { get; set; }
            public string DateFromIso { get; set; }
            public string DateToIso { get; set; }
            public List<string> EvidenceIds { get; set; }
        }

        public class PepByAssociationEntry
        {
            public string QrCode { get; set; }
            public string ResourceUri { get; set; }
            public string ResourceId { get; set; }
            public List<string> EvidenceIds { get; set; }
        }

        public class SanEntry
        {
            public string SanctionId { get; set; }
            public List<string> Measures { get; set; }
            public Regime Regime { get; set; }
            public List<EventInfo> Events { get; set; }
        }
        public class RelEntry
        {
            public string Category { get; set; }
            public string Subcategory { get; set; }
            public List<EventInfo> Events { get; set; }
        }

        public class RreEntry
        {
            public string Category { get; set; }
            public string Subcategory { get; set; }
            public List<EventInfo> Events { get; set; }
        }

        public class PoiEntryPosition
        {
            public string Position { get; set; }
            public string Segment { get; set; }
            public string CountryIsoCode { get; set; }
            public string DateFromIso { get; set; }
            public string DateToIso { get; set; }
        }

        public class PoiEntry
        {
            public string Category { get; set; }
            public List<string> EvidenceIds { get; set; }
            public List<PoiEntryPosition> Positions { get; set; }
        }

        public class InsEntry
        {
            public string Type { get; set; }
            public string InsolvencyIdNumber { get; set; }
            public string Solicitor { get; set; }
            public string Court { get; set; }
            public string Petitioner { get; set; }
            public string Debt { get; set; }
            public string AccountantInBankruptcyCaseNumber { get; set; }
            public string InsolvencyStartDateIso { get; set; }
            public string InsolvencyEndDateIso { get; set; }
            public string HearingDateIso { get; set; }
            public string PresentedDateOfPetitionIso { get; set; }
            public string GazetteIssueDateIso { get; set; }
            public string AwardDateIso { get; set; }
            public string FirstOrderDateIso { get; set; }
            public List<string> EvidenceIds { get; set; }
        }

        public class SoeEntry
        {
            public string Level { get; set; }
            public string Status { get; set; }
            public List<string> EvidenceIds { get; set; }
        }
    }
}
