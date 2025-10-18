using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Oss.Zakat.Data;
using Oss.Zakat.Models;
using Oss.Zakat.Models.Entity;
using Oss.Zakat.Models.ViewModels;
using Oss.Zakat.SSLCommerz;
using Microsoft.AspNetCore.Identity;
using Oss.Zakat.Services;

namespace Oss.Zakat.Controllers
{
    //[Authorize]
    public class TransactionController : Controller
    {
        private ApplicationDbContext _db;
        private readonly SignInManager<ApplicationUser> signInManager;
        private SSLCommerzAuthentication _ssl;

        //protected List<String> key_list;
        //protected String generated_hash;
        //protected string error;

        //protected string Store_ID;
        //protected string Store_Pass;
        //protected bool Store_Test_Mode;

        //protected string SSLCz_URL = "https://securepay.sslcommerz.com/";
        //protected string SSLCz_URL = "https://sandbox.sslcommerz.com/";
        //protected string Submit_URL = "gwprocess/v3/api.php";
        //protected string Validation_URL = "validator/api/validationserverAPI.php";
        //protected string Checking_URL = "validator/api/merchantTransIDvalidationAPI.php";

        public UserManager<ApplicationUser> UserManager { get; }
        private readonly IntegrationService _integrationService;


        public TransactionController(ApplicationDbContext db, 
                                    IOptions<SSLCommerzAuthentication> ssl, 
                                    UserManager<ApplicationUser> userManager,
                                    SignInManager<ApplicationUser> signInManager)
        {
            _ssl = ssl.Value;
            _db = db;
            UserManager = userManager;
            this.signInManager = signInManager;
            _integrationService = new IntegrationService(db, userManager, signInManager, ssl);

        }
        //public TransactionController(string Store_ID, string Store_Pass, bool Store_Test_Mode = false)
        //{

        //    System.Net.ServicePointManager.SecurityProtocol = (SecurityProtocolType)0x00000C00;

        //    if (Store_ID != "" && Store_Pass != "")
        //    {
        //        this.Store_ID = Store_ID;
        //        this.Store_Pass = Store_Pass;
        //        this.SetSSLCzTestMode(Store_Test_Mode);
        //    }
        //    else
        //    {
        //        throw new Exception("Please provide Store ID and Password to initialize SSLCommerz");
        //    }
        //}

        //public string InitiateTransaction(NameValueCollection PostData, bool GetGateWayList = false)
        //{
        //    PostData.Add("store_id", _ssl.store_id);
        //    PostData.Add("store_passwd", _ssl.store_password);
        //    string response = this.SendPost(PostData);
        //    try
        //    {
        //        SSLCommerzInitResponses resp = JsonConvert.DeserializeObject<SSLCommerzInitResponses>(response);
        //        //SSLCommerzInitResponse resp = new JavaScriptSerializer().Deserialize<SSLCommerzInitResponse>(response);
        //        if (resp.status == "SUCCESS")
        //        {
        //            if (GetGateWayList)
        //            {
        //                // We will work on it!
        //            }
        //            else
        //            {
        //                return resp.redirectGatewayURL.ToString();
        //            }
        //        }
        //        else
        //        {
        //            throw new Exception("Unable to get data from SSLCommerz. Please contact your manager!");
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        throw new Exception(e.Message.ToString());
        //    }

        //    return response;
        //}
        ////public bool OrderValidate(string MerchantTrxID, string MerchantTrxAmount, string MerchantTrxCurrency, HttpRequest req)
        ////{
        ////    bool hash_verified = this.ipn_hash_verify(req);
        ////    if (hash_verified)
        ////    {

        ////        string json = string.Empty;

        ////        string EncodedValID = System.Web.HttpUtility.UrlEncode(req.Form["val_id"]);
        ////        string EncodedStoreID = System.Web.HttpUtility.UrlEncode(this.Store_ID);
        ////        string EncodedStorePassword = System.Web.HttpUtility.UrlEncode(this.Store_Pass);

        ////        string validate_url = this.SSLCz_URL + this.Validation_URL + "?val_id=" + EncodedValID + "&store_id=" + EncodedStoreID + "&store_passwd=" + EncodedStorePassword + "&v=1&format=json";

        ////        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(validate_url);
        ////        HttpWebResponse response = (HttpWebResponse)request.GetResponse();
        ////        Stream resStream = response.GetResponseStream();
        ////        using (StreamReader reader = new StreamReader(resStream))
        ////        {
        ////            json = reader.ReadToEnd();
        ////        }
        ////        if (json != "")
        ////        {
        ////            SSLCommerzValidatorResponseVM resp = JsonConvert.DeserializeObject<SSLCommerzValidatorResponseVM>(json);
        ////            //SSLCommerzValidatorResponse resp = new JavaScriptSerializer().Deserialize<SSLCommerzValidatorResponse>(json);

