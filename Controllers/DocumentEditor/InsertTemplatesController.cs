using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EJ2MVCSampleBrowser.Controllers.DocumentEditor
{
    public partial class DocumentEditorController : Controller
    {
        // GET: InsertTemplates
        public ActionResult InsertTemplates()
        {
            this.DocumentEditorViewResultHelper();
            List<object> listdata = new List<object>();
            listdata.Add(new
            {
                text = "Cover Page",
                description = "Provides the key details of the agreement.",
                id = 1,
                Category = "Drag or click the template to insert.",
                htmlAttributes = new { draggable = true }
            });
            listdata.Add(new
            {
                text = "Acceptance",
                description = "Defines the criteria for deliverable acceptance.",
                id = 2,
                Category = "Drag or click the template to insert.",
                htmlAttributes = new { draggable = true }
            });
            listdata.Add(new
            {
                text = "Confidentiality & Data Protection",
                description = "Governs confidential information, privacy, and data security requirements.",
                id = 3,
                Category = "Drag or click the template to insert.",
                htmlAttributes = new { draggable = true }
            });
            listdata.Add(new
            {
                text = "Intellectual Property",
                description = "Establishes ownership of intellectual property rights.",
                id = 4,
                Category = "Drag or click the template to insert.",
                htmlAttributes = new { draggable = true }
            });
            listdata.Add(new
            {
                text = "Warranty & Liability",
                description = "Outlines warranty obligations and liability limitations.",
                id = 5,
                Category = "Drag or click the template to insert.",
                htmlAttributes = new { draggable = true }
            });
            listdata.Add(new
            {
                text = "Service Levels",
                description = "Defines agreed service performance standards.",
                id = 6,
                Category = "Drag or click the template to insert.",
                htmlAttributes = new { draggable = true }
            });
            listdata.Add(new
            {
                text = "Change Control & Subcontracting",
                description = "Governs project changes and subcontracting arrangements.",
                id = 7,
                Category = "Drag or click the template to insert.",
                htmlAttributes = new { draggable = true }
            });
            listdata.Add(new
            {
                text = "SLA Targets",
                description = "Specifies service response and resolution commitments.",
                id = 8,
                Category = "Drag or click the template to insert.",
                htmlAttributes = new { draggable = true }
            });
            ViewData["dataSource"] = listdata;
            return View();
        }
    }
}
