using BulkUploader.Models;
using DevExpress.Data.Extensions;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace BulkUploader.Controllers
{
    public class MassUploaderController : BaseController
    {
        // =====================UploadExcel Uploader Start======== //
        [HttpGet]
        [ValidateInput(false)]
        [OverrideAuthentication]
        public ActionResult UploadExcel()
        {
            return View();
        }

        // POST
        [HttpPost]
        public ActionResult UploadExcel(
            HttpPostedFileBase KPINational,
            HttpPostedFileBase KPINational1,
            HttpPostedFileBase MISLocation,
            HttpPostedFileBase KPILocation1,
            //HttpPostedFileBase MISNational,
            HttpPostedFileBase MTDNational1,
            HttpPostedFileBase MTDNational2,
            HttpPostedFileBase MTDLocation3,
            HttpPostedFileBase MTDLocation4,
            HttpPostedFileBase LeadsCalled,
            HttpPostedFileBase EmployeeRepData,
            HttpPostedFileBase Marketing,
            HttpPostedFileBase RequisitionsTable,
            HttpPostedFileBase Wiredraw,
            HttpPostedFileBase Wirelessraw,
            HttpPostedFileBase EmployeeDetailforTime,
            HttpPostedFileBase ATTUIDDetailsMIS,
            HttpPostedFileBase TATotalHoursSummary,
            HttpPostedFileBase RepDataDayWise,
            string date,
            string IsFinal = "0"
            )
        {
            try
            {
                var files = new Dictionary<string, (HttpPostedFileBase File, string Table)>
                {
                    
                    { "KPINational", (KPINational, "Temp_Daily_MTD_KPINational") },
                    { "KPINational1", (KPINational1,"Temp_Daily_MTD_KPINational1") },
                    { "MISLocation", (MISLocation, "Temp_Daily_MTD_MISLocation") },
                    { "KPILocation1", (KPILocation1,"Temp_Daily_MTD_KPILocation") },
                    //{ "MISNational", (MISNational, "") },
                    { "MTDNational1", (MTDNational1,"Temp_Daily_MTD_MTDNational1") },
                    { "MTDNational2", (MTDNational2,"Temp_Daily_MTD_MTDNational2") },
                    { "MTDLocation3", (MTDLocation3,"Temp_Daily_MTD_MTDLocation3") },
                    { "MTDLocation4", (MTDLocation4,"Temp_Daily_MTD_MTDLocation4") },
                    { "LeadsCalled", (LeadsCalled, "Temp_Daily_others_Leadscalled") },
                    { "EmployeeRepData", (EmployeeRepData, "Temp_Daily_MTD_Repdata") },
                    { "Marketing", (Marketing, "Temp_Daily_others_Marketing") },
                    { "RequisitionsTable", (RequisitionsTable, "Temp_Daily_others_Requisitions") },
                    { "Wiredraw", (Wiredraw, "Temp_Daily_others_Wiredraw") },
                    { "Wirelessraw", (Wirelessraw, "Temp_Daily_others_Wirelessraw") },
                    { "EmployeeDetailforTime", (EmployeeDetailforTime, "Temp_Daily_MTD_EmployeeDetailforTime") },
                    { "ATTUIDDetailsMIS", (ATTUIDDetailsMIS, "Temp_Daily_others_ATTUID") },
                    { "TATotalHoursSummary", (TATotalHoursSummary, "Temp_Daily_MTD_TotalHours") },
                    { "RepDataDayWise", (RepDataDayWise, "Temp_Daily_MTD_RepdataDayWise") },
                    
                 
                };
                //var missingFiles = files.Where(f => f.Value.File == null || f.Value.File.ContentLength == 0).Select(f => f.Key).ToList();
                var uploadedFiles = new List<string>();
                var missingFiles = new List<string>();
                string res = "";
                string status = "";
                foreach (var item in files)
                {
                    var file = item.Value.File;

                    if (file != null && file.ContentLength > 0)
                    {
                        SaveFiles(file);
                        res = UploadToTable(file, item.Value.Table);
                        if(res != "1")
                        {
                            //ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key;
                            ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key +"\n" + res;
                            continue;
                        }
                        uploadedFiles.Add(item.Key);
                    }
                    else
                    {
                        missingFiles.Add(item.Key);
                    }
                }

                if (uploadedFiles.Any() && res != "" && res != null)
                {
                    ViewBag.Success = "Data Uploaded to temp table: " + string.Join(", ", uploadedFiles);
                } 

                if (missingFiles.Any())
                    ViewBag.Warning = ViewBag.Warning + "\n" + "Not Selected Files: " + string.Join(", ", missingFiles);

                if (res == "1" && !missingFiles.Any() && string.IsNullOrWhiteSpace(Convert.ToString(ViewBag.Warning)))
                {
                    status = DataStringGp.UploaderUpdateSTP(date, IsFinal);
                    if (status == "1")
                    {
                        ViewBag.Success = "Uploaded Successfully!";
                    }
                    else
                    {
                        //ViewBag.Warning = ViewBag.Warning + "\n" + "Not Uploaded Successfully ❌";
                        ViewBag.Error =  status;
                    }
                }
                else
                {
                    ViewBag.Warning = (ViewBag.Warning ?? "") + "\nAll files must be uploaded to the temp tables.";
                }

                return View("UploadExcel");

                //UploadToTable(KPILocation, "Temp_KPILocation_MTD");
                //UploadToTable(KPINational, "Temp_KPINational_MTD");
                //UploadToTable(MISLocation, "Temp_MISLocation_MTD");
                //UploadToTable(MTDLocation3, "Temp_MTDLocation3_MTD");
                //UploadToTable(MTDLocation4, "Temp_MTDLocation4_MTD");
                //UploadToTable(MTDNational1, "Temp_MTDNational1_MTD");
                //UploadToTable(MTDNational2, "Temp_MTDNational2_MTD");
                //UploadToTable(file8, "Table8");
                //UploadToTable(file9, "Table9");
                //UploadToTable(file10, "Table10");

                //ViewBag.Message = "All files uploaded successfully!";
            }
            catch (System.Exception ex)
            {
                ViewBag.Warning = ex.ToString() + "\n\n" + ex.StackTrace;
                return View("UploadExcel");
                //ViewBag.Message = "Error: " + ex.Message;
            }

            //return View("Upload");
        }
        // =====================UploadExcel Uploader End======== //

        // =====================Commission Uploader Start======== //
        [HttpGet]
        [ValidateInput(false)]
        [OverrideAuthentication]
        public ActionResult CommissionUploader()
        {
            return View();
        }

        // POST
        [HttpPost]
        public ActionResult CommissionUploader(
            HttpPostedFileBase CommissionDetails,
            HttpPostedFileBase CommissionAccessories,
            HttpPostedFileBase SMFBBDetail,
            HttpPostedFileBase SMFBBSummary,
            HttpPostedFileBase SMFDetail,
            HttpPostedFileBase SMFSummary,
            //HttpPostedFileBase ARCompensationOffset,
            //HttpPostedFileBase DemoDevices,
            //HttpPostedFileBase IntangibleSKUs,
            //HttpPostedFileBase Jline,
            //HttpPostedFileBase ManualDiscount,
            //HttpPostedFileBase Restocking,
            //HttpPostedFileBase Returns,
            //HttpPostedFileBase RLONotReceived,
            //HttpPostedFileBase SerializedSold,
            //HttpPostedFileBase Shrink1,
            //HttpPostedFileBase Shrink2,
            //HttpPostedFileBase TradeIns,
            //HttpPostedFileBase Treasury,
            //HttpPostedFileBase WirelessBillCreds,
            //HttpPostedFileBase Wiredbillcredits,
            HttpPostedFileBase ComKPINational,
            //HttpPostedFileBase InitCashFund,
            //HttpPostedFileBase RLOCondition,
            string date
            )
        {
            try
            {             
                var files = new Dictionary<string, (HttpPostedFileBase File, string Table)>
                    {
                        { "CommissionDetails", (CommissionDetails, "Temp_my_mtdommissionDetail") },
                        { "CommissionAccessories", (CommissionAccessories,"Temp_my_mtdcommissionAccessories") },
                        { "SMFBBDetail", (SMFBBDetail,"Temp_SMFBBDetail") },
                        { "SMFBBSummary", (SMFBBSummary,"Temp_SMFBBSummary") },
                        { "SMFDetail", (SMFDetail,"Temp_SMFDetail") },
                        { "SMFSummary", (SMFSummary,"Temp_SMFSummary") },
                        //{ "ARCompensationOffset", (ARCompensationOffset,"Temp_ARCompensation_Offset") },
                        //{ "DemoDevices", (DemoDevices,"temp_demodevices") },
                        //{ "IntangibleSKUs", (IntangibleSKUs,"Temp_intangible") },
                        //{ "Jline", (Jline,"temp_jline") },
                        //{ "ManualDiscount", (ManualDiscount,"temp_manualdiscounts") },
                        //{ "Restocking", (Restocking,"Temp_Restocking") },
                        //{ "Returns", (Returns,"Temp_Returns") },
                        //{ "RLONotReceived", (RLONotReceived,"Temp_RLONotRecieved") },
                        //{ "SerializedSold", (SerializedSold,"Temp_SerializedSold") },
                        //{ "Shrink1", (Shrink1,"Temp_Shrink1") },
                        //{ "Shrink2", (Shrink2,"Temp_Shrink2") },
                        //{ "TradeIns", (TradeIns,"temp_tradein") },
                        //{ "Treasury", (Treasury,"temp_treasury") },
                        //{ "WirelessBillCreds", (WirelessBillCreds,"Temp_WirelessBillCreds") },
                        //{ "Wiredbillcredits", (Wiredbillcredits,"Temp_Wiredbillcredits") },
                        { "ComKPINational", (ComKPINational,"Temp_Commission_NationalKPI") },
                        //{ "InitCashFund", (InitCashFund,"Temp_InitialCashFund") },
                        //{ "RLOCondition", (RLOCondition,"Temp_RLOcondition") },
                    };
                //var missingFiles = files.Where(f => f.Value.File == null || f.Value.File.ContentLength == 0).Select(f => f.Key).ToList();
                var uploadedFiles = new List<string>();
                var missingFiles = new List<string>();
                string res = "";
                string status = "";
                foreach (var item in files)
                {
                    var file = item.Value.File;

                    if (file != null && file.ContentLength > 0)
                    {
                        SaveFiles(file);
                        res = UploadToTable(file, item.Value.Table, false, true);
                        if (res != "1")
                        {
                            //ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key;
                            ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key + "\n" + res;
                            continue;
                        }
                        uploadedFiles.Add(item.Key);
                    }
                    else
                    {
                        missingFiles.Add(item.Key);
                    }
                }
                if (uploadedFiles.Any() && res != "" && res != null)
                {
                    ViewBag.Success = "Data Uploaded to temp table: " + string.Join(", ", uploadedFiles);
                }
                if (missingFiles.Any())
                    ViewBag.Warning = ViewBag.Warning + "\n" + "Not Selected Files: " + string.Join(", ", missingFiles);

                if (res == "1" && !missingFiles.Any() && string.IsNullOrWhiteSpace(Convert.ToString(ViewBag.Warning)))
                {
                    status = DataStringGp.CommissionUpdateSTP(date);
                    //if (status == "1" || Convert.ToInt32(status) > 0)
                    //{
                    //    ViewBag.Success = "Uploaded Successfully!";
                    //}
                    //else
                    //{
                    //    //ViewBag.Warning = ViewBag.Warning + "\n" + "Not Uploaded Successfully ❌";
                    //    ViewBag.Error = status;
                    //}
                    if (status == "1" || (int.TryParse(status, out int result) && result > 0))
                    {
                        ViewBag.Success = "Uploaded Successfully!";
                    }
                    else
                    {
                        ViewBag.Error = status;
                    }
                }
                else
                {
                    ViewBag.Warning = (ViewBag.Warning ?? "") + "\nAll files must be uploaded to the temp tables.";
                }
                return View("CommissionUploader");
            }
            catch (System.Exception ex)
            {
                ViewBag.Warning = ex.ToString() + "\n\n" + ex.StackTrace;
                return View("CommissionUploader");
            }
        }
        // =====================Commission Uploader End======== //

        // =====================Fraud Transaction Raw Uploader Start======== //
        [HttpGet]
        [ValidateInput(false)]
        public ActionResult FraudTransactionUploader()
        {
            return View();
        }
        [HttpPost]
        public ActionResult FraudTransactionUploader(HttpPostedFileBase ManualCC,HttpPostedFileBase MAPARHistoricalAnalysis, string date)
        {
            try
            {
                var files = new Dictionary<string, (HttpPostedFileBase File, string Table)>
            {

                { "ManualCC", (ManualCC,"Temp_ManualCC") },
                { "MAPARHistoricalAnalysis", (MAPARHistoricalAnalysis, "Temp_MAPARHistoricalAnalysis") },
            };
                //var missingFiles = files.Where(f => f.Value.File == null || f.Value.File.ContentLength == 0).Select(f => f.Key).ToList();
                var uploadedFiles = new List<string>();
                var missingFiles = new List<string>();
                string res = "";
                string status = "";
                foreach (var item in files)
                {
                    var file = item.Value.File;

                    if (file != null && file.ContentLength > 0)
                    {
                        SaveFiles(file);
                        res = UploadToTable(file, item.Value.Table);
                        if (res != "1")
                        {
                            //ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key;
                            ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key + "\n" + res;
                            continue;
                        }
                        uploadedFiles.Add(item.Key);
                    }
                    else
                    {
                        missingFiles.Add(item.Key);
                    }
                }
                if (uploadedFiles.Any() && res != "" && res != null)
                {
                    ViewBag.Success = "Data Uploaded to temp table: " + string.Join(", ", uploadedFiles);
                }
                if (missingFiles.Any())
                    ViewBag.Warning = ViewBag.Warning + "\n" + "Not Selected Files: " + string.Join(", ", missingFiles);

                if (res == "1" && !missingFiles.Any() && string.IsNullOrWhiteSpace(Convert.ToString(ViewBag.Warning)))
                {
                    status = DataStringGp.FraudTransactionUpdateSTP(date);
                    if (status == "1" || Convert.ToInt32(status) > 0)
                    {
                        ViewBag.Success = "Uploaded Successfully!";
                    }
                    else
                    {
                        //ViewBag.Warning = ViewBag.Warning + "\n" + "Not Uploaded Successfully ❌";
                        ViewBag.Error = status;
                    }
                }
                else
                {
                    ViewBag.Warning = (ViewBag.Warning ?? "") + "\nAll files must be uploaded to the temp tables.";
                }
                return View("FraudTransactionUploader");
            }
            catch (System.Exception ex)
            {
                ViewBag.Warning = ex.ToString() + "\n\n" + ex.StackTrace;
                return View("FraudTransactionUploader");
            }
        }
        // =====================Fraud Transaction Raw Uploader End======== //


        [HttpGet]
        [ValidateInput(false)]
        [OverrideAuthentication]
        public ActionResult MTDUploader()
        {
            return View();
        }
        [HttpPost]
        public ActionResult MTDUploader(
            HttpPostedFileBase KPINational,
            HttpPostedFileBase KPINational1,
            HttpPostedFileBase MISLocation,
            HttpPostedFileBase KPILocation1,
            HttpPostedFileBase MTDNational1,
            HttpPostedFileBase MTDNational2,
            HttpPostedFileBase MTDLocation3,
            HttpPostedFileBase MTDLocation4,
            HttpPostedFileBase MTDLocation5,
            HttpPostedFileBase EmployeeRepData,
            HttpPostedFileBase EmployeeDetailforTime,
            HttpPostedFileBase ATTUIDDetailsMIS,
            HttpPostedFileBase TATotalHoursSummary,
            HttpPostedFileBase RepDataDayWise,
            string date,
            string IsFinal = "0"
            )
        {
            try
            {
                var files = new Dictionary<string, (HttpPostedFileBase File, string Table)>
                {

                    { "KPINational", (KPINational, "Temp_Daily_MTD_KPINational") },
                    { "KPINational1", (KPINational1,"Temp_Daily_MTD_KPINational1") },
                    { "MISLocation", (MISLocation, "Temp_Daily_MTD_MISLocation") },
                    { "KPILocation1", (KPILocation1,"Temp_Daily_MTD_KPILocation") },
                    { "MTDNational1", (MTDNational1,"Temp_Daily_MTD_MTDNational1") },
                    { "MTDNational2", (MTDNational2,"Temp_Daily_MTD_MTDNational2") },
                    { "MTDLocation3", (MTDLocation3,"Temp_Daily_MTD_MTDLocation3") },
                    { "MTDLocation4", (MTDLocation4,"Temp_Daily_MTD_MTDLocation4") },
                    { "MTDLocation5", (MTDLocation5,"Temp_Daily_MTD_MTDLocation5") },
                    { "EmployeeRepData", (EmployeeRepData, "Temp_Daily_MTD_Repdata") },
                    { "EmployeeDetailforTime", (EmployeeDetailforTime, "Temp_Daily_MTD_EmployeeDetailforTime") },
                    { "ATTUIDDetailsMIS", (ATTUIDDetailsMIS, "Temp_Daily_others_ATTUID") },
                    { "TATotalHoursSummary", (TATotalHoursSummary, "Temp_Daily_MTD_TotalHours") },
                    { "RepDataDayWise", (RepDataDayWise, "Temp_Daily_MTD_RepdataDayWise") },
                };
                //var missingFiles = files.Where(f => f.Value.File == null || f.Value.File.ContentLength == 0).Select(f => f.Key).ToList();
                var uploadedFiles = new List<string>();
                var missingFiles = new List<string>();
                string res = "";
                string status = "";
                foreach (var item in files)
                {
                    var file = item.Value.File;

                    if (file != null && file.ContentLength > 0)
                    {
                        SaveFiles(file);
                        res = UploadToTable(file, item.Value.Table, true);
                        if (res != "1")
                        {
                            //ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key;
                            ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key + "\n" + res;
                            continue;
                        }
                        uploadedFiles.Add(item.Key);
                    }
                    else
                    {
                        missingFiles.Add(item.Key);
                    }                                                                                
                }

                if (uploadedFiles.Any() && res != "" && res != null)
                {
                    ViewBag.Success = "Data Uploaded to temp table: " + string.Join(", ", uploadedFiles);
                }

                //if (missingFiles.Any())
                //    ViewBag.Warning = ViewBag.Warning + "\n" + "Not Selected Files: " + string.Join(", ", missingFiles);

                if(missingFiles.Contains("RepDataDayWise") && missingFiles.Contains("EmployeeRepData"))
                {
                    var executeRepDataSts = DataStringGp.ExecuteRepDataSTP();
                }

                var filesToWarn = missingFiles.Where(file => file != "RepDataDayWise" && file != "EmployeeRepData").ToList();
                if (filesToWarn.Any())
                {
                    ViewBag.Warning = ViewBag.Warning + "\n" + "Not Selected Files: " + string.Join(", ", filesToWarn);
                }


                if (res == "1" && !filesToWarn.Any() && string.IsNullOrWhiteSpace(Convert.ToString(ViewBag.Warning)))
                {
                    status = DataStringGp.MTDUploaderUpdateSTP(date, IsFinal);
                    if (status == "1")
                    {
                        ViewBag.Success = "Uploaded Successfully!";
                    }
                    else
                    {
                        //ViewBag.Warning = ViewBag.Warning + "\n" + "Not Uploaded Successfully ❌";
                        ViewBag.Error = status;
                    }
                } else {
                    ViewBag.Warning = (ViewBag.Warning ?? "") + "\nAll files must be uploaded to the temp tables.";
                }

                return View("MTDUploader");
            }
            catch (System.Exception ex)
            {
                ViewBag.Warning = ex.ToString() + "\n\n" + ex.StackTrace;
                return View("MTDUploader");
                //ViewBag.Message = "Error: " + ex.Message;
            }
        }


        [HttpGet]
        [ValidateInput(false)]
        [OverrideAuthentication]
        public ActionResult DailyUploader()
        {
            return View();
        }
        [HttpPost]
        public ActionResult DailyUploader(
            HttpPostedFileBase LeadsCalled,
            HttpPostedFileBase Marketing,
            HttpPostedFileBase RequisitionsTable,
            //HttpPostedFileBase Wiredraw,
            //HttpPostedFileBase Wirelessraw,
            //HttpPostedFileBase WirelessActivity,
            HttpPostedFileBase ChangeOrderInformation,
            //HttpPostedFileBase DTSAllInformation,
            string date
            )
        {
            try
            {
                var files = new Dictionary<string, (HttpPostedFileBase File, string Table)>
                {

            
                    { "LeadsCalled", (LeadsCalled, "Temp_Daily_others_Leadscalled") },
                    { "Marketing", (Marketing, "Temp_Daily_others_Marketing") },
                    { "RequisitionsTable", (RequisitionsTable, "Temp_Daily_others_Requisitions") },
                    //{ "Wiredraw", (Wiredraw, "Temp_Daily_others_Wiredraw") },
                    //{ "Wirelessraw", (Wirelessraw, "Temp_Daily_others_Wirelessraw") },
                    //{ "WirelessActivity", (WirelessActivity, "Temp_Wirelessactivity") },
                    { "ChangeOrderInformation", (ChangeOrderInformation, "Temp_ChangeOrderInformation") },
                    //{ "DTSAllInformation", (DTSAllInformation, "Temp_DTSAllInformation") },
                };
                //var missingFiles = files.Where(f => f.Value.File == null || f.Value.File.ContentLength == 0).Select(f => f.Key).ToList();
                var uploadedFiles = new List<string>();
                var missingFiles = new List<string>();
                string res = "";
                string status = "";
                foreach (var item in files)
                {
                    var file = item.Value.File;

                    if (file != null && file.ContentLength > 0)
                    {
                        SaveFiles(file);
                        res = UploadToTable(file, item.Value.Table);
                        if (res != "1")
                        {
                            ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key + "\n" + res;
                            continue;
                        }
                        uploadedFiles.Add(item.Key);
                    }
                    else
                    {
                        missingFiles.Add(item.Key);
                    }
                }

                if (uploadedFiles.Any() && res != "" && res != null)
                {
                    ViewBag.Success = "Data Uploaded to temp table: " + string.Join(", ", uploadedFiles);
                }

                if (missingFiles.Any())
                    ViewBag.Warning = ViewBag.Warning + "\n" + "Not Selected Files: " + string.Join(", ", missingFiles);

                if (res == "1" && !missingFiles.Any() && string.IsNullOrWhiteSpace(Convert.ToString(ViewBag.Warning)))
                {
                    status = DataStringGp.DailyUploaderUpdateSTP(date);
                    if (status == "1" || Convert.ToInt32(status) > 0)
                    {
                        ViewBag.Success = "Uploaded Successfully!";
                    }
                    else
                    {
                        //ViewBag.Warning = ViewBag.Warning + "\n" + "Not Uploaded Successfully ❌";
                        ViewBag.Error = status;
                    }
                }
                else
                {
                    ViewBag.Warning = (ViewBag.Warning ?? "") + "\nAll files must be uploaded to the temp tables.";
                }

                return View("DailyUploader");
            }
            catch (System.Exception ex)
            {
                ViewBag.Warning = ex.ToString() + "\n\n" + ex.StackTrace;
                return View("DailyUploader");
                //ViewBag.Message = "Error: " + ex.Message;
            }
        }


        [HttpGet]
        [ValidateInput(false)]
        [OverrideAuthentication]
        public ActionResult WireDrawUploader()
        {
            return View();
        }
        [HttpPost]
        public ActionResult WireDrawUploader(
            HttpPostedFileBase Wiredraw,
            string date
            )
        {
            try
            {
                var files = new Dictionary<string, (HttpPostedFileBase File, string Table)>
                {
                    { "Wiredraw", (Wiredraw, "Temp_Daily_others_Wiredraw") },
                };
                //var missingFiles = files.Where(f => f.Value.File == null || f.Value.File.ContentLength == 0).Select(f => f.Key).ToList();
                var uploadedFiles = new List<string>();
                var missingFiles = new List<string>();
                string res = "";
                string status = "";
                int rowCount = 0;
                foreach (var item in files)
                {
                    var file = item.Value.File;
                    if (file != null && file.ContentLength > 0)
                    {
                        using (var package = new ExcelPackage(file.InputStream))
                        {
                            var worksheet = package.Workbook.Worksheets[1];
                            rowCount = worksheet.Dimension?.Rows ?? 0;
                            // Exclude the header row
                            rowCount = Math.Max(0, rowCount - 1);
                        }
                        file.InputStream.Position = 0;

                        SaveFiles(file);
                        res = UploadToTable(file, item.Value.Table);
                        if (res != "1")
                        {
                            ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key + "\n" + res;
                            continue;
                        }
                        uploadedFiles.Add(item.Key);
                    }
                    else
                    {
                        missingFiles.Add(item.Key);
                    }
                }

                if (uploadedFiles.Any() && res != "" && res != null)
                {
                    ViewBag.Success = "Data Uploaded to temp table: " + string.Join(", ", uploadedFiles);
                }

                if (missingFiles.Any())
                    ViewBag.Warning = ViewBag.Warning + "\n" + "Not Selected Files: " + string.Join(", ", missingFiles);


                if (res == "1" && !missingFiles.Any() && string.IsNullOrWhiteSpace(Convert.ToString(ViewBag.Warning)))
                {
                    status = DataStringGp.WiredrawUpdateSTP(date);
                    
                    if (int.TryParse(status, out int result) && result > 0)
                    {
                        //ViewBag.Success = status + " Records Uploaded Successfully!";
                        if (rowCount == Convert.ToInt32(status))
                        {
                            ViewBag.Success = "All records uploaded successfully.";
                        }
                        else if (rowCount != Convert.ToInt32(status))
                        {
                            ViewBag.Success = "Excel records: " + rowCount + ", Uploaded records: " + status;
                        }
                    }
                    else
                    {
                        ViewBag.Error = status;
                    }
                }
                else
                {
                    ViewBag.Warning = (ViewBag.Warning ?? "") + "\nAll files must be uploaded to the temp tables.";
                }

                return View("WireDrawUploader");
            }
            catch (System.Exception ex)
            {
                ViewBag.Warning = ex.ToString() + "\n\n" + ex.StackTrace;
                return View("WireDrawUploader");
                //ViewBag.Message = "Error: " + ex.Message;
            }
        }

        [HttpGet]
        [ValidateInput(false)]
        [OverrideAuthentication]
        public ActionResult WirelessrawUploader()
        {
            return View();
        }
        [HttpPost]
        public ActionResult WirelessrawUploader(
            HttpPostedFileBase Wirelessraw,
            string date
            )
        {
            try
            {
                var files = new Dictionary<string, (HttpPostedFileBase File, string Table)>
                {
                    { "Wirelessraw", (Wirelessraw, "Temp_Daily_others_Wirelessraw") },
                };
                //var missingFiles = files.Where(f => f.Value.File == null || f.Value.File.ContentLength == 0).Select(f => f.Key).ToList();
                var uploadedFiles = new List<string>();
                var missingFiles = new List<string>();
                string res = "";
                string status = "";
                int rowCount = 0;
                foreach (var item in files)
                {
                    var file = item.Value.File;

                    if (file != null && file.ContentLength > 0)
                    {
                        using(var package = new ExcelPackage(file.InputStream))
    {
                            var worksheet = package.Workbook.Worksheets[1];
                            rowCount = worksheet.Dimension?.Rows ?? 0;
                            // Exclude the header row
                            rowCount = Math.Max(0, rowCount - 1);
                        }
                        file.InputStream.Position = 0;

                        SaveFiles(file);
                        res = UploadToTable(file, item.Value.Table);
                        if (res != "1")
                        {
                            ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key + "\n" + res;
                            continue;
                        }
                        uploadedFiles.Add(item.Key);
                    }
                    else
                    {
                        missingFiles.Add(item.Key);
                    }
                }

                if (uploadedFiles.Any() && res != "" && res != null)
                {
                    ViewBag.Success = "Data Uploaded to temp table: " + string.Join(", ", uploadedFiles);
                }

                if (missingFiles.Any())
                    ViewBag.Warning = ViewBag.Warning + "\n" + "Not Selected Files: " + string.Join(", ", missingFiles);

                if (res == "1" && !missingFiles.Any() && string.IsNullOrWhiteSpace(Convert.ToString(ViewBag.Warning)))
                {
                    status = DataStringGp.WirelessRawUpdateSTP(date);
                    if (int.TryParse(status, out int result) && result > 0)
                    {
                        //ViewBag.Success = status + " Records Uploaded Successfully!";
                        if (rowCount == Convert.ToInt32(status))
                        {
                            ViewBag.Success = "All records uploaded successfully.";
                        }
                        else if (rowCount != Convert.ToInt32(status))
                        {
                            ViewBag.Success = "Excel records: " + rowCount + ", Uploaded records: " + status;
                        }
                    }
                    else
                    {
                        ViewBag.Error = status;
                    }
                    //if (status == "1" || Convert.ToInt32(status) > 0)
                    //{
                    //    ViewBag.Success = "Uploaded Successfully!";
                    //}
                    //else
                    //{
                    //    //ViewBag.Warning = ViewBag.Warning + "\n" + "Not Uploaded Successfully ❌";
                    //    ViewBag.Error = status;
                    //}
                }
                else
                {
                    ViewBag.Warning = (ViewBag.Warning ?? "") + "\nAll files must be uploaded to the temp tables.";
                }

                return View("WirelessrawUploader");
            }
            catch (System.Exception ex)
            {
                ViewBag.Warning = ex.ToString() + "\n\n" + ex.StackTrace;
                return View("WirelessrawUploader");
                //ViewBag.Message = "Error: " + ex.Message;
            }
        }

        [HttpGet]
        [ValidateInput(false)]
        [OverrideAuthentication]
        public ActionResult WirelessActivityUploader()
        {
            return View();
        }
        [HttpPost]
        public ActionResult WirelessActivityUploader(
            HttpPostedFileBase WirelessActivity,
            string date
            )
        {
            try
            {
                var files = new Dictionary<string, (HttpPostedFileBase File, string Table)>
                {
                    { "WirelessActivity", (WirelessActivity, "Temp_Wirelessactivity") },
                };
                //var missingFiles = files.Where(f => f.Value.File == null || f.Value.File.ContentLength == 0).Select(f => f.Key).ToList();
                var uploadedFiles = new List<string>();
                var missingFiles = new List<string>();
                string res = "";
                string status = "";
                int rowCount = 0;
                foreach (var item in files)
                {
                    var file = item.Value.File;

                    if (file != null && file.ContentLength > 0)
                    {
                        using (var package = new ExcelPackage(file.InputStream))
                        {
                            var worksheet = package.Workbook.Worksheets[1];
                            rowCount = worksheet.Dimension?.Rows ?? 0;
                            // Exclude the header row
                            rowCount = Math.Max(0, rowCount - 1);
                        }
                        file.InputStream.Position = 0;

                        SaveFiles(file);
                        res = UploadToTable(file, item.Value.Table);
                        if (res != "1")
                        {
                            ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key + "\n" + res;
                            continue;
                        }
                        uploadedFiles.Add(item.Key);
                    }
                    else
                    {
                        missingFiles.Add(item.Key);
                    }
                }

                if (uploadedFiles.Any() && res != "" && res != null)
                {
                    ViewBag.Success = "Data Uploaded to temp table: " + string.Join(", ", uploadedFiles);
                }

                if (missingFiles.Any())
                    ViewBag.Warning = ViewBag.Warning + "\n" + "Not Selected Files: " + string.Join(", ", missingFiles);

                if (res == "1" && !missingFiles.Any() && string.IsNullOrWhiteSpace(Convert.ToString(ViewBag.Warning)))
                {
                    status = DataStringGp.WirelessActivityUpdateSTP(date);
                    //if (status == "1" || Convert.ToInt32(status) > 0)
                    //{
                    //    ViewBag.Success = "Uploaded Successfully!";
                    //}
                    //else
                    //{
                    //    //ViewBag.Warning = ViewBag.Warning + "\n" + "Not Uploaded Successfully ❌";
                    //    ViewBag.Error = status;
                    //}
                    if (int.TryParse(status, out int result) && result > 0)
                    {
                        //ViewBag.Success = status + " Records Uploaded Successfully!";
                        if (rowCount == Convert.ToInt32(status))
                        {
                            ViewBag.Success = "All records uploaded successfully.";
                        }
                        else if (rowCount != Convert.ToInt32(status))
                        {
                            ViewBag.Success = "Excel records: " + rowCount + ", Uploaded records: " + status;
                        }
                    }
                    else
                    {
                        ViewBag.Error = status;
                    }
                }
                else
                {
                    ViewBag.Warning = (ViewBag.Warning ?? "") + "\nAll files must be uploaded to the temp tables.";
                }

                return View("WirelessActivityUploader");
            }
            catch (System.Exception ex)
            {
                ViewBag.Warning = ex.ToString() + "\n\n" + ex.StackTrace;
                return View("WirelessActivityUploader");
                //ViewBag.Message = "Error: " + ex.Message;
            }
        }

        [HttpGet]
        [ValidateInput(false)]
        [OverrideAuthentication]
        public ActionResult EdftUploader()
        {
            return View();
        }
        [HttpPost]
        public ActionResult EdftUploader(HttpPostedFileBase EmployeeDetailForTime,string date)
        {
            try
            {
                var files = new Dictionary<string, (HttpPostedFileBase File, string Table)>
                {
                    { "EmployeeDetailForTime", (EmployeeDetailForTime,"Temp_Daily_MTD_EmployeeDetailforTimeNew") }
                };
                //var missingFiles = files.Where(f => f.Value.File == null || f.Value.File.ContentLength == 0).Select(f => f.Key).ToList();
                var uploadedFiles = new List<string>();
                var missingFiles = new List<string>();
                string res = "";
                string status = "";
                foreach (var item in files)
                {
                    var file = item.Value.File;

                    if (file != null && file.ContentLength > 0)
                    {
                        SaveFiles(file);
                        res = UploadToTable(file, item.Value.Table);
                        if (res != "1")
                        {
                            //ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key;
                            ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key + "\n" + res;
                            continue;
                        }
                        uploadedFiles.Add(item.Key);
                    }
                    else
                    {
                        missingFiles.Add(item.Key);
                    }
                }
                if (uploadedFiles.Any() && res != "" && res != null)
                {
                    ViewBag.Success = "Data Uploaded to temp table: " + string.Join(", ", uploadedFiles);
                }
                if (missingFiles.Any())
                    ViewBag.Warning = ViewBag.Warning + "\n" + "Not Selected Files: " + string.Join(", ", missingFiles);

                if (res == "1" && !missingFiles.Any() && string.IsNullOrWhiteSpace(Convert.ToString(ViewBag.Warning)))
                {
                    status = DataStringGp.EdftUpdateSTP(date);
                    if (status == "1" || (int.TryParse(status, out int result) && result > 0))
                    {
                        ViewBag.Success = "Uploaded Successfully!";
                    }
                    else
                    {
                        //ViewBag.Warning = ViewBag.Warning + "\n" + "Not Uploaded Successfully ❌";
                        ViewBag.Error = status;
                    }
                }
                else
                {
                    ViewBag.Warning = (ViewBag.Warning ?? "") + "\nAll files must be uploaded to the temp tables.";
                }
                return View("EdftUploader");
            }
            catch (System.Exception ex)
            {
                ViewBag.Warning = ex.ToString() + "\n\n" + ex.StackTrace;
                return View("EdftUploader");
            }
        }

        [HttpGet]
        [ValidateInput(false)]
        public ActionResult VABTargetUploader()
        {
            return View();
        }
        [HttpPost]
        public ActionResult VABTargetUploader(HttpPostedFileBase Targets, HttpPostedFileBase Tiers, string date)
        {
            try
            {
                var files = new Dictionary<string, (HttpPostedFileBase File, string Table)>
                {
                    { "Targets", (Targets,"Temp_targets") },
                    { "Tiers", (Tiers, "Temp_tiers") },
                };
                //var missingFiles = files.Where(f => f.Value.File == null || f.Value.File.ContentLength == 0).Select(f => f.Key).ToList();
                var uploadedFiles = new List<string>();
                var missingFiles = new List<string>();
                string res = "";
                string status = "";
                foreach (var item in files)
                {
                    var file = item.Value.File;

                    if (file != null && file.ContentLength > 0)
                    {
                        SaveFiles(file);
                        res = UploadToTable(file, item.Value.Table);
                        if (res != "1")
                        {
                            //ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key;
                            ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key + "\n" + res;
                            continue;
                        }
                        uploadedFiles.Add(item.Key);
                    }
                    else
                    {
                        missingFiles.Add(item.Key);
                    }
                }
                if (uploadedFiles.Any() && res != "" && res != null)
                {
                    ViewBag.Success = "Data Uploaded to temp table: " + string.Join(", ", uploadedFiles);
                }
                if (missingFiles.Any())
                    ViewBag.Warning = ViewBag.Warning + "\n" + "Not Selected Files: " + string.Join(", ", missingFiles);

                if (res == "1" && !missingFiles.Any() && string.IsNullOrWhiteSpace(Convert.ToString(ViewBag.Warning)))
                {
                    status = DataStringGp.VABTargetUpdateSTP(date);
                    if (status == "1" || (int.TryParse(status, out int result) && result > 0))
                    {
                        ViewBag.Success = "Uploaded Successfully!";
                    }
                    else
                    {
                        //ViewBag.Warning = ViewBag.Warning + "\n" + "Not Uploaded Successfully ❌";
                        ViewBag.Error = status;
                    }
                }
                else
                {
                    ViewBag.Warning = (ViewBag.Warning ?? "") + "\nAll files must be uploaded to the temp tables.";
                }
                return View("VABTargetUploader");
            }
            catch (System.Exception ex)
            {
                ViewBag.Warning = ex.ToString() + "\n\n" + ex.StackTrace;
                return View("VABTargetUploader");
            }
        }


        [HttpGet]
        [ValidateInput(false)]
        public ActionResult CommissionPayOutUploader()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CommissionPayOutUploader(HttpPostedFileBase QuantumFiber, HttpPostedFileBase AuthorizedRetailPremium, HttpPostedFileBase CommissionDeduction, HttpPostedFileBase EmployeeEarnings, HttpPostedFileBase EmployeeKPI, string date)
        {
            try
            {
                var files = new Dictionary<string, (HttpPostedFileBase File, string Table)>
                {
                    { "QuantumFiber", (QuantumFiber,"Temp_QuantumFiber") },
                    { "AuthorizedRetailPremium", (AuthorizedRetailPremium, "Temp_AuthorizedRetailPremium") },
                    { "CommissionDeduction", (CommissionDeduction, "Temp_CommissionDeduction") },
                    { "EmployeeEarnings", (EmployeeEarnings, "Temp_EmployeeEarnings") },
                    { "EmployeeKPI", (EmployeeKPI, "Temp_EmployeeKPI") },
                };
                //var missingFiles = files.Where(f => f.Value.File == null || f.Value.File.ContentLength == 0).Select(f => f.Key).ToList();
                var uploadedFiles = new List<string>();
                var missingFiles = new List<string>();
                string res = "";
                string status = "";
                foreach (var item in files)
                {
                    var file = item.Value.File;

                    if (file != null && file.ContentLength > 0)
                    {
                        SaveFiles(file);
                        res = UploadToTable(file, item.Value.Table);
                        if (res != "1")
                        {
                            //ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key;
                            ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key + "\n" + res;
                            continue;
                        }
                        uploadedFiles.Add(item.Key);
                    }
                    else
                    {
                        missingFiles.Add(item.Key);
                    }
                }
                if (uploadedFiles.Any() && res != "" && res != null)
                {
                    ViewBag.Success = "Data Uploaded to temp table: " + string.Join(", ", uploadedFiles);
                }
                if (missingFiles.Any())
                    ViewBag.Warning = ViewBag.Warning + "\n" + "Not Selected Files: " + string.Join(", ", missingFiles);

                if (res == "1" && !missingFiles.Any() && string.IsNullOrWhiteSpace(Convert.ToString(ViewBag.Warning)))
                {
                    status = DataStringGp.QuantumUpdateSTP(date);
                    if (status == "1" || (int.TryParse(status, out int result) && result > 0))
                    {
                        ViewBag.Success = "Uploaded Successfully!";
                    }
                    else
                    {
                        //ViewBag.Warning = ViewBag.Warning + "\n" + "Not Uploaded Successfully ❌";
                        ViewBag.Error = status;
                    }
                }
                else
                {
                    ViewBag.Warning = (ViewBag.Warning ?? "") + "\nAll files must be uploaded to the temp tables.";
                }
                return View("CommissionPayOutUploader");
            }
            catch (System.Exception ex)
            {
                ViewBag.Warning = ex.ToString() + "\n\n" + ex.StackTrace;
                return View("CommissionPayOutUploader");
            }
        }

        [HttpGet]
        [ValidateInput(false)]
        public ActionResult RetailUploader()
        {
            return View();
        }
        [HttpPost]
        public ActionResult RetailUploader(HttpPostedFileBase RetailNext, string date)
        {
            try
            {
                var files = new Dictionary<string, (HttpPostedFileBase File, string Table)>
        {
            { "RetailNext", (RetailNext, "Temp_RetailNext") },
        };
                //var missingFiles = files.Where(f => f.Value.File == null || f.Value.File.ContentLength == 0).Select(f => f.Key).ToList();
                var uploadedFiles = new List<string>();
                var missingFiles = new List<string>();
                string res = "";
                string status = "";
                foreach (var item in files)
                {
                    var file = item.Value.File;

                    if (file != null && file.ContentLength > 0)
                    {
                        SaveFiles(file);
                        res = UploadToTable(file, item.Value.Table);
                        if (res != "1")
                        {
                            //ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key;
                            ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key + "\n" + res;
                            continue;
                        }
                        uploadedFiles.Add(item.Key);
                    }
                    else
                    {
                        missingFiles.Add(item.Key);
                    }
                }
                if (uploadedFiles.Any() && res != "" && res != null)
                {
                    ViewBag.Success = "Data Uploaded to temp table: " + string.Join(", ", uploadedFiles);
                }
                if (missingFiles.Any())
                    ViewBag.Warning = ViewBag.Warning + "\n" + "Not Selected Files: " + string.Join(", ", missingFiles);

                if (res == "1" && !missingFiles.Any() && string.IsNullOrWhiteSpace(Convert.ToString(ViewBag.Warning)))
                {
                    status = DataStringGp.RetailUpdateSTP(date);
                    if (status == "1" || (int.TryParse(status, out int result) && result > 0))
                    {
                        ViewBag.Success = "Uploaded Successfully!";
                    }
                    else
                    {
                        //ViewBag.Warning = ViewBag.Warning + "\n" + "Not Uploaded Successfully ❌";
                        ViewBag.Error = status;
                    }
                }
                else
                {
                    ViewBag.Warning = (ViewBag.Warning ?? "") + "\nAll files must be uploaded to the temp tables.";
                }
                return View("RetailUploader");
            }
            catch (System.Exception ex)
            {
                ViewBag.Warning = ex.ToString() + "\n\n" + ex.StackTrace;
                return View("RetailUploader");
            }
        }


        [HttpGet]
        [ValidateInput(false)]
        [OverrideAuthentication]
        public ActionResult WeeklyOffsetUploader()
        {
            return View();
        }

        // POST
        [HttpPost]
        public ActionResult WeeklyOffsetUploader(
            HttpPostedFileBase Discounts,
            HttpPostedFileBase IntangibleReturns,
            HttpPostedFileBase JLines,
            HttpPostedFileBase RestockingFees,
            HttpPostedFileBase Return,
            HttpPostedFileBase TradeIn,
            HttpPostedFileBase WirelessBillCredits,
            string date
            )
        {
            try
            {
                var files = new Dictionary<string, (HttpPostedFileBase File, string Table)>
            {
                { "Discounts", (Discounts,"Temp_Discounts_Weekly") },
                { "IntangibleReturns", (IntangibleReturns,"Temp_IntangibleReturns_Weekly") },
                { "JLines", (JLines,"Temp_Jlines_Weekly") },
                { "RestockingFees", (RestockingFees,"Temp_Restocking_Weekly") },
                { "Return", (Return,"Temp_Returns_Weekly") },
                { "TradeIn", (TradeIn,"Temp_TradeIn_Weekly") },
                { "WirelessBillCredits", (WirelessBillCredits,"Temp_WirelessbillCredit_Weekly") },
            };
                //var missingFiles = files.Where(f => f.Value.File == null || f.Value.File.ContentLength == 0).Select(f => f.Key).ToList();
                var uploadedFiles = new List<string>();
                var missingFiles = new List<string>();
                string res = "";
                string status = "";
                foreach (var item in files)
                {
                    var file = item.Value.File;

                    if (file != null && file.ContentLength > 0)
                    {
                        SaveFiles(file);
                        res = UploadToTable(file, item.Value.Table, false, true);
                        if (res != "1")
                        {
                            //ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key;
                            ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key + "\n" + res;
                            continue;
                        }
                        uploadedFiles.Add(item.Key);
                    }
                    else
                    {
                        missingFiles.Add(item.Key);
                    }
                }
                if (uploadedFiles.Any() && res != "" && res != null)
                {
                    ViewBag.Success = "Data Uploaded to temp table: " + string.Join(", ", uploadedFiles);
                }
                if (missingFiles.Any())
                    ViewBag.Warning = ViewBag.Warning + "\n" + "Not Selected Files: " + string.Join(", ", missingFiles);

                if (res == "1" && !missingFiles.Any() && string.IsNullOrWhiteSpace(Convert.ToString(ViewBag.Warning)))
                {
                    status = DataStringGp.WeeklyOffsetUpdateSTP(date);
                    if (status == "1" || (int.TryParse(status, out int result) && result > 0))
                    {
                        ViewBag.Success = "All files uploaded successfully!";
                    }
                    else
                    {
                        ViewBag.Error = status;
                    }
                }
                else
                {
                    ViewBag.Warning = (ViewBag.Warning ?? "") + "\nAll files must be uploaded to the temp tables.";
                }
                return View("WeeklyOffsetUploader");
            }
            catch (System.Exception ex)
            {
                ViewBag.Warning = ex.ToString() + "\n\n" + ex.StackTrace;
                return View("WeeklyOffsetUploader");
            }
        }
        // =====================Weekly Offset Uploader End======== //

        [HttpGet]
        [ValidateInput(false)]
        public ActionResult ExpectedCommissionUploader()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ExpectedCommissionUploader(HttpPostedFileBase MonthlyTransaction, HttpPostedFileBase ARCompensationOffset, HttpPostedFileBase CommissionKPINational, string date)
        {
            try
            {
                var files = new Dictionary<string, (HttpPostedFileBase File, string Table)>
                {
                    { "MonthlyTransaction", (MonthlyTransaction,"Temp_ChargebackRaw") },
                    { "ARCompensationOffset", (ARCompensationOffset, "temp_ARCompensation_Offset") },
                    { "CommissionKPINational", (CommissionKPINational, "Temp_Commission_NationalKPI") },
                };
                //var missingFiles = files.Where(f => f.Value.File == null || f.Value.File.ContentLength == 0).Select(f => f.Key).ToList();
                var uploadedFiles = new List<string>();
                var missingFiles = new List<string>();
                string res = "";
                string status = "";
                foreach (var item in files)
                {
                    var file = item.Value.File;

                    if (file != null && file.ContentLength > 0)
                    {
                        SaveFiles(file);
                        res = UploadToTable(file, item.Value.Table);
                        if (res != "1")
                        {
                            //ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key;
                            ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key + "\n" + res;
                            continue;
                        }
                        uploadedFiles.Add(item.Key);
                    }
                    else
                    {
                        missingFiles.Add(item.Key);
                    }
                }
                if (uploadedFiles.Any() && res != "" && res != null)
                {
                    ViewBag.Success = "Data Uploaded to temp table: " + string.Join(", ", uploadedFiles);
                }
                if (missingFiles.Any())
                    ViewBag.Warning = ViewBag.Warning + "\n" + "Not Selected Files: " + string.Join(", ", missingFiles);

                if (res == "1" && !missingFiles.Any() && string.IsNullOrWhiteSpace(Convert.ToString(ViewBag.Warning)))
                {
                    status = DataStringGp.ExpectedCommissionUpdateSTP(date);
                    if (status == "1" || (int.TryParse(status, out int result) && result > 0))
                    {
                        ViewBag.Success = "Uploaded Successfully!";
                    }
                    else
                    {
                        //ViewBag.Warning = ViewBag.Warning + "\n" + "Not Uploaded Successfully ❌";
                        ViewBag.Error = status;
                    }
                }
                else
                {
                    ViewBag.Warning = (ViewBag.Warning ?? "") + "\nAll files must be uploaded to the temp tables.";
                }
                return View("ExpectedCommissionUploader");
            }
            catch (System.Exception ex)
            {
                ViewBag.Warning = ex.ToString() + "\n\n" + ex.StackTrace;
                return View("ExpectedCommissionUploader");
            }
        }


        [HttpGet]
        [ValidateInput(false)]
        public ActionResult EntertainmentDetailsUploader()
        {
            return View();
        }
        [HttpPost]
        public ActionResult EntertainmentDetailsUploader(HttpPostedFileBase EntertainmentOrderDetails, string date)
        {
            try
            {
                var files = new Dictionary<string, (HttpPostedFileBase File, string Table)>
                {
                    { "EntertainmentOrderDetails", (EntertainmentOrderDetails,"Temp_EntertainmentOrderDetails") },
                };
                var uploadedFiles = new List<string>();
                var missingFiles = new List<string>();
                string res = "";
                string status = "";
                foreach (var item in files)
                {
                    var file = item.Value.File;

                    if (file != null && file.ContentLength > 0)
                    {
                        SaveFiles(file);
                        res = UploadToTable(file, item.Value.Table);
                        if (res != "1")
                        {
                            //ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key;
                            ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key + "\n" + res;
                            continue;
                        }
                        uploadedFiles.Add(item.Key);
                    }
                    else
                    {
                        missingFiles.Add(item.Key);
                    }
                }
                if (uploadedFiles.Any() && res != "" && res != null)
                {
                    ViewBag.Success = "Data Uploaded to temp table: " + string.Join(", ", uploadedFiles);
                }
                if (missingFiles.Any())
                    ViewBag.Warning = ViewBag.Warning + "\n" + "Not Selected Files: " + string.Join(", ", missingFiles);

                if (res == "1" && !missingFiles.Any() && string.IsNullOrWhiteSpace(Convert.ToString(ViewBag.Warning)))
                {
                    status = DataStringGp.EntertainmentOrderDetailsUpdateSTP(date);
                    if (status == "1" || (int.TryParse(status, out int result) && result > 0))
                    {
                        ViewBag.Success = "Uploaded Successfully!";
                    }
                    else
                    {
                        //ViewBag.Warning = ViewBag.Warning + "\n" + "Not Uploaded Successfully ❌";
                        ViewBag.Error = status;
                    }
                }
                else
                {
                    ViewBag.Warning = (ViewBag.Warning ?? "") + "\nAll files must be uploaded to the temp tables.";
                }
                return View("EntertainmentDetailsUploader");
            }
            catch (System.Exception ex)
            {
                ViewBag.Warning = ex.ToString() + "\n\n" + ex.StackTrace;
                return View("EntertainmentDetailsUploader");
            }
        }

        [HttpGet]
        [ValidateInput(false)]
        public ActionResult VABCompensationUploader()
        {
            return View();
        }
        [HttpPost]
        public ActionResult VABCompensationUploader(HttpPostedFileBase VABTarget, HttpPostedFileBase DealerATandTMarketMapping, HttpPostedFileBase VABPayoutRate, string date)
        {
            try
            {
                var files = new Dictionary<string, (HttpPostedFileBase File, string Table)>
                {
                    { "VABTarget", (VABTarget,"Temp_VABTarget") },
                    { "DealerATandTMarketMapping", (DealerATandTMarketMapping, "Temp_DealerATandTMarketMapping") },
                    { "VABPayoutRate", (VABPayoutRate, "Temp_VABPayoutRate") },
                };
                //var missingFiles = files.Where(f => f.Value.File == null || f.Value.File.ContentLength == 0).Select(f => f.Key).ToList();
                var uploadedFiles = new List<string>();
                var missingFiles = new List<string>();
                string res = "";
                string status = "";
                foreach (var item in files)
                {
                    var file = item.Value.File;

                    if (file != null && file.ContentLength > 0)
                    {
                        SaveFiles(file);
                        res = UploadToTable(file, item.Value.Table);
                        if (res != "1")
                        {
                            //ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key;
                            ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key + "\n" + res;
                            continue;
                        }
                        uploadedFiles.Add(item.Key);
                    }
                    else
                    {
                        missingFiles.Add(item.Key);
                    }
                }
                if (uploadedFiles.Any() && res != "" && res != null)
                {
                    ViewBag.Success = "Data Uploaded to temp table: " + string.Join(", ", uploadedFiles);
                }
                if (missingFiles.Any())
                    ViewBag.Warning = ViewBag.Warning + "\n" + "Not Selected Files: " + string.Join(", ", missingFiles);

                if (res == "1" && !missingFiles.Any() && string.IsNullOrWhiteSpace(Convert.ToString(ViewBag.Warning)))
                {
                    status = DataStringGp.VABCompensationUpdateSTP(date);
                    if (status == "1" || (int.TryParse(status, out int result) && result > 0))
                    {
                        ViewBag.Success = "Uploaded Successfully!";
                    }
                    else
                    {
                        //ViewBag.Warning = ViewBag.Warning + "\n" + "Not Uploaded Successfully ❌";
                        ViewBag.Error = status;
                    }
                }
                else
                {
                    ViewBag.Warning = (ViewBag.Warning ?? "") + "\nAll files must be uploaded to the temp tables.";
                }
                return View("VABCompensationUploader");
            }
            catch (System.Exception ex)
            {
                ViewBag.Warning = ex.ToString() + "\n\n" + ex.StackTrace;
                return View("VABCompensationUploader");
            }
        }

        [HttpGet]
        [ValidateInput(false)]
        public ActionResult DigitalTransactionUploader()
        {
            return View();
        }
        [HttpPost]
        public ActionResult DigitalTransactionUploader(HttpPostedFileBase DigitalTransaction, string date)
        {
            try
            {
                var files = new Dictionary<string, (HttpPostedFileBase File, string Table)>
                {
                    { "DigitalTransaction", (DigitalTransaction,"Temp_DigitalTransaction") },
                };
                var uploadedFiles = new List<string>();
                var missingFiles = new List<string>();
                string res = "";
                string status = "";
                foreach (var item in files)
                {
                    var file = item.Value.File;

                    if (file != null && file.ContentLength > 0)
                    {
                        SaveFiles(file);
                        res = UploadToTable(file, item.Value.Table);
                        if (res != "1")
                        {
                            //ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key;
                            ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key + "\n" + res;
                            continue;
                        }
                        uploadedFiles.Add(item.Key);
                    }
                    else
                    {
                        missingFiles.Add(item.Key);
                    }
                }
                if (uploadedFiles.Any() && res != "" && res != null)
                {
                    ViewBag.Success = "Data Uploaded to temp table: " + string.Join(", ", uploadedFiles);
                }
                if (missingFiles.Any())
                    ViewBag.Warning = ViewBag.Warning + "\n" + "Not Selected Files: " + string.Join(", ", missingFiles);

                if (res == "1" && !missingFiles.Any() && string.IsNullOrWhiteSpace(Convert.ToString(ViewBag.Warning)))
                {
                    status = DataStringGp.DigitalTransactionUpdateSTP(date);
                    if (status == "1" || (int.TryParse(status, out int result) && result > 0))
                    {
                        ViewBag.Success = "Uploaded Successfully!";
                    }
                    else
                    {
                        //ViewBag.Warning = ViewBag.Warning + "\n" + "Not Uploaded Successfully ❌";
                        ViewBag.Error = status;
                    }
                }
                else
                {
                    ViewBag.Warning = (ViewBag.Warning ?? "") + "\nAll files must be uploaded to the temp tables.";
                }
                return View("DigitalTransactionUploader");
            }
            catch (System.Exception ex)
            {
                ViewBag.Warning = ex.ToString() + "\n\n" + ex.StackTrace;
                return View("DigitalTransactionUploader");
            }
        }


        [HttpGet]
        [ValidateInput(false)]
        public ActionResult NewMTDUploader()
        {
            return View();
        }
        [HttpPost]
        public ActionResult NewMTDUploader(HttpPostedFileBase QuantumFiber, HttpPostedFileBase DigitalTrans, HttpPostedFileBase EntertainmentOrder, string date)
        {
            try
            {
                var files = new Dictionary<string, (HttpPostedFileBase File, string Table)>
                {
                    { "QuantumFiber", (QuantumFiber,"Temp_QuantumFiber") },
                    { "DigitalTrans", (DigitalTrans, "Temp_DigitalTransaction") },
                    { "EntertainmentOrder", (EntertainmentOrder, "Temp_EntertainmentOrderDetails") },
                };
                //var missingFiles = files.Where(f => f.Value.File == null || f.Value.File.ContentLength == 0).Select(f => f.Key).ToList();
                var uploadedFiles = new List<string>();
                var missingFiles = new List<string>();
                string res = "";
                string status = "";
                foreach (var item in files)
                {
                    var file = item.Value.File;

                    if (file != null && file.ContentLength > 0)
                    {
                        SaveFiles(file);
                        res = UploadToTable(file, item.Value.Table);
                        if (res != "1")
                        {
                            //ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key;
                            ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key + "\n" + res;
                            continue;
                        }
                        uploadedFiles.Add(item.Key);
                    }
                    else
                    {
                        missingFiles.Add(item.Key);
                    }
                }
                if (uploadedFiles.Any() && res != "" && res != null)
                {
                    ViewBag.Success = "Data Uploaded to temp table: " + string.Join(", ", uploadedFiles);
                }
                if (missingFiles.Any())
                    ViewBag.Warning = ViewBag.Warning + "\n" + "Not Selected Files: " + string.Join(", ", missingFiles);

                if (res == "1" && !missingFiles.Any() && string.IsNullOrWhiteSpace(Convert.ToString(ViewBag.Warning)))
                {
                    status = DataStringGp.NewMTDUpdateSTP(date);
                    if (status == "1" || (int.TryParse(status, out int result) && result > 0))
                    {
                        ViewBag.Success = "Uploaded Successfully!";
                    }
                    else
                    {
                        //ViewBag.Warning = ViewBag.Warning + "\n" + "Not Uploaded Successfully ❌";
                        ViewBag.Error = status;
                    }
                }
                else
                {
                    ViewBag.Warning = (ViewBag.Warning ?? "") + "\nAll files must be uploaded to the temp tables.";
                }
                return View("NewMTDUploader");
            }
            catch (System.Exception ex)
            {
                ViewBag.Warning = ex.ToString() + "\n\n" + ex.StackTrace;
                return View("NewMTDUploader");
            }
        }

        [HttpGet]
        [ValidateInput(false)]
        [OverrideAuthentication]
        public ActionResult MonthlyOffsetUploader()
        {
            return View();
        }

        // POST
        [HttpPost]
        public ActionResult MonthlyOffsetUploader(
            HttpPostedFileBase ARCompensationOffset,
            HttpPostedFileBase DemoDevices,
            HttpPostedFileBase IntangibleSKUs,
            HttpPostedFileBase Jline,
            HttpPostedFileBase ManualDiscount,
            HttpPostedFileBase Restocking,
            HttpPostedFileBase Returns,
            HttpPostedFileBase RLONotReceived,
            HttpPostedFileBase SerializedSold,
            HttpPostedFileBase Shrink1,
            HttpPostedFileBase Shrink2,
            HttpPostedFileBase TradeIns,
            HttpPostedFileBase Treasury,
            HttpPostedFileBase WirelessBillCreds,
            HttpPostedFileBase Wiredbillcredits,
            HttpPostedFileBase InitCashFund,
            HttpPostedFileBase RLOCondition,
            string date
            )
        {
            try
            {
                var files = new Dictionary<string, (HttpPostedFileBase File, string Table)>
                    {
                        { "ARCompensationOffset", (ARCompensationOffset,"Temp_ARCompensation_Offset") },
                        { "DemoDevices", (DemoDevices,"temp_demodevices") },
                        { "IntangibleSKUs", (IntangibleSKUs,"Temp_intangible") },
                        { "Jline", (Jline,"temp_jline") },
                        { "ManualDiscount", (ManualDiscount,"temp_manualdiscounts") },
                        { "Restocking", (Restocking,"Temp_Restocking") },
                        { "Returns", (Returns,"Temp_Returns") },
                        { "RLONotReceived", (RLONotReceived,"Temp_RLONotRecieved") },
                        { "SerializedSold", (SerializedSold,"Temp_SerializedSold") },
                        { "Shrink1", (Shrink1,"Temp_Shrink1") },
                        { "Shrink2", (Shrink2,"Temp_Shrink2") },
                        { "TradeIns", (TradeIns,"temp_tradein") },
                        { "Treasury", (Treasury,"temp_treasury") },
                        { "WirelessBillCreds", (WirelessBillCreds,"Temp_WirelessBillCreds") },
                        { "Wiredbillcredits", (Wiredbillcredits,"Temp_Wiredbillcredits") },
                        { "InitCashFund", (InitCashFund,"Temp_InitialCashFund") },
                        { "RLOCondition", (RLOCondition,"Temp_RLOcondition") },
                    };
                //var missingFiles = files.Where(f => f.Value.File == null || f.Value.File.ContentLength == 0).Select(f => f.Key).ToList();
                var uploadedFiles = new List<string>();
                var missingFiles = new List<string>();
                string res = "";
                string status = "";
                foreach (var item in files)
                {
                    var file = item.Value.File;

                    if (file != null && file.ContentLength > 0)
                    {
                        SaveFiles(file);
                        res = UploadToTable(file, item.Value.Table, false, true);
                        if (res != "1")
                        {
                            //ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key;
                            ViewBag.Warning = "Data is not uploaded on temp table for: " + item.Key + "\n" + res;
                            continue;
                        }
                        uploadedFiles.Add(item.Key);
                    }
                    else
                    {
                        missingFiles.Add(item.Key);
                    }
                }
                if (uploadedFiles.Any() && res != "" && res != null)
                {
                    ViewBag.Success = "Data Uploaded to temp table: " + string.Join(", ", uploadedFiles);
                }
                if (missingFiles.Any())
                    ViewBag.Warning = ViewBag.Warning + "\n" + "Not Selected Files: " + string.Join(", ", missingFiles);

                if (res == "1" && !missingFiles.Any() && string.IsNullOrWhiteSpace(Convert.ToString(ViewBag.Warning)))
                {
                    status = DataStringGp.MonthlyOffsetUpdateSTP(date);
                    //if (status == "1" || Convert.ToInt32(status) > 0)
                    //{
                    //    ViewBag.Success = "Uploaded Successfully!";
                    //}
                    //else
                    //{
                    //    //ViewBag.Warning = ViewBag.Warning + "\n" + "Not Uploaded Successfully ❌";
                    //    ViewBag.Error = status;
                    //}
                    if (status == "1" || (int.TryParse(status, out int result) && result > 0))
                    {
                        ViewBag.Success = "Uploaded Successfully!";
                    }
                    else
                    {
                        ViewBag.Error = status;
                    }
                }
                else
                {
                    ViewBag.Warning = (ViewBag.Warning ?? "") + "\nAll files must be uploaded to the temp tables.";
                }
                return View("MonthlyOffsetUploader");
            }
            catch (System.Exception ex)
            {
                ViewBag.Warning = ex.ToString() + "\n\n" + ex.StackTrace;
                return View("MonthlyOffsetUploader");
            }
        }


        public void SaveFiles(HttpPostedFileBase file)
        {
            try
            {
                if (file == null || file.ContentLength == 0)
                    return;

                string date = DateTime.Now.ToString("yyyyMMdd");
                string dateTime = DateTime.Now.ToString("yyyyMMdd_HHmmss");

                // Create folder paths
                string rootPath = Server.MapPath($"~/UploadedFiles/{date}");
                string reportPath = Path.Combine(rootPath, file.FileName);

                // Ensure directories exist
                Directory.CreateDirectory(reportPath);

                // Safe filename handling
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(file.FileName).Replace(" ", "");
                string extension = Path.GetExtension(file.FileName);

                string newFileName = $"{fileNameWithoutExt}_{dateTime}{extension}";

                string fullPath = Path.Combine(reportPath, newFileName);

                file.SaveAs(fullPath);
            }
            catch (Exception ex)
            {
                var st = new StackTrace(ex, true);
                var frame = st.GetFrame(0);
                string line = frame?.GetFileLineNumber().ToString();
                Common.recorderror("BukhUploader/MassUploaderController/SaveFiles", ex.Message, "", line);
            }
        }

        // COMMON UPLOAD METHOD
        // =============================
        private string UploadToTable(HttpPostedFileBase file, string tableName, bool mtduploader = false, bool comexlDt = false)
        {
            try
            {
                if (file == null || file.ContentLength <= 0)
                {
                    throw new Exception("File was not selected.");
                }

                using (var package = new ExcelPackage(file.InputStream))
                {
                    var worksheet = package.Workbook.Worksheets[1];
                    DataTable dt;

                    if(comexlDt)
                    {
                        dt = ExcelHelper.ExcelToCommissionDataTable(worksheet);
                    } else
                    {
                        dt = ExcelHelper.ExcelToDataTable(worksheet);
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        foreach (DataColumn col in dt.Columns)
                        {
                            if (row[col] == null || string.IsNullOrWhiteSpace(row[col].ToString()))
                            {
                                row[col] = DBNull.Value;
                            }
                            else
                            {
                                string value = row[col].ToString().Trim();

                                // Scientific notation
                                if (value.Contains("E") || value.Contains("e"))
                                {
                                    if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal sciVal))
                                    {
                                        row[col] = sciVal;
                                        continue;
                                    }
                                }

                                // Remove red
                                if (value.StartsWith("Red(") && value.EndsWith(")"))
                                {
                                    value = value.Substring(3); // Remove "Red"
                                }

                                // Currency, %, commas
                                if (Regex.IsMatch(value, @"^[\(\)\d\$\.,%]+$"))
                                {
                                    value = value.Replace("$", "")
                                                 .Replace(",", "")
                                                 .Replace("%", "");

                                    if (decimal.TryParse(value, out decimal num))
                                    {
                                        row[col] = num;
                                    }
                                    else
                                    {
                                        row[col] = value;
                                    }
                                } 
                                else                                                                       
                                {
                                    row[col] = value;
                                }
                            }
                        }
                    }
                    return mtduploader ? BulkInsertMTD(dt, tableName) : BulkInsert(dt, tableName);
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        // =============================
        // BULK INSERT METHOD
        // =============================
        public string BulkInsertMTD(DataTable dt, string tableName)
        {
            try
            {
                string conStr = ConfigurationManager.ConnectionStrings["APIConnStr"].ConnectionString;

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();
                    // 🔹 Step 1: Delete old records
                    using (SqlCommand cmd = new SqlCommand($"DELETE FROM [{tableName}]", con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                    // 🔹 Step 2: Bulk insert new records
                    using (SqlBulkCopy bulk = new SqlBulkCopy(con))
                    {
                        bulk.DestinationTableName = tableName;
                        bulk.WriteToServer(dt);
                    }
                }
                return "1";
            }
            catch (Exception ex)
            {
                return "Error has occured :  " + ex.Message;
                //return "0";
            }
        }

        public string BulkInsert(DataTable dt, string tableName)
        {
            try
            {
                string conStr = ConfigurationManager.ConnectionStrings["APIConnStr"].ConnectionString;

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();

                    // Get table schema
                    DataTable dbSchema = con.GetSchema("Columns", new[] { null, null, tableName, null });
                    var destinationColumns = dbSchema.AsEnumerable().Select(r => r["COLUMN_NAME"].ToString()).ToList();

                    // Sort by ordinal position of table column
                    var dbColumns = dbSchema.AsEnumerable()
                        .Select(r => Regex.Replace(
                            r["COLUMN_NAME"].ToString().Trim(),@"\s+","").ToLower())
                        .ToList();

                    // excel column name
                    var excelColumns = dt.Columns.Cast<DataColumn>()
                    .Select(c => Regex.Replace(c.ColumnName.Trim(), @"\s+", "").ToLower())
                    .ToList();

                    // Check column count
                    if (dbColumns.Count != excelColumns.Count)
                    {
                        return $"Column count mismatch. Excel has {excelColumns.Count} columns while table has {dbColumns.Count} columns.";
                    }

                    // Check column names and order
                    for (int i = 0; i < dbColumns.Count; i++)
                    {
                        if (!dbColumns[i].Equals(excelColumns[i], StringComparison.OrdinalIgnoreCase))
                        {
                            return $"Column mismatch at position {i + 1}. Expected '{dbColumns[i]}', but found '{excelColumns[i]}'.";
                        }
                    }

                    // Delete old records
                    using (SqlCommand cmd = new SqlCommand($"DELETE FROM [{tableName}]", con))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // Bulk Insert
                    using (SqlBulkCopy bulk = new SqlBulkCopy(con))
                    {
                        bulk.DestinationTableName = tableName;

                        // Explicit mapping
                        foreach (DataColumn col in dt.Columns)
                        {
                            string key = Regex.Replace(col.ColumnName.Trim(), @"\s+", "").ToLower();

                            string destinationColumn = destinationColumns.FirstOrDefault(
                                x => Regex.Replace(x.Trim(), @"\s+", "").ToLower() == key
                            );

                            if (destinationColumn != null)
                            {
                                bulk.ColumnMappings.Add(col.ColumnName, destinationColumn);
                            }
                        }

                        bulk.WriteToServer(dt);
                    }
                }

                return "1";
            }
            catch (Exception ex)
            {
                return "Error has occurred: " + ex.Message;
            }
        }
    }
}