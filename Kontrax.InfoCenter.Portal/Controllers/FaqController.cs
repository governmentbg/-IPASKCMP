using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Kontrax.InfoCenter.Portal.Models;
using Kontrax.InfoCenter.Portal.Properties;

namespace Kontrax.InfoCenter.Portal.Controllers
{
    public class FaqController : BaseController
    {

        public ActionResult Public()
        {
            return View();
        }

        public ActionResult Index()
        {
            AlreadyPopulated = false; 
            return View();
        }

        public bool AlreadyPopulated
        {
            get
            {
                return (Session["AlreadyPopulated"] == null ? false : (bool)Session["AlreadyPopulated"]);
            }
            set
            {
                Session["AlreadyPopulated"] = (bool)value;
            }

        }

        [HttpPost]
        public JsonResult GetTreeData()
        {
            if (AlreadyPopulated == false)
            {
                JsTreeModel rootNode = new JsTreeModel();
                rootNode.attr = new JsTreeAttribute();
                rootNode.data = ViewRes.Faq.Index.FAQ;
                string rootPath = Server.MapPath(Settings.Default.FAQ_Path);
                rootNode.attr.id = rootPath;
                rootNode.attr.rel = "folder";
                rootNode.attr.url = String.Empty;
                PopulateTree(rootPath, rootNode);
                AlreadyPopulated = true;
                return Json(rootNode);
            }
            else
            {
                return null;
            }
        }

        public void PopulateTree(string dir, JsTreeModel node)
        {
            if (node.children == null)
            {
                node.children = new List<JsTreeModel>();
            }
            // get the information of the directory
            DirectoryInfo directory = new DirectoryInfo(dir);
            // loop through each subdirectory
            foreach (DirectoryInfo d in directory.GetDirectories())
            {
                // create a new node
                JsTreeModel t = new JsTreeModel();
                t.attr = new JsTreeAttribute();
                t.attr.id = d.FullName;
                t.attr.rel = "folder";
                t.attr.url = string.Empty;
                t.data = d.Name.ToString();
                // populate the new node recursively
                PopulateTree(d.FullName, t);
                node.children.Add(t); // add the node to the "master" node
            }
            // lastly, loop through each file in the directory, and add these as nodes
            int physicalRootLength = Server.MapPath(Settings.Default.FAQ_Path).Length;
            foreach (FileInfo f in directory.GetFiles())
            {
                // create a new node
                JsTreeModel t = new JsTreeModel();
                t.attr = new JsTreeAttribute();
                t.attr.rel = GetFileType(f.Extension.Replace(".", ""));
                t.attr.id = f.FullName;
                if (f.Extension.Replace(".", "") == "url")
                {
                    if (f.Length < 1000)
                    {
                        string url = string.Empty;
                        try
                        {
                            url = System.IO.File.ReadAllText(f.FullName);
                        }
                        catch (Exception ex)
                        {
                            Logger.Error("Грешка при четене на файл("+ f.FullName +") в процеса на създаване на дървото за ЧЗВ.", ex);
                        }
                        t.attr.url = url;
                        t.data = f.Name.Replace(f.Extension, "");
                    }
                    else
                    {
                        Logger.Error("Ignoriran e файл(" + f.FullName + ") в процеса на създаване на дървото за ЧЗВ, поради голямо съдържание.");
                    }
                }
                else
                {
                    t.attr.url = Settings.Default.FAQ_Path.Replace("~", Request.ApplicationPath) +
                        f.FullName.Substring(physicalRootLength).Replace('\\', '/');
                    t.data = f.Name.ToString();
                }
                node.children.Add(t);
            }
        }

        public string GetFileType(string extension)
        {
            if (extension == "app" || extension == "bat" || extension == "cgi" || extension == "com" || extension == "exe" ||
                extension == "gadget" || extension == "jar" || extension == "pif" || extension == "vb" || extension == "wsf")
                return "app";
            if (extension == "xlsx" || extension == "xls")
                return "chart";
            if (extension == "asp" || extension == "cer" || extension == "csr" || extension == "css" || extension == "htm" ||
                extension == "html" || extension == "js" || extension == "jsp" || extension == "php" || extension == "rss" ||
                extension == "xhtml" || extension == "url")
                return "html";
            if (extension == "bmp" || extension == "gif" || extension == "jpg" || extension == "png" || extension == "psd" ||
                extension == "pspimage" || extension == "thm" || extension == "tif" || extension == "yuv" || extension == "ai" ||
                extension == "drw" || extension == "eps" || extension == "ps" || extension == "svg")
                return "img";
            if (extension == "aif" || extension == "iff" || extension == "m3u" || extension == "m4a" || extension == "mid" ||
                extension == "mp3" || extension == "mpa" || extension == "ra" || extension == "wav" || extension == "wma")
                return "music";
            if (extension == "docx" || extension == "doc" || extension == "rtf")
                return "doc";
            if (extension == "pdf")
                return "pdf";
            if (extension == "txt" || extension == "csv" || extension == "log")
                return "txt";
            if (extension == "3g2" || extension == "3gp" || extension == "asf" || extension == "asx" || extension == "avi" ||
                extension == "flv" || extension == "mov" || extension == "mp4" || extension == "mpg" || extension == "rm" ||
                extension == "swf" || extension == "vob" || extension == "wmv")
                return "film";


            return "file";
        }
    }
}
