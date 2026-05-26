using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DevExpress.XtraReports.UI;
using System.Data.SqlClient;
using System.Data;
using DataAcess;
using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

public partial class PrintControllers_MD_00_BaoCaoXNTon_TinhHinhVatTu : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        EntityContext db = new EntityContext();
        TinhHinhVatTu report = new TinhHinhVatTu();
        String sql = this.CreateSql();
        this.viewReport(report, sql);
		//Response.Write(sql);
    }

    public void viewReport(XtraReport report, String SqlQuery)
    {
        SqlDataAdapter da = new SqlDataAdapter(SqlQuery, Mbg.Data.SqlClient.SqlHelper.GetConnection);
        DataSet ds = new DataSet();
        da.Fill(ds);
        report.DataSource = ds;
        report.DataAdapter = da;
        ReportViewer1.Report = report;
    }

    public String CreateSql()
    {
		HttpContext context = HttpContext.Current;
		EntityContext db = new EntityContext();
		//--
		string tungay = context.Request.QueryString["tungay"];
		string denngay = context.Request.QueryString["denngay"];
		string mahh = context.Request.QueryString["mahh"];
		string dtkd = context.Request.QueryString["dtkd"];
		string trangthai = context.Request.QueryString["trangthai"];
		//--
		string where_ex = "";
		string[] arr_mahh = mahh.Split(',');
		if(mahh != null & mahh != "") {
			if((arr_mahh.Count()-1) == 1)
			{
				where_ex += " and c.ma_sanpham like '" + mahh + "%'";
			}
			else
			{
				string ma_hh_where = "(", or = "or";
				for(int i = 0; i <= arr_mahh.Count() - 1; i++)
				{
					if(i == (arr_mahh.Count() - 1)) or = "";
					
					ma_hh_where += " c.ma_sanpham like '" + arr_mahh[i] + "%' " + or;
				}
				ma_hh_where += ")";
				where_ex += " and " + ma_hh_where ;
			}
		}

		if(dtkd != null & dtkd != "") {
			where_ex += " and e.ma_dtkd = '" + dtkd + "'";
		}
		
		if(trangthai != null & trangthai != "" & trangthai != "null") {
			where_ex += " and a.md_trangthai_id = '" + trangthai + "'";
		}
		
		string sql = string.Format(@"
		select convert(datetime,N'{0} 00:00',103) as tungay,convert(datetime,N'{1} 23:59',103) as denngay,
			   GETDATE() as ngay, isnull(c.ma_sanpham,b.md_sanpham_id) as ma_sp, c.mota_tiengviet as ten_sp,
			   c.mota_tiengviet as ten_sp,
			   a.ngaygiaohang as ngaygiao,
			   a.sochungtu as sochungtu,
			   b.sl_dadat as sl,
			   b.dongiamua as dongia,
			   b.thanhtien as thanhtien,
			   f.ten_dvt as dvt,
			   e.ma_dtkd as ncu,
			   b.mota as quycach,
			   thue.ten_thue_sanpham as vat
		FROM c_donmuahang a WITH (nolock)
		LEFT JOIN c_donmuahang_cdmh b WITH (nolock) ON b.c_donmuahang_id = a.c_donmuahang_id
		LEFT JOIN md_sanpham c WITH (nolock) ON c.md_sanpham_id = b.md_sanpham_id
		left join md_donvitinhsanpham f WITH (nolock) on f.md_donvitinhsanpham_id = c.md_donvitinhsanpham_id
		LEFT JOIN md_doitackinhdoanh e WITH (nolock) ON e.md_doitackinhdoanh_id = a.md_doitackinhdoanh_id
		left join md_thue_sanpham thue on thue.md_thue_sanpham_id = b.thue
		where a.ngaygiaohang >= convert(datetime,N'{0} 00:00',103)
		and a.ngaygiaohang <= convert(datetime,N'{1} 23:59',103)
			{2}
		order by  a.ngaygiaohang asc,isnull(c.ma_sanpham,b.md_sanpham_id) asc, a.sochungtu asc
		", tungay,denngay, where_ex);
		return sql;
    }
}

/// <summary>
/// Summary description for TinhHinhVatTu
/// </summary>
/// 
public class TinhHinhVatTu : DevExpress.XtraReports.UI.XtraReport
{
    private DevExpress.XtraReports.UI.DetailBand Detail;
    private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
    private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
    private ReportHeaderBand ReportHeader;
    private XRTable xrTable2;
    private XRTableRow xrTableRow2;
    private XRTableCell ma_sp;
    private XRTableCell ten_sp;
    private XRTableCell sochungtu;
    private XRTableCell sl;
    private ReportFooterBand ReportFooter;
    private XRTable xrTable3;
    private XRTableRow xrTableRow3;
    private XRTableCell xrTableCell10;
    private XRTableCell tong_sl;
    private XRTableCell xrTableCell6;
    private PageHeaderBand PageHeader;
    private XRTable xrTable1;
    private XRTableRow xrTableRow1;
    private XRTableCell xrTableCell5;
    private XRTableCell xrTableCell1;
    private XRTableCell xrTableCell2;
    private XRTableCell xrTableCell3;
    private XRTableCell xrTableCell4;
    private XRLabel ngay;
    private XRLabel xrLabel10;
    private XRLabel tungay;
    private XRLabel xrLabel4;
    private XRLabel xrLabel1;
    private XRLabel xrLabel18;
    private XRLabel xrLabel17;
    private XRLabel xrLabel3;
    private XRLabel denngay;
    private XRTableCell ngaygiao;
    private XRTableCell xrTableCell16;
    private XRTableCell ncu;
    private XRTableCell dvt;
    private XRTableCell dongia;
    private XRTableCell thanhtien;
    private XRTableCell xrTableCell17;
    private XRTableCell xrTableCell18;
    private XRTableCell xrTableCell7;
    private XRTableCell xrTableCell8;
    private XRTableCell xrTableCell9;
    private XRTableCell xrTableCell11;
    private XRTableCell xrTableCell12;
    private XRTableCell quycach;

    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    public TinhHinhVatTu()
    {
        InitializeComponent();
        //
        // TODO: Add constructor logic here
        //
    }

