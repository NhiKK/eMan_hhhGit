using System;
using System.Globalization;
using System.Web;
using DataAcess;
using System.Linq;
using System.Collections.Generic;
/// <summary>
/// Summary description for Helper
/// </summary>
public static class Helper
{
    public static string COMPANY = "VINHGIA";
    #region Trạng Thái
    public static string SOANTHAO = "SOANTHAO";
    public static string HIEULUC = "HIEULUC";
    public static string HUYBO = "HUYBO";
    public static string KETTHUC = "KETTHUC";
    #endregion Trạng Thái

    public static string getNewId()
    {
        return Guid.NewGuid().ToString().Replace("-", "");
    }

    public static string getConnectStrings(string ten_connectstring)
    {
        return System.Web.Configuration.WebConfigurationManager.ConnectionStrings[ten_connectstring].ConnectionString;
    }

    public static string getFilter(HttpContext context)
    {
        string filter = "";
        jqGridHelper.Filter f = new jqGridHelper.Filter();
        bool _search = bool.Parse(context.Request.QueryString["_search"]);
        if (_search)
        {
            String _filters = context.Request.QueryString["filters"];
            if (_filters != null & _filters != "")
            {
                f = jqGridHelper.Filter.CreateFilter(_filters);
                filter = f.ToScript();
            }
        }
        return filter;
    }

    public static int getPage(HttpContext context)
    {
        int kq = 1;
        if (VNN_Validate.check_number(context.Request.QueryString["page"], "int"))
        {
            kq = int.Parse(context.Request.QueryString["page"]);
        }
        return kq;
    }

