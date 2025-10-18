using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Oss.Zakat.SSLCommerz
{

    public class SSLCommerzAuthentication
    {
        public string store_id { get; set; }
        public string store_password { get; set; }
        public string SSLCz_URL { get; set; }
        public string Submit_URL { get; set; }
        public string Validation_URL { get; set; }
        public string Checking_URL { get; set; }

        //"https://securepay.sslcommerz.com/"
        //"gwprocess/v3/api.php"
        //"validator/api/validationserverAPI.php"
        //"validator/api/merchantTransIDvalidationAPI.php"
    }
    public class SSLCommerzGetSessionProperty : SSLCommerzAuthentication
    {
        public string amount { get; set; }
        public decimal total_amount { get; set; }
        public string currency { get; set; }
        public string tran_id { get; set; }
        public int emi_option { get; set; }
        public string cus_name { get; set; }
        public string cus_email { get; set; }
        public string cus_add1 { get; set; }
        public string cus_city { get; set; }
        public string cus_postcode { get; set; }
        public string cus_country { get; set; }
        public string cus_phone { get; set; }
        public string shipping_method { get; set; }
        public int num_of_item { get; set; }
        public int product_name { get; set; }
        public int product_category { get; set; }
        public int product_profile { get; set; }
    }
    //public String MD5(String s)
    //{
    //    byte[] asciiBytes = ASCIIEncoding.ASCII.GetBytes(s);
    //    byte[] hashedBytes = System.Security.Cryptography.MD5CryptoServiceProvider.Create().ComputeHash(asciiBytes);
    //    string hashedString = BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();
    //    return hashedString;
    //}

    public class Gw
    {
        public string visa { get; set; }
        public string master { get; set; }
        public string amex { get; set; }
        public string othercards { get; set; }
        public string internetbanking { get; set; }
        public string mobilebanking { get; set; }
    }

    public class Desc
    {
        public string name { get; set; }
        public string type { get; set; }
        public string logo { get; set; }
        public string gw { get; set; }
    }

    public class SSLCommerzInitResponses
    {
        public string status { get; set; }
        public string failedreason { get; set; }
        public string sessionkey { get; set; }
        public Gw gw { get; set; }
        public string redirectGatewayURL { get; set; }
        public string redirectGatewayURLFailed { get; set; }
        public string GatewayPageURL { get; set; }
        public string storeBanner { get; set; }
        public string storeLogo { get; set; }
        public List<Desc> desc { get; set; }
        public string is_direct_pay_enable { get; set; }
    }
    public class SSLCommerzValidatorResponses
    {
        public string status { get; set; }
        public string tran_date { get; set; }
        public string tran_id { get; set; }
        public string val_id { get; set; }
        public string amount { get; set; }
        public string store_amount { get; set; }
        public string currency { get; set; }
        public string bank_tran_id { get; set; }
        public string card_type { get; set; }
        public string card_no { get; set; }
        public string card_issuer { get; set; }
        public string card_brand { get; set; }
        public string card_issuer_country { get; set; }
        public string card_issuer_country_code { get; set; }
        public string currency_type { get; set; }
        public string currency_amount { get; set; }
        public string currency_rate { get; set; }
        public string base_fair { get; set; }
        public string value_a { get; set; }
        public string value_b { get; set; }
        public string value_c { get; set; }
        public string value_d { get; set; }
        public string emi_instalment { get; set; }
        public string emi_amount { get; set; }
        public string emi_description { get; set; }
        public string emi_issuer { get; set; }
        public string account_details { get; set; }
        public string risk_title { get; set; }
        public string risk_level { get; set; }
        public string APIConnect { get; set; }
        public string validated_on { get; set; }
        public string gw_version { get; set; }
        public string token_key { get; set; }
    }
}