    /// <summary> 
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        DevExpress.XtraReports.UI.XRSummary xrSummary1 = new DevExpress.XtraReports.UI.XRSummary();
        DevExpress.XtraReports.UI.XRSummary xrSummary2 = new DevExpress.XtraReports.UI.XRSummary();
        this.Detail = new DevExpress.XtraReports.UI.DetailBand();
        this.xrTable2 = new DevExpress.XtraReports.UI.XRTable();
        this.xrTableRow2 = new DevExpress.XtraReports.UI.XRTableRow();
        this.xrTableCell6 = new DevExpress.XtraReports.UI.XRTableCell();
        this.ma_sp = new DevExpress.XtraReports.UI.XRTableCell();
        this.ten_sp = new DevExpress.XtraReports.UI.XRTableCell();
        this.quycach = new DevExpress.XtraReports.UI.XRTableCell();
        this.ngaygiao = new DevExpress.XtraReports.UI.XRTableCell();
        this.sochungtu = new DevExpress.XtraReports.UI.XRTableCell();
        this.ncu = new DevExpress.XtraReports.UI.XRTableCell();
        this.dvt = new DevExpress.XtraReports.UI.XRTableCell();
        this.sl = new DevExpress.XtraReports.UI.XRTableCell();
        this.dongia = new DevExpress.XtraReports.UI.XRTableCell();
        this.thanhtien = new DevExpress.XtraReports.UI.XRTableCell();
        this.vat = new DevExpress.XtraReports.UI.XRTableCell();
        this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
        this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
        this.ReportHeader = new DevExpress.XtraReports.UI.ReportHeaderBand();
        this.ngay = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel10 = new DevExpress.XtraReports.UI.XRLabel();
        this.tungay = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel4 = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel18 = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel17 = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel3 = new DevExpress.XtraReports.UI.XRLabel();
        this.denngay = new DevExpress.XtraReports.UI.XRLabel();
        this.ReportFooter = new DevExpress.XtraReports.UI.ReportFooterBand();
        this.xrTable3 = new DevExpress.XtraReports.UI.XRTable();
        this.xrTableRow3 = new DevExpress.XtraReports.UI.XRTableRow();
        this.xrTableCell10 = new DevExpress.XtraReports.UI.XRTableCell();
        this.tong_sl = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell17 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell18 = new DevExpress.XtraReports.UI.XRTableCell();
        this.PageHeader = new DevExpress.XtraReports.UI.PageHeaderBand();
        this.xrTable1 = new DevExpress.XtraReports.UI.XRTable();
        this.xrTableRow1 = new DevExpress.XtraReports.UI.XRTableRow();
        this.xrTableCell5 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell1 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell2 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell12 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell16 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell3 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell7 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell8 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell4 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell9 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell11 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell13 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell15 = new DevExpress.XtraReports.UI.XRTableCell();
        ((System.ComponentModel.ISupportInitialize)(this.xrTable2)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.xrTable3)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
        // 
        // Detail
        // 
        this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTable2});
        this.Detail.HeightF = 25F;
        this.Detail.Name = "Detail";
        this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
        this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
        // 
        // xrTable2
        // 
        this.xrTable2.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
        | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTable2.Font = new System.Drawing.Font("Times New Roman", 9.75F);
        this.xrTable2.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
        this.xrTable2.Name = "xrTable2";
        this.xrTable2.Padding = new DevExpress.XtraPrinting.PaddingInfo(3, 3, 3, 3, 100F);
        this.xrTable2.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow2});
        this.xrTable2.SizeF = new System.Drawing.SizeF(1169F, 25F);
        this.xrTable2.StylePriority.UseBorders = false;
        this.xrTable2.StylePriority.UseFont = false;
        this.xrTable2.StylePriority.UsePadding = false;
        this.xrTable2.StylePriority.UseTextAlignment = false;
        this.xrTable2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // xrTableRow2
        // 
        this.xrTableRow2.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell6,
            this.ma_sp,
            this.ten_sp,
            this.quycach,
            this.ngaygiao,
            this.sochungtu,
            this.ncu,
            this.dvt,
            this.sl,
            this.dongia,
            this.thanhtien,
            this.vat});
        this.xrTableRow2.Name = "xrTableRow2";
        this.xrTableRow2.Weight = 0.65934076989826074D;
        // 
        // xrTableCell6
        // 
        this.xrTableCell6.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell6.Name = "xrTableCell6";
        this.xrTableCell6.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
        this.xrTableCell6.StylePriority.UseBorders = false;
        this.xrTableCell6.StylePriority.UsePadding = false;
        this.xrTableCell6.StylePriority.UseTextAlignment = false;
        xrSummary1.Func = DevExpress.XtraReports.UI.SummaryFunc.RecordNumber;
        xrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
        this.xrTableCell6.Summary = xrSummary1;
        this.xrTableCell6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        this.xrTableCell6.Weight = 0.28735528401982857D;
        // 
        // ma_sp
        // 
        this.ma_sp.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.ma_sp.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ma_sp")});
        this.ma_sp.Name = "ma_sp";
        this.ma_sp.StylePriority.UseBorders = false;
        this.ma_sp.Weight = 0.59793668866283989D;
        // 
        // ten_sp
        // 
        this.ten_sp.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.ten_sp.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ten_sp")});
        this.ten_sp.Multiline = true;
        this.ten_sp.Name = "ten_sp";
        this.ten_sp.StylePriority.UseBorders = false;
        this.ten_sp.Weight = 1.4621987885102155D;
        // 
        // quycach
        // 
        this.quycach.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.quycach.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "quycach")});
        this.quycach.Multiline = true;
        this.quycach.Name = "quycach";
        this.quycach.StylePriority.UseBorders = false;
        this.quycach.Weight = 1.2976277926424691D;
        // 
        // ngaygiao
        // 
        this.ngaygiao.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.ngaygiao.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ngaygiao", "{0:dd/MM/yyyy}")});
        this.ngaygiao.Multiline = true;
        this.ngaygiao.Name = "ngaygiao";
        this.ngaygiao.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
        this.ngaygiao.StylePriority.UseBorders = false;
        this.ngaygiao.StylePriority.UsePadding = false;
        this.ngaygiao.StylePriority.UseTextAlignment = false;
        this.ngaygiao.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        this.ngaygiao.Weight = 0.59707689586594215D;
        // 
        // sochungtu
        // 
        this.sochungtu.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.sochungtu.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "sochungtu")});
        this.sochungtu.Name = "sochungtu";
        this.sochungtu.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
        this.sochungtu.StylePriority.UseBorders = false;
        this.sochungtu.StylePriority.UsePadding = false;
        this.sochungtu.StylePriority.UseTextAlignment = false;
        this.sochungtu.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        this.sochungtu.Weight = 0.7642393706049303D;
        // 
        // ncu
        // 
        this.ncu.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.ncu.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ncu")});
        this.ncu.Multiline = true;
        this.ncu.Name = "ncu";
        this.ncu.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
        this.ncu.StylePriority.UseBorders = false;
        this.ncu.StylePriority.UsePadding = false;
        this.ncu.StylePriority.UseTextAlignment = false;
        this.ncu.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        this.ncu.Weight = 1.1602759218698928D;
        // 
        // dvt
        // 
        this.dvt.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.dvt.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "dvt")});
        this.dvt.Multiline = true;
        this.dvt.Name = "dvt";
        this.dvt.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
        this.dvt.StylePriority.UseBorders = false;
        this.dvt.StylePriority.UsePadding = false;
        this.dvt.StylePriority.UseTextAlignment = false;
        this.dvt.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        this.dvt.Weight = 0.24942296144387266D;
        // 
        // sl
        // 
        this.sl.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.sl.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "sl", "{0:n2}")});
        this.sl.Name = "sl";
        this.sl.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0, 100F);
        this.sl.StylePriority.UseBorders = false;
        this.sl.StylePriority.UsePadding = false;
        this.sl.StylePriority.UseTextAlignment = false;
        this.sl.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        this.sl.Weight = 0.6002585383411656D;
        // 
        // dongia
        // 
        this.dongia.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.dongia.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "dongia", "{0:n0}")});
        this.dongia.Multiline = true;
        this.dongia.Name = "dongia";
        this.dongia.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0, 100F);
        this.dongia.StylePriority.UseBorders = false;
        this.dongia.StylePriority.UsePadding = false;
        this.dongia.StylePriority.UseTextAlignment = false;
        this.dongia.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        this.dongia.Weight = 0.66814081051700591D;
        // 
        // thanhtien
        // 
        this.thanhtien.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.thanhtien.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "thanhtien", "{0:n0}")});
        this.thanhtien.Multiline = true;
        this.thanhtien.Name = "thanhtien";
        this.thanhtien.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0, 100F);
        this.thanhtien.StylePriority.UseBorders = false;
        this.thanhtien.StylePriority.UsePadding = false;
        this.thanhtien.StylePriority.UseTextAlignment = false;
        this.thanhtien.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        this.thanhtien.Weight = 0.69453951667564273D;
        // 
        // vat
        // 
        this.vat.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.vat.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "vat")});
        this.vat.Multiline = true;
        this.vat.Name = "vat";
        this.vat.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0, 100F);
        this.vat.StylePriority.UseBorders = false;
        this.vat.StylePriority.UsePadding = false;
        this.vat.StylePriority.UseTextAlignment = false;
        this.vat.Text = "vat";
        this.vat.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        this.vat.Weight = 0.43809528783084817D;
        // 
        // TopMargin
        // 
        this.TopMargin.HeightF = 0F;
        this.TopMargin.Name = "TopMargin";
        this.TopMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
        this.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
        // 
        // BottomMargin
        // 
        this.BottomMargin.HeightF = 0F;
        this.BottomMargin.Name = "BottomMargin";
        this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
        this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
        // 
        // ReportHeader
        // 
        this.ReportHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.ngay,
            this.xrLabel10,
            this.tungay,
            this.xrLabel4,
            this.xrLabel1,
            this.xrLabel18,
            this.xrLabel17,
            this.xrLabel3,
            this.denngay});
        this.ReportHeader.HeightF = 124.5417F;
        this.ReportHeader.Name = "ReportHeader";
        // 
        // ngay
        // 
        this.ngay.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ngay", "{0:dd/MM/yyyy}")});
        this.ngay.Font = new System.Drawing.Font("Arial", 9F);
        this.ngay.LocationFloat = new DevExpress.Utils.PointFloat(863.4454F, 99.54169F);
        this.ngay.Multiline = true;
        this.ngay.Name = "ngay";
        this.ngay.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
        this.ngay.SizeF = new System.Drawing.SizeF(137F, 25F);
        this.ngay.StylePriority.UseFont = false;
        this.ngay.StylePriority.UsePadding = false;
        this.ngay.StylePriority.UseTextAlignment = false;
        this.ngay.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // xrLabel10
        // 
        this.xrLabel10.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
        this.xrLabel10.LocationFloat = new DevExpress.Utils.PointFloat(726.4454F, 99.54169F);
        this.xrLabel10.Multiline = true;
        this.xrLabel10.Name = "xrLabel10";
        this.xrLabel10.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
        this.xrLabel10.SizeF = new System.Drawing.SizeF(137F, 25F);
        this.xrLabel10.StylePriority.UseFont = false;
        this.xrLabel10.StylePriority.UsePadding = false;
        this.xrLabel10.StylePriority.UseTextAlignment = false;
        this.xrLabel10.Text = "Ngày in\r\n";
        this.xrLabel10.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        // 
        // tungay
        // 
        this.tungay.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "tungay", "{0:dd/MM/yyyy}")});
        this.tungay.Font = new System.Drawing.Font("Arial", 9F);
        this.tungay.LocationFloat = new DevExpress.Utils.PointFloat(315.4455F, 99.54169F);
        this.tungay.Multiline = true;
        this.tungay.Name = "tungay";
        this.tungay.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
        this.tungay.SizeF = new System.Drawing.SizeF(137F, 25F);
        this.tungay.StylePriority.UseFont = false;
        this.tungay.StylePriority.UsePadding = false;
        this.tungay.StylePriority.UseTextAlignment = false;
        this.tungay.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // xrLabel4
        // 
        this.xrLabel4.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
        this.xrLabel4.LocationFloat = new DevExpress.Utils.PointFloat(452.4455F, 99.54169F);
        this.xrLabel4.Multiline = true;
        this.xrLabel4.Name = "xrLabel4";
        this.xrLabel4.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
        this.xrLabel4.SizeF = new System.Drawing.SizeF(137F, 25F);
        this.xrLabel4.StylePriority.UseFont = false;
        this.xrLabel4.StylePriority.UsePadding = false;
        this.xrLabel4.StylePriority.UseTextAlignment = false;
        this.xrLabel4.Text = "Đến ngày\r\n";
        this.xrLabel4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        // 
        // xrLabel1
        // 
        this.xrLabel1.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
        this.xrLabel1.ForeColor = System.Drawing.Color.Black;
        this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 78.04169F);
        this.xrLabel1.Multiline = true;
        this.xrLabel1.Name = "xrLabel1";
        this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
        this.xrLabel1.SizeF = new System.Drawing.SizeF(1168.5F, 21.5F);
        this.xrLabel1.StylePriority.UseFont = false;
        this.xrLabel1.StylePriority.UseForeColor = false;
        this.xrLabel1.StylePriority.UseTextAlignment = false;
        this.xrLabel1.Text = "BÁO CÁO TÌNH TRẠNG MUA THEO MÃ VẬT TƯ";
        this.xrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
        // 
        // xrLabel18
        // 
        this.xrLabel18.Font = new System.Drawing.Font("Arial", 10F);
        this.xrLabel18.ForeColor = System.Drawing.Color.Black;
        this.xrLabel18.LocationFloat = new DevExpress.Utils.PointFloat(0F, 37.50002F);
        this.xrLabel18.Multiline = true;
        this.xrLabel18.Name = "xrLabel18";
        this.xrLabel18.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
        this.xrLabel18.SizeF = new System.Drawing.SizeF(1168.5F, 40.54169F);
        this.xrLabel18.StylePriority.UseFont = false;
        this.xrLabel18.StylePriority.UseForeColor = false;
        this.xrLabel18.StylePriority.UseTextAlignment = false;
        this.xrLabel18.Text = "Tam Hiep 2 Urban residential area,  Nui Thanh Commune, Danang City" +