    public static int Week_(DateTime? nullable)
    {
        if (nullable.HasValue)
        {
            GregorianCalendar gCalendar = new GregorianCalendar();
            int WeekNumber = gCalendar.GetWeekOfYear(nullable.Value, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
            return WeekNumber;
        }
        else
            return 0;
    }

    public static DateTime FirstDateOfWeekISO8601(int year, int weekOfYear)
    {
        DateTime jan1 = new DateTime(year, 1, 1);
        int daysOffset = DayOfWeek.Thursday - jan1.DayOfWeek;
        DateTime firstThursday = jan1.AddDays(daysOffset);
        var cal = CultureInfo.CurrentCulture.Calendar;
        int firstWeek = cal.GetWeekOfYear(firstThursday, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

        var weekNum = weekOfYear;
        if (firstWeek == 1)
        {
            weekNum -= 1;
        }
        var result = firstThursday.AddDays(weekNum * 7);
        return result.AddDays(-3);
    }

    public static dynamic setDefaultValueWhenInsertOrUpdate(dynamic a, User_TK us, bool edit)
    {
        if (!edit)
        {
            a.ngaytao = DateTime.Now;

            a.nguoitao = us.ad_user_id;
            a.value_nguoitao = us.ma_user;

            a.bophantao = us.md_phongban_id;
            a.value_bophantao = us.ten_phongban;

            a.vaitrotao = us.ad_role_id;
            a.value_vaitrotao = us.ten_role;
            a.hoatdong = true;
        }

        a.ngaycapnhat = DateTime.Now;

        a.nguoicapnhat = us.ad_user_id;

        a.value_nguoicapnhat = us.ma_user;

        a.bophancapnhat = us.md_phongban_id;

        a.value_bophancapnhat = us.ten_phongban;

        a.vaitrocapnhat = us.ad_role_id;

        a.value_vaitrocapnhat = us.ten_role;

        return a;
    }

    public static string edit_MD_01_DKDHJQGS(
        string module,
        string id,
        decimal sl_dat, //SL đặt SX
        decimal sl_conlai, //SL Lấy Tồn
        decimal sl_conlai2,
        decimal sl_datmua,//SL Mua Ngoài
        string ncu, //NCU
        EntityContext db = null)
    {
        if (db == null)
            db = new EntityContext();
        Func<EntityContext, c_doichieuhangton_dkdh, string> dequyDCTHT_CDH = null;
        dequyDCTHT_CDH = new Func<EntityContext, c_doichieuhangton_dkdh, string>((dblc, objectMain) =>
        {
            foreach (var object_ in dblc.c_doichieuhangton_dkdh.Where(s => s.macuoi_id.Contains(objectMain.md_sanpham_id)
                & s.md_sanpham_id != objectMain.md_sanpham_id
                & s.c_doichieuhangton_id == objectMain.c_doichieuhangton_id).ToList())
            {
                var sl_cu = object_.sl_conlai.GetValueOrDefault(0);

                var sp = dblc.md_sanpham.Where(s =>
                    s.md_sanpham_id == object_.md_sanpham_id).FirstOrDefault();

                var lstMaCuoi = object_.macuoi_id.Split(',').ToList();
                if (sp.ma_sanpham == object_.macuoi)
                {
                    var sldat2 = object_.sl_dathang_cp - object_.sl_giamhanngach.GetValueOrDefault(0);
                    object_.sl_conlai = sldat2 >= object_.sl_conlai ? object_.sl_conlai : sldat2;

                    object_.sl_dat = object_.sl_dathang_cp - object_.sl_giamhanngach.GetValueOrDefault(0) - object_.sl_conlai;
                    dblc.SaveChanges();
                }
                else if (lstMaCuoi.Contains(sp.md_sanpham_id))
                {
                    decimal sldat = 0;
                    var dkdhMaCuoisServer = dblc.c_doichieuhangton_dkdh.Where(s =>
                            lstMaCuoi.Contains(s.md_sanpham_id)
                            & s.md_sanpham_id != sp.md_sanpham_id
                            & s.c_doichieuhangton_id == object_.c_doichieuhangton_id).ToList();

                    var dkdhMaCuois = dblc.c_doichieuhangton_dkdh.Local.Where(s =>
                            lstMaCuoi.Contains(s.md_sanpham_id)
                            & s.md_sanpham_id != sp.md_sanpham_id
                            & s.c_doichieuhangton_id == object_.c_doichieuhangton_id).ToList();

                    var items = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(object_.phukien);
                    foreach (var macuoi in dkdhMaCuois)
                    {
                        var slMC = decimal.Parse(items.Where(s => s["id"] == macuoi.md_sanpham_id).Select(s => s["soluong"]).FirstOrDefault());
                        sldat += slMC * macuoi.sl_dat.GetValueOrDefault(0);
                    }

                    var sldat2 = sldat + object_.sl_dathang;
                    object_.sl_conlai = sldat2 >= object_.sl_conlai ? object_.sl_conlai : sldat2;

                    object_.sl_dat = sldat + object_.sl_dathang - object_.sl_conlai;
                    //object_.sl_dat = object_.sl_dathang_cp - object_.sl_conlai;
                    dblc.SaveChanges();
                }
                else
                {
                    // truong hop ma cuoi
                    //if (lstMaCuoi.Count > 0)
                    {
                        decimal sldat = 0;
                        var dkdhMaCuoisServer = dblc.c_doichieuhangton_dkdh.Where(s =>
                                lstMaCuoi.Contains(s.md_sanpham_id)
                                & s.c_doichieuhangton_id == object_.c_doichieuhangton_id).ToList();

                        var dkdhMaCuois = dblc.c_doichieuhangton_dkdh.Local.Where(s =>
                                lstMaCuoi.Contains(s.md_sanpham_id)
                                & s.c_doichieuhangton_id == object_.c_doichieuhangton_id).ToList();

                        var items = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(object_.phukien);
                        foreach (var macuoi in dkdhMaCuois)
                        {
                            var slMC = decimal.Parse(items.Where(s => s["id"] == macuoi.md_sanpham_id).Select(s => s["soluong"]).FirstOrDefault());
                            sldat += slMC * macuoi.sl_dat.GetValueOrDefault(0);
                        }

                        var sldat2 = sldat;
                        object_.sl_conlai = sldat2 >= object_.sl_conlai ? object_.sl_conlai : sldat2;

                        object_.sl_dat = sldat - object_.sl_conlai;
                        //don vi la kg
                        //if (object_.md_donvitinhsanpham_id == "00E6D6D5AF254645AD1AFAB7FF9EC7E3")
                        //{
                        //    object_.sl_dat = object_.sl_dathang_cp - object_.sl_conlai;
                        //}

                        dblc.SaveChanges();
                    }
                }



                var sl_moi = object_.sl_conlai.GetValueOrDefault(0);

                if (sl_moi != sl_cu)
                {
                    var dklhts = dblc.c_doichieuhangton_dklht.Where(s => s.c_doichieuhangton_id == object_.c_doichieuhangton_id & s.md_sanpham_id == object_.md_sanpham_id).OrderBy(s => s.makho).ToList();
                    dklhts = dklhts.OrderBy(s => s.sl_lay == sl_moi ? 0 : (s.sl_lay < sl_moi ? 1 : 2)).ToList();
                    foreach (var item in dklhts)
                    {
                        if (sl_moi > 0)
                        {
                            item.sl_lay = sl_moi > item.sl_conlai.GetValueOrDefault(0) ? item.sl_conlai.GetValueOrDefault(0) : sl_moi;
                            sl_moi = sl_moi - item.sl_lay.GetValueOrDefault(0);
                        }
                        else
                        {
                            item.sl_lay = 0;
                        }
                    }
                }
                dequyDCTHT_CDH(dblc, object_);
            }
            return "";
        });

        string msg = "";
        try
        {
            var object_ =
                db.c_doichieuhangton_dkdh.Where(p => p.c_doichieuhangton_dkdh_id == id)
                    .Take(1)
                    .FirstOrDefault();
            c_doichieuhangton dc = db.c_doichieuhangton.Where(s => s.c_doichieuhangton_id == object_.c_doichieuhangton_id).FirstOrDefault();
            if (object_ == null)
            {
                msg = "Lỗi:Không tìm thấy đối tượng cần sửa ";
            }
            else if (!string.IsNullOrWhiteSpace(dc.phieuhangton))
            {
                msg = "Lỗi: \"" + dc.ten_donhang + "\" đã lập phiếu lấy hàng tồn.";
            }
            else if (!string.IsNullOrWhiteSpace(dc.kehoach))
            {
                msg = "Lỗi: \"" + dc.ten_donhang + "\" đã lập kế hoạch";
            }
            else if (sl_conlai > sl_conlai2)
            {
                msg = "Lỗi: Không thể vượt quá số lượng tồn kho hiện có : \"" + sl_conlai2 + "\"";
            }
            else if (string.IsNullOrWhiteSpace(object_.phukien))
            {
                msg = "Lỗi: Hãy tính lại tồn kho";
            }
            //else if ((sl_datmua + sl_conlai) > object_.sl_dathang)
            //{
            //    msg = "Lỗi: Không thể vượt quá số lượng đơn hàng!";
            //}
            else if (sl_datmua > 0 & string.IsNullOrWhiteSpace(ncu))
            {
                msg = "Lỗi: Chưa nhập thông tin nhà cung ứng khi đặt mua ngoài!";
            }
            if (msg.Length <= 0)
            {
                var sl_cu = object_.sl_conlai.GetValueOrDefault(0);
                var sp = db.md_sanpham.Where(s => s.md_sanpham_id == object_.md_sanpham_id).FirstOrDefault();
                var lstMaCuoi = object_.macuoi_id.Split(',').ToList();
                if (sp.ma_sanpham == object_.macuoi)
                {
                    var sldat2 = object_.sl_dathang_cp - object_.sl_giamhanngach.GetValueOrDefault(0);
                    object_.sl_conlai = sldat2 >= sl_conlai ? sl_conlai : sldat2;
                    object_.sl_datmua = sl_datmua;
                    object_.md_doitackinhdoanh_id = object_.sl_datmua > 0 ? ncu : "";
                    object_.sl_dat = object_.sl_dathang_cp - object_.sl_giamhanngach.GetValueOrDefault(0) - object_.sl_conlai - object_.sl_datmua;
                }
                else if (lstMaCuoi.Contains(sp.md_sanpham_id))
                {
                    decimal sldat = 0;
                    var dkdhMaCuois = db.c_doichieuhangton_dkdh.Where(s =>
                            lstMaCuoi.Contains(s.md_sanpham_id)
                            & s.md_sanpham_id != sp.md_sanpham_id
                            & s.c_doichieuhangton_id == object_.c_doichieuhangton_id).ToList();

                    var items = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(object_.phukien);
                    foreach (var macuoi in dkdhMaCuois)
                    {
                        var slMC = decimal.Parse(items.Where(s => s["id"] == macuoi.md_sanpham_id).Select(s => s["soluong"]).FirstOrDefault());
                        sldat += slMC * macuoi.sl_dat.GetValueOrDefault(0);
                    }

                    var sldat2 = sldat + object_.sl_dathang;
                    object_.sl_conlai = sldat2 >= sl_conlai ? sl_conlai : sldat2;
                    object_.sl_datmua = sl_datmua;
                    object_.md_doitackinhdoanh_id = object_.sl_datmua > 0 ? ncu : "";
                    object_.sl_dat = sldat + object_.sl_dathang - object_.sl_conlai - object_.sl_datmua;
                    //object_.sl_dat = object_.sl_dathang_cp - object_.sl_conlai;
                }
                else
                {
                    decimal sldat = 0;
                    var dkdhMaCuois = db.c_doichieuhangton_dkdh.Where(s =>
                            lstMaCuoi.Contains(s.md_sanpham_id)
                            & s.c_doichieuhangton_id == object_.c_doichieuhangton_id).ToList();

                    var items = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(object_.phukien);
                    foreach (var macuoi in dkdhMaCuois)
                    {
                        var slMC = decimal.Parse(items.Where(s => s["id"] == macuoi.md_sanpham_id).Select(s => s["soluong"]).FirstOrDefault());
                        sldat += slMC * macuoi.sl_dat.GetValueOrDefault(0);
                    }

                    var sldat2 = sldat;
                    object_.sl_conlai = sldat2 >= sl_conlai ? sl_conlai : sldat2;
                    object_.sl_datmua = sl_datmua;
                    object_.md_doitackinhdoanh_id = object_.sl_datmua > 0 ? ncu : "";
                    object_.sl_dat = sldat - object_.sl_conlai - object_.sl_datmua;
                    //don vi la kg
                    //if (object_.md_donvitinhsanpham_id == "00E6D6D5AF254645AD1AFAB7FF9EC7E3")
                    //{
                    //    object_.sl_dat = object_.sl_dathang_cp - object_.sl_conlai;
                    //}
                }

                var sl_moi = object_.sl_conlai.GetValueOrDefault(0);

                if (sl_moi != sl_cu)
                {
                    var dklhts = db.c_doichieuhangton_dklht.Where(s => s.c_doichieuhangton_id == dc.c_doichieuhangton_id & s.md_sanpham_id == object_.md_sanpham_id).OrderBy(s => s.makho).ToList();
                    dklhts = dklhts.OrderBy(s => s.sl_lay == sl_moi ? 0 : (s.sl_lay < sl_moi ? 1 : 2)).ToList();
                    foreach (var item in dklhts)
                    {
                        if (sl_moi > 0)
                        {
                            item.sl_lay = sl_moi > item.sl_conlai.GetValueOrDefault(0) ? item.sl_conlai.GetValueOrDefault(0) : sl_moi;
                            sl_moi = sl_moi - item.sl_lay.GetValueOrDefault(0);
                        }
                        else
                        {
                            item.sl_lay = 0;
                        }
                    }
                }
                dequyDCTHT_CDH(db, object_);
            }
        }
        catch (Exception ex)
        {
            msg = ex + "";
        }

        if (msg.Length <= 0)
        {
            db.SaveChanges();
            msg = string.Format("true#Cập nhật số lượng lấy tồn thành công.");
        }
        else
        {
            msg = string.Format("false#Lỗi:{0}.", msg);
        }

        return msg;
    }

    public static void viewFile(DevExpress.XtraReports.Web.ReportViewer viewer)
    {
        string linkExcel = viewer.Attributes["linkExcel"];
        string linkViewExcel = viewer.Attributes["linkViewExcel"];
        string nameExcel = viewer.Attributes["nameExcel"];
        string data = viewer.Attributes["files"];
        string url = "";

        string link = "", linkView = "", name = "";
        if (string.IsNullOrWhiteSpace(linkExcel))
        {
            var pathRp = pathReport(viewer.Report.DisplayName + ".pdf");
            viewer.Report.ExportToPdf(pathRp["link"]);
            linkView = pathRp["linkView"];
            link = pathRp["link"];
            name = pathRp["name"];
        }
        else
        {
            linkView = linkViewExcel;
            link = linkExcel;
            name = nameExcel;
        }

        if (!string.IsNullOrWhiteSpace(data))
        {
            var items = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(data);
            var files = new List<string>();
            files.Add(link);
            foreach (var item in items)
            {
                files.Add(ExcuteSignalRStatic.mapPathSignalR("~/" + item["link"]));
            }

            string newName = name + ".merge.pdf";
            linkView = linkView.Replace(name, newName);
            MergeMultiplePDF(files.ToArray(), link.Replace(name, newName));
            url = linkView;
        }
        else
        {
            url = Security.UrlBase() + "ViewPDFPublic/index.aspx?url_pdf=" + linkView + "&remove=true&zoom=page-width&zoomprint=0.999&id=" + Guid.NewGuid();
        }

        HttpContext.Current.Response.Redirect(url);
    }

    public static void MergeMultiplePDF(string[] PDFfileNames, string OutputFile)
    {
        // Create document object  
        iTextSharp.text.Document PDFdoc = new iTextSharp.text.Document();
        // Create a object of FileStream which will be disposed at the end  
        using (System.IO.FileStream MyFileStream = new System.IO.FileStream(OutputFile, System.IO.FileMode.Create))
        {
            // Create a PDFwriter that is listens to the Pdf document  
            iTextSharp.text.pdf.PdfCopy PDFwriter = new iTextSharp.text.pdf.PdfCopy(PDFdoc, MyFileStream);
            if (PDFwriter == null)
            {
                return;
            }
            // Open the PDFdocument  
            PDFdoc.Open();
            int pageNum = 0;
            foreach (string fileName in PDFfileNames)
            {
                string type = fileName.Substring(fileName.LastIndexOf(".") + 1).ToLower();
                if (type == "pdf")
                {
                    // Create a PDFreader for a certain PDFdocument  
                    iTextSharp.text.pdf.PdfReader PDFreader = new iTextSharp.text.pdf.PdfReader(fileName);
                    PDFreader.ConsolidateNamedDestinations();
                    // Add content  
                    for (int i = 1; i <= PDFreader.NumberOfPages; i++)
                    {
                        iTextSharp.text.pdf.PdfImportedPage page = PDFwriter.GetImportedPage(PDFreader, i);
                        PDFwriter.AddPage(page);
                        pageNum++;
                    }
                    iTextSharp.text.pdf.PRAcroForm form = PDFreader.AcroForm;
                    if (form != null)
                    {
                        PDFwriter.CopyAcroForm(PDFreader);
                    }
                    // Close PDFreader  
                    PDFreader.Close();
                }
                else if (type == "jpg" | type == "png")
                {
                    var document = new iTextSharp.text.Document();
                    var memStream = new System.IO.MemoryStream();
                    iTextSharp.text.pdf.PdfWriter.GetInstance(document, memStream).SetFullCompression();
                    document.Open();
                    var image = iTextSharp.text.Image.GetInstance(fileName);
                    image.ScaleToFit(document.PageSize.Width - 10, document.PageSize.Height - 10);
                    image.SetAbsolutePosition((document.PageSize.Width - image.ScaledWidth) / 2, (document.PageSize.Height - image.ScaledHeight) / 2);
                    document.Add(image);
                    document.Close();

                    iTextSharp.text.pdf.PdfReader PDFreader = new iTextSharp.text.pdf.PdfReader(memStream.GetBuffer());
                    PDFreader.ConsolidateNamedDestinations();
                    // Add content  
                    for (int i = 1; i <= PDFreader.NumberOfPages; i++)
                    {
                        iTextSharp.text.pdf.PdfImportedPage page = PDFwriter.GetImportedPage(PDFreader, i);
                        PDFwriter.AddPage(page);
                        pageNum++;
                    }
                    iTextSharp.text.pdf.PRAcroForm form = PDFreader.AcroForm;
                    if (form != null)
                    {
                        PDFwriter.CopyAcroForm(PDFreader);
                    }
                    // Close PDFreader  
                    PDFreader.Close();
                    memStream.Close();
                }
            }
            // Close the PDFdocument and PDFwriter  
            PDFwriter.Close();
            PDFdoc.Close();
        }// Disposes the Object of FileStream
    }

    public static string EncodeHTML_VNN(string a)
    {
        if (a == null)
        {
            a = "";
        }
        a = a.Replace("&", "%26");
        a = a.Replace("+", "%2B");
        a = a.Replace("&", "%26");
        a = a.Replace("+", "%2B");
        return a;
    }

    public static Dictionary<string, string> pathReport(string name)
    {
        name = name.Replace("/", "-");
        var obj = new System.Collections.Generic.Dictionary<string, string>();
        obj["name"] = name;
        obj["link"] = HttpContext.Current.Server.MapPath("~/DEV_REPORT/pdfs/" + name);
        obj["linkView"] = EncodeHTML_VNN(Security.UrlBase() + "DEV_REPORT/pdfs/" + name);
        return obj;
    }
}