        ////            if (resp.status == "VALID" || resp.status == "VALIDATED")
        ////            {
        ////                if (MerchantTrxCurrency == "BDT")
        ////                {
        ////                    if (MerchantTrxID == resp.tran_id && (Math.Abs(Convert.ToDecimal(MerchantTrxAmount) - Convert.ToDecimal(resp.amount)) < 1) && MerchantTrxCurrency == "BDT")
        ////                    {
        ////                        return true;
        ////                    }
        ////                    else
        ////                    {
        ////                        this.error = "Amount not matching";
        ////                        return false;
        ////                    }
        ////                }
        ////                else
        ////                {
        ////                    if (MerchantTrxID == resp.tran_id && (Math.Abs(Convert.ToDecimal(MerchantTrxAmount) - Convert.ToDecimal(resp.currency_amount)) < 1) && MerchantTrxCurrency == resp.currency_type)
        ////                    {
        ////                        return true;
        ////                    }
        ////                    else
        ////                    {
        ////                        this.error = "Currency Amount not matching";
        ////                        return false;
        ////                    }

        ////                }
        ////            }
        ////            else
        ////            {
        ////                this.error = "This transaction is either expired or fails";
        ////                return false;
        ////            }
        ////        }
        ////        else
        ////        {
        ////            this.error = "Unable to get Transaction JSON status";
        ////            return false;

        ////        }
        ////    }
        ////    else
        ////    {
        ////        this.error = "Unable to verify hash";
        ////        return false;
        ////    }
        ////}

        //public string OrderValidate(string MerchantTrxID, string MerchantTrxAmount, string MerchantTrxCurrency, string val_id)
        //{
        //    string json = string.Empty;

        //    string EncodedValID = val_id;
        //    string EncodedStoreID = _ssl.store_id;
        //    string EncodedStorePassword = _ssl.store_password;

        //    string validate_url = this.SSLCz_URL + this.Validation_URL + "?val_id=" + EncodedValID + "&store_id=" + EncodedStoreID + "&store_passwd=" + EncodedStorePassword + "&v=1&format=json";

        //    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(validate_url);
        //    HttpWebResponse response = (HttpWebResponse)request.GetResponse();
        //    Stream resStream = response.GetResponseStream();
        //    using (StreamReader reader = new StreamReader(resStream))
        //    {
        //        json = reader.ReadToEnd();
        //    }
        //    if (json != "")
        //    {
        //        SSLCommerzValidatorResponseVM resp = JsonConvert.DeserializeObject<SSLCommerzValidatorResponseVM>(json);

        //        if (resp.status == "VALID" || resp.status == "VALIDATED")
        //        {
        //            if (MerchantTrxCurrency == "BDT")
        //            {
        //                if (MerchantTrxID == resp.tran_id && (Math.Abs(Convert.ToDecimal(MerchantTrxAmount) - Convert.ToDecimal(resp.amount)) < 1) && MerchantTrxCurrency == "BDT")
        //                {
        //                    SSLCommerzValidatorResponse sslcvr = new SSLCommerzValidatorResponse
        //                    {
        //                        status = resp.status,
        //                        tran_date = resp.tran_date,
        //                        tran_id = resp.tran_id,
        //                        amount = resp.amount,
        //                        store_amount = resp.store_amount,
        //                        currency = resp.currency,
        //                        currency_type = resp.currency_type,
        //                        bank_tran_id = resp.bank_tran_id,
        //                        card_type = resp.card_type,
        //                        card_no = resp.card_no,
        //                        card_issuer = resp.card_issuer,
        //                        card_brand = resp.card_brand,
        //                        card_issuer_country = resp.card_issuer_country,
        //                        card_issuer_country_code = resp.card_issuer_country_code,
        //                        currency_amount = resp.currency_amount,
        //                        currency_rate = resp.currency_rate,
        //                        base_fair = resp.base_fair,
        //                        value_a = resp.value_a,
        //                        value_b = resp.value_b,
        //                        value_c = resp.value_c,
        //                        value_d = resp.value_d,
        //                        emi_instalment = resp.emi_instalment,
        //                        emi_amount = resp.emi_amount,
        //                        emi_description = resp.emi_description,
        //                        emi_issuer = resp.emi_issuer,
        //                        account_details = resp.account_details,
        //                        risk_title = resp.risk_title,
        //                        risk_level = resp.risk_level,
        //                        APIConnect = resp.APIConnect,
        //                        validated_on = resp.validated_on,
        //                        gw_version = resp.gw_version,
        //                        token_key = resp.token_key,
        //                        val_id = resp.val_id,
        //                    };
        //                    _db.SSLCommerzValidatorResponse.Add(sslcvr);
        //                    _db.SaveChanges();
        //                    return "Successfully Transferred";
        //                }
        //                else
        //                {
        //                    return this.error = "Amount not matching";
        //                }
        //            }
        //            else
        //            {
        //                if (MerchantTrxID == resp.tran_id && (Math.Abs(Convert.ToDecimal(MerchantTrxAmount) - Convert.ToDecimal(resp.currency_amount)) < 1) && MerchantTrxCurrency == resp.currency_type)
        //                {
        //                    SSLCommerzValidatorResponse sslcvr = new SSLCommerzValidatorResponse
        //                    {
        //                        status = resp.status,
        //                        tran_date = resp.tran_date,
        //                        tran_id = resp.tran_id,
        //                        amount = resp.amount,
        //                        store_amount = resp.store_amount,
        //                        currency = resp.currency,
        //                        currency_type = resp.currency_type,
        //                        bank_tran_id = resp.bank_tran_id,
        //                        card_type = resp.card_type,
        //                        card_no = resp.card_no,
        //                        card_issuer = resp.card_issuer,
        //                        card_brand = resp.card_brand,
        //                        card_issuer_country = resp.card_issuer_country,
        //                        card_issuer_country_code = resp.card_issuer_country_code,
        //                        currency_amount = resp.currency_amount,
        //                        currency_rate = resp.currency_rate,
        //                        base_fair = resp.base_fair,
        //                        value_a = resp.value_a,
        //                        value_b = resp.value_b,
        //                        value_c = resp.value_c,
        //                        value_d = resp.value_d,
        //                        emi_instalment = resp.emi_instalment,
        //                        emi_amount = resp.emi_amount,
        //                        emi_description = resp.emi_description,
        //                        emi_issuer = resp.emi_issuer,
        //                        account_details = resp.account_details,
        //                        risk_title = resp.risk_title,
        //                        risk_level = resp.risk_level,
        //                        APIConnect = resp.APIConnect,
        //                        validated_on = resp.validated_on,
        //                        gw_version = resp.gw_version,
        //                        token_key = resp.token_key,
        //                        val_id = resp.val_id,                                
                                