", Viet Nam\r\nTel.: (84-235) 3567393   Fax:  (84-235) 3567494  Email: vinhg" +
"iachulai@yahoo.com\r\n";
        this.xrLabel18.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
        // 
        // xrLabel17
        // 
        this.xrLabel17.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
        this.xrLabel17.ForeColor = System.Drawing.Color.Black;
        this.xrLabel17.LocationFloat = new DevExpress.Utils.PointFloat(123.9583F, 0F);
        this.xrLabel17.Multiline = true;
        this.xrLabel17.Name = "xrLabel17";
        this.xrLabel17.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
        this.xrLabel17.SizeF = new System.Drawing.SizeF(920.5836F, 37.5F);
        this.xrLabel17.StylePriority.UseFont = false;
        this.xrLabel17.StylePriority.UseForeColor = false;
        this.xrLabel17.StylePriority.UseTextAlignment = false;
		this.xrLabel17.Text = "HOANG HUY HUNG COMPANY LIMITED";
        this.xrLabel17.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
        // 
        // xrLabel3
        // 
        this.xrLabel3.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
        this.xrLabel3.LocationFloat = new DevExpress.Utils.PointFloat(178.4455F, 99.54169F);
        this.xrLabel3.Multiline = true;
        this.xrLabel3.Name = "xrLabel3";
        this.xrLabel3.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
        this.xrLabel3.SizeF = new System.Drawing.SizeF(137F, 25F);
        this.xrLabel3.StylePriority.UseFont = false;
        this.xrLabel3.StylePriority.UsePadding = false;
        this.xrLabel3.StylePriority.UseTextAlignment = false;
        this.xrLabel3.Text = "Từ ngày\r\n";
        this.xrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        // 
        // denngay
        // 
        this.denngay.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "denngay", "{0:dd/MM/yyyy}")});
        this.denngay.Font = new System.Drawing.Font("Arial", 9F);
        this.denngay.LocationFloat = new DevExpress.Utils.PointFloat(589.4455F, 99.54169F);
        this.denngay.Multiline = true;
        this.denngay.Name = "denngay";
        this.denngay.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
        this.denngay.SizeF = new System.Drawing.SizeF(137F, 25F);
        this.denngay.StylePriority.UseFont = false;
        this.denngay.StylePriority.UsePadding = false;
        this.denngay.StylePriority.UseTextAlignment = false;
        this.denngay.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // ReportFooter
        // 
        this.ReportFooter.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTable3});
        this.ReportFooter.HeightF = 25F;
        this.ReportFooter.Name = "ReportFooter";
        // 
        // xrTable3
        // 
        this.xrTable3.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
        | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTable3.LocationFloat = new DevExpress.Utils.PointFloat(0.000125885F, 0F);
        this.xrTable3.Name = "xrTable3";
        this.xrTable3.Padding = new DevExpress.XtraPrinting.PaddingInfo(3, 3, 3, 3, 100F);
        this.xrTable3.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow3});
        this.xrTable3.SizeF = new System.Drawing.SizeF(1169F, 25F);
        this.xrTable3.StylePriority.UseBorders = false;
        this.xrTable3.StylePriority.UsePadding = false;
        this.xrTable3.StylePriority.UseTextAlignment = false;
        this.xrTable3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
        // 
        // xrTableRow3
        // 
        this.xrTableRow3.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell10,
            this.tong_sl,
            this.xrTableCell17,
            this.xrTableCell18,
            this.xrTableCell15});
        this.xrTableRow3.Name = "xrTableRow3";
        this.xrTableRow3.Weight = 1D;
        // 
        // xrTableCell10
        // 
        this.xrTableCell10.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell10.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
        this.xrTableCell10.Name = "xrTableCell10";
        this.xrTableCell10.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
        this.xrTableCell10.StylePriority.UseBorders = false;
        this.xrTableCell10.StylePriority.UseFont = false;
        this.xrTableCell10.StylePriority.UsePadding = false;
        this.xrTableCell10.StylePriority.UseTextAlignment = false;
        this.xrTableCell10.Text = "Tổng:";
        this.xrTableCell10.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        this.xrTableCell10.Weight = 3.4316085694367766D;
        // 
        // tong_sl
        // 
        this.tong_sl.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.tong_sl.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "sl")});
        this.tong_sl.Name = "tong_sl";
        this.tong_sl.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
        this.tong_sl.StylePriority.UseBorders = false;
        this.tong_sl.StylePriority.UsePadding = false;
        this.tong_sl.StylePriority.UseTextAlignment = false;
        xrSummary2.FormatString = "{0:n2}";
        xrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
        this.tong_sl.Summary = xrSummary2;
        this.tong_sl.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        this.tong_sl.Weight = 0.32104382268146792D;
        // 
        // xrTableCell17
        // 
        this.xrTableCell17.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell17.Multiline = true;
        this.xrTableCell17.Name = "xrTableCell17";
        this.xrTableCell17.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
        this.xrTableCell17.StylePriority.UseBorders = false;
        this.xrTableCell17.StylePriority.UsePadding = false;
        this.xrTableCell17.StylePriority.UseTextAlignment = false;
        this.xrTableCell17.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        this.xrTableCell17.Weight = 0.35734839707688093D;
        // 
        // xrTableCell18
        // 
        this.xrTableCell18.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell18.Multiline = true;
        this.xrTableCell18.Name = "xrTableCell18";
        this.xrTableCell18.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
        this.xrTableCell18.StylePriority.UseBorders = false;
        this.xrTableCell18.StylePriority.UsePadding = false;
        this.xrTableCell18.StylePriority.UseTextAlignment = false;
        this.xrTableCell18.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        this.xrTableCell18.Weight = 0.37146428510162371D;
        // 
        // PageHeader
        // 
        this.PageHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTable1});
        this.PageHeader.HeightF = 25F;
        this.PageHeader.Name = "PageHeader";
        // 
        // xrTable1
        // 
        this.xrTable1.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
        | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTable1.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
        this.xrTable1.LocationFloat = new DevExpress.Utils.PointFloat(9.934107E-05F, 0F);
        this.xrTable1.Name = "xrTable1";
        this.xrTable1.Padding = new DevExpress.XtraPrinting.PaddingInfo(3, 3, 3, 3, 100F);
        this.xrTable1.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow1});
        this.xrTable1.SizeF = new System.Drawing.SizeF(1169F, 25F);
        this.xrTable1.StylePriority.UseBorders = false;
        this.xrTable1.StylePriority.UseFont = false;
        this.xrTable1.StylePriority.UsePadding = false;
        this.xrTable1.StylePriority.UseTextAlignment = false;
        this.xrTable1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
        // 
        // xrTableRow1
        // 
        this.xrTableRow1.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell5,
            this.xrTableCell1,
            this.xrTableCell2,
            this.xrTableCell12,
            this.xrTableCell16,
            this.xrTableCell3,
            this.xrTableCell7,
            this.xrTableCell8,
            this.xrTableCell4,
            this.xrTableCell9,
            this.xrTableCell11,
            this.xrTableCell13});
        this.xrTableRow1.Name = "xrTableRow1";
        this.xrTableRow1.Weight = 1D;
        // 
        // xrTableCell5
        // 
        this.xrTableCell5.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell5.Name = "xrTableCell5";
        this.xrTableCell5.StylePriority.UseBorders = false;
        this.xrTableCell5.Text = "STT";
        this.xrTableCell5.Weight = 0.15484833617127325D;
        // 
        // xrTableCell1
        // 
        this.xrTableCell1.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell1.Name = "xrTableCell1";
        this.xrTableCell1.StylePriority.UseBorders = false;
        this.xrTableCell1.Text = "Mã Vật Tư";
        this.xrTableCell1.Weight = 0.32221336049029248D;
        // 
        // xrTableCell2
        // 
        this.xrTableCell2.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell2.Name = "xrTableCell2";
        this.xrTableCell2.StylePriority.UseBorders = false;
        this.xrTableCell2.Text = "Mô tả tên Vật Tư";
        this.xrTableCell2.Weight = 0.78794301474200457D;
        // 
        // xrTableCell12
        // 
        this.xrTableCell12.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell12.Multiline = true;
        this.xrTableCell12.Name = "xrTableCell12";
        this.xrTableCell12.StylePriority.UseBorders = false;
        this.xrTableCell12.Text = "Quy  Cách";
        this.xrTableCell12.Weight = 0.6992595000168722D;
        // 
        // xrTableCell16
        // 
        this.xrTableCell16.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell16.Multiline = true;
        this.xrTableCell16.Name = "xrTableCell16";
        this.xrTableCell16.StylePriority.UseBorders = false;
        this.xrTableCell16.Text = "Ngày giao";
        this.xrTableCell16.Weight = 0.32175030277356631D;
        // 
        // xrTableCell3
        // 
        this.xrTableCell3.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell3.Name = "xrTableCell3";
        this.xrTableCell3.StylePriority.UseBorders = false;
        this.xrTableCell3.Text = "Đơn mua vật tư";
        this.xrTableCell3.Weight = 0.41182930890296277D;
        // 
        // xrTableCell7
        // 
        this.xrTableCell7.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell7.Multiline = true;
        this.xrTableCell7.Name = "xrTableCell7";
        this.xrTableCell7.StylePriority.UseBorders = false;
        this.xrTableCell7.Text = "Nhà cung ứng";
        this.xrTableCell7.Weight = 0.62524494473009218D;
        // 
        // xrTableCell8
        // 
        this.xrTableCell8.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell8.Multiline = true;
        this.xrTableCell8.Name = "xrTableCell8";
        this.xrTableCell8.StylePriority.UseBorders = false;
        this.xrTableCell8.Text = "ĐVT";
        this.xrTableCell8.Weight = 0.13440805763163616D;
        // 
        // xrTableCell4
        // 
        this.xrTableCell4.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
        | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell4.Name = "xrTableCell4";
        this.xrTableCell4.StylePriority.UseBorders = false;
        this.xrTableCell4.Text = "SL";
        this.xrTableCell4.Weight = 0.32346446649352967D;
        // 
        // xrTableCell9
        // 
        this.xrTableCell9.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
        | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell9.Multiline = true;
        this.xrTableCell9.Name = "xrTableCell9";
        this.xrTableCell9.StylePriority.UseBorders = false;
        this.xrTableCell9.Text = "Đơn giá mua";
        this.xrTableCell9.Weight = 0.36004464482787935D;
        // 
        // xrTableCell11
        // 
        this.xrTableCell11.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
        | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell11.Multiline = true;
        this.xrTableCell11.Name = "xrTableCell11";
        this.xrTableCell11.StylePriority.UseBorders = false;
        this.xrTableCell11.Text = "Thành tiền";
        this.xrTableCell11.Weight = 0.37426976152647895D;
        // 
        // xrTableCell13
        // 
        this.xrTableCell13.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
        | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell13.Multiline = true;
        this.xrTableCell13.Name = "xrTableCell13";
        this.xrTableCell13.StylePriority.UseBorders = false;
        this.xrTableCell13.Text = "VAT";
        this.xrTableCell13.Weight = 0.23607899312623068D;
        // 
        // xrTableCell15
        // 
        this.xrTableCell15.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell15.Multiline = true;
        this.xrTableCell15.Name = "xrTableCell15";
        this.xrTableCell15.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
        this.xrTableCell15.StylePriority.UseBorders = false;
        this.xrTableCell15.StylePriority.UsePadding = false;
        this.xrTableCell15.StylePriority.UseTextAlignment = false;
        this.xrTableCell15.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        this.xrTableCell15.Weight = 0.23430788672933176D;
        // 
        // TinhHinhVatTu
        // 
        this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin,
            this.ReportHeader,
            this.ReportFooter,
            this.PageHeader});
        this.Landscape = true;
        this.Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0);
        this.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
        this.PageColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
        this.PageHeight = 827;
        this.PageWidth = 1169;
        this.PaperKind = System.Drawing.Printing.PaperKind.A4;
        this.Version = "21.2";
        ((System.ComponentModel.ISupportInitialize)(this.xrTable2)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.xrTable3)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

    }

    #endregion

    private XRTableCell vat;
    private XRTableCell xrTableCell13;
    private XRTableCell xrTableCell15;
}


