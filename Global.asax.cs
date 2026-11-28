using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Syncfusion.Licensing;
using Syncfusion.EJ2.SpellChecker;
using System.IO;
using System.Web.Hosting;
using Newtonsoft.Json;
using System.Net;
using Syncfusion.Telemetry;

namespace EJ2MVCSampleBrowser
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            Telemetry.Disable();
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            if (File.Exists(Server.MapPath("SyncfusionLicense.txt")))
            {
                string licenseKey = System.IO.File.ReadAllText(Server.MapPath("SyncfusionLicense.txt"), Encoding.UTF8).Trim();
                SyncfusionLicenseProvider.RegisterLicense(licenseKey);
                if (File.Exists(Server.MapPath("Scripts/index.js")))
                {
                    string regexPattern = "ej.base.registerLicense(.*);";
                    string jsContent = File.ReadAllText(Server.MapPath("Scripts/index.js"), Encoding.UTF8);
                    MatchCollection matchCases = Regex.Matches(jsContent, regexPattern);
                    foreach (Match matchCase in matchCases)
                    {
                        var replaceableString = matchCase.ToString();
                        jsContent = jsContent.Replace(replaceableString, "ej.base.registerLicense('" + licenseKey + "');");
                    }
                    File.WriteAllText(Server.MapPath("Scripts/index.js"), jsContent);
                }
            }
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string path = Path.Combine(baseDir, "App_Data");
            string jsonFileName = Path.Combine(path, "spellcheck.json");
            if (System.IO.File.Exists(jsonFileName))
            {
                string jsonImport = File.ReadAllText(jsonFileName);
                List<DictionaryData> spellChecks = JsonConvert.DeserializeObject<List<DictionaryData>>(jsonImport);
                List<DictionaryData> spellDictCollection = new List<DictionaryData>();
                string personalDictPath = string.Empty;

                foreach (var spellCheck in spellChecks)
                {
                    personalDictPath = Path.Combine(path, spellCheck.PersonalDictPath);
                    spellDictCollection.Add(new DictionaryData(spellCheck.LanguadeID, Path.Combine(path, spellCheck.DictionaryPath), Path.Combine(path, spellCheck.AffixPath), personalDictPath));
                }

                SpellChecker.InitializeDictionaries(spellDictCollection, personalDictPath, 2);
            }
        }
        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            if (Request.Url.AbsolutePath.Contains("/Content/") || Request.Url.AbsolutePath.Contains("/Scripts/") || Request.HttpMethod == "POST")
            {
                return;
            }

            // Check for uppercase characters
            if (Regex.IsMatch(Request.Url.ToString(), @"[A-Z]"))
            {
                var url = Request.Url.ToString().ToLower();
                Response.Clear();
                Response.Status = "301 Moved Permanently";
                Response.StatusCode = (int)HttpStatusCode.MovedPermanently;
                Response.AddHeader("Location", url);
                Response.End();
            }
        }

        protected void Application_AcquireRequestState(object sender, EventArgs e)
        {
#if RELEASE && STAGING
            HttpContext.Current.Items["BuildConfig"] = "Release";
#else
            HttpContext.Current.Items["BuildConfig"] = "Debug";
#endif
        }


    }

}