        //                    };
        //                    _db.SSLCommerzValidatorResponse.Add(sslcvr);
        //                    _db.SaveChanges();
        //                    return "Successfully Transferred";
        //                }
        //                else
        //                {
        //                    return this.error = "Currency Amount not matching";
        //                }

        //            }
        //        }
        //        else
        //        {
        //            return this.error = "This transaction is either expired or fails";
        //        }
        //    }
        //    else
        //    {
        //        return this.error = "Unable to get Transaction JSON status";

        //    }
        //}

        //protected void SetSSLCzTestMode(bool mode)
        //{
        //    this.Store_Test_Mode = mode;
        //    if (mode)
        //    {
        //        this.Store_ID = "testbox";
        //        this.Store_Pass = "qwerty";
        //        this.SSLCz_URL = "https://sandbox.sslcommerz.com/";
        //    }
        //}

        //protected string SendPost(NameValueCollection PostData)
        //{
        //    Console.WriteLine(this.SSLCz_URL + this.Submit_URL);
        //    string response = Post(this.SSLCz_URL + this.Submit_URL, PostData);
        //    return response;
        //}
        //public static string Post(string uri, NameValueCollection PostData)
        //{
        //    byte[] response = null;
        //    using (WebClient client = new WebClient())
        //    {
        //        response = client.UploadValues(uri, PostData);
        //    }
        //    return System.Text.Encoding.UTF8.GetString(response);
        //}
        ///// <summary>
        ///// SSLCommerz IPN Hash Verify method
        ///// </summary>
        ///// <param name="req"></param>
        ///// <param name="pass"></param>
        ///// <returns>Boolean - True or False</returns>
        //public Boolean ipn_hash_verify(HttpRequest req)
        //{

        //    // Check For verify_sign and verify_key parameters
        //    if (req.Form["verify_sign"] != "" && req.Form["verify_key"] != "")
        //    {
        //        // Get the verify key
        //        String verify_key = req.Form["verify_key"];
        //        if (verify_key != "")
        //        {

        //            // Split key string by comma to make a list array
        //            key_list = verify_key.Split(',').ToList<String>();

        //            // Initiate a key value pair list array
        //            List<KeyValuePair<String, String>> data_array = new List<KeyValuePair<string, string>>();

        //            // Store key and value of post in a list
        //            foreach (String k in key_list)
        //            {
        //                data_array.Add(new KeyValuePair<string, string>(k, req.Form[k]));
        //            }

        //            // Store Hashed Password in list
        //            String hashed_pass = this.MD5(this.Store_Pass);
        //            data_array.Add(new KeyValuePair<string, string>("store_passwd", hashed_pass));

        //            // Sort Array
        //            data_array.Sort(
        //                delegate (KeyValuePair<string, string> pair1,
        //                KeyValuePair<string, string> pair2)
        //                {
        //                    return pair1.Key.CompareTo(pair2.Key);
        //                }
        //            );


        //            // Concat and make String from array
        //            String hash_string = "";
        //            foreach (var kv in data_array)
        //            {
        //                hash_string += kv.Key + "=" + kv.Value + "&";
        //            }
        //            // Trim & from end of this string
        //            hash_string = hash_string.TrimEnd('&');

        //            // Make hash by hash_string and store
        //            generated_hash = this.MD5(hash_string);

        //            // Check if generated hash and verify_sign match or not
        //            if (generated_hash == req.Form["verify_sign"])
        //            {
        //                return true; // Matched
        //            }
        //        }

        //        return false;
        //    }
        //    else
        //    {
        //        return false;
        //    }
        //}

        ///// <summary>
        ///// Make PHP like MD5 Hashing
        ///// </summary>
        ///// <param name="s"></param>
        ///// <returns>md5 Hashed String</returns>
        //public String MD5(String s)
        //{
        //    byte[] asciiBytes = ASCIIEncoding.ASCII.GetBytes(s);
        //    byte[] hashedBytes = System.Security.Cryptography.MD5CryptoServiceProvider.Create().ComputeHash(asciiBytes);
        //    string hashedString = BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();
        //    return hashedString;
        //}
        public IActionResult Index()
        {
            return View();
        }


        public IActionResult PreviousPayment()
        {
            return View(_db.Payment.Include(x => x.PaymentRecepients).Where(s=>s.IsSadka == false).AsEnumerable());
        }

        