//public class TinhHinhVatTu : DevExpress.XtraReports.UI.XtraReport
//{
//    private DevExpress.XtraReports.UI.DetailBand Detail;
//        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
//        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
//        private ReportHeaderBand ReportHeader;
//        private XRTable xrTable2;
//        private XRTableRow xrTableRow2;
//        private XRTableCell ma_sp;
//        private XRTableCell ten_sp;
//        private XRTableCell sochungtu;
//        private XRTableCell sl;
//        private ReportFooterBand ReportFooter;
//        private XRTable xrTable3;
//        private XRTableRow xrTableRow3;
//        private XRTableCell xrTableCell10;
//        private XRTableCell tong_sl;
//        private XRTableCell xrTableCell6;
//        private PageHeaderBand PageHeader;
//        private XRTable xrTable1;
//        private XRTableRow xrTableRow1;
//        private XRTableCell xrTableCell5;
//        private XRTableCell xrTableCell1;
//        private XRTableCell xrTableCell2;
//        private XRTableCell xrTableCell3;
//        private XRTableCell xrTableCell4;
//        private XRLabel ngay;
//        private XRLabel xrLabel10;
//        private XRLabel tungay;
//        private XRLabel xrLabel4;
//        private XRLabel xrLabel1;
//        private XRLabel xrLabel18;
//        private XRLabel xrLabel17;
//        private XRLabel xrLabel3;
//        private XRLabel denngay;
//        private XRTableCell ngaygiao;
//        private XRTableCell xrTableCell16;
//        private XRTableCell ncu;
//        private XRTableCell dvt;
//        private XRTableCell dongia;
//        private XRTableCell thanhtien;
//        private XRTableCell xrTableCell17;
//        private XRTableCell xrTableCell18;
//        private XRTableCell xrTableCell7;
//        private XRTableCell xrTableCell8;
//        private XRTableCell xrTableCell9;
//        private XRTableCell xrTableCell11;
//        private XRTableCell xrTableCell12;
//        private XRTableCell quycach;

