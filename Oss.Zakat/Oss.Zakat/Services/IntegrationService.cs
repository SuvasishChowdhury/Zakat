using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MimeKit;
using Newtonsoft.Json;
using Oss.Zakat.Data;
using Oss.Zakat.Models;
using Oss.Zakat.Models.Entity;
using Oss.Zakat.Models.ViewModels;
using Oss.Zakat.SSLCommerz;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Oss.Zakat.Services
{
    public class IntegrationService: BaseService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly SSLCommerzAuthentication _ssl;

        protected List<String> key_list;
        protected String generated_hash;
        protected string error;

        protected string Store_ID;
        protected string Store_Pass;
        protected bool Store_Test_Mode;

        //protected string SSLCz_URL = "https://securepay.sslcommerz.com/";
        protected string SSLCz_URL = "https://sandbox.sslcommerz.com/";
        protected string Submit_URL = "gwprocess/v4/api.php";
        protected string Validation_URL = "validator/api/validationserverAPI.php";
        protected string Checking_URL = "validator/api/merchantTransIDvalidationAPI.php";

        public IntegrationService(ApplicationDbContext db,
                                    UserManager<ApplicationUser> userManager,
                                    SignInManager<ApplicationUser> signInManager,
                                    IOptions<SSLCommerzAuthentication> ssl)
        {
            _db = db;
            _userManager = userManager;
            _signInManager = signInManager;
            _ssl = ssl.Value;
        }

        public async Task<int> AccountConfirmationByEmailIntegration(string confirmationLink, string email)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Bono Chy", "developerbono@gmail.com"));
            message.To.Add(new MailboxAddress("Client Address", email));
            message.Subject = "Confirmation Email";
            message.Body = new TextPart("plain")
            {
                Text = confirmationLink
            };

            using (var client = new SmtpClient())
            {
                await client.ConnectAsync("smtp.gmail.com", 587, false).ConfigureAwait(false);
                await client.AuthenticateAsync("developerbono@gmail.com", "Zerocool").ConfigureAwait(false);
                await client.SendAsync(message).ConfigureAwait(false);
                await client.DisconnectAsync(true).ConfigureAwait(false);
            }

            return 1;

        }

        ////////////////////////////////////////////////////////////////////////
        ///
        public string InitiateTransaction(NameValueCollection PostData, bool GetGateWayList = false)
        {
            PostData.Add("store_id", _ssl.store_id);
            PostData.Add("store_passwd", _ssl.store_password);
            string response = this.SendPost(PostData);
            try
            {
                SSLCommerzInitResponses resp = JsonConvert.DeserializeObject<SSLCommerzInitResponses>(response);
                //SSLCommerzInitResponse resp = new JavaScriptSerializer().Deserialize<SSLCommerzInitResponse>(response);
                if (resp.status == "SUCCESS")
                {
                    if (GetGateWayList)
                    {
                        // We will work on it!
                    }
                    else
                    {
                        return resp.redirectGatewayURL.ToString();
                    }
                }
                else
                {
                    throw new Exception("Unable to get data from SSLCommerz. Please contact your manager!");
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message.ToString());
            }

            return response;
        }

        public string OrderValidate(string MerchantTrxID, string MerchantTrxAmount, string MerchantTrxCurrency, string val_id)
        {
            string json = string.Empty;

            string EncodedValID = val_id;
            string EncodedStoreID = _ssl.store_id;
            string EncodedStorePassword = _ssl.store_password;

            string validate_url = this.SSLCz_URL + this.Validation_URL + "?val_id=" + EncodedValID + "&store_id=" + EncodedStoreID + "&store_passwd=" + EncodedStorePassword + "&v=1&format=json";

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(validate_url);
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            Stream resStream = response.GetResponseStream();
            using (StreamReader reader = new StreamReader(resStream))
            {
                json = reader.ReadToEnd();
            }
            if (json != "")
            {
                SSLCommerzValidatorResponseVM resp = JsonConvert.DeserializeObject<SSLCommerzValidatorResponseVM>(json);

                if (resp.status == "VALID" || resp.status == "VALIDATED")
                {
                    if (MerchantTrxCurrency == "BDT")
                    {
                        if (MerchantTrxID == resp.tran_id && (Math.Abs(Convert.ToDecimal(MerchantTrxAmount) - Convert.ToDecimal(resp.amount)) < 1) && MerchantTrxCurrency == "BDT")
                        {
                            SSLCommerzValidatorResponse sslcvr = new SSLCommerzValidatorResponse
                            {
                                status = resp.status,
                                tran_date = resp.tran_date,
                                tran_id = resp.tran_id,
                                amount = resp.amount,
                                store_amount = resp.store_amount,
                                currency = resp.currency,
                                currency_type = resp.currency_type,
                                bank_tran_id = resp.bank_tran_id,
                                card_type = resp.card_type,
                                card_no = resp.card_no,
                                card_issuer = resp.card_issuer,
                                card_brand = resp.card_brand,
                                card_issuer_country = resp.card_issuer_country,
                                card_issuer_country_code = resp.card_issuer_country_code,
                                currency_amount = resp.currency_amount,
                                currency_rate = resp.currency_rate,
                                base_fair = resp.base_fair,
                                value_a = resp.value_a,
                                value_b = resp.value_b,
                                value_c = resp.value_c,
                                value_d = resp.value_d,
                                emi_instalment = resp.emi_instalment,
                                emi_amount = resp.emi_amount,
                                emi_description = resp.emi_description,
                                emi_issuer = resp.emi_issuer,
                                account_details = resp.account_details,
                                risk_title = resp.risk_title,
                                risk_level = resp.risk_level,
                                APIConnect = resp.APIConnect,
                                validated_on = resp.validated_on,
                                gw_version = resp.gw_version,
                                token_key = resp.token_key,
                                val_id = resp.val_id,
                            };
                            _db.SSLCommerzValidatorResponse.Add(sslcvr);
                            _db.SaveChanges();
                            return "Successfully Transferred";
                        }
                        else
                        {
                            return this.error = "Amount not matching";
                        }
                    }
                    else
                    {
                        if (MerchantTrxID == resp.tran_id && (Math.Abs(Convert.ToDecimal(MerchantTrxAmount) - Convert.ToDecimal(resp.currency_amount)) < 1) && MerchantTrxCurrency == resp.currency_type)
                        {
                            SSLCommerzValidatorResponse sslcvr = new SSLCommerzValidatorResponse
                            {
                                status = resp.status,
                                tran_date = resp.tran_date,
                                tran_id = resp.tran_id,
                                amount = resp.amount,
                                store_amount = resp.store_amount,
                                currency = resp.currency,
                                currency_type = resp.currency_type,
                                bank_tran_id = resp.bank_tran_id,
                                card_type = resp.card_type,
                                card_no = resp.card_no,
                                card_issuer = resp.card_issuer,
                                card_brand = resp.card_brand,
                                card_issuer_country = resp.card_issuer_country,
                                card_issuer_country_code = resp.card_issuer_country_code,
                                currency_amount = resp.currency_amount,
                                currency_rate = resp.currency_rate,
                                base_fair = resp.base_fair,
                                value_a = resp.value_a,
                                value_b = resp.value_b,
                                value_c = resp.value_c,
                                value_d = resp.value_d,
                                emi_instalment = resp.emi_instalment,
                                emi_amount = resp.emi_amount,
                                emi_description = resp.emi_description,
                                emi_issuer = resp.emi_issuer,
                                account_details = resp.account_details,
                                risk_title = resp.risk_title,
                                risk_level = resp.risk_level,
                                APIConnect = resp.APIConnect,
                                validated_on = resp.validated_on,
                                gw_version = resp.gw_version,
                                token_key = resp.token_key,
                                val_id = resp.val_id,

                            };
                            _db.SSLCommerzValidatorResponse.Add(sslcvr);
                            _db.SaveChanges();
                            return "Successfully Transferred";
                        }
                        else
                        {
                            return this.error = "Currency Amount not matching";
                        }

                    }
                }
                else
                {
                    return this.error = "This transaction is either expired or fails";
                }
            }
            else
            {
                return this.error = "Unable to get Transaction JSON status";

            }
        }

        protected void SetSSLCzTestMode(bool mode)
        {
            this.Store_Test_Mode = mode;
            if (mode)
            {
                this.Store_ID = "testbox";
                this.Store_Pass = "qwerty";
                this.SSLCz_URL = "https://sandbox.sslcommerz.com/";
            }
        }

        protected string SendPost(NameValueCollection PostData)
        {
            Console.WriteLine(this.SSLCz_URL + this.Submit_URL);
            string response = Post(this.SSLCz_URL + this.Submit_URL, PostData);
            return response;
        }
        public static string Post(string uri, NameValueCollection PostData)
        {
            byte[] response = null;
            using (WebClient client = new WebClient())
            {
                response = client.UploadValues(uri, PostData);
            }
            return System.Text.Encoding.UTF8.GetString(response);
        }
        /// <summary>
        /// SSLCommerz IPN Hash Verify method
        /// </summary>
        /// <param name="req"></param>
        /// <param name="pass"></param>
        /// <returns>Boolean - True or False</returns>
        public Boolean ipn_hash_verify(HttpRequest req)
        {

            // Check For verify_sign and verify_key parameters
            if (req.Form["verify_sign"] != "" && req.Form["verify_key"] != "")
            {
                // Get the verify key
                String verify_key = req.Form["verify_key"];
                if (verify_key != "")
                {

                    // Split key string by comma to make a list array
                    key_list = verify_key.Split(',').ToList<String>();

                    // Initiate a key value pair list array
                    List<KeyValuePair<String, String>> data_array = new List<KeyValuePair<string, string>>();

                    // Store key and value of post in a list
                    foreach (String k in key_list)
                    {
                        data_array.Add(new KeyValuePair<string, string>(k, req.Form[k]));
                    }

                    // Store Hashed Password in list
                    String hashed_pass = this.MD5(this.Store_Pass);
                    data_array.Add(new KeyValuePair<string, string>("store_passwd", hashed_pass));

                    // Sort Array
                    data_array.Sort(
                        delegate (KeyValuePair<string, string> pair1,
                        KeyValuePair<string, string> pair2)
                        {
                            return pair1.Key.CompareTo(pair2.Key);
                        }
                    );


                    // Concat and make String from array
                    String hash_string = "";
                    foreach (var kv in data_array)
                    {
                        hash_string += kv.Key + "=" + kv.Value + "&";
                    }
                    // Trim & from end of this string
                    hash_string = hash_string.TrimEnd('&');

                    // Make hash by hash_string and store
                    generated_hash = this.MD5(hash_string);

                    // Check if generated hash and verify_sign match or not
                    if (generated_hash == req.Form["verify_sign"])
                    {
                        return true; // Matched
                    }
                }

                return false;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Make PHP like MD5 Hashing
        /// </summary>
        /// <param name="s"></param>
        /// <returns>md5 Hashed String</returns>
        public String MD5(String s)
        {
            byte[] asciiBytes = ASCIIEncoding.ASCII.GetBytes(s);
            byte[] hashedBytes = System.Security.Cryptography.MD5CryptoServiceProvider.Create().ComputeHash(asciiBytes);
            string hashedString = BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();
            return hashedString;
        }
    }
}