        //[Authorize(Roles = "User")]
        public IActionResult Details(int? id)
        {
            var model = new DisburseReportVM();

            if (id == null || id <= 0) { return View(model); }
            model.SenderName = _db.Payment.Where(x => x.ID == id).Select(x => x.SenderName).FirstOrDefault();
            model.Disburses = (from DPM in _db.DisbursePaymentMapping.Where(x => x.PaymentId == id)
                               join D in _db.Disburse on DPM.DisburseId equals D.ID
                               join R in _db.Recepient on D.RecepientId equals R.ID
                               select new DisburseVM()
                               {
                                   DisburseId = D.ID,
                                   DisburseDate = D.DisburseDate,
                                   RecepientType = D.RecepientType,
                                   DisburseAmount = D.DisburseAmount,
                                   RecepientName = !string.IsNullOrEmpty(R.OrganizationName) ? R.OrganizationName : R.Name,
                                   RecepientPhone = R.Phone
                               }).ToList();

            return View(model);
        }
        public IActionResult PreviousPaymentSadka()
        {
            return View(_db.Payment.Include(x => x.PaymentRecepients).Where(s=>s.IsSadka == true).AsEnumerable());
        }
        [Authorize(Roles = "User")]
        public IActionResult DetailsSadka(int? id)
        {
            var model = new DisburseReportVM();

            if (id == null || id <= 0) { return View(model); }
            model.SenderName = _db.Payment.Where(x => x.ID == id).Select(x => x.SenderName).FirstOrDefault();
            model.Disburses = (from DPM in _db.DisbursePaymentMapping.Where(x => x.PaymentId == id)
                               join D in _db.Disburse on DPM.DisburseId equals D.ID
                               join R in _db.Recepient on D.RecepientId equals R.ID
                               select new DisburseVM()
                               {
                                   DisburseId = D.ID,
                                   DisburseDate = D.DisburseDate,
                                   RecepientType = D.RecepientType,
                                   DisburseAmount = D.DisburseAmount,
                                   RecepientName = !string.IsNullOrEmpty(R.OrganizationName) ? R.OrganizationName : R.Name,
                                   RecepientPhone = R.Phone
                               }).ToList();

            return View(model);
        }
        [AllowAnonymous]
        public async Task<IActionResult> Payment(decimal? a)
        {
            var userid = UserManager.GetUserId(HttpContext.User);
            var user = userid != null ? await UserManager.FindByIdAsync(userid) : null;
            PaymentVM model = new PaymentVM();

            model.SenderName = user != null ? user.UserName : "";
            model.SenderPhone = user != null ? user.PhoneNumber : "";
            model.SenderEmail = user != null ? user.Email : null;

            model.PaymentType = true;
            if(a != null)
            {
                model.PaymentAmount = Convert.ToDouble(a);
            }
            return View(model);
        }
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Payment(PaymentVM modelvm)
        {
            var userid = UserManager.GetUserId(HttpContext.User);
            var user = userid != null? await UserManager.FindByIdAsync(userid) : null;
            string Recepients = "";
            Payment model = new Payment();
            model.DBUser = user != null?user.UserName:modelvm.SenderName;
            model.UserID = user!=null?user.Id:"Anonymouse";
            model.SenderName = modelvm.SenderName;
            model.SenderPhone = modelvm.SenderPhone;
            model.SenderEmail = modelvm.SenderEmail ?? "annonymous@czm-zakat.org";
            model.PaymentAmount = modelvm.PaymentAmount;
            model.IsSadka = modelvm.PaymentType;
            _db.Payment.Add(model);
            if (_db.SaveChanges() > 0)
            {
                ViewBag.Message = "Successful";
                NameValueCollection PostData = new NameValueCollection();
                PostData.Add("total_amount", Convert.ToString(modelvm.PaymentAmount));
                PostData.Add("currency", model.CurrencyName!="0"?model.CurrencyName:"BDT");
                PostData.Add("tran_id", Convert.ToString(model.ID));
                PostData.Add("product_category", modelvm.PaymentType==true?"Zakat":"Sadka");
                //PostData.Add("success_url", "https://localhost:44305/Transaction/Success");
                //PostData.Add("fail_url", "https://localhost:44305/Transaction/Fail");
                //PostData.Add("cancel_url", "https://localhost:44305/Transaction/Cancel");
                PostData.Add("success_url", "http://czm-zakat.org/Transaction/Success");
                PostData.Add("fail_url", "http://czm-zakat.org/Transaction/Fail");
                PostData.Add("cancel_url", "http://czm-zakat.org/Transaction/Cancel");
                PostData.Add("emi_option", "0");
                PostData.Add("cus_name", user !=null? user.UserName: modelvm.SenderName);
                PostData.Add("cus_email", model.SenderEmail);
                PostData.Add("cus_add1", user != null? user.Address : "Anonymous");
                PostData.Add("cus_city", user != null ? user.City : "Anonymous");
                PostData.Add("cus_postcode", user != null ? user.PostCode : "Anonymous");
                PostData.Add("cus_country", user != null ? user.Country : "Anonymous");
                PostData.Add("cus_phone", user != null ? user.Address : modelvm.SenderPhone);
                PostData.Add("shipping_method", "No");
                //PostData.Add("num_of_item", (model.PaymentRecepients.Count).ToString() != null? (model.PaymentRecepients.Count).ToString() : "Anonymous");
                PostData.Add("num_of_item",  "1");
                PostData.Add("product_name", Recepients != "" ? Recepients : "Anonymous");
                PostData.Add("product_profile", "General");

                string res = _integrationService.InitiateTransaction(PostData, false);

                if (res != "")
                {
                    return Redirect(res);
                }
            }

            Payment newmodel = new Payment()
            {
                PaymentRecepients = Base.GetEnumList<EnumRecepientType>()
                .Select(x => new PaymentRecipients()
                {
                    RecepientType = (int)x.GetType().GetProperty("Value").GetValue(x, null),
                    IsRecepient = (int)x.GetType().GetProperty("Value").GetValue(x, null) == 1 ? true : false

                }).ToList()
            };


            return RedirectToAction("Payment");
        }
        //[Authorize(Roles = "User")]
        // public IActionResult PaymentNow(decimal? a) //Before
        //  public IActionResult PaymentNow(decimal? a,string Name,decimal Amount, string Email, string Mobile, bool Zakat, bool Condition)//After
        public IActionResult PaymentNow(decimal? a)//after change kazi
        {
            Payment model = new Payment()
            {
                PaymentRecepients = Base.GetEnumList<EnumRecepientType>() 
                .Select(x => new PaymentRecipients()
                {
                    RecepientType = (int)x.GetType().GetProperty("Value").GetValue(x, null),
                    IsRecepient = (int)x.GetType().GetProperty("Value").GetValue(x, null) == 1 ? true : false

                }).ToList()
            };
            model.IsSadka = false;
            model.PaymentAmount = Convert.ToDouble(a); 

            return View(model);
        }
        