//        /// <summary>
//        /// Required designer variable.
//        /// </summary>
//        private System.ComponentModel.IContainer components = null;

//        public TinhHinhVatTu()
//        {
//            InitializeComponent();
//            //
//            // TODO: Add constructor logic here
//            //
//        }

//        /// <summary> 
//        /// Clean up any resources being used.
//        /// </summary>
//        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//            {
//                components.Dispose();
//            }
//            base.Dispose(disposing);
//        }

//        #region Designer generated code

//        /// <summary>
//        /// Required method for Designer support - do not modify
//        /// the contents of this method with the code editor.
//        /// </summary>
//        private void InitializeComponent()
//        {
//            DevExpress.XtraReports.UI.XRSummary xrSummary1 = new DevExpress.XtraReports.UI.XRSummary();
//            DevExpress.XtraReports.UI.XRSummary xrSummary2 = new DevExpress.XtraReports.UI.XRSummary();
//            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
//            this.xrTable2 = new DevExpress.XtraReports.UI.XRTable();
//            this.xrTableRow2 = new DevExpress.XtraReports.UI.XRTableRow();
//            this.xrTableCell6 = new DevExpress.XtraReports.UI.XRTableCell();
//            this.ma_sp = new DevExpress.XtraReports.UI.XRTableCell();
//            this.ten_sp = new DevExpress.XtraReports.UI.XRTableCell();
//            this.ngaygiao = new DevExpress.XtraReports.UI.XRTableCell();
//            this.sochungtu = new DevExpress.XtraReports.UI.XRTableCell();
//            this.ncu = new DevExpress.XtraReports.UI.XRTableCell();
//            this.dvt = new DevExpress.XtraReports.UI.XRTableCell();
//            this.sl = new DevExpress.XtraReports.UI.XRTableCell();
//            this.dongia = new DevExpress.XtraReports.UI.XRTableCell();
//            this.thanhtien = new DevExpress.XtraReports.UI.XRTableCell();
//            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
//            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
//            this.ReportHeader = new DevExpress.XtraReports.UI.ReportHeaderBand();
//            this.ngay = new DevExpress.XtraReports.UI.XRLabel();
//            this.xrLabel10 = new DevExpress.XtraReports.UI.XRLabel();
//            this.tungay = new DevExpress.XtraReports.UI.XRLabel();
//            this.xrLabel4 = new DevExpress.XtraReports.UI.XRLabel();
//            this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
//            this.xrLabel18 = new DevExpress.XtraReports.UI.XRLabel();
//            this.xrLabel17 = new DevExpress.XtraReports.UI.XRLabel();
//            this.xrLabel3 = new DevExpress.XtraReports.UI.XRLabel();
//            this.denngay = new DevExpress.XtraReports.UI.XRLabel();
//            this.ReportFooter = new DevExpress.XtraReports.UI.ReportFooterBand();
//            this.xrTable3 = new DevExpress.XtraReports.UI.XRTable();
//            this.xrTableRow3 = new DevExpress.XtraReports.UI.XRTableRow();
//            this.xrTableCell10 = new DevExpress.XtraReports.UI.XRTableCell();
//            this.tong_sl = new DevExpress.XtraReports.UI.XRTableCell();
//            this.xrTableCell17 = new DevExpress.XtraReports.UI.XRTableCell();
//            this.xrTableCell18 = new DevExpress.XtraReports.UI.XRTableCell();
//            this.PageHeader = new DevExpress.XtraReports.UI.PageHeaderBand();
//            this.xrTable1 = new DevExpress.XtraReports.UI.XRTable();
//            this.xrTableRow1 = new DevExpress.XtraReports.UI.XRTableRow();
//            this.xrTableCell5 = new DevExpress.XtraReports.UI.XRTableCell();
//            this.xrTableCell1 = new DevExpress.XtraReports.UI.XRTableCell();
//            this.xrTableCell2 = new DevExpress.XtraReports.UI.XRTableCell();
//            this.xrTableCell16 = new DevExpress.XtraReports.UI.XRTableCell();
//            this.xrTableCell3 = new DevExpress.XtraReports.UI.XRTableCell();
//            this.xrTableCell7 = new DevExpress.XtraReports.UI.XRTableCell();
//            this.xrTableCell8 = new DevExpress.XtraReports.UI.XRTableCell();
//            this.xrTableCell4 = new DevExpress.XtraReports.UI.XRTableCell();
//            this.xrTableCell9 = new DevExpress.XtraReports.UI.XRTableCell();
//            this.xrTableCell11 = new DevExpress.XtraReports.UI.XRTableCell();
//            this.xrTableCell12 = new DevExpress.XtraReports.UI.XRTableCell();
//            this.quycach = new DevExpress.XtraReports.UI.XRTableCell();
//            ((System.ComponentModel.ISupportInitialize)(this.xrTable2)).BeginInit();
//            ((System.ComponentModel.ISupportInitialize)(this.xrTable3)).BeginInit();
//            ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).BeginInit();
//            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
//            // 
//            // Detail
//            // 
//            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
//            this.xrTable2});
//            this.Detail.HeightF = 25F;
//            this.Detail.Name = "Detail";
//            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
//            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
//            // 
//            // xrTable2
//            // 
//            this.xrTable2.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
//            | DevExpress.XtraPrinting.BorderSide.Right) 
//            | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.xrTable2.Font = new System.Drawing.Font("Times New Roman", 9.75F);
//            this.xrTable2.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
//            this.xrTable2.Name = "xrTable2";
//            this.xrTable2.Padding = new DevExpress.XtraPrinting.PaddingInfo(3, 3, 3, 3, 100F);
//            this.xrTable2.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
//            this.xrTableRow2});
//            this.xrTable2.SizeF = new System.Drawing.SizeF(1169F, 25F);
//            this.xrTable2.StylePriority.UseBorders = false;
//            this.xrTable2.StylePriority.UseFont = false;
//            this.xrTable2.StylePriority.UsePadding = false;
//            this.xrTable2.StylePriority.UseTextAlignment = false;
//            this.xrTable2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
//            // 
//            // xrTableRow2
//            // 
//            this.xrTableRow2.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
//            this.xrTableCell6,
//            this.ma_sp,
//            this.ten_sp,
//            this.quycach,
//            this.ngaygiao,
//            this.sochungtu,
//            this.ncu,
//            this.dvt,
//            this.sl,
//            this.dongia,
//            this.thanhtien});
//            this.xrTableRow2.Name = "xrTableRow2";
//            this.xrTableRow2.Weight = 0.65934076989826074D;
//            // 
//            // xrTableCell6
//            // 
//            this.xrTableCell6.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.xrTableCell6.Name = "xrTableCell6";
//            this.xrTableCell6.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
//            this.xrTableCell6.StylePriority.UseBorders = false;
//            this.xrTableCell6.StylePriority.UsePadding = false;
//            this.xrTableCell6.StylePriority.UseTextAlignment = false;
//            xrSummary1.Func = DevExpress.XtraReports.UI.SummaryFunc.RecordNumber;
//            xrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
//            this.xrTableCell6.Summary = xrSummary1;
//            this.xrTableCell6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
//            this.xrTableCell6.Weight = 0.28735528401982857D;
//            // 
//            // ma_sp
//            // 
//            this.ma_sp.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.ma_sp.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
//            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ma_sp")});
//            this.ma_sp.Name = "ma_sp";
//            this.ma_sp.StylePriority.UseBorders = false;
//            this.ma_sp.Weight = 0.59793668866283989D;
//            // 
//            // ten_sp
//            // 
//            this.ten_sp.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.ten_sp.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
//            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ten_sp")});
//            this.ten_sp.Multiline = true;
//            this.ten_sp.Name = "ten_sp";
//            this.ten_sp.StylePriority.UseBorders = false;
//            this.ten_sp.Weight = 1.4621987885102155D;
//            // 
//            // ngaygiao
//            // 
//            this.ngaygiao.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.ngaygiao.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
//            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ngaygiao", "{0:dd/MM/yyyy}")});
//            this.ngaygiao.Multiline = true;
//            this.ngaygiao.Name = "ngaygiao";
//            this.ngaygiao.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
//            this.ngaygiao.StylePriority.UseBorders = false;
//            this.ngaygiao.StylePriority.UsePadding = false;
//            this.ngaygiao.StylePriority.UseTextAlignment = false;
//            this.ngaygiao.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
//            this.ngaygiao.Weight = 0.502795917531465D;
//            // 
//            // sochungtu
//            // 
//            this.sochungtu.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.sochungtu.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
//            new DevExpress.XtraReports.UI.XRBinding("Text", null, "sochungtu")});
//            this.sochungtu.Name = "sochungtu";
//            this.sochungtu.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
//            this.sochungtu.StylePriority.UseBorders = false;
//            this.sochungtu.StylePriority.UsePadding = false;
//            this.sochungtu.StylePriority.UseTextAlignment = false;
//            this.sochungtu.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
//            this.sochungtu.Weight = 0.7642393706049303D;
//            // 
//            // ncu
//            // 
//            this.ncu.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.ncu.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
//            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ncu")});
//            this.ncu.Multiline = true;
//            this.ncu.Name = "ncu";
//            this.ncu.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
//            this.ncu.StylePriority.UseBorders = false;
//            this.ncu.StylePriority.UsePadding = false;
//            this.ncu.StylePriority.UseTextAlignment = false;
//            this.ncu.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
//            this.ncu.Weight = 1.1602759218698928D;
//            // 
//            // dvt
//            // 
//            this.dvt.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.dvt.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
//            new DevExpress.XtraReports.UI.XRBinding("Text", null, "dvt")});
//            this.dvt.Multiline = true;
//            this.dvt.Name = "dvt";
//            this.dvt.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
//            this.dvt.StylePriority.UseBorders = false;
//            this.dvt.StylePriority.UsePadding = false;
//            this.dvt.StylePriority.UseTextAlignment = false;
//            this.dvt.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
//            this.dvt.Weight = 0.24942296144387266D;
//            // 
//            // sl
//            // 
//            this.sl.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right) 
//            | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.sl.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
//            new DevExpress.XtraReports.UI.XRBinding("Text", null, "sl", "{0:n2}")});
//            this.sl.Name = "sl";
//            this.sl.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0, 100F);
//            this.sl.StylePriority.UseBorders = false;
//            this.sl.StylePriority.UsePadding = false;
//            this.sl.StylePriority.UseTextAlignment = false;
//            this.sl.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
//            this.sl.Weight = 0.6002585383411656D;
//            // 
//            // dongia
//            // 
//            this.dongia.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right) 
//            | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.dongia.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
//            new DevExpress.XtraReports.UI.XRBinding("Text", null, "dongia", "{0:n0}")});
//            this.dongia.Multiline = true;
//            this.dongia.Name = "dongia";
//            this.dongia.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0, 100F);
//            this.dongia.StylePriority.UseBorders = false;
//            this.dongia.StylePriority.UsePadding = false;
//            this.dongia.StylePriority.UseTextAlignment = false;
//            this.dongia.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
//            this.dongia.Weight = 0.6002585383411656D;
//            // 
//            // thanhtien
//            // 
//            this.thanhtien.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right) 
//            | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.thanhtien.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
//            new DevExpress.XtraReports.UI.XRBinding("Text", null, "thanhtien", "{0:n0}")});
//            this.thanhtien.Multiline = true;
//            this.thanhtien.Name = "thanhtien";
//            this.thanhtien.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 5, 0, 0, 100F);
//            this.thanhtien.StylePriority.UseBorders = false;
//            this.thanhtien.StylePriority.UsePadding = false;
//            this.thanhtien.StylePriority.UseTextAlignment = false;
//            this.thanhtien.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
//            this.thanhtien.Weight = 0.6002585383411656D;
//            // 
//            // TopMargin
//            // 
//            this.TopMargin.HeightF = 0F;
//            this.TopMargin.Name = "TopMargin";
//            this.TopMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
//            this.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
//            // 
//            // BottomMargin
//            // 
//            this.BottomMargin.HeightF = 0F;
//            this.BottomMargin.Name = "BottomMargin";
//            this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
//            this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
//            // 
//            // ReportHeader
//            // 
//            this.ReportHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
//            this.ngay,
//            this.xrLabel10,
//            this.tungay,
//            this.xrLabel4,
//            this.xrLabel1,
//            this.xrLabel18,
//            this.xrLabel17,
//            this.xrLabel3,
//            this.denngay});
//            this.ReportHeader.HeightF = 124.5417F;
//            this.ReportHeader.Name = "ReportHeader";
//            // 
//            // ngay
//            // 
//            this.ngay.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
//            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ngay", "{0:dd/MM/yyyy}")});
//            this.ngay.Font = new System.Drawing.Font("Arial", 9F);
//            this.ngay.LocationFloat = new DevExpress.Utils.PointFloat(863.4454F, 99.54169F);
//            this.ngay.Multiline = true;
//            this.ngay.Name = "ngay";
//            this.ngay.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
//            this.ngay.SizeF = new System.Drawing.SizeF(137F, 25F);
//            this.ngay.StylePriority.UseFont = false;
//            this.ngay.StylePriority.UsePadding = false;
//            this.ngay.StylePriority.UseTextAlignment = false;
//            this.ngay.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
//            // 
//            // xrLabel10
//            // 
//            this.xrLabel10.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
//            this.xrLabel10.LocationFloat = new DevExpress.Utils.PointFloat(726.4454F, 99.54169F);
//            this.xrLabel10.Multiline = true;
//            this.xrLabel10.Name = "xrLabel10";
//            this.xrLabel10.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
//            this.xrLabel10.SizeF = new System.Drawing.SizeF(137F, 25F);
//            this.xrLabel10.StylePriority.UseFont = false;
//            this.xrLabel10.StylePriority.UsePadding = false;
//            this.xrLabel10.StylePriority.UseTextAlignment = false;
//            this.xrLabel10.Text = "Ngày in\r\n";
//            this.xrLabel10.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
//            // 
//            // tungay
//            // 
//            this.tungay.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
//            new DevExpress.XtraReports.UI.XRBinding("Text", null, "tungay", "{0:dd/MM/yyyy}")});
//            this.tungay.Font = new System.Drawing.Font("Arial", 9F);
//            this.tungay.LocationFloat = new DevExpress.Utils.PointFloat(315.4455F, 99.54169F);
//            this.tungay.Multiline = true;
//            this.tungay.Name = "tungay";
//            this.tungay.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
//            this.tungay.SizeF = new System.Drawing.SizeF(137F, 25F);
//            this.tungay.StylePriority.UseFont = false;
//            this.tungay.StylePriority.UsePadding = false;
//            this.tungay.StylePriority.UseTextAlignment = false;
//            this.tungay.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
//            // 
//            // xrLabel4
//            // 
//            this.xrLabel4.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
//            this.xrLabel4.LocationFloat = new DevExpress.Utils.PointFloat(452.4455F, 99.54169F);
//            this.xrLabel4.Multiline = true;
//            this.xrLabel4.Name = "xrLabel4";
//            this.xrLabel4.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
//            this.xrLabel4.SizeF = new System.Drawing.SizeF(137F, 25F);
//            this.xrLabel4.StylePriority.UseFont = false;
//            this.xrLabel4.StylePriority.UsePadding = false;
//            this.xrLabel4.StylePriority.UseTextAlignment = false;
//            this.xrLabel4.Text = "Đến ngày\r\n";
//            this.xrLabel4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
//            // 
//            // xrLabel1
//            // 
//            this.xrLabel1.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
//            this.xrLabel1.ForeColor = System.Drawing.Color.Black;
//            this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 78.04169F);
//            this.xrLabel1.Multiline = true;
//            this.xrLabel1.Name = "xrLabel1";
//            this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
//            this.xrLabel1.SizeF = new System.Drawing.SizeF(1168.5F, 21.5F);
//            this.xrLabel1.StylePriority.UseFont = false;
//            this.xrLabel1.StylePriority.UseForeColor = false;
//            this.xrLabel1.StylePriority.UseTextAlignment = false;
//            this.xrLabel1.Text = "BÁO CÁO TÌNH TRẠNG MUA THEO MÃ VẬT TƯ";
//            this.xrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
//            // 
//            // xrLabel18
//            // 
//            this.xrLabel18.Font = new System.Drawing.Font("Arial", 10F);
//            this.xrLabel18.ForeColor = System.Drawing.Color.Black;
//            this.xrLabel18.LocationFloat = new DevExpress.Utils.PointFloat(0F, 37.50002F);
//            this.xrLabel18.Multiline = true;
//            this.xrLabel18.Name = "xrLabel18";
//            this.xrLabel18.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
//            this.xrLabel18.SizeF = new System.Drawing.SizeF(1168.5F, 40.54169F);
//            this.xrLabel18.StylePriority.UseFont = false;
//            this.xrLabel18.StylePriority.UseForeColor = false;
//            this.xrLabel18.StylePriority.UseTextAlignment = false;
//            this.xrLabel18.Text = "Northern Chu Lai Industrial Zone, Tam Hiep Community, Nui Thanh Ward, Quang Nam P" +
//    "rovince, Viet Nam\r\nTel.: (84-235) 3567393   Fax:  (84-235) 3567494  Email: vinhg" +
//    "iachulai@yahoo.com\r\n";
//            this.xrLabel18.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
//            // 
//            // xrLabel17
//            // 
//            this.xrLabel17.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
//            this.xrLabel17.ForeColor = System.Drawing.Color.Black;
//            this.xrLabel17.LocationFloat = new DevExpress.Utils.PointFloat(123.9583F, 0F);
//            this.xrLabel17.Multiline = true;
//            this.xrLabel17.Name = "xrLabel17";
//            this.xrLabel17.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
//            this.xrLabel17.SizeF = new System.Drawing.SizeF(920.5836F, 37.5F);
//            this.xrLabel17.StylePriority.UseFont = false;
//            this.xrLabel17.StylePriority.UseForeColor = false;
//            this.xrLabel17.StylePriority.UseTextAlignment = false;
//            this.xrLabel17.Text = "VINH GIA COMPANY LIMITED";
//            this.xrLabel17.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
//            // 
//            // xrLabel3
//            // 
//            this.xrLabel3.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
//            this.xrLabel3.LocationFloat = new DevExpress.Utils.PointFloat(178.4455F, 99.54169F);
//            this.xrLabel3.Multiline = true;
//            this.xrLabel3.Name = "xrLabel3";
//            this.xrLabel3.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
//            this.xrLabel3.SizeF = new System.Drawing.SizeF(137F, 25F);
//            this.xrLabel3.StylePriority.UseFont = false;
//            this.xrLabel3.StylePriority.UsePadding = false;
//            this.xrLabel3.StylePriority.UseTextAlignment = false;
//            this.xrLabel3.Text = "Từ ngày\r\n";
//            this.xrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
//            // 
//            // denngay
//            // 
//            this.denngay.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
//            new DevExpress.XtraReports.UI.XRBinding("Text", null, "denngay", "{0:dd/MM/yyyy}")});
//            this.denngay.Font = new System.Drawing.Font("Arial", 9F);
//            this.denngay.LocationFloat = new DevExpress.Utils.PointFloat(589.4455F, 99.54169F);
//            this.denngay.Multiline = true;
//            this.denngay.Name = "denngay";
//            this.denngay.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
//            this.denngay.SizeF = new System.Drawing.SizeF(137F, 25F);
//            this.denngay.StylePriority.UseFont = false;
//            this.denngay.StylePriority.UsePadding = false;
//            this.denngay.StylePriority.UseTextAlignment = false;
//            this.denngay.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
//            // 
//            // ReportFooter
//            // 
//            this.ReportFooter.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
//            this.xrTable3});
//            this.ReportFooter.HeightF = 25F;
//            this.ReportFooter.Name = "ReportFooter";
//            // 
//            // xrTable3
//            // 
//            this.xrTable3.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
//            | DevExpress.XtraPrinting.BorderSide.Right) 
//            | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.xrTable3.LocationFloat = new DevExpress.Utils.PointFloat(0.000125885F, 0F);
//            this.xrTable3.Name = "xrTable3";
//            this.xrTable3.Padding = new DevExpress.XtraPrinting.PaddingInfo(3, 3, 3, 3, 100F);
//            this.xrTable3.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
//            this.xrTableRow3});
//            this.xrTable3.SizeF = new System.Drawing.SizeF(1168.999F, 25F);
//            this.xrTable3.StylePriority.UseBorders = false;
//            this.xrTable3.StylePriority.UsePadding = false;
//            this.xrTable3.StylePriority.UseTextAlignment = false;
//            this.xrTable3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
//            // 
//            // xrTableRow3
//            // 
//            this.xrTableRow3.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
//            this.xrTableCell10,
//            this.tong_sl,
//            this.xrTableCell17,
//            this.xrTableCell18});
//            this.xrTableRow3.Name = "xrTableRow3";
//            this.xrTableRow3.Weight = 1D;
//            // 
//            // xrTableCell10
//            // 
//            this.xrTableCell10.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.xrTableCell10.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
//            this.xrTableCell10.Name = "xrTableCell10";
//            this.xrTableCell10.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
//            this.xrTableCell10.StylePriority.UseBorders = false;
//            this.xrTableCell10.StylePriority.UseFont = false;
//            this.xrTableCell10.StylePriority.UsePadding = false;
//            this.xrTableCell10.StylePriority.UseTextAlignment = false;
//            this.xrTableCell10.Text = "Tổng:";
//            this.xrTableCell10.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
//            this.xrTableCell10.Weight = 3.4316085694367766D;
//            // 
//            // tong_sl
//            // 
//            this.tong_sl.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right) 
//            | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.tong_sl.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
//            new DevExpress.XtraReports.UI.XRBinding("Text", null, "sl")});
//            this.tong_sl.Name = "tong_sl";
//            this.tong_sl.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
//            this.tong_sl.StylePriority.UseBorders = false;
//            this.tong_sl.StylePriority.UsePadding = false;
//            this.tong_sl.StylePriority.UseTextAlignment = false;
//            xrSummary2.FormatString = "{0:n2}";
//            xrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
//            this.tong_sl.Summary = xrSummary2;
//            this.tong_sl.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
//            this.tong_sl.Weight = 0.32104382268146792D;
//            // 
//            // xrTableCell17
//            // 
//            this.xrTableCell17.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right) 
//            | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.xrTableCell17.Multiline = true;
//            this.xrTableCell17.Name = "xrTableCell17";
//            this.xrTableCell17.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
//            this.xrTableCell17.StylePriority.UseBorders = false;
//            this.xrTableCell17.StylePriority.UsePadding = false;
//            this.xrTableCell17.StylePriority.UseTextAlignment = false;
//            this.xrTableCell17.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
//            this.xrTableCell17.Weight = 0.3210422164929212D;
//            // 
//            // xrTableCell18
//            // 
//            this.xrTableCell18.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right) 
//            | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.xrTableCell18.Multiline = true;
//            this.xrTableCell18.Name = "xrTableCell18";
//            this.xrTableCell18.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
//            this.xrTableCell18.StylePriority.UseBorders = false;
//            this.xrTableCell18.StylePriority.UsePadding = false;
//            this.xrTableCell18.StylePriority.UseTextAlignment = false;
//            this.xrTableCell18.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
//            this.xrTableCell18.Weight = 0.32103917620745759D;
//            // 
//            // PageHeader
//            // 
//            this.PageHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
//            this.xrTable1});
//            this.PageHeader.HeightF = 25F;
//            this.PageHeader.Name = "PageHeader";
//            // 
//            // xrTable1
//            // 
//            this.xrTable1.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
//            | DevExpress.XtraPrinting.BorderSide.Right) 
//            | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.xrTable1.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
//            this.xrTable1.LocationFloat = new DevExpress.Utils.PointFloat(9.934107E-05F, 0F);
//            this.xrTable1.Name = "xrTable1";
//            this.xrTable1.Padding = new DevExpress.XtraPrinting.PaddingInfo(3, 3, 3, 3, 100F);
//            this.xrTable1.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
//            this.xrTableRow1});
//            this.xrTable1.SizeF = new System.Drawing.SizeF(1169F, 25F);
//            this.xrTable1.StylePriority.UseBorders = false;
//            this.xrTable1.StylePriority.UseFont = false;
//            this.xrTable1.StylePriority.UsePadding = false;
//            this.xrTable1.StylePriority.UseTextAlignment = false;
//            this.xrTable1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
//            // 
//            // xrTableRow1
//            // 
//            this.xrTableRow1.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
//            this.xrTableCell5,
//            this.xrTableCell1,
//            this.xrTableCell2,
//            this.xrTableCell12,
//            this.xrTableCell16,
//            this.xrTableCell3,
//            this.xrTableCell7,
//            this.xrTableCell8,
//            this.xrTableCell4,
//            this.xrTableCell9,
//            this.xrTableCell11});
//            this.xrTableRow1.Name = "xrTableRow1";
//            this.xrTableRow1.Weight = 1D;
//            // 
//            // xrTableCell5
//            // 
//            this.xrTableCell5.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
//            | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.xrTableCell5.Name = "xrTableCell5";
//            this.xrTableCell5.StylePriority.UseBorders = false;
//            this.xrTableCell5.Text = "STT";
//            this.xrTableCell5.Weight = 0.15484833617127325D;
//            // 
//            // xrTableCell1
//            // 
//            this.xrTableCell1.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
//            | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.xrTableCell1.Name = "xrTableCell1";
//            this.xrTableCell1.StylePriority.UseBorders = false;
//            this.xrTableCell1.Text = "Mã Vật Tư";
//            this.xrTableCell1.Weight = 0.32221336049029248D;
//            // 
//            // xrTableCell2
//            // 
//            this.xrTableCell2.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
//            | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.xrTableCell2.Name = "xrTableCell2";
//            this.xrTableCell2.StylePriority.UseBorders = false;
//            this.xrTableCell2.Text = "Mô tả tên Vật Tư";
//            this.xrTableCell2.Weight = 0.78794301474200457D;
//            // 
//            // xrTableCell16
//            // 
//            this.xrTableCell16.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
//            | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.xrTableCell16.Multiline = true;
//            this.xrTableCell16.Name = "xrTableCell16";
//            this.xrTableCell16.StylePriority.UseBorders = false;
//            this.xrTableCell16.Text = "Ngày giao";
//            this.xrTableCell16.Weight = 0.27094466663749084D;
//            // 
//            // xrTableCell3
//            // 
//            this.xrTableCell3.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
//            | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.xrTableCell3.Name = "xrTableCell3";
//            this.xrTableCell3.StylePriority.UseBorders = false;
//            this.xrTableCell3.Text = "Đơn mua vật tư";
//            this.xrTableCell3.Weight = 0.41182930890296277D;
//            // 
//            // xrTableCell7
//            // 
//            this.xrTableCell7.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
//            | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.xrTableCell7.Multiline = true;
//            this.xrTableCell7.Name = "xrTableCell7";
//            this.xrTableCell7.StylePriority.UseBorders = false;
//            this.xrTableCell7.Text = "Nhà cung ứng";
//            this.xrTableCell7.Weight = 0.62524494473009218D;
//            // 
//            // xrTableCell8
//            // 
//            this.xrTableCell8.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
//            | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.xrTableCell8.Multiline = true;
//            this.xrTableCell8.Name = "xrTableCell8";
//            this.xrTableCell8.StylePriority.UseBorders = false;
//            this.xrTableCell8.Text = "ĐVT";
//            this.xrTableCell8.Weight = 0.13440805763163616D;
//            // 
//            // xrTableCell4
//            // 
//            this.xrTableCell4.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
//            | DevExpress.XtraPrinting.BorderSide.Right) 
//            | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.xrTableCell4.Name = "xrTableCell4";
//            this.xrTableCell4.StylePriority.UseBorders = false;
//            this.xrTableCell4.Text = "SL";
//            this.xrTableCell4.Weight = 0.32346446649352967D;
//            // 
//            // xrTableCell9
//            // 
//            this.xrTableCell9.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
//            | DevExpress.XtraPrinting.BorderSide.Right) 
//            | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.xrTableCell9.Multiline = true;
//            this.xrTableCell9.Name = "xrTableCell9";
//            this.xrTableCell9.StylePriority.UseBorders = false;
//            this.xrTableCell9.Text = "Đơn giá mua";
//            this.xrTableCell9.Weight = 0.32346446649352967D;
//            // 
//            // xrTableCell11
//            // 
//            this.xrTableCell11.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
//            | DevExpress.XtraPrinting.BorderSide.Right) 
//            | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.xrTableCell11.Multiline = true;
//            this.xrTableCell11.Name = "xrTableCell11";
//            this.xrTableCell11.StylePriority.UseBorders = false;
//            this.xrTableCell11.Text = "Thành tiền";
//            this.xrTableCell11.Weight = 0.32346446649352967D;
//            // 
//            // xrTableCell12
//            // 
//            this.xrTableCell12.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
//            | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.xrTableCell12.Multiline = true;
//            this.xrTableCell12.Name = "xrTableCell12";
//            this.xrTableCell12.StylePriority.UseBorders = false;
//            this.xrTableCell12.Text = "Quy  Cách";
//            this.xrTableCell12.Weight = 0.75006513615294768D;
//            // 
//            // quycach
//            // 
//            this.quycach.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
//            this.quycach.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
//            new DevExpress.XtraReports.UI.XRBinding("Text", null, "quycach")});
//            this.quycach.Multiline = true;
//            this.quycach.Name = "quycach";
//            this.quycach.StylePriority.UseBorders = false;
//            this.quycach.Weight = 1.3919087709769462D;
//            // 
//            // TinhHinhVatTu
//            // 
//            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
//            this.Detail,
//            this.TopMargin,
//            this.BottomMargin,
//            this.ReportHeader,
//            this.ReportFooter,
//            this.PageHeader});
//            this.Landscape = true;
//            this.Margins = new System.Drawing.Printing.Margins(0, 0, 0, 0);
//            this.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
//            this.PageHeight = 827;
//            this.PageWidth = 1169;
//            this.PaperKind = System.Drawing.Printing.PaperKind.A4;
//            this.Version = "20.1";
//            ((System.ComponentModel.ISupportInitialize)(this.xrTable2)).EndInit();
//            ((System.ComponentModel.ISupportInitialize)(this.xrTable3)).EndInit();
//            ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).EndInit();
//            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

//        }

//        #endregion
//}