        //[Authorize(Roles = "User")]
        [HttpPost]
        public async Task<IActionResult> PaymentNow(Payment model)
        {
            var userid = UserManager.GetUserId(HttpContext.User);
            var user = await UserManager.FindByIdAsync(userid);
            string Recepients = "";
            foreach(var i in model.PaymentRecepients)
            {
                if(i.IsRecepient== true)
                {
                    Recepients += i.RecepientTypeName + ", ";
                }
            }

            model.PaymentRecepients = model.PaymentRecepients
                                    .Where(x => x.IsRecepient && (EnumRecepientType)x.RecepientType == EnumRecepientType.All).Any() ?
                                    model.PaymentRecepients.Where(x => (EnumRecepientType)x.RecepientType != EnumRecepientType.All).ToList() :
                                    model.PaymentRecepients.Where(x => (EnumRecepientType)x.RecepientType != EnumRecepientType.All && x.IsRecepient).ToList();

            if (model.PaymentRecepients == null || model.PaymentRecepients.Count <= 0)
            {
                if (model.PaymentRecepients == null || model.PaymentRecepients.Count <= 0)
                {
                    ModelState.AddModelError("PaymentRecipients", "Please select atleast one Preferred Recepient");
                    model.PaymentRecepients = Base.GetEnumList<EnumRecepientType>()
                    .Select(x => new PaymentRecipients()
                    {
                        RecepientType = (int)x.GetType().GetProperty("Value").GetValue(x, null),
                        IsRecepient = (int)x.GetType().GetProperty("Value").GetValue(x, null) == 1 ? true : false

                    }).ToList();
                }

                return View("PaymentNow", model);
            }
            model.DBUser = user.UserName;
            model.UserID = user.Id;
            model.SenderName = user.UserName;
            model.SenderPhone = user.PhoneNumber;
            model.IsSadka = false;
            _db.Payment.Add(model);
            if (_db.SaveChanges() > 0)
            {
                ViewBag.Message = "Successful";
                NameValueCollection PostData = new NameValueCollection();
                PostData.Add("total_amount", Convert.ToString(model.PaymentAmount));
                PostData.Add("currency", model.CurrencyName);
                PostData.Add("tran_id", Convert.ToString(model.ID));
                PostData.Add("product_category", "Zakat");
                //PostData.Add("success_url", "https://localhost:44305/Transaction/Success");
                //PostData.Add("fail_url", "https://localhost:44305/Transaction/Fail");
                //PostData.Add("cancel_url", "https://localhost:44305/Transaction/Cancel");
                PostData.Add("success_url", "http://czm-zakat.org/Transaction/Success");
                PostData.Add("fail_url", "http://czm-zakat.org/Transaction/Fail");
                PostData.Add("cancel_url", "http://czm-zakat.org/Transaction/Cancel");
                PostData.Add("emi_option", "0");
                PostData.Add("cus_name", user.UserName);
                PostData.Add("cus_email", user.Email);
                PostData.Add("cus_add1", user.Address);
                PostData.Add("cus_city", user.City);
                PostData.Add("cus_postcode", user.PostCode);
                PostData.Add("cus_country", user.Country);
                PostData.Add("cus_phone", user.PhoneNumber);
                PostData.Add("shipping_method", "No");
                PostData.Add("num_of_item", (model.PaymentRecepients.Count).ToString());
                PostData.Add("product_name", Recepients);
                PostData.Add("product_profile", "General");

                string res = _integrationService.InitiateTransaction(PostData, false);

                if (res != "")
                {
                    return Redirect(res);
                }
            }

            Payment newmodel = new Payment()
            {
                PaymentRecepients = Base.GetEnumList<EnumRecepientType>()
                .Select(x => new PaymentRecipients()
                {
                    RecepientType = (int)x.GetType().GetProperty("Value").GetValue(x, null),
                    IsRecepient = (int)x.GetType().GetProperty("Value").GetValue(x, null) == 1 ? true : false

                }).ToList()
            };


            return RedirectToAction("PreviousPayment");
            
        }


        //[Authorize(Roles = "User")]
        public IActionResult PaymentNowSadka()
        {
            Payment model = new Payment()
            {
                PaymentRecepients = Base.GetEnumList<EnumRecepientType>()
                .Select(x => new PaymentRecipients()
                {
                    RecepientType = (int)x.GetType().GetProperty("Value").GetValue(x, null),
                    IsRecepient = (int)x.GetType().GetProperty("Value").GetValue(x, null) == 1 ? true : false

                }).ToList()
            };
            model.IsSadka = true;

            return View(model);
        }
        //[Authorize(Roles = "User")]
        [HttpPost]
        public async Task<IActionResult> PaymentNowSadka(Payment model)
        {
            model.UserID = UserManager.GetUserId(HttpContext.User);
            var user = await UserManager.FindByIdAsync(model.UserID);
            string Recepients = "";
            foreach (var i in model.PaymentRecepients)
            {
                if (i.IsRecepient == true)
                {
                    Recepients += i.RecepientTypeName + ", ";
                }
            }

            model.PaymentRecepients = model.PaymentRecepients
                .Where(x => x.IsRecepient && (EnumRecepientType)x.RecepientType == EnumRecepientType.All).Any() ?
                model.PaymentRecepients.Where(x => (EnumRecepientType)x.RecepientType != EnumRecepientType.All).ToList() :
                model.PaymentRecepients.Where(x => (EnumRecepientType)x.RecepientType != EnumRecepientType.All && x.IsRecepient).ToList();

            if (model.PaymentRecepients == null || model.PaymentRecepients.Count <= 0)
            {

                if (model.PaymentRecepients == null || model.PaymentRecepients.Count <= 0)
                {

                    ModelState.AddModelError("PaymentRecipients", "Please select atleast one Preferred Recepient");
                    model.PaymentRecepients = Base.GetEnumList<EnumRecepientType>()
                    .Select(x => new PaymentRecipients()
                    {
                        RecepientType = (int)x.GetType().GetProperty("Value").GetValue(x, null),
                        IsRecepient = (int)x.GetType().GetProperty("Value").GetValue(x, null) == 1 ? true : false

                    }).ToList();

                }

                return View("PaymentNow", model);
            }



            model.DBUser = user.UserName;
            model.UserID = user.Id;
            model.SenderName = user.UserName;
            model.SenderPhone = user.PhoneNumber;
            model.IsSadka = true;
            _db.Payment.Add(model);
            if (_db.SaveChanges() > 0)
            {
                ViewBag.Message = "Successful"; NameValueCollection PostData = new NameValueCollection();
                PostData.Add("total_amount", Convert.ToString(model.PaymentAmount));
                PostData.Add("currency", model.CurrencyName);
                PostData.Add("tran_id", Convert.ToString(model.ID));
                PostData.Add("product_category", "Zakat");
                //PostData.Add("success_url", "https://localhost:5001/Transaction/Success");
                //PostData.Add("fail_url", "https://localhost:5001/Transaction/Fail");
                //PostData.Add("cancel_url", "https://localhost:5001/Transaction/Cancel");
                PostData.Add("success_url", "http://czm-zakat.org/Transaction/Success");
                PostData.Add("fail_url", "http://czm-zakat.org/Transaction/Fail");
                PostData.Add("cancel_url", "http://czm-zakat.org/Transaction/Cancel");

                PostData.Add("emi_option", "0");
                PostData.Add("cus_name", user.UserName);
                PostData.Add("cus_email", user.Email);
                PostData.Add("cus_add1", user.Address);
                PostData.Add("cus_city", user.City);
                PostData.Add("cus_postcode", user.PostCode);
                PostData.Add("cus_country", user.Country);
                PostData.Add("cus_phone", user.PhoneNumber);
                PostData.Add("shipping_method", "No");
                PostData.Add("num_of_item", (model.PaymentRecepients.Count).ToString());
                PostData.Add("product_name", Recepients);
                PostData.Add("product_profile", "General");

                string res = _integrationService.InitiateTransaction(PostData, false);

                if (res != "")
                {
                    return Redirect(res);
                }
            }

            Payment newmodel = new Payment()
            {
                PaymentRecepients = Base.GetEnumList<EnumRecepientType>()
                .Select(x => new PaymentRecipients()
                {
                    RecepientType = (int)x.GetType().GetProperty("Value").GetValue(x, null),
                    IsRecepient = (int)x.GetType().GetProperty("Value").GetValue(x, null) == 1 ? true : false

                }).ToList()
            };


            return View("PaymentNow", newmodel);
        }


        [Authorize(Roles = "Admin")]
        public IActionResult PaymentList()
        {
            var model = new PaymentReportVM();
            model.Payments = (from P in _db.Payment.Include(x => x.PaymentRecepients)
                              select new PaymentVM()
                              {
                                  PaymentId = P.ID,
                                  SenderName = P.SenderName,
                                  SenderPhone = P.SenderPhone,
                                  PaymentDate = P.PaymentDate,
                                  Currency = P.PaymentCurrency,
                                  PaymentAmount = P.PaymentAmount,
                                  Note = P.Note,
                                  //PaymentRecepients = P.PaymentRecepients != null ? P.PaymentRecepients : new List<PaymentRecipients>(),
                                  //DisburseAmount = _db.DisbursePaymentMapping.Include(x => x.Disburse).Where(x => x.PaymentId == P.ID).Sum(x => x.Disburse.DisburseAmount)
                              }).ToList();
            return View(model);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult ReceivedAmount(int? id)
        {
            PaymentReportVM PRVM = new PaymentReportVM();
            if (id == 1)
            {
                ViewBag.Client = "Md. Mahfuzur Rahman";
            }
            else if (id == 2)
            {
                ViewBag.Client = "Md. Anisul Haque";
            }
            else if (id == 3)
            {
                ViewBag.Client = "Hazi Shafiqur Rahman";
            }
            else if (id == 4)
            {
                ViewBag.Client = "Kutub Uddin";

            }
            else
            {
                ViewBag.Client = "Org-5";
            }
            return View(PRVM);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult DisburseAmount(int? id)
        {
            var model = new DisburseReportVM();

            if (id == null || id <= 0) { return View(model); }
            model.SenderName = _db.Payment.Where(x => x.ID == id).Select(x => x.SenderName).FirstOrDefault();
            model.Disburses = (from DPM in _db.DisbursePaymentMapping.Where(x => x.PaymentId == id)
                               join D in _db.Disburse on DPM.DisburseId equals D.ID
                               join R in _db.Recepient on D.RecepientId equals R.ID
                               select new DisburseVM()
                               {
                                   DisburseId = D.ID,
                                   DisburseDate = D.DisburseDate,
                                   RecepientType = D.RecepientType,
                                   DisburseAmount = D.DisburseAmount,
                                   RecepientName = !string.IsNullOrEmpty(R.OrganizationName) ? R.OrganizationName : R.Name,
                                   RecepientPhone = R.Phone
                               }).ToList();

            return View(model);
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Disburse()
        {
            Models.Entity.Disburse model = new Models.Entity.Disburse()
            {
                RecepientList = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_db.Recepient.Select(x => new { Value = x.ID, Text = !string.IsNullOrEmpty(x.OrganizationName) ? x.OrganizationName : x.Name }).AsEnumerable(), "Value", "Text")
            };


            return base.View("Disburse", model);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Disburse(Models.Entity.Disburse model)
        {

            if (!ModelState.IsValid)
            {
                return base.View("Disburse", model);
            }
            model.DBUser = User.Identity.Name;
            model.UserID = UserManager.GetUserId(User);

            List<Disburse> enDs = new List<Disburse>();

            List<Payment> enPs = new List<Payment>();
            enPs = (from P in _db.Payment.OrderBy(x => x.DBDateTime)
                    join PR in _db.PaymentRecipients on P.ID equals PR.PaymentId
                    where PR.RecepientType == model.RecepientType
                    select new Payment()
                    {
                        ID = P.ID,
                        PaymentAmount = P.PaymentAmount,
                        DisburseAmount = _db.DisbursePaymentMapping.Include(x => x.Disburse).Where(x => x.PaymentId == P.ID).Sum(x => x.Disburse.DisburseAmount)
                    }).ToList();

            foreach (Payment oItem in enPs)
            {
                if (model.DisburseAmount <= 0) { break; }
                Disburse enD = new Disburse()
                {
                    RecepientType = model.RecepientType,
                    RecepientId = model.RecepientId,
                    DisburseAmount = model.DisburseAmount,
                    DisburseCurrencyType = model.DisburseCurrencyType,
                    Note = model.Note
                };
                enD.DisbursePaymentMappings.Add(new DisbursePaymentMapping() { PaymentId = oItem.ID });
                if (oItem.AvailableAmount <= model.DisburseAmount)
                {
                    enD.DisburseAmount = oItem.AvailableAmount;
                    model.DisburseAmount = model.DisburseAmount - oItem.AvailableAmount;
                }

                enDs.Add(enD);
            }


            _db.Disburse.AddRange(enDs);
            if (_db.SaveChanges() > 0)
            {
                
                ViewBag.Message = "Successful";
            }

            Models.Entity.Disburse newmodel = new Models.Entity.Disburse();


            return base.View("Disburse", newmodel);
        }

        [HttpGet]
        public IActionResult AvailableAmountForType(int id = 0)
        {
            var AvailableAmount = (from P in _db.Payment.OrderBy(x => x.DBDateTime)
                                   join PR in _db.PaymentRecipients on P.ID equals PR.PaymentId
                                   where PR.RecepientType == id
                                   select new Payment()
                                   {
                                       ID = P.ID,
                                       PaymentAmount = P.PaymentAmount,
                                       DisburseAmount = _db.DisbursePaymentMapping.Include(x => x.Disburse).Where(x => x.PaymentId == P.ID).Sum(x => x.Disburse.DisburseAmount)
                                   }).Sum(x => x.AvailableAmount);
            return Json(AvailableAmount);
        }
        [HttpGet]
        public IActionResult RecepientByType(int id = 0)
        {
            return Json(_db.Recepient.Where(x => x.RecepientType == id).Select(x => new { Value = x.ID, Text = !string.IsNullOrEmpty(x.OrganizationName) ? x.OrganizationName : x.Name }).AsEnumerable());
        }

        public IActionResult RecepientGroupWiseSummary(int id = 0)
        {
            var model = new DisburseReportVM();

            model.RecepientType = id == 0 ? 1 : (int)id;

            model.Disburses = (from D in _db.Disburse
                               join R in _db.Recepient on D.RecepientId equals R.ID
                               where D.RecepientType == model.RecepientType || model.RecepientType == 1
                               select new DisburseVM()
                               {
                                   DisburseId = D.ID,
                                   DisburseDate = D.DisburseDate,
                                   RecepientType = D.RecepientType,
                                   DisburseAmount = D.DisburseAmount,
                                   RecepientName = !string.IsNullOrEmpty(R.OrganizationName) ? R.OrganizationName : R.Name,
                                   RecepientPhone = R.Phone
                               }).ToList();

            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Success()
        {

            SSLCommerzValidatorResponseVM model = new SSLCommerzValidatorResponseVM();
            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        public IActionResult Success(string status, string tran_date, string tran_id, string amount, string store_amount, string currency, string bank_tran_id, string card_type, string card_issuer, string card_brand, string card_issuer_country, string card_issuer_country_code, string currency_amount,
                string currency_rate, string base_fair, string value_a, string value_b, string value_c, string value_d, string emi_instalment, string emi_amount, string emi_description, string emi_issuer, string account_details, string risk_title, string risk_level, string APIConnect, string validated_on, string gw_version, string token_key, string val_id)
        {

            SSLCommerzValidatorResponseVM model = new SSLCommerzValidatorResponseVM();
            model.Message = _integrationService.OrderValidate(tran_id, amount, currency, val_id);
            if (model.Message == "Successfully Transferred")
            {
                var info = _db.SSLCommerzValidatorResponse.Where(s => s.tran_id == tran_id && tran_date == tran_date.ToString() && s.val_id == val_id).FirstOrDefault();
                if (info != null)
                {
                    model.status = info.status;
                    model.tran_date = info.tran_date;
                    model.tran_id = info.tran_id;
                    model.amount = info.amount;
                    model.store_amount = info.store_amount;
                    model.currency = info.currency;
                    model.bank_tran_id = info.bank_tran_id;
                    model.card_no = info.card_no;
                    model.card_type = info.card_type;
                    model.card_issuer = info.card_issuer;
                    model.card_brand = info.card_brand;
                    model.card_issuer_country = info.card_issuer_country;
                    model.card_issuer_country_code = info.card_issuer_country_code;
                    model.currency_amount = info.currency_amount;
                    model.currency_rate = info.currency_rate;
                    model.base_fair = info.base_fair;
                    model.value_a = info.value_a;
                    model.value_b = info.value_b;
                    model.value_c = info.value_c;
                    model.value_d = info.value_d;
                    model.emi_instalment = info.emi_instalment;
                    model.emi_amount = info.emi_amount;
                    model.emi_description = info.emi_description;
                    model.emi_issuer = info.emi_issuer;
                    model.account_details = info.account_details;
                    model.risk_title = info.risk_title;
                    model.risk_level = info.risk_level;
                    model.APIConnect = info.APIConnect;
                    model.validated_on = info.validated_on;
                    model.gw_version = info.gw_version;
                    model.token_key = info.token_key;
                    model.val_id = info.val_id;
                };
            }
            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        public IActionResult Cancel()
        {
            SSLCommerzValidatorResponseVM model = new SSLCommerzValidatorResponseVM();
            return View(model);
        }
        [HttpPost]
        [AllowAnonymous]
        public IActionResult Cancel(string status, string tran_date, string tran_id, string amount, string store_amount, string currency, string bank_tran_id, string card_type, string card_issuer, string card_brand, string card_issuer_country, string card_issuer_country_code, string currency_amount,
                string currency_rate, string base_fair, string value_a, string value_b, string value_c, string value_d, string emi_instalment, string emi_amount, string emi_description, string emi_issuer, string account_details, string risk_title, string risk_level, string APIConnect, string validated_on, string gw_version, string token_key, string val_id)
        {

            SSLCommerzValidatorResponseVM model = new SSLCommerzValidatorResponseVM();
            model.Message = _integrationService.OrderValidate(tran_id, amount, currency, val_id);
            return View(model);
        }
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Fail()
        {

            SSLCommerzValidatorResponseVM model = new SSLCommerzValidatorResponseVM();
            
            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]

        public IActionResult Fail(string status, string tran_date, string tran_id, string amount, string store_amount, string currency, string bank_tran_id, string card_type, string card_issuer, string card_brand, string card_issuer_country, string card_issuer_country_code, string currency_amount,
                string currency_rate, string base_fair, string value_a, string value_b, string value_c, string value_d, string emi_instalment, string emi_amount, string emi_description, string emi_issuer, string account_details, string risk_title, string risk_level, string APIConnect, string validated_on, string gw_version, string token_key, string val_id)
        {

            SSLCommerzValidatorResponseVM model = new SSLCommerzValidatorResponseVM();
            model.Message = _integrationService.OrderValidate(tran_id, amount, currency, val_id);
            return View(model);
        }
    }
}