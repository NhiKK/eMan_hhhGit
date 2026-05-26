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

public partial class PrintControllers_MD_00_XuatBan_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        EntityContext db = new EntityContext();
        rptPhieuXuatKho report = new rptPhieuXuatKho();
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
        string md_xuatban_id = context.Request.QueryString["md_xuatban_id"];
        string khoden = context.Request.QueryString["khoden"];
        md_xuatban xb = db.md_xuatban.Where(s => s.md_xuatban_id == md_xuatban_id).Take(1).FirstOrDefault();
        /*md_doitackinhdoanh dtkd = db.md_doitackinhdoanh.Where(s => s.md_doitackinhdoanh_id == xb.md_doitackinhdoanh_id).Take(1).FirstOrDefault(); */
		//string pxkt = "order by xb_cdh.ngaytao asc";
		//if(xb.xuat_thanhly == 1)
			//pxkt =  "order by xb_cdh.ngaytao asc";

        string sql = string.Format(@"
		SELECT GETDATE() AS ngay,
			   xb.donhang_thamchieu AS sochungtu,
			   xb.sctdathang AS so_dsdh,
			   xb.ngaychuyen AS ngay_xuat_,
			   N'CÔNG TY TNHH VINH GIA' AS ncc,
			   dsdh.diachigiaohang AS noi_giaohang,
			   sp.ma_sanpham AS ma,
			   ddsdh.ma_sanpham_khach2 AS ten,
			   sp.mota_tiengviet AS mota_tiengviet,
			   dvtsp.ten_dvt AS dvt,
			   (cast(ddsdh.sl_outer AS nvarchar) + ' ' + ddsdh.dvt_outer) AS dong_goi,
			   ddsdh.sl_dathang AS sl,
			   /*ddsdh.sl_dagiao AS sl_daxuat,*/
			   (CASE
					WHEN ddsdh.sl_dagiao is null THEN xb_cdh.sl_daxuat
					ELSE ddsdh.sl_dagiao
				END) AS sl_daxuat,
			   xb_cdh.tong_sl_xuat AS sl_yeucau,
			   (CASE
					WHEN xb.trangthai = 'SOANTHAO' THEN NULL
					ELSE xb_cdh.sl_xuat
				END) AS sl_thucxuat,
			   (CASE
					WHEN ddsdh.sl_outer <= 0 THEN 0
					ELSE ROUND((ddsdh.sl_dathang / ddsdh.sl_outer), 1)
				END) AS s_kien,
			   '' AS so_kien,
			   xb_cdh.mota AS ghichu,
			   (xb.mota + ' ' + (CASE
					WHEN dsdh.huongdanlamhang is null THEN ''
					ELSE dsdh.huongdanlamhang
				END)) AS hdlh,
			   dsdh.huongdanlamhangchung AS hdlhchung
		from md_xuatban xb with (nolock)
		left join md_xuatban_cdh xb_cdh  with (nolock) on xb.md_xuatban_id = xb_cdh.md_xuatban_id
		left join c_danhsachdathang dsdh  with (nolock) on dsdh.c_danhsachdathang_id = xb.c_danhsachdathang_id
		left join c_dongdsdh ddsdh  with (nolock) on ddsdh.c_danhsachdathang_id = dsdh.c_danhsachdathang_id and ddsdh.md_sanpham_id = xb_cdh.md_sanpham_id
		left join md_doitackinhdoanh dtkd  with (nolock) on xb.md_doitackinhdoanh_id = dtkd.md_doitackinhdoanh_id
		left join md_kho kho  with (nolock) on kho.md_kho_id = xb.tukho
		left join md_sanpham sp  with (nolock) on xb_cdh.md_sanpham_id = sp.md_sanpham_id
		left join md_donvitinhsanpham dvtsp  with (nolock) on xb_cdh.md_donvitinhsanpham_id = dvtsp.md_donvitinhsanpham_id
		where xb.md_xuatban_id = '{0}' order by sp.ma_sanpham asc
		", md_xuatban_id);
        return sql;
		//and (xb_cdh.sl_xuat > 0 or xb_cdh.sl_daxuat > 0)
    }
}

/// <summary>
/// Summary description for rptPhieuXuatKho
/// </summary>
public class rptPhieuXuatKho : DevExpress.XtraReports.UI.XtraReport
{
	private DevExpress.XtraReports.UI.DetailBand Detail;
	private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
	private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
	private ReportHeaderBand ReportHeader;
	private XRLabel xrLabel7;
	private PageHeaderBand PageHeader;
	private XRLabel xrLabel12;
	private XRLabel xrLabel28;
	private XRLabel xrLabel26;
	private XRLabel xrLabel25;
	private XRLabel xrLabel24;
	private XRLabel xrLabel23;
	private XRLabel xrLabel19;
	private XRLabel xrLabel17;
	private XRLabel xrLabel18;
	private XRTable xrTable1;
	private XRTableRow xrTableRow1;
	private XRTableCell tt;
	private XRTableCell ma;
	private XRTableCell ma_khach;
	private XRTableCell dvt;
	private XRTableCell SL;
	private XRTableCell sl_daxuat;
	private XRTableCell ghichu;
	private XRTableCell mota;
	private XRLabel xrLabel6;
	private XRPictureBox logo;
	private XRLabel xrLabel1;
	private XRLabel noi_giaohang;
	private XRLabel so_dsdh;
	private XRLabel ncc;
	private XRLabel xrLabel39;
	private XRLabel xrLabel38;
	private XRLabel xrLabel37;
	private XRLabel xrLabel29;
	private XRLabel sochungtu;
	private XRLabel so_cont;
	private XRLabel ngay;
	private XRLabel xrLabel9;
	private XRLabel xrLabel43;
	private XRLabel so_seal;
	private XRLabel ngay_xuat;
	private XRLabel xrLabel36;
	private XRLabel con;
	private XRLabel xrLabel64;
	private XRLabel xrLabel63;
	private XRLabel xrLabel62;
	private XRLabel xrLabel61;
	private XRLabel xrLabel60;
	private XRTableCell dong_goi;
	private XRTableCell sl_yeucau;
	private XRTableCell sl_thucxuat;
	private XRTableCell so_kien;
	private XRLabel xrLabel45;
	private XRLabel xrLabel15;
	private ReportFooterBand ReportFooter;
	private XRTable xrTable3;
	private XRTableRow xrTableRow3;
	private XRTableCell xrTableCell25;
	private XRTableCell hdlh;
	private XRTableRow xrTableRow4;
	private XRTableCell xrTableCell26;
	private XRTableCell hdlhchung;
	private XRLabel xrLabel10;
	private XRLabel xrLabel8;
	private XRLabel xrLabel5;
	private XRLabel xrLabel3;
	private XRLabel xrLabel16;
	private XRLabel xrLabel14;
	private XRLabel xrLabel13;
	private XRLabel xrLabel11;

	/// <summary>
	/// Required designer variable.
	/// </summary>
	private System.ComponentModel.IContainer components = null;

	public rptPhieuXuatKho()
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
		this.Detail = new DevExpress.XtraReports.UI.DetailBand();
		this.xrTable1 = new DevExpress.XtraReports.UI.XRTable();
		this.xrTableRow1 = new DevExpress.XtraReports.UI.XRTableRow();
		this.tt = new DevExpress.XtraReports.UI.XRTableCell();
		this.ma = new DevExpress.XtraReports.UI.XRTableCell();
		this.ma_khach = new DevExpress.XtraReports.UI.XRTableCell();
		this.mota = new DevExpress.XtraReports.UI.XRTableCell();
		this.dvt = new DevExpress.XtraReports.UI.XRTableCell();
		this.dong_goi = new DevExpress.XtraReports.UI.XRTableCell();
		this.SL = new DevExpress.XtraReports.UI.XRTableCell();
		this.sl_daxuat = new DevExpress.XtraReports.UI.XRTableCell();
		this.sl_yeucau = new DevExpress.XtraReports.UI.XRTableCell();
		this.sl_thucxuat = new DevExpress.XtraReports.UI.XRTableCell();
		this.so_kien = new DevExpress.XtraReports.UI.XRTableCell();
		this.ghichu = new DevExpress.XtraReports.UI.XRTableCell();
		this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
		this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
		this.ReportHeader = new DevExpress.XtraReports.UI.ReportHeaderBand();
		this.xrLabel36 = new DevExpress.XtraReports.UI.XRLabel();
		this.con = new DevExpress.XtraReports.UI.XRLabel();
		this.ngay_xuat = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel43 = new DevExpress.XtraReports.UI.XRLabel();
		this.so_seal = new DevExpress.XtraReports.UI.XRLabel();
		this.noi_giaohang = new DevExpress.XtraReports.UI.XRLabel();
		this.so_dsdh = new DevExpress.XtraReports.UI.XRLabel();
		this.ncc = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel39 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel38 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel37 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel29 = new DevExpress.XtraReports.UI.XRLabel();
		this.sochungtu = new DevExpress.XtraReports.UI.XRLabel();
		this.so_cont = new DevExpress.XtraReports.UI.XRLabel();
		this.ngay = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel9 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
		this.logo = new DevExpress.XtraReports.UI.XRPictureBox();
		this.xrLabel17 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel18 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel19 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel7 = new DevExpress.XtraReports.UI.XRLabel();
		this.PageHeader = new DevExpress.XtraReports.UI.PageHeaderBand();
		this.xrLabel64 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel63 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel62 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel61 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel60 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel24 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel12 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel28 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel6 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel26 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel25 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel23 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel45 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel15 = new DevExpress.XtraReports.UI.XRLabel();
		this.ReportFooter = new DevExpress.XtraReports.UI.ReportFooterBand();
		this.xrLabel16 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel14 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel13 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel11 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel10 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel8 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel5 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel3 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrTable3 = new DevExpress.XtraReports.UI.XRTable();
		this.xrTableRow3 = new DevExpress.XtraReports.UI.XRTableRow();
		this.xrTableCell25 = new DevExpress.XtraReports.UI.XRTableCell();
		this.hdlh = new DevExpress.XtraReports.UI.XRTableCell();
		this.xrTableRow4 = new DevExpress.XtraReports.UI.XRTableRow();
		this.xrTableCell26 = new DevExpress.XtraReports.UI.XRTableCell();
		this.hdlhchung = new DevExpress.XtraReports.UI.XRTableCell();
		((System.ComponentModel.ISupportInitialize)(this.xrTable1)).BeginInit();
		((System.ComponentModel.ISupportInitialize)(this.xrTable3)).BeginInit();
		((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
		// 
		// Detail
		// 
		this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
		this.xrTable1});
		this.Detail.HeightF = 53.71332F;
		this.Detail.KeepTogether = true;
		this.Detail.Name = "Detail";
		this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
		this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
		// 
		// xrTable1
		// 
		this.xrTable1.Font = new System.Drawing.Font("Times New Roman", 9F);
		this.xrTable1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
		this.xrTable1.Name = "xrTable1";
		this.xrTable1.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrTable1.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
		this.xrTableRow1});
		this.xrTable1.SizeF = new System.Drawing.SizeF(1169F, 53.71332F);
		this.xrTable1.StylePriority.UseFont = false;
		this.xrTable1.StylePriority.UsePadding = false;
		// 
		// xrTableRow1
		// 
		this.xrTableRow1.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
		this.tt,
		this.ma,
		this.ma_khach,
		this.mota,
		this.dvt,
		this.dong_goi,
		this.SL,
		this.sl_daxuat,
		this.sl_yeucau,
		this.sl_thucxuat,
		this.so_kien,
		this.ghichu});
		this.xrTableRow1.Name = "xrTableRow1";
		this.xrTableRow1.Weight = 1D;
		// 
		// tt
		// 
		this.tt.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.tt.Font = new System.Drawing.Font("Times New Roman", 11.75F);
		this.tt.Name = "tt";
		this.tt.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.tt.StylePriority.UseBorders = false;
		this.tt.StylePriority.UseFont = false;
		this.tt.StylePriority.UsePadding = false;
		this.tt.StylePriority.UseTextAlignment = false;
		xrSummary1.Func = DevExpress.XtraReports.UI.SummaryFunc.RecordNumber;
		xrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
		this.tt.Summary = xrSummary1;
		this.tt.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		this.tt.Weight = 0.14697365284090053D;
		// 
		// ma
		// 
		this.ma.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.ma.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "ma")});
		this.ma.Font = new System.Drawing.Font("Times New Roman", 11.75F);
		this.ma.Name = "ma";
		this.ma.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.ma.StylePriority.UseBorders = false;
		this.ma.StylePriority.UseFont = false;
		this.ma.StylePriority.UsePadding = false;
		this.ma.StylePriority.UseTextAlignment = false;
		this.ma.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		this.ma.Weight = 0.51324756891119838D;
		// 
		// ma_khach
		// 
		this.ma_khach.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.ma_khach.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "ten")});
		this.ma_khach.Font = new System.Drawing.Font("Times New Roman", 11.75F);
		this.ma_khach.Multiline = true;
		this.ma_khach.Name = "ma_khach";
		this.ma_khach.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.ma_khach.StylePriority.UseBorders = false;
		this.ma_khach.StylePriority.UseFont = false;
		this.ma_khach.StylePriority.UsePadding = false;
		this.ma_khach.StylePriority.UseTextAlignment = false;
		this.ma_khach.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		this.ma_khach.Weight = 0.51324761907406558D;
		// 
		// mota
		// 
		this.mota.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.mota.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "mota_tiengviet")});
		this.mota.Font = new System.Drawing.Font("Times New Roman", 11.75F);
		this.mota.Multiline = true;
		this.mota.Name = "mota";
		this.mota.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.mota.StylePriority.UseBorders = false;
		this.mota.StylePriority.UseFont = false;
		this.mota.StylePriority.UsePadding = false;
		this.mota.StylePriority.UseTextAlignment = false;
		this.mota.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		this.mota.Weight = 1.2338472488277426D;
		// 
		// dvt
		// 
		this.dvt.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.dvt.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "dvt")});
		this.dvt.Font = new System.Drawing.Font("Times New Roman", 11.75F);
		this.dvt.Name = "dvt";
		this.dvt.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.dvt.StylePriority.UseBorders = false;
		this.dvt.StylePriority.UseFont = false;
		this.dvt.StylePriority.UsePadding = false;
		this.dvt.StylePriority.UseTextAlignment = false;
		this.dvt.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		this.dvt.Weight = 0.17322634655298655D;
		// 
		// dong_goi
		// 
		this.dong_goi.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.dong_goi.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "dong_goi")});
		this.dong_goi.Font = new System.Drawing.Font("Times New Roman", 11.75F);
		this.dong_goi.Multiline = true;
		this.dong_goi.Name = "dong_goi";
		this.dong_goi.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.dong_goi.StylePriority.UseBorders = false;
		this.dong_goi.StylePriority.UseFont = false;
		this.dong_goi.StylePriority.UsePadding = false;
		this.dong_goi.StylePriority.UseTextAlignment = false;
		this.dong_goi.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		this.dong_goi.Weight = 0.3897165234582402D;
		// 
		// SL
		// 
		this.SL.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.SL.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "sl", "{0:0.#,#}")});
		this.SL.Font = new System.Drawing.Font("Times New Roman", 11.75F);
		this.SL.Name = "SL";
		this.SL.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.SL.StylePriority.UseBorders = false;
		this.SL.StylePriority.UseFont = false;
		this.SL.StylePriority.UsePadding = false;
		this.SL.StylePriority.UseTextAlignment = false;
		this.SL.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
		this.SL.Weight = 0.25004368310496183D;
		// 
		// sl_daxuat
		// 
		this.sl_daxuat.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.sl_daxuat.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "sl_daxuat", "{0:0.#,#}")});
		this.sl_daxuat.Font = new System.Drawing.Font("Times New Roman", 11.75F);
		this.sl_daxuat.Name = "sl_daxuat";
		this.sl_daxuat.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.sl_daxuat.StylePriority.UseBorders = false;
		this.sl_daxuat.StylePriority.UseFont = false;
		this.sl_daxuat.StylePriority.UsePadding = false;
		this.sl_daxuat.StylePriority.UseTextAlignment = false;
		this.sl_daxuat.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
		this.sl_daxuat.Weight = 0.25004393053761848D;
		// 
		// sl_yeucau
		// 
		this.sl_yeucau.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.sl_yeucau.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "sl_yeucau", "{0:0.#,#}")});
		this.sl_yeucau.Font = new System.Drawing.Font("Times New Roman", 11.75F);
		this.sl_yeucau.Multiline = true;
		this.sl_yeucau.Name = "sl_yeucau";
		this.sl_yeucau.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.sl_yeucau.StylePriority.UseBorders = false;
		this.sl_yeucau.StylePriority.UseFont = false;
		this.sl_yeucau.StylePriority.UsePadding = false;
		this.sl_yeucau.StylePriority.UseTextAlignment = false;
		this.sl_yeucau.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
		this.sl_yeucau.Weight = 0.25004395368605303D;
		// 
		// sl_thucxuat
		// 
		this.sl_thucxuat.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.sl_thucxuat.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "sl_thucxuat", "{0:0.#,#}")});
		this.sl_thucxuat.Font = new System.Drawing.Font("Times New Roman", 11.75F);
		this.sl_thucxuat.Multiline = true;
		this.sl_thucxuat.Name = "sl_thucxuat";
		this.sl_thucxuat.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.sl_thucxuat.StylePriority.UseBorders = false;
		this.sl_thucxuat.StylePriority.UseFont = false;
		this.sl_thucxuat.StylePriority.UsePadding = false;
		this.sl_thucxuat.StylePriority.UseTextAlignment = false;
		this.sl_thucxuat.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
		this.sl_thucxuat.Weight = 0.25004394211183578D;
		// 
		// so_kien
		// 
		this.so_kien.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.so_kien.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "so_kien", "{0:0.#,#}")});
		this.so_kien.Font = new System.Drawing.Font("Times New Roman", 11.75F);
		this.so_kien.Multiline = true;
		this.so_kien.Name = "so_kien";
		this.so_kien.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.so_kien.StylePriority.UseBorders = false;
		this.so_kien.StylePriority.UseFont = false;
		this.so_kien.StylePriority.UsePadding = false;
		this.so_kien.StylePriority.UseTextAlignment = false;
		this.so_kien.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
		this.so_kien.Weight = 0.25004342851606387D;
		// 
		// ghichu
		// 
		this.ghichu.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right) 
		| DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.ghichu.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "ghichu")});
		this.ghichu.Font = new System.Drawing.Font("Times New Roman", 11.75F);
		this.ghichu.Name = "ghichu";
		this.ghichu.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.ghichu.StylePriority.UseBorders = false;
		this.ghichu.StylePriority.UseFont = false;
		this.ghichu.StylePriority.UsePadding = false;
		this.ghichu.StylePriority.UseTextAlignment = false;
		this.ghichu.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		this.ghichu.Weight = 0.90761096767412641D;
		// 
		// TopMargin
		// 
		this.TopMargin.HeightF = 2F;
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
		this.xrLabel36,
		this.con,
		this.ngay_xuat,
		this.xrLabel43,
		this.so_seal,
		this.noi_giaohang,
		this.so_dsdh,
		this.ncc,
		this.xrLabel39,
		this.xrLabel38,
		this.xrLabel37,
		this.xrLabel29,
		this.sochungtu,
		this.so_cont,
		this.ngay,
		this.xrLabel9,
		this.xrLabel1,
		this.logo,
		this.xrLabel17,
		this.xrLabel18,
		this.xrLabel19,
		this.xrLabel7});
		this.ReportHeader.HeightF = 270.5939F;
		this.ReportHeader.Name = "ReportHeader";
		// 
		// xrLabel36
		// 
		this.xrLabel36.Font = new System.Drawing.Font("Times New Roman", 9F);
		this.xrLabel36.LocationFloat = new DevExpress.Utils.PointFloat(723.2061F, 170.5938F);
		this.xrLabel36.Name = "xrLabel36";
		this.xrLabel36.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel36.SizeF = new System.Drawing.SizeF(79.71826F, 24.99997F);
		this.xrLabel36.StylePriority.UseFont = false;
		this.xrLabel36.StylePriority.UseTextAlignment = false;
		this.xrLabel36.Text = "Container:";
		this.xrLabel36.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// con
		// 
		this.con.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "con")});
		this.con.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
		this.con.LocationFloat = new DevExpress.Utils.PointFloat(802.9243F, 170.5938F);
		this.con.Name = "con";
		this.con.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.con.SizeF = new System.Drawing.SizeF(174.6184F, 25.00002F);
		this.con.StylePriority.UseFont = false;
		this.con.StylePriority.UseTextAlignment = false;
		this.con.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// ngay_xuat
		// 
		this.ngay_xuat.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "ngay_xuat", "{0:dd/MM/yyyy}")});
		this.ngay_xuat.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
		this.ngay_xuat.LocationFloat = new DevExpress.Utils.PointFloat(565.1823F, 145.5936F);
		this.ngay_xuat.Multiline = true;
		this.ngay_xuat.Name = "ngay_xuat";
		this.ngay_xuat.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.ngay_xuat.SizeF = new System.Drawing.SizeF(80.13837F, 25F);
		this.ngay_xuat.StylePriority.UseFont = false;
		this.ngay_xuat.StylePriority.UsePadding = false;
		this.ngay_xuat.StylePriority.UseTextAlignment = false;
		this.ngay_xuat.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// xrLabel43
		// 
		this.xrLabel43.Font = new System.Drawing.Font("Times New Roman", 9F);
		this.xrLabel43.LocationFloat = new DevExpress.Utils.PointFloat(485.0439F, 170.5938F);
		this.xrLabel43.Name = "xrLabel43";
		this.xrLabel43.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel43.SizeF = new System.Drawing.SizeF(80.13831F, 25F);
		this.xrLabel43.StylePriority.UseFont = false;
		this.xrLabel43.StylePriority.UseTextAlignment = false;
		this.xrLabel43.Text = "Số Seal:";
		this.xrLabel43.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// so_seal
		// 
		this.so_seal.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "so_seal")});
		this.so_seal.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
		this.so_seal.LocationFloat = new DevExpress.Utils.PointFloat(565.1823F, 170.5938F);
		this.so_seal.Name = "so_seal";
		this.so_seal.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.so_seal.SizeF = new System.Drawing.SizeF(158.0237F, 25.00002F);
		this.so_seal.StylePriority.UseFont = false;
		this.so_seal.StylePriority.UseTextAlignment = false;
		this.so_seal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// noi_giaohang
		// 
		this.noi_giaohang.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "noi_giaohang")});
		this.noi_giaohang.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
		this.noi_giaohang.LocationFloat = new DevExpress.Utils.PointFloat(292.1405F, 245.5939F);
		this.noi_giaohang.Name = "noi_giaohang";
		this.noi_giaohang.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.noi_giaohang.SizeF = new System.Drawing.SizeF(712.4023F, 25.00003F);
		this.noi_giaohang.StylePriority.UseFont = false;
		this.noi_giaohang.StylePriority.UseTextAlignment = false;
		this.noi_giaohang.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// so_dsdh
		// 
		this.so_dsdh.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "so_dsdh")});
		this.so_dsdh.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
		this.so_dsdh.LocationFloat = new DevExpress.Utils.PointFloat(313.8868F, 220.5939F);
		this.so_dsdh.Name = "so_dsdh";
		this.so_dsdh.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.so_dsdh.SizeF = new System.Drawing.SizeF(690.6559F, 25.00003F);
		this.so_dsdh.StylePriority.UseFont = false;
		this.so_dsdh.StylePriority.UseTextAlignment = false;
		this.so_dsdh.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// ncc
		// 
		this.ncc.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "ncc")});
		this.ncc.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
		this.ncc.LocationFloat = new DevExpress.Utils.PointFloat(289.1405F, 195.5937F);
		this.ncc.Name = "ncc";
		this.ncc.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.ncc.SizeF = new System.Drawing.SizeF(715.4023F, 25F);
		this.ncc.StylePriority.UseFont = false;
		this.ncc.StylePriority.UseTextAlignment = false;
		this.ncc.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// xrLabel39
		// 
		this.xrLabel39.Font = new System.Drawing.Font("Times New Roman", 9F);
		this.xrLabel39.LocationFloat = new DevExpress.Utils.PointFloat(177.5471F, 245.5937F);
		this.xrLabel39.Name = "xrLabel39";
		this.xrLabel39.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel39.SizeF = new System.Drawing.SizeF(114.5934F, 24.99997F);
		this.xrLabel39.StylePriority.UseFont = false;
		this.xrLabel39.StylePriority.UsePadding = false;
		this.xrLabel39.StylePriority.UseTextAlignment = false;
		this.xrLabel39.Text = "Nơi giao hàng:";
		this.xrLabel39.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// xrLabel38
		// 
		this.xrLabel38.Font = new System.Drawing.Font("Times New Roman", 9F);
		this.xrLabel38.LocationFloat = new DevExpress.Utils.PointFloat(177.5471F, 220.5936F);
		this.xrLabel38.Name = "xrLabel38";
		this.xrLabel38.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel38.SizeF = new System.Drawing.SizeF(136.3398F, 25F);
		this.xrLabel38.StylePriority.UseFont = false;
		this.xrLabel38.StylePriority.UsePadding = false;
		this.xrLabel38.StylePriority.UseTextAlignment = false;
		this.xrLabel38.Text = "Xuất theo DSHD số: ";
		this.xrLabel38.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// xrLabel37
		// 
		this.xrLabel37.Font = new System.Drawing.Font("Times New Roman", 9F);
		this.xrLabel37.LocationFloat = new DevExpress.Utils.PointFloat(177.5428F, 195.5937F);
		this.xrLabel37.Name = "xrLabel37";
		this.xrLabel37.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel37.SizeF = new System.Drawing.SizeF(111.5977F, 25.00002F);
		this.xrLabel37.StylePriority.UseFont = false;
		this.xrLabel37.StylePriority.UsePadding = false;
		this.xrLabel37.StylePriority.UseTextAlignment = false;
		this.xrLabel37.Text = "Nhà cung ứng:";
		this.xrLabel37.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// xrLabel29
		// 
		this.xrLabel29.Font = new System.Drawing.Font("Times New Roman", 9F);
		this.xrLabel29.LocationFloat = new DevExpress.Utils.PointFloat(485.0439F, 145.5936F);
		this.xrLabel29.Name = "xrLabel29";
		this.xrLabel29.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel29.SizeF = new System.Drawing.SizeF(80.13835F, 25.00003F);
		this.xrLabel29.StylePriority.UseFont = false;
		this.xrLabel29.StylePriority.UseTextAlignment = false;
		this.xrLabel29.Text = "Ngày xuất:";
		this.xrLabel29.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// sochungtu
		// 
		this.sochungtu.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "sochungtu")});
		this.sochungtu.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
		this.sochungtu.LocationFloat = new DevExpress.Utils.PointFloat(239.3452F, 145.5936F);
		this.sochungtu.Name = "sochungtu";
		this.sochungtu.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.sochungtu.SizeF = new System.Drawing.SizeF(245.6988F, 25.00002F);
		this.sochungtu.StylePriority.UseFont = false;
		this.sochungtu.StylePriority.UseTextAlignment = false;
		this.sochungtu.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// so_cont
		// 
		this.so_cont.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "so_cont")});
		this.so_cont.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
		this.so_cont.LocationFloat = new DevExpress.Utils.PointFloat(313.8869F, 170.5938F);
		this.so_cont.Name = "so_cont";
		this.so_cont.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.so_cont.SizeF = new System.Drawing.SizeF(171.1571F, 25.00002F);
		this.so_cont.StylePriority.UseFont = false;
		this.so_cont.StylePriority.UseTextAlignment = false;
		this.so_cont.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// ngay
		// 
		this.ngay.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "ngay", "{0:dd/MM/yyyy}")});
		this.ngay.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
		this.ngay.LocationFloat = new DevExpress.Utils.PointFloat(747.2112F, 120.1978F);
		this.ngay.Multiline = true;
		this.ngay.Name = "ngay";
		this.ngay.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.ngay.SizeF = new System.Drawing.SizeF(79.71832F, 25F);
		this.ngay.StylePriority.UseFont = false;
		this.ngay.StylePriority.UsePadding = false;
		this.ngay.StylePriority.UseTextAlignment = false;
		this.ngay.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// xrLabel9
		// 
		this.xrLabel9.Font = new System.Drawing.Font("Times New Roman", 9F);
		this.xrLabel9.LocationFloat = new DevExpress.Utils.PointFloat(616.0407F, 120.1978F);
		this.xrLabel9.Multiline = true;
		this.xrLabel9.Name = "xrLabel9";
		this.xrLabel9.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel9.SizeF = new System.Drawing.SizeF(131.1705F, 24.99998F);
		this.xrLabel9.StylePriority.UseFont = false;
		this.xrLabel9.StylePriority.UsePadding = false;
		this.xrLabel9.StylePriority.UseTextAlignment = false;
		this.xrLabel9.Text = "ngày\r\n";
		this.xrLabel9.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
		// 
		// xrLabel1
		// 
		this.xrLabel1.Font = new System.Drawing.Font("Times New Roman", 9F);
		this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(177.5428F, 145.5936F);
		this.xrLabel1.Name = "xrLabel1";
		this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel1.SizeF = new System.Drawing.SizeF(61.80241F, 25F);
		this.xrLabel1.StylePriority.UseFont = false;
		this.xrLabel1.StylePriority.UsePadding = false;
		this.xrLabel1.StylePriority.UseTextAlignment = false;
		this.xrLabel1.Text = "Số PO:";
		this.xrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// logo
		// 
		this.logo.Borders = DevExpress.XtraPrinting.BorderSide.None;
		this.logo.ImageUrl = "http://eman2019.vinhgia.com/eman_new/upload/2d329184c2344d11b5fa218f5490b12e1.png" +
"";
		this.logo.LocationFloat = new DevExpress.Utils.PointFloat(52.52534F, 0F);
		this.logo.Name = "logo";
		this.logo.SizeF = new System.Drawing.SizeF(125.0175F, 125.0175F);
		this.logo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.AutoSize;
		this.logo.StylePriority.UseBorders = false;
		// 
		// xrLabel17
		// 
		this.xrLabel17.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Bold);
		this.xrLabel17.ForeColor = System.Drawing.Color.Black;
		this.xrLabel17.LocationFloat = new DevExpress.Utils.PointFloat(177.5428F, 0F);
		this.xrLabel17.Multiline = true;
		this.xrLabel17.Name = "xrLabel17";
		this.xrLabel17.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel17.SizeF = new System.Drawing.SizeF(827F, 36.45832F);
		this.xrLabel17.StylePriority.UseFont = false;
		this.xrLabel17.StylePriority.UseForeColor = false;
		this.xrLabel17.StylePriority.UseTextAlignment = false;
		this.xrLabel17.Text = "VINH GIA COMPANY LIMITED";
		this.xrLabel17.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel18
		// 
		this.xrLabel18.Font = new System.Drawing.Font("Times New Roman", 10F);
		this.xrLabel18.ForeColor = System.Drawing.Color.Black;
		this.xrLabel18.LocationFloat = new DevExpress.Utils.PointFloat(177.5428F, 36.45832F);
		this.xrLabel18.Multiline = true;
		this.xrLabel18.Name = "xrLabel18";
		this.xrLabel18.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel18.SizeF = new System.Drawing.SizeF(827F, 45.19783F);
		this.xrLabel18.StylePriority.UseFont = false;
		this.xrLabel18.StylePriority.UseForeColor = false;
		this.xrLabel18.StylePriority.UseTextAlignment = false;
		this.xrLabel18.Text = "Northern Chu Lai Industrial Zone, Tam Hiep Community, Nui Thanh Ward, Quang Nam P" +
"rovince, Viet Nam\r\nTel.: (84-235) 3567393   Fax:  (84-235) 3567494  Email: vinhg" +
"iachulai@yahoo.com\r\n";
		this.xrLabel18.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
		// 
		// xrLabel19
		// 
		this.xrLabel19.Font = new System.Drawing.Font("Times New Roman", 9F);
		this.xrLabel19.LocationFloat = new DevExpress.Utils.PointFloat(177.5429F, 170.5938F);
		this.xrLabel19.Name = "xrLabel19";
		this.xrLabel19.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel19.SizeF = new System.Drawing.SizeF(136.344F, 25F);
		this.xrLabel19.StylePriority.UseFont = false;
		this.xrLabel19.StylePriority.UseTextAlignment = false;
		this.xrLabel19.Text = "Số container:";
		this.xrLabel19.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// xrLabel7
		// 
		this.xrLabel7.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Bold);
		this.xrLabel7.ForeColor = System.Drawing.Color.Black;
		this.xrLabel7.LocationFloat = new DevExpress.Utils.PointFloat(177.5428F, 81.65612F);
		this.xrLabel7.Multiline = true;
		this.xrLabel7.Name = "xrLabel7";
		this.xrLabel7.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel7.SizeF = new System.Drawing.SizeF(827F, 38.54167F);
		this.xrLabel7.StylePriority.UseFont = false;
		this.xrLabel7.StylePriority.UseForeColor = false;
		this.xrLabel7.StylePriority.UseTextAlignment = false;
		this.xrLabel7.Text = "PHIẾU YÊU CẦU VÀ XÁC NHẬN XUẤT HÀNG ";
		this.xrLabel7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// PageHeader
		// 
		this.PageHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
		this.xrLabel64,
		this.xrLabel63,
		this.xrLabel62,
		this.xrLabel61,
		this.xrLabel60,
		this.xrLabel24,
		this.xrLabel12,
		this.xrLabel28,
		this.xrLabel6,
		this.xrLabel26,
		this.xrLabel25,
		this.xrLabel23});
		this.PageHeader.HeightF = 36.62515F;
		this.PageHeader.Name = "PageHeader";
		// 
		// xrLabel64
		// 
		this.xrLabel64.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
		this.xrLabel64.BorderColor = System.Drawing.Color.Black;
		this.xrLabel64.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
		this.xrLabel64.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
		| DevExpress.XtraPrinting.BorderSide.Right) 
		| DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.xrLabel64.CanGrow = false;
		this.xrLabel64.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
		this.xrLabel64.ForeColor = System.Drawing.Color.Black;
		this.xrLabel64.LocationFloat = new DevExpress.Utils.PointFloat(962.1008F, 0F);
		this.xrLabel64.Multiline = true;
		this.xrLabel64.Name = "xrLabel64";
		this.xrLabel64.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel64.SizeF = new System.Drawing.SizeF(206.8992F, 45.62501F);
		this.xrLabel64.StylePriority.UseBackColor = false;
		this.xrLabel64.StylePriority.UseBorderColor = false;
		this.xrLabel64.StylePriority.UseBorderDashStyle = false;
		this.xrLabel64.StylePriority.UseBorders = false;
		this.xrLabel64.StylePriority.UseBorderWidth = false;
		this.xrLabel64.StylePriority.UseFont = false;
		this.xrLabel64.StylePriority.UseForeColor = false;
		this.xrLabel64.StylePriority.UsePadding = false;
		this.xrLabel64.StylePriority.UseTextAlignment = false;
		this.xrLabel64.Text = "Ghi chú";
		this.xrLabel64.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel63
		// 
		this.xrLabel63.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
		this.xrLabel63.BorderColor = System.Drawing.Color.Black;
		this.xrLabel63.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
		this.xrLabel63.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
		| DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.xrLabel63.CanGrow = false;
		this.xrLabel63.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
		this.xrLabel63.ForeColor = System.Drawing.Color.Black;
		this.xrLabel63.LocationFloat = new DevExpress.Utils.PointFloat(905.1009F, 0.0001324548F);
		this.xrLabel63.Multiline = true;
		this.xrLabel63.Name = "xrLabel63";
		this.xrLabel63.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel63.SizeF = new System.Drawing.SizeF(57F, 45.62501F);
		this.xrLabel63.StylePriority.UseBackColor = false;
		this.xrLabel63.StylePriority.UseBorderColor = false;
		this.xrLabel63.StylePriority.UseBorderDashStyle = false;
		this.xrLabel63.StylePriority.UseBorders = false;
		this.xrLabel63.StylePriority.UseBorderWidth = false;
		this.xrLabel63.StylePriority.UseFont = false;
		this.xrLabel63.StylePriority.UseForeColor = false;
		this.xrLabel63.StylePriority.UsePadding = false;
		this.xrLabel63.StylePriority.UseTextAlignment = false;
		this.xrLabel63.Text = "Số kiện";
		this.xrLabel63.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel62
		// 
		this.xrLabel62.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
		this.xrLabel62.BorderColor = System.Drawing.Color.Black;
		this.xrLabel62.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
		this.xrLabel62.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
		| DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.xrLabel62.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
		this.xrLabel62.ForeColor = System.Drawing.Color.Black;
		this.xrLabel62.LocationFloat = new DevExpress.Utils.PointFloat(848.1008F, 0F);
		this.xrLabel62.Multiline = true;
		this.xrLabel62.Name = "xrLabel62";
		this.xrLabel62.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel62.SizeF = new System.Drawing.SizeF(57.00006F, 45.62501F);
		this.xrLabel62.StylePriority.UseBackColor = false;
		this.xrLabel62.StylePriority.UseBorderColor = false;
		this.xrLabel62.StylePriority.UseBorderDashStyle = false;
		this.xrLabel62.StylePriority.UseBorders = false;
		this.xrLabel62.StylePriority.UseBorderWidth = false;
		this.xrLabel62.StylePriority.UseFont = false;
		this.xrLabel62.StylePriority.UseForeColor = false;
		this.xrLabel62.StylePriority.UsePadding = false;
		this.xrLabel62.StylePriority.UseTextAlignment = false;
		this.xrLabel62.Text = "SL thực xuất";
		this.xrLabel62.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel61
		// 
		this.xrLabel61.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
		this.xrLabel61.BorderColor = System.Drawing.Color.Black;
		this.xrLabel61.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
		this.xrLabel61.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
		| DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.xrLabel61.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
		this.xrLabel61.ForeColor = System.Drawing.Color.Black;
		this.xrLabel61.LocationFloat = new DevExpress.Utils.PointFloat(791.1008F, 0.0001324548F);
		this.xrLabel61.Multiline = true;
		this.xrLabel61.Name = "xrLabel61";
		this.xrLabel61.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel61.SizeF = new System.Drawing.SizeF(57F, 45.62501F);
		this.xrLabel61.StylePriority.UseBackColor = false;
		this.xrLabel61.StylePriority.UseBorderColor = false;
		this.xrLabel61.StylePriority.UseBorderDashStyle = false;
		this.xrLabel61.StylePriority.UseBorders = false;
		this.xrLabel61.StylePriority.UseBorderWidth = false;
		this.xrLabel61.StylePriority.UseFont = false;
		this.xrLabel61.StylePriority.UseForeColor = false;
		this.xrLabel61.StylePriority.UsePadding = false;
		this.xrLabel61.StylePriority.UseTextAlignment = false;
		this.xrLabel61.Text = "SL yêu cầu";
		this.xrLabel61.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel60
		// 
		this.xrLabel60.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
		this.xrLabel60.BorderColor = System.Drawing.Color.Black;
		this.xrLabel60.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
		this.xrLabel60.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
		| DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.xrLabel60.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
		this.xrLabel60.ForeColor = System.Drawing.Color.Black;
		this.xrLabel60.LocationFloat = new DevExpress.Utils.PointFloat(734.1007F, 0.0001589457F);
		this.xrLabel60.Multiline = true;
		this.xrLabel60.Name = "xrLabel60";
		this.xrLabel60.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel60.SizeF = new System.Drawing.SizeF(57F, 45.62501F);
		this.xrLabel60.StylePriority.UseBackColor = false;
		this.xrLabel60.StylePriority.UseBorderColor = false;
		this.xrLabel60.StylePriority.UseBorderDashStyle = false;
		this.xrLabel60.StylePriority.UseBorders = false;
		this.xrLabel60.StylePriority.UseBorderWidth = false;
		this.xrLabel60.StylePriority.UseFont = false;
		this.xrLabel60.StylePriority.UseForeColor = false;
		this.xrLabel60.StylePriority.UsePadding = false;
		this.xrLabel60.StylePriority.UseTextAlignment = false;
		this.xrLabel60.Text = "SL đã xuất";
		this.xrLabel60.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel24
		// 
		this.xrLabel24.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
		this.xrLabel24.BorderColor = System.Drawing.Color.Black;
		this.xrLabel24.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
		this.xrLabel24.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
		| DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.xrLabel24.CanGrow = false;
		this.xrLabel24.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
		this.xrLabel24.ForeColor = System.Drawing.Color.Black;
		this.xrLabel24.LocationFloat = new DevExpress.Utils.PointFloat(150.5041F, 0.0001059638F);
		this.xrLabel24.Name = "xrLabel24";
		this.xrLabel24.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel24.SizeF = new System.Drawing.SizeF(117F, 45.62501F);
		this.xrLabel24.StylePriority.UseBackColor = false;
		this.xrLabel24.StylePriority.UseBorderColor = false;
		this.xrLabel24.StylePriority.UseBorderDashStyle = false;
		this.xrLabel24.StylePriority.UseBorders = false;
		this.xrLabel24.StylePriority.UseBorderWidth = false;
		this.xrLabel24.StylePriority.UseFont = false;
		this.xrLabel24.StylePriority.UseForeColor = false;
		this.xrLabel24.StylePriority.UsePadding = false;
		this.xrLabel24.StylePriority.UseTextAlignment = false;
		this.xrLabel24.Text = "Mã khách";
		this.xrLabel24.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel12
		// 
		this.xrLabel12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
		this.xrLabel12.BorderColor = System.Drawing.Color.Black;
		this.xrLabel12.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
		this.xrLabel12.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
		| DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.xrLabel12.CanGrow = false;
		this.xrLabel12.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
		this.xrLabel12.ForeColor = System.Drawing.Color.Black;
		this.xrLabel12.LocationFloat = new DevExpress.Utils.PointFloat(677.1007F, 0F);
		this.xrLabel12.Multiline = true;
		this.xrLabel12.Name = "xrLabel12";
		this.xrLabel12.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel12.SizeF = new System.Drawing.SizeF(57F, 45.62501F);
		this.xrLabel12.StylePriority.UseBackColor = false;
		this.xrLabel12.StylePriority.UseBorderColor = false;
		this.xrLabel12.StylePriority.UseBorderDashStyle = false;
		this.xrLabel12.StylePriority.UseBorders = false;
		this.xrLabel12.StylePriority.UseBorderWidth = false;
		this.xrLabel12.StylePriority.UseFont = false;
		this.xrLabel12.StylePriority.UseForeColor = false;
		this.xrLabel12.StylePriority.UsePadding = false;
		this.xrLabel12.StylePriority.UseTextAlignment = false;
		this.xrLabel12.Text = "SL PO";
		this.xrLabel12.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel28
		// 
		this.xrLabel28.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
		this.xrLabel28.BorderColor = System.Drawing.Color.Black;
		this.xrLabel28.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
		this.xrLabel28.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
		| DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.xrLabel28.CanGrow = false;
		this.xrLabel28.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
		this.xrLabel28.ForeColor = System.Drawing.Color.Black;
		this.xrLabel28.LocationFloat = new DevExpress.Utils.PointFloat(588.2609F, 0F);
		this.xrLabel28.Multiline = true;
		this.xrLabel28.Name = "xrLabel28";
		this.xrLabel28.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel28.SizeF = new System.Drawing.SizeF(88.83987F, 45.62501F);
		this.xrLabel28.StylePriority.UseBackColor = false;
		this.xrLabel28.StylePriority.UseBorderColor = false;
		this.xrLabel28.StylePriority.UseBorderDashStyle = false;
		this.xrLabel28.StylePriority.UseBorders = false;
		this.xrLabel28.StylePriority.UseBorderWidth = false;
		this.xrLabel28.StylePriority.UseFont = false;
		this.xrLabel28.StylePriority.UseForeColor = false;
		this.xrLabel28.StylePriority.UsePadding = false;
		this.xrLabel28.StylePriority.UseTextAlignment = false;
		this.xrLabel28.Text = "Đóng gói";
		this.xrLabel28.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel6
		// 
		this.xrLabel6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
		this.xrLabel6.BorderColor = System.Drawing.Color.Black;
		this.xrLabel6.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
		this.xrLabel6.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
		| DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.xrLabel6.CanGrow = false;
		this.xrLabel6.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
		this.xrLabel6.ForeColor = System.Drawing.Color.Black;
		this.xrLabel6.LocationFloat = new DevExpress.Utils.PointFloat(267.5042F, 0F);
		this.xrLabel6.Multiline = true;
		this.xrLabel6.Name = "xrLabel6";
		this.xrLabel6.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel6.SizeF = new System.Drawing.SizeF(281.268F, 45.62501F);
		this.xrLabel6.StylePriority.UseBackColor = false;
		this.xrLabel6.StylePriority.UseBorderColor = false;
		this.xrLabel6.StylePriority.UseBorderDashStyle = false;
		this.xrLabel6.StylePriority.UseBorders = false;
		this.xrLabel6.StylePriority.UseBorderWidth = false;
		this.xrLabel6.StylePriority.UseFont = false;
		this.xrLabel6.StylePriority.UseForeColor = false;
		this.xrLabel6.StylePriority.UsePadding = false;
		this.xrLabel6.StylePriority.UseTextAlignment = false;
		this.xrLabel6.Text = "Mô tả";
		this.xrLabel6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel26
		// 
		this.xrLabel26.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
		this.xrLabel26.BorderColor = System.Drawing.Color.Black;
		this.xrLabel26.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
		this.xrLabel26.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
		| DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.xrLabel26.CanGrow = false;
		this.xrLabel26.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
		this.xrLabel26.ForeColor = System.Drawing.Color.Black;
		this.xrLabel26.LocationFloat = new DevExpress.Utils.PointFloat(548.7722F, 0F);
		this.xrLabel26.Multiline = true;
		this.xrLabel26.Name = "xrLabel26";
		this.xrLabel26.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel26.SizeF = new System.Drawing.SizeF(39.48868F, 45.62501F);
		this.xrLabel26.StylePriority.UseBackColor = false;
		this.xrLabel26.StylePriority.UseBorderColor = false;
		this.xrLabel26.StylePriority.UseBorderDashStyle = false;
		this.xrLabel26.StylePriority.UseBorders = false;
		this.xrLabel26.StylePriority.UseBorderWidth = false;
		this.xrLabel26.StylePriority.UseFont = false;
		this.xrLabel26.StylePriority.UseForeColor = false;
		this.xrLabel26.StylePriority.UsePadding = false;
		this.xrLabel26.StylePriority.UseTextAlignment = false;
		this.xrLabel26.Text = "ĐVT";
		this.xrLabel26.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel25
		// 
		this.xrLabel25.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
		this.xrLabel25.BorderColor = System.Drawing.Color.Black;
		this.xrLabel25.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
		this.xrLabel25.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
		| DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.xrLabel25.CanGrow = false;
		this.xrLabel25.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
		this.xrLabel25.ForeColor = System.Drawing.Color.Black;
		this.xrLabel25.LocationFloat = new DevExpress.Utils.PointFloat(33.50414F, 0F);
		this.xrLabel25.Multiline = true;
		this.xrLabel25.Name = "xrLabel25";
		this.xrLabel25.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel25.SizeF = new System.Drawing.SizeF(117F, 45.62501F);
		this.xrLabel25.StylePriority.UseBackColor = false;
		this.xrLabel25.StylePriority.UseBorderColor = false;
		this.xrLabel25.StylePriority.UseBorderDashStyle = false;
		this.xrLabel25.StylePriority.UseBorders = false;
		this.xrLabel25.StylePriority.UseBorderWidth = false;
		this.xrLabel25.StylePriority.UseFont = false;
		this.xrLabel25.StylePriority.UseForeColor = false;
		this.xrLabel25.StylePriority.UsePadding = false;
		this.xrLabel25.StylePriority.UseTextAlignment = false;
		this.xrLabel25.Text = "Mã số";
		this.xrLabel25.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel23
		// 
		this.xrLabel23.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
		this.xrLabel23.BorderColor = System.Drawing.Color.Black;
		this.xrLabel23.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
		this.xrLabel23.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
		| DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.xrLabel23.CanGrow = false;
		this.xrLabel23.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
		this.xrLabel23.ForeColor = System.Drawing.Color.Black;
		this.xrLabel23.LocationFloat = new DevExpress.Utils.PointFloat(0F, 1.986821E-06F);
		this.xrLabel23.Name = "xrLabel23";
		this.xrLabel23.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel23.SizeF = new System.Drawing.SizeF(33.50414F, 45.62501F);
		this.xrLabel23.StylePriority.UseBackColor = false;
		this.xrLabel23.StylePriority.UseBorderColor = false;
		this.xrLabel23.StylePriority.UseBorderDashStyle = false;
		this.xrLabel23.StylePriority.UseBorders = false;
		this.xrLabel23.StylePriority.UseBorderWidth = false;
		this.xrLabel23.StylePriority.UseFont = false;
		this.xrLabel23.StylePriority.UseForeColor = false;
		this.xrLabel23.StylePriority.UsePadding = false;
		this.xrLabel23.StylePriority.UseTextAlignment = false;
		this.xrLabel23.Text = "STT";
		this.xrLabel23.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel45
		// 
		this.xrLabel45.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
		this.xrLabel45.LocationFloat = new DevExpress.Utils.PointFloat(0F, 50F);
		this.xrLabel45.Multiline = true;
		this.xrLabel45.Name = "xrLabel45";
		this.xrLabel45.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel45.SizeF = new System.Drawing.SizeF(233F, 25F);
		this.xrLabel45.StylePriority.UseFont = false;
		this.xrLabel45.StylePriority.UseTextAlignment = false;
		this.xrLabel45.Text = "Người lập phiếu";
		this.xrLabel45.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel15
		// 
		this.xrLabel15.Font = new System.Drawing.Font("Times New Roman", 9F);
		this.xrLabel15.LocationFloat = new DevExpress.Utils.PointFloat(0F, 75F);
		this.xrLabel15.Multiline = true;
		this.xrLabel15.Name = "xrLabel15";
		this.xrLabel15.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel15.SizeF = new System.Drawing.SizeF(233F, 25F);
		this.xrLabel15.StylePriority.UseFont = false;
		this.xrLabel15.StylePriority.UseTextAlignment = false;
		this.xrLabel15.Text = "Ký và ghi rõ họ tên";
		this.xrLabel15.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// ReportFooter
		// 
		this.ReportFooter.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
		this.xrLabel16,
		this.xrLabel14,
		this.xrLabel13,
		this.xrLabel11,
		this.xrLabel10,
		this.xrLabel8,
		this.xrLabel5,
		this.xrLabel3,
		this.xrTable3,
		this.xrLabel15,
		this.xrLabel45});
		this.ReportFooter.HeightF = 261.0954F;
		this.ReportFooter.KeepTogether = true;
		this.ReportFooter.Name = "ReportFooter";
		// 
		// xrLabel16
		// 
		this.xrLabel16.Font = new System.Drawing.Font("Times New Roman", 9F);
		this.xrLabel16.LocationFloat = new DevExpress.Utils.PointFloat(936F, 75F);
		this.xrLabel16.Multiline = true;
		this.xrLabel16.Name = "xrLabel16";
		this.xrLabel16.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel16.SizeF = new System.Drawing.SizeF(233F, 25F);
		this.xrLabel16.StylePriority.UseFont = false;
		this.xrLabel16.StylePriority.UseTextAlignment = false;
		this.xrLabel16.Text = "Ký và ghi rõ họ tên";
		this.xrLabel16.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel14
		// 
		this.xrLabel14.Font = new System.Drawing.Font("Times New Roman", 9F);
		this.xrLabel14.LocationFloat = new DevExpress.Utils.PointFloat(703F, 75F);
		this.xrLabel14.Multiline = true;
		this.xrLabel14.Name = "xrLabel14";
		this.xrLabel14.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel14.SizeF = new System.Drawing.SizeF(233F, 25F);
		this.xrLabel14.StylePriority.UseFont = false;
		this.xrLabel14.StylePriority.UseTextAlignment = false;
		this.xrLabel14.Text = "Ký và ghi rõ họ tên";
		this.xrLabel14.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel13
		// 
		this.xrLabel13.Font = new System.Drawing.Font("Times New Roman", 9F);
		this.xrLabel13.LocationFloat = new DevExpress.Utils.PointFloat(470F, 74.99997F);
		this.xrLabel13.Multiline = true;
		this.xrLabel13.Name = "xrLabel13";
		this.xrLabel13.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel13.SizeF = new System.Drawing.SizeF(233F, 25F);
		this.xrLabel13.StylePriority.UseFont = false;
		this.xrLabel13.StylePriority.UseTextAlignment = false;
		this.xrLabel13.Text = "Ký và ghi rõ họ tên";
		this.xrLabel13.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel11
		// 
		this.xrLabel11.Font = new System.Drawing.Font("Times New Roman", 9F);
		this.xrLabel11.LocationFloat = new DevExpress.Utils.PointFloat(237F, 75F);
		this.xrLabel11.Multiline = true;
		this.xrLabel11.Name = "xrLabel11";
		this.xrLabel11.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel11.SizeF = new System.Drawing.SizeF(233F, 25F);
		this.xrLabel11.StylePriority.UseFont = false;
		this.xrLabel11.StylePriority.UseTextAlignment = false;
		this.xrLabel11.Text = "Ký và ghi rõ họ tên";
		this.xrLabel11.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel10
		// 
		this.xrLabel10.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
		this.xrLabel10.LocationFloat = new DevExpress.Utils.PointFloat(936F, 49.99999F);
		this.xrLabel10.Multiline = true;
		this.xrLabel10.Name = "xrLabel10";
		this.xrLabel10.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel10.SizeF = new System.Drawing.SizeF(233F, 25F);
		this.xrLabel10.StylePriority.UseFont = false;
		this.xrLabel10.StylePriority.UseTextAlignment = false;
		this.xrLabel10.Text = "Nhà cung ứng";
		this.xrLabel10.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel8
		// 
		this.xrLabel8.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
		this.xrLabel8.LocationFloat = new DevExpress.Utils.PointFloat(703F, 49.99999F);
		this.xrLabel8.Multiline = true;
		this.xrLabel8.Name = "xrLabel8";
		this.xrLabel8.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel8.SizeF = new System.Drawing.SizeF(233F, 25F);
		this.xrLabel8.StylePriority.UseFont = false;
		this.xrLabel8.StylePriority.UseTextAlignment = false;
		this.xrLabel8.Text = "KCS";
		this.xrLabel8.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel5
		// 
		this.xrLabel5.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
		this.xrLabel5.LocationFloat = new DevExpress.Utils.PointFloat(470F, 49.99999F);
		this.xrLabel5.Multiline = true;
		this.xrLabel5.Name = "xrLabel5";
		this.xrLabel5.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel5.SizeF = new System.Drawing.SizeF(233F, 25F);
		this.xrLabel5.StylePriority.UseFont = false;
		this.xrLabel5.StylePriority.UseTextAlignment = false;
		this.xrLabel5.Text = "Thủ kho";
		this.xrLabel5.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel3
		// 
		this.xrLabel3.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
		this.xrLabel3.LocationFloat = new DevExpress.Utils.PointFloat(237F, 49.99999F);
		this.xrLabel3.Multiline = true;
		this.xrLabel3.Name = "xrLabel3";
		this.xrLabel3.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.xrLabel3.SizeF = new System.Drawing.SizeF(233F, 25F);
		this.xrLabel3.StylePriority.UseFont = false;
		this.xrLabel3.StylePriority.UseTextAlignment = false;
		this.xrLabel3.Text = "Người lên conts";
		this.xrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrTable3
		// 
		this.xrTable3.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
		this.xrTable3.Name = "xrTable3";
		this.xrTable3.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
		this.xrTableRow3,
		this.xrTableRow4});
		this.xrTable3.SizeF = new System.Drawing.SizeF(1169F, 50F);
		// 
		// xrTableRow3
		// 
		this.xrTableRow3.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
		this.xrTableCell25,
		this.hdlh});
		this.xrTableRow3.Name = "xrTableRow3";
		this.xrTableRow3.Weight = 1D;
		// 
		// xrTableCell25
		// 
		this.xrTableCell25.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
		this.xrTableCell25.Multiline = true;
		this.xrTableCell25.Name = "xrTableCell25";
		this.xrTableCell25.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 5, 5, 100F);
		this.xrTableCell25.StylePriority.UseFont = false;
		this.xrTableCell25.StylePriority.UsePadding = false;
		this.xrTableCell25.StylePriority.UseTextAlignment = false;
		this.xrTableCell25.Text = "HDLH làm hàng:";
		this.xrTableCell25.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
		this.xrTableCell25.Weight = 0.32131589779401792D;
		// 
		// hdlh
		// 
		this.hdlh.CanShrink = true;
		this.hdlh.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "hdlh")});
		this.hdlh.Font = new System.Drawing.Font("Times New Roman", 11.75F);
		this.hdlh.Multiline = true;
		this.hdlh.Name = "hdlh";
		this.hdlh.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.hdlh.StylePriority.UseFont = false;
		this.hdlh.StylePriority.UsePadding = false;
		this.hdlh.StylePriority.UseTextAlignment = false;
		this.hdlh.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
		this.hdlh.Weight = 2.7019599642749479D;
		// 
		// xrTableRow4
		// 
		this.xrTableRow4.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
		this.xrTableCell26,
		this.hdlhchung});
		this.xrTableRow4.Name = "xrTableRow4";
		this.xrTableRow4.Weight = 1D;
		// 
		// xrTableCell26
		// 
		this.xrTableCell26.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
		this.xrTableCell26.Name = "xrTableCell26";
		this.xrTableCell26.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 5, 5, 100F);
		this.xrTableCell26.StylePriority.UseFont = false;
		this.xrTableCell26.StylePriority.UsePadding = false;
		this.xrTableCell26.StylePriority.UseTextAlignment = false;
		this.xrTableCell26.Text = "HDLH Cơ bản:";
		this.xrTableCell26.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
		this.xrTableCell26.Weight = 0.32131593725640345D;
		// 
		// hdlhchung
		// 
		this.hdlhchung.CanShrink = true;
		this.hdlhchung.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "hdlhchung")});
		this.hdlhchung.Font = new System.Drawing.Font("Times New Roman", 11.75F);
		this.hdlhchung.Multiline = true;
		this.hdlhchung.Name = "hdlhchung";
		this.hdlhchung.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
		this.hdlhchung.StylePriority.UseFont = false;
		this.hdlhchung.StylePriority.UsePadding = false;
		this.hdlhchung.StylePriority.UseTextAlignment = false;
		this.hdlhchung.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
		this.hdlhchung.Weight = 2.7019599248125621D;
		// 
		// rptDanhSachDatHang
		// 
		this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
		this.Detail,
		this.TopMargin,
		this.BottomMargin,
		this.ReportHeader,
		this.ReportFooter,
		this.PageHeader});
		this.Landscape = true;
		this.Margins = new System.Drawing.Printing.Margins(0, 0, 2, 0);
		this.PageHeight = 827;
		this.PageWidth = 1169;
		this.PaperKind = System.Drawing.Printing.PaperKind.A4;
		this.Version = "21.2";
		((System.ComponentModel.ISupportInitialize)(this.xrTable1)).EndInit();
		((System.ComponentModel.ISupportInitialize)(this.xrTable3)).EndInit();
		((System.ComponentModel.ISupportInitialize)(this)).EndInit();

	}

	#endregion
	/*
    private DevExpress.XtraReports.UI.DetailBand Detail;
    private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
    private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
    private ReportHeaderBand ReportHeader;
    private XRLabel xrLabel2;
    private XRLabel xrLabel7;
    private PageHeaderBand PageHeader;
    private XRLabel xrLabel12;
    private XRLabel xrLabel28;
    private XRLabel xrLabel26;
    private XRLabel xrLabel25;
    private XRLabel xrLabel24;
    private XRLabel xrLabel23;
    private XRLabel xrLabel19;
    private XRLabel xrLabel17;
    private XRLabel xrLabel18;
    private XRTable xrTable1;
    private XRTableRow xrTableRow1;
    private XRTableCell tt;
    private XRTableCell ma;
    private XRTableCell ma_khach;
    private XRTableCell dvt;
    private XRTableCell SL;
    private XRTableCell sl_daxuat;
    private XRTableCell ghichu;
    private XRTableCell mota;
    private XRLabel xrLabel6;
    private XRPictureBox logo;
    private XRLabel xrLabel1;
    private XRLabel noi_giaohang;
    private XRLabel so_dsdh;
    private XRLabel ncc;
    private XRLabel xrLabel39;
    private XRLabel xrLabel38;
    private XRLabel xrLabel37;
    private XRLabel xrLabel29;
    private XRLabel sochungtu;
    private XRLabel so_cont;
    private XRLabel ngay;
    private XRLabel xrLabel9;
    private XRLabel xrLabel43;
    private XRLabel so_seal;
    private XRLabel ngay_xuat;
    private XRLabel xrLabel36;
    private XRLabel con;
    private XRLabel xrLabel64;
    private XRLabel xrLabel63;
    private XRLabel xrLabel62;
    private XRLabel xrLabel61;
    private XRLabel xrLabel60;
    private XRTableCell dong_goi;
    private XRTableCell sl_yeucau;
    private XRTableCell sl_thucxuat;
    private XRTableCell so_kien;
    private XRLabel xrLabel45;
    private XRLabel xrLabel15;
    private ReportFooterBand ReportFooter;
    private XRTable xrTable3;
    private XRTableRow xrTableRow3;
    private XRTableCell xrTableCell25;
    private XRTableCell hdlh;
    private XRTableRow xrTableRow4;
    private XRTableCell xrTableCell26;
    private XRTableCell hdlhchung;
    private XRLabel xrLabel10;
    private XRLabel xrLabel8;
    private XRLabel xrLabel5;
    private XRLabel xrLabel3;
    private XRLabel xrLabel16;
    private XRLabel xrLabel14;
    private XRLabel xrLabel13;
    private XRLabel xrLabel11;

    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    public rptPhieuXuatKho()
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
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.xrTable1 = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRow1 = new DevExpress.XtraReports.UI.XRTableRow();
            this.tt = new DevExpress.XtraReports.UI.XRTableCell();
            this.ma = new DevExpress.XtraReports.UI.XRTableCell();
            this.ma_khach = new DevExpress.XtraReports.UI.XRTableCell();
            this.mota = new DevExpress.XtraReports.UI.XRTableCell();
            this.dvt = new DevExpress.XtraReports.UI.XRTableCell();
            this.dong_goi = new DevExpress.XtraReports.UI.XRTableCell();
            this.SL = new DevExpress.XtraReports.UI.XRTableCell();
            this.sl_daxuat = new DevExpress.XtraReports.UI.XRTableCell();
            this.sl_yeucau = new DevExpress.XtraReports.UI.XRTableCell();
            this.sl_thucxuat = new DevExpress.XtraReports.UI.XRTableCell();
            this.so_kien = new DevExpress.XtraReports.UI.XRTableCell();
            this.ghichu = new DevExpress.XtraReports.UI.XRTableCell();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.ReportHeader = new DevExpress.XtraReports.UI.ReportHeaderBand();
            this.xrLabel36 = new DevExpress.XtraReports.UI.XRLabel();
            this.con = new DevExpress.XtraReports.UI.XRLabel();
            this.ngay_xuat = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel43 = new DevExpress.XtraReports.UI.XRLabel();
            this.so_seal = new DevExpress.XtraReports.UI.XRLabel();
            this.noi_giaohang = new DevExpress.XtraReports.UI.XRLabel();
            this.so_dsdh = new DevExpress.XtraReports.UI.XRLabel();
            this.ncc = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel39 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel38 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel37 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel29 = new DevExpress.XtraReports.UI.XRLabel();
            this.sochungtu = new DevExpress.XtraReports.UI.XRLabel();
            this.so_cont = new DevExpress.XtraReports.UI.XRLabel();
            this.ngay = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel9 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
            this.logo = new DevExpress.XtraReports.UI.XRPictureBox();
            this.xrLabel17 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel18 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel19 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel7 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel2 = new DevExpress.XtraReports.UI.XRLabel();
            this.PageHeader = new DevExpress.XtraReports.UI.PageHeaderBand();
            this.xrLabel64 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel63 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel62 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel61 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel60 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel24 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel12 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel28 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel6 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel26 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel25 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel23 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel45 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel15 = new DevExpress.XtraReports.UI.XRLabel();
            this.ReportFooter = new DevExpress.XtraReports.UI.ReportFooterBand();
            this.xrLabel16 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel14 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel13 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel11 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel10 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel8 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel5 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel3 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrTable3 = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRow3 = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCell25 = new DevExpress.XtraReports.UI.XRTableCell();
            this.hdlh = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableRow4 = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCell26 = new DevExpress.XtraReports.UI.XRTableCell();
            this.hdlhchung = new DevExpress.XtraReports.UI.XRTableCell();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTable1});
            this.Detail.HeightF = 53.71332F;
            this.Detail.KeepTogether = true;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // xrTable1
            // 
            this.xrTable1.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.xrTable1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.xrTable1.Name = "xrTable1";
            this.xrTable1.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrTable1.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow1});
            this.xrTable1.SizeF = new System.Drawing.SizeF(1169F, 53.71332F);
            this.xrTable1.StylePriority.UseFont = false;
            this.xrTable1.StylePriority.UsePadding = false;
            // 
            // xrTableRow1
            // 
            this.xrTableRow1.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.tt,
            this.ma,
            this.ma_khach,
            this.mota,
            this.dvt,
            this.dong_goi,
            this.SL,
            this.sl_daxuat,
            this.sl_yeucau,
            this.sl_thucxuat,
            this.so_kien,
            this.ghichu});
            this.xrTableRow1.Name = "xrTableRow1";
            this.xrTableRow1.Weight = 1D;
            // 
            // tt
            // 
            this.tt.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.tt.Font = new System.Drawing.Font("Times New Roman", 11.75F);
            this.tt.Name = "tt";
            this.tt.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.tt.StylePriority.UseBorders = false;
            this.tt.StylePriority.UseFont = false;
            this.tt.StylePriority.UsePadding = false;
            this.tt.StylePriority.UseTextAlignment = false;
            xrSummary1.Func = DevExpress.XtraReports.UI.SummaryFunc.RecordNumber;
            xrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
            this.tt.Summary = xrSummary1;
            this.tt.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.tt.Weight = 0.14697365284090053D;
            // 
            // ma
            // 
            this.ma.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.ma.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ma")});
            this.ma.Font = new System.Drawing.Font("Times New Roman", 11.75F);
            this.ma.Name = "ma";
            this.ma.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.ma.StylePriority.UseBorders = false;
            this.ma.StylePriority.UseFont = false;
            this.ma.StylePriority.UsePadding = false;
            this.ma.StylePriority.UseTextAlignment = false;
            this.ma.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.ma.Weight = 0.51324756891119838D;
            // 
            // ma_khach
            // 
            this.ma_khach.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.ma_khach.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ten")});
            this.ma_khach.Font = new System.Drawing.Font("Times New Roman", 11.75F);
            this.ma_khach.Multiline = true;
            this.ma_khach.Name = "ma_khach";
            this.ma_khach.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.ma_khach.StylePriority.UseBorders = false;
            this.ma_khach.StylePriority.UseFont = false;
            this.ma_khach.StylePriority.UsePadding = false;
            this.ma_khach.StylePriority.UseTextAlignment = false;
            this.ma_khach.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.ma_khach.Weight = 0.51324761907406558D;
            // 
            // mota
            // 
            this.mota.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.mota.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "mota_tiengviet")});
            this.mota.Font = new System.Drawing.Font("Times New Roman", 11.75F);
            this.mota.Multiline = true;
            this.mota.Name = "mota";
            this.mota.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.mota.StylePriority.UseBorders = false;
            this.mota.StylePriority.UseFont = false;
            this.mota.StylePriority.UsePadding = false;
            this.mota.StylePriority.UseTextAlignment = false;
            this.mota.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.mota.Weight = 1.2338472488277426D;
            // 
            // dvt
            // 
            this.dvt.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.dvt.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "dvt")});
            this.dvt.Font = new System.Drawing.Font("Times New Roman", 11.75F);
            this.dvt.Name = "dvt";
            this.dvt.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.dvt.StylePriority.UseBorders = false;
            this.dvt.StylePriority.UseFont = false;
            this.dvt.StylePriority.UsePadding = false;
            this.dvt.StylePriority.UseTextAlignment = false;
            this.dvt.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.dvt.Weight = 0.17322634655298655D;
            // 
            // dong_goi
            // 
            this.dong_goi.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.dong_goi.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "dong_goi")});
            this.dong_goi.Font = new System.Drawing.Font("Times New Roman", 11.75F);
            this.dong_goi.Multiline = true;
            this.dong_goi.Name = "dong_goi";
            this.dong_goi.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.dong_goi.StylePriority.UseBorders = false;
            this.dong_goi.StylePriority.UseFont = false;
            this.dong_goi.StylePriority.UsePadding = false;
            this.dong_goi.StylePriority.UseTextAlignment = false;
            this.dong_goi.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.dong_goi.Weight = 0.3897165234582402D;
            // 
            // SL
            // 
            this.SL.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.SL.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "sl", "{0:0.#,#}")});
            this.SL.Font = new System.Drawing.Font("Times New Roman", 11.75F);
            this.SL.Name = "SL";
            this.SL.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.SL.StylePriority.UseBorders = false;
            this.SL.StylePriority.UseFont = false;
            this.SL.StylePriority.UsePadding = false;
            this.SL.StylePriority.UseTextAlignment = false;
            this.SL.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.SL.Weight = 0.25004368310496183D;
            // 
            // sl_daxuat
            // 
            this.sl_daxuat.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.sl_daxuat.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "sl_daxuat", "{0:0.#,#}")});
            this.sl_daxuat.Font = new System.Drawing.Font("Times New Roman", 11.75F);
            this.sl_daxuat.Name = "sl_daxuat";
            this.sl_daxuat.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.sl_daxuat.StylePriority.UseBorders = false;
            this.sl_daxuat.StylePriority.UseFont = false;
            this.sl_daxuat.StylePriority.UsePadding = false;
            this.sl_daxuat.StylePriority.UseTextAlignment = false;
            this.sl_daxuat.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.sl_daxuat.Weight = 0.25004393053761848D;
            // 
            // sl_yeucau
            // 
            this.sl_yeucau.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.sl_yeucau.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "sl_yeucau", "{0:0.#,#}")});
            this.sl_yeucau.Font = new System.Drawing.Font("Times New Roman", 11.75F);
            this.sl_yeucau.Multiline = true;
            this.sl_yeucau.Name = "sl_yeucau";
            this.sl_yeucau.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.sl_yeucau.StylePriority.UseBorders = false;
            this.sl_yeucau.StylePriority.UseFont = false;
            this.sl_yeucau.StylePriority.UsePadding = false;
            this.sl_yeucau.StylePriority.UseTextAlignment = false;
            this.sl_yeucau.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.sl_yeucau.Weight = 0.25004395368605303D;
            // 
            // sl_thucxuat
            // 
            this.sl_thucxuat.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.sl_thucxuat.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "sl_thucxuat", "{0:0.#,#}")});
            this.sl_thucxuat.Font = new System.Drawing.Font("Times New Roman", 11.75F);
            this.sl_thucxuat.Multiline = true;
            this.sl_thucxuat.Name = "sl_thucxuat";
            this.sl_thucxuat.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.sl_thucxuat.StylePriority.UseBorders = false;
            this.sl_thucxuat.StylePriority.UseFont = false;
            this.sl_thucxuat.StylePriority.UsePadding = false;
            this.sl_thucxuat.StylePriority.UseTextAlignment = false;
            this.sl_thucxuat.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.sl_thucxuat.Weight = 0.25004394211183578D;
            // 
            // so_kien
            // 
            this.so_kien.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.so_kien.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "so_kien", "{0:0.#,#}")});
            this.so_kien.Font = new System.Drawing.Font("Times New Roman", 11.75F);
            this.so_kien.Multiline = true;
            this.so_kien.Name = "so_kien";
            this.so_kien.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.so_kien.StylePriority.UseBorders = false;
            this.so_kien.StylePriority.UseFont = false;
            this.so_kien.StylePriority.UsePadding = false;
            this.so_kien.StylePriority.UseTextAlignment = false;
            this.so_kien.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.so_kien.Weight = 0.25004342851606387D;
            // 
            // ghichu
            // 
            this.ghichu.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.ghichu.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ghichu")});
            this.ghichu.Font = new System.Drawing.Font("Times New Roman", 11.75F);
            this.ghichu.Name = "ghichu";
            this.ghichu.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.ghichu.StylePriority.UseBorders = false;
            this.ghichu.StylePriority.UseFont = false;
            this.ghichu.StylePriority.UsePadding = false;
            this.ghichu.StylePriority.UseTextAlignment = false;
            this.ghichu.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.ghichu.Weight = 0.90761096767412641D;
            // 
            // TopMargin
            // 
            this.TopMargin.HeightF = 2F;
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
            this.xrLabel36,
            this.con,
            this.ngay_xuat,
            this.xrLabel43,
            this.so_seal,
            this.noi_giaohang,
            this.so_dsdh,
            this.ncc,
            this.xrLabel39,
            this.xrLabel38,
            this.xrLabel37,
            this.xrLabel29,
            this.sochungtu,
            this.so_cont,
            this.ngay,
            this.xrLabel9,
            this.xrLabel1,
            this.logo,
            this.xrLabel17,
            this.xrLabel18,
            this.xrLabel19,
            this.xrLabel7,
            this.xrLabel2});
            this.ReportHeader.HeightF = 270.5939F;
            this.ReportHeader.Name = "ReportHeader";
            // 
            // xrLabel36
            // 
            this.xrLabel36.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.xrLabel36.LocationFloat = new DevExpress.Utils.PointFloat(723.2061F, 170.5938F);
            this.xrLabel36.Name = "xrLabel36";
            this.xrLabel36.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel36.SizeF = new System.Drawing.SizeF(79.71826F, 24.99997F);
            this.xrLabel36.StylePriority.UseFont = false;
            this.xrLabel36.StylePriority.UseTextAlignment = false;
            this.xrLabel36.Text = "Container:";
            this.xrLabel36.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // con
            // 
            this.con.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "con")});
            this.con.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            this.con.LocationFloat = new DevExpress.Utils.PointFloat(802.9243F, 170.5938F);
            this.con.Name = "con";
            this.con.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.con.SizeF = new System.Drawing.SizeF(174.6184F, 25.00002F);
            this.con.StylePriority.UseFont = false;
            this.con.StylePriority.UseTextAlignment = false;
            this.con.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // ngay_xuat
            // 
            this.ngay_xuat.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ngay_xuat", "{0:dd/MM/yyyy}")});
            this.ngay_xuat.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            this.ngay_xuat.LocationFloat = new DevExpress.Utils.PointFloat(565.1823F, 145.5936F);
            this.ngay_xuat.Multiline = true;
            this.ngay_xuat.Name = "ngay_xuat";
            this.ngay_xuat.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.ngay_xuat.SizeF = new System.Drawing.SizeF(80.13837F, 25F);
            this.ngay_xuat.StylePriority.UseFont = false;
            this.ngay_xuat.StylePriority.UsePadding = false;
            this.ngay_xuat.StylePriority.UseTextAlignment = false;
            this.ngay_xuat.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel43
            // 
            this.xrLabel43.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.xrLabel43.LocationFloat = new DevExpress.Utils.PointFloat(485.0439F, 170.5938F);
            this.xrLabel43.Name = "xrLabel43";
            this.xrLabel43.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel43.SizeF = new System.Drawing.SizeF(80.13831F, 25F);
            this.xrLabel43.StylePriority.UseFont = false;
            this.xrLabel43.StylePriority.UseTextAlignment = false;
            this.xrLabel43.Text = "Số Seal:";
            this.xrLabel43.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // so_seal
            // 
            this.so_seal.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "so_seal")});
            this.so_seal.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            this.so_seal.LocationFloat = new DevExpress.Utils.PointFloat(565.1823F, 170.5938F);
            this.so_seal.Name = "so_seal";
            this.so_seal.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.so_seal.SizeF = new System.Drawing.SizeF(158.0237F, 25.00002F);
            this.so_seal.StylePriority.UseFont = false;
            this.so_seal.StylePriority.UseTextAlignment = false;
            this.so_seal.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // noi_giaohang
            // 
            this.noi_giaohang.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "noi_giaohang")});
            this.noi_giaohang.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            this.noi_giaohang.LocationFloat = new DevExpress.Utils.PointFloat(292.1405F, 245.5939F);
            this.noi_giaohang.Name = "noi_giaohang";
            this.noi_giaohang.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.noi_giaohang.SizeF = new System.Drawing.SizeF(712.4023F, 25.00003F);
            this.noi_giaohang.StylePriority.UseFont = false;
            this.noi_giaohang.StylePriority.UseTextAlignment = false;
            this.noi_giaohang.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // so_dsdh
            // 
            this.so_dsdh.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "so_dsdh")});
            this.so_dsdh.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            this.so_dsdh.LocationFloat = new DevExpress.Utils.PointFloat(313.8868F, 220.5939F);
            this.so_dsdh.Name = "so_dsdh";
            this.so_dsdh.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.so_dsdh.SizeF = new System.Drawing.SizeF(690.6559F, 25.00003F);
            this.so_dsdh.StylePriority.UseFont = false;
            this.so_dsdh.StylePriority.UseTextAlignment = false;
            this.so_dsdh.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // ncc
            // 
            this.ncc.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ncc")});
            this.ncc.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            this.ncc.LocationFloat = new DevExpress.Utils.PointFloat(289.1405F, 195.5937F);
            this.ncc.Name = "ncc";
            this.ncc.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.ncc.SizeF = new System.Drawing.SizeF(715.4023F, 25F);
            this.ncc.StylePriority.UseFont = false;
            this.ncc.StylePriority.UseTextAlignment = false;
            this.ncc.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel39
            // 
            this.xrLabel39.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.xrLabel39.LocationFloat = new DevExpress.Utils.PointFloat(177.5471F, 245.5937F);
            this.xrLabel39.Name = "xrLabel39";
            this.xrLabel39.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel39.SizeF = new System.Drawing.SizeF(114.5934F, 24.99997F);
            this.xrLabel39.StylePriority.UseFont = false;
            this.xrLabel39.StylePriority.UsePadding = false;
            this.xrLabel39.StylePriority.UseTextAlignment = false;
            this.xrLabel39.Text = "Nơi giao hàng:";
            this.xrLabel39.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel38
            // 
            this.xrLabel38.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.xrLabel38.LocationFloat = new DevExpress.Utils.PointFloat(177.5471F, 220.5936F);
            this.xrLabel38.Name = "xrLabel38";
            this.xrLabel38.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel38.SizeF = new System.Drawing.SizeF(136.3398F, 25F);
            this.xrLabel38.StylePriority.UseFont = false;
            this.xrLabel38.StylePriority.UsePadding = false;
            this.xrLabel38.StylePriority.UseTextAlignment = false;
            this.xrLabel38.Text = "Xuất theo DSHD số: ";
            this.xrLabel38.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel37
            // 
            this.xrLabel37.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.xrLabel37.LocationFloat = new DevExpress.Utils.PointFloat(177.5428F, 195.5937F);
            this.xrLabel37.Name = "xrLabel37";
            this.xrLabel37.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel37.SizeF = new System.Drawing.SizeF(111.5977F, 25.00002F);
            this.xrLabel37.StylePriority.UseFont = false;
            this.xrLabel37.StylePriority.UsePadding = false;
            this.xrLabel37.StylePriority.UseTextAlignment = false;
            this.xrLabel37.Text = "Nhà cung ứng:";
            this.xrLabel37.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel29
            // 
            this.xrLabel29.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.xrLabel29.LocationFloat = new DevExpress.Utils.PointFloat(485.0439F, 145.5936F);
            this.xrLabel29.Name = "xrLabel29";
            this.xrLabel29.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel29.SizeF = new System.Drawing.SizeF(80.13835F, 25.00003F);
            this.xrLabel29.StylePriority.UseFont = false;
            this.xrLabel29.StylePriority.UseTextAlignment = false;
            this.xrLabel29.Text = "Ngày xuất:";
            this.xrLabel29.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // sochungtu
            // 
            this.sochungtu.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "sochungtu")});
            this.sochungtu.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            this.sochungtu.LocationFloat = new DevExpress.Utils.PointFloat(239.3452F, 145.5936F);
            this.sochungtu.Name = "sochungtu";
            this.sochungtu.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.sochungtu.SizeF = new System.Drawing.SizeF(245.6988F, 25.00002F);
            this.sochungtu.StylePriority.UseFont = false;
            this.sochungtu.StylePriority.UseTextAlignment = false;
            this.sochungtu.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // so_cont
            // 
            this.so_cont.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "so_cont")});
            this.so_cont.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            this.so_cont.LocationFloat = new DevExpress.Utils.PointFloat(313.8869F, 170.5938F);
            this.so_cont.Name = "so_cont";
            this.so_cont.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.so_cont.SizeF = new System.Drawing.SizeF(171.1571F, 25.00002F);
            this.so_cont.StylePriority.UseFont = false;
            this.so_cont.StylePriority.UseTextAlignment = false;
            this.so_cont.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // ngay
            // 
            this.ngay.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ngay", "{0:dd/MM/yyyy}")});
            this.ngay.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            this.ngay.LocationFloat = new DevExpress.Utils.PointFloat(747.2112F, 120.1978F);
            this.ngay.Multiline = true;
            this.ngay.Name = "ngay";
            this.ngay.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.ngay.SizeF = new System.Drawing.SizeF(79.71832F, 25F);
            this.ngay.StylePriority.UseFont = false;
            this.ngay.StylePriority.UsePadding = false;
            this.ngay.StylePriority.UseTextAlignment = false;
            this.ngay.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel9
            // 
            this.xrLabel9.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.xrLabel9.LocationFloat = new DevExpress.Utils.PointFloat(616.0407F, 120.1978F);
            this.xrLabel9.Multiline = true;
            this.xrLabel9.Name = "xrLabel9";
            this.xrLabel9.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel9.SizeF = new System.Drawing.SizeF(131.1705F, 24.99998F);
            this.xrLabel9.StylePriority.UseFont = false;
            this.xrLabel9.StylePriority.UsePadding = false;
            this.xrLabel9.StylePriority.UseTextAlignment = false;
            this.xrLabel9.Text = "ngày\r\n";
            this.xrLabel9.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // xrLabel1
            // 
            this.xrLabel1.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(177.5428F, 145.5936F);
            this.xrLabel1.Name = "xrLabel1";
            this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel1.SizeF = new System.Drawing.SizeF(61.80241F, 25F);
            this.xrLabel1.StylePriority.UseFont = false;
            this.xrLabel1.StylePriority.UsePadding = false;
            this.xrLabel1.StylePriority.UseTextAlignment = false;
            this.xrLabel1.Text = "Số PO:";
            this.xrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // logo
            // 
            this.logo.Borders = DevExpress.XtraPrinting.BorderSide.None;
            //this.logo.ImageUrl = "http://eman2019.vinhgia.com/eman/upload/2d329184c2344d11b5fa218f5490b12e1.png";
			this.logo.ImageUrl = "http://eman2019.vinhgia.com/eman_new/upload/2d329184c2344d11b5fa218f5490b12e1.png";
            this.logo.LocationFloat = new DevExpress.Utils.PointFloat(177.5429F, 0F);
            this.logo.Name = "logo";
            this.logo.SizeF = new System.Drawing.SizeF(123.9583F, 31.25F);
            this.logo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.AutoSize;
            this.logo.StylePriority.UseBorders = false;
            // 
            // xrLabel17
            // 
            this.xrLabel17.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Bold);
            this.xrLabel17.ForeColor = System.Drawing.Color.Black;
            this.xrLabel17.LocationFloat = new DevExpress.Utils.PointFloat(320F, 0F);
            this.xrLabel17.Multiline = true;
            this.xrLabel17.Name = "xrLabel17";
            this.xrLabel17.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel17.SizeF = new System.Drawing.SizeF(547.3469F, 36.45832F);
            this.xrLabel17.StylePriority.UseFont = false;
            this.xrLabel17.StylePriority.UseForeColor = false;
            this.xrLabel17.StylePriority.UseTextAlignment = false;
            this.xrLabel17.Text = "VINH GIA COMPANY LIMITED";
            this.xrLabel17.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel18
            // 
            this.xrLabel18.Font = new System.Drawing.Font("Times New Roman", 10F);
            this.xrLabel18.ForeColor = System.Drawing.Color.Black;
            this.xrLabel18.LocationFloat = new DevExpress.Utils.PointFloat(0F, 36.45832F);
            this.xrLabel18.Multiline = true;
            this.xrLabel18.Name = "xrLabel18";
            this.xrLabel18.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel18.SizeF = new System.Drawing.SizeF(1169F, 45.19783F);
            this.xrLabel18.StylePriority.UseFont = false;
            this.xrLabel18.StylePriority.UseForeColor = false;
            this.xrLabel18.StylePriority.UseTextAlignment = false;
            this.xrLabel18.Text = "Northern Chu Lai Industrial Zone, Tam Hiep Community, Nui Thanh Ward, Quang Nam P" +
    "rovince, Viet Nam\r\nTel.: (84-235) 3567393   Fax:  (84-235) 3567494  Email: vinhg" +
    "iachulai@yahoo.com\r\n";
            this.xrLabel18.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // xrLabel19
            // 
            this.xrLabel19.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.xrLabel19.LocationFloat = new DevExpress.Utils.PointFloat(177.5429F, 170.5938F);
            this.xrLabel19.Name = "xrLabel19";
            this.xrLabel19.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel19.SizeF = new System.Drawing.SizeF(136.344F, 25F);
            this.xrLabel19.StylePriority.UseFont = false;
            this.xrLabel19.StylePriority.UseTextAlignment = false;
            this.xrLabel19.Text = "Số container:";
            this.xrLabel19.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel7
            // 
            this.xrLabel7.Font = new System.Drawing.Font("Times New Roman", 14F, System.Drawing.FontStyle.Bold);
            this.xrLabel7.ForeColor = System.Drawing.Color.Black;
            this.xrLabel7.LocationFloat = new DevExpress.Utils.PointFloat(0F, 81.65612F);
            this.xrLabel7.Multiline = true;
            this.xrLabel7.Name = "xrLabel7";
            this.xrLabel7.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel7.SizeF = new System.Drawing.SizeF(1169F, 38.54167F);
            this.xrLabel7.StylePriority.UseFont = false;
            this.xrLabel7.StylePriority.UseForeColor = false;
            this.xrLabel7.StylePriority.UseTextAlignment = false;
            this.xrLabel7.Text = "PHIẾU YÊU CẦU VÀ XÁC NHẬN XUẤT HÀNG ";
            this.xrLabel7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel2
            // 
            this.xrLabel2.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.xrLabel2.LocationFloat = new DevExpress.Utils.PointFloat(867.3469F, 0F);
            this.xrLabel2.Name = "xrLabel2";
            this.xrLabel2.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel2.SizeF = new System.Drawing.SizeF(150.2795F, 36.45832F);
            this.xrLabel2.StylePriority.UseFont = false;
            this.xrLabel2.StylePriority.UseTextAlignment = false;
            this.xrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // PageHeader
            // 
            this.PageHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel64,
            this.xrLabel63,
            this.xrLabel62,
            this.xrLabel61,
            this.xrLabel60,
            this.xrLabel24,
            this.xrLabel12,
            this.xrLabel28,
            this.xrLabel6,
            this.xrLabel26,
            this.xrLabel25,
            this.xrLabel23});
            this.PageHeader.HeightF = 36.62515F;
            this.PageHeader.Name = "PageHeader";
            // 
            // xrLabel64
            // 
            this.xrLabel64.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
            this.xrLabel64.BorderColor = System.Drawing.Color.Black;
            this.xrLabel64.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            this.xrLabel64.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrLabel64.CanGrow = false;
            this.xrLabel64.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.xrLabel64.ForeColor = System.Drawing.Color.Black;
            this.xrLabel64.LocationFloat = new DevExpress.Utils.PointFloat(962.1008F, 0F);
            this.xrLabel64.Multiline = true;
            this.xrLabel64.Name = "xrLabel64";
            this.xrLabel64.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel64.SizeF = new System.Drawing.SizeF(206.8992F, 45.62501F);
            this.xrLabel64.StylePriority.UseBackColor = false;
            this.xrLabel64.StylePriority.UseBorderColor = false;
            this.xrLabel64.StylePriority.UseBorderDashStyle = false;
            this.xrLabel64.StylePriority.UseBorders = false;
            this.xrLabel64.StylePriority.UseBorderWidth = false;
            this.xrLabel64.StylePriority.UseFont = false;
            this.xrLabel64.StylePriority.UseForeColor = false;
            this.xrLabel64.StylePriority.UsePadding = false;
            this.xrLabel64.StylePriority.UseTextAlignment = false;
            this.xrLabel64.Text = "Ghi chú";
            this.xrLabel64.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel63
            // 
            this.xrLabel63.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
            this.xrLabel63.BorderColor = System.Drawing.Color.Black;
            this.xrLabel63.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            this.xrLabel63.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrLabel63.CanGrow = false;
            this.xrLabel63.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.xrLabel63.ForeColor = System.Drawing.Color.Black;
            this.xrLabel63.LocationFloat = new DevExpress.Utils.PointFloat(905.1009F, 0.0001324548F);
            this.xrLabel63.Multiline = true;
            this.xrLabel63.Name = "xrLabel63";
            this.xrLabel63.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel63.SizeF = new System.Drawing.SizeF(57F, 45.62501F);
            this.xrLabel63.StylePriority.UseBackColor = false;
            this.xrLabel63.StylePriority.UseBorderColor = false;
            this.xrLabel63.StylePriority.UseBorderDashStyle = false;
            this.xrLabel63.StylePriority.UseBorders = false;
            this.xrLabel63.StylePriority.UseBorderWidth = false;
            this.xrLabel63.StylePriority.UseFont = false;
            this.xrLabel63.StylePriority.UseForeColor = false;
            this.xrLabel63.StylePriority.UsePadding = false;
            this.xrLabel63.StylePriority.UseTextAlignment = false;
            this.xrLabel63.Text = "Số kiện";
            this.xrLabel63.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel62
            // 
            this.xrLabel62.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
            this.xrLabel62.BorderColor = System.Drawing.Color.Black;
            this.xrLabel62.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            this.xrLabel62.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrLabel62.CanGrow = true;
            this.xrLabel62.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.xrLabel62.ForeColor = System.Drawing.Color.Black;
            this.xrLabel62.LocationFloat = new DevExpress.Utils.PointFloat(848.1008F, 0F);
            this.xrLabel62.Multiline = true;
            this.xrLabel62.Name = "xrLabel62";
            this.xrLabel62.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel62.SizeF = new System.Drawing.SizeF(57.00006F, 45.62501F);
            this.xrLabel62.StylePriority.UseBackColor = false;
            this.xrLabel62.StylePriority.UseBorderColor = false;
            this.xrLabel62.StylePriority.UseBorderDashStyle = false;
            this.xrLabel62.StylePriority.UseBorders = false;
            this.xrLabel62.StylePriority.UseBorderWidth = false;
            this.xrLabel62.StylePriority.UseFont = false;
            this.xrLabel62.StylePriority.UseForeColor = false;
            this.xrLabel62.StylePriority.UsePadding = false;
            this.xrLabel62.StylePriority.UseTextAlignment = false;
            this.xrLabel62.Text = "SL thực xuất";
            this.xrLabel62.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel61
            // 
            this.xrLabel61.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
            this.xrLabel61.BorderColor = System.Drawing.Color.Black;
            this.xrLabel61.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            this.xrLabel61.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrLabel61.CanGrow = true;
            this.xrLabel61.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.xrLabel61.ForeColor = System.Drawing.Color.Black;
            this.xrLabel61.LocationFloat = new DevExpress.Utils.PointFloat(791.1008F, 0.0001324548F);
            this.xrLabel61.Multiline = true;
            this.xrLabel61.Name = "xrLabel61";
            this.xrLabel61.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel61.SizeF = new System.Drawing.SizeF(57F, 45.62501F);
            this.xrLabel61.StylePriority.UseBackColor = false;
            this.xrLabel61.StylePriority.UseBorderColor = false;
            this.xrLabel61.StylePriority.UseBorderDashStyle = false;
            this.xrLabel61.StylePriority.UseBorders = false;
            this.xrLabel61.StylePriority.UseBorderWidth = false;
            this.xrLabel61.StylePriority.UseFont = false;
            this.xrLabel61.StylePriority.UseForeColor = false;
            this.xrLabel61.StylePriority.UsePadding = false;
            this.xrLabel61.StylePriority.UseTextAlignment = false;
            this.xrLabel61.Text = "SL yêu cầu";
            this.xrLabel61.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel60
            // 
            this.xrLabel60.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
            this.xrLabel60.BorderColor = System.Drawing.Color.Black;
            this.xrLabel60.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            this.xrLabel60.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrLabel60.CanGrow = true;
            this.xrLabel60.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.xrLabel60.ForeColor = System.Drawing.Color.Black;
            this.xrLabel60.LocationFloat = new DevExpress.Utils.PointFloat(734.1007F, 0.0001589457F);
            this.xrLabel60.Multiline = true;
            this.xrLabel60.Name = "xrLabel60";
            this.xrLabel60.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel60.SizeF = new System.Drawing.SizeF(57F, 45.62501F);
            this.xrLabel60.StylePriority.UseBackColor = false;
            this.xrLabel60.StylePriority.UseBorderColor = false;
            this.xrLabel60.StylePriority.UseBorderDashStyle = false;
            this.xrLabel60.StylePriority.UseBorders = false;
            this.xrLabel60.StylePriority.UseBorderWidth = false;
            this.xrLabel60.StylePriority.UseFont = false;
            this.xrLabel60.StylePriority.UseForeColor = false;
            this.xrLabel60.StylePriority.UsePadding = false;
            this.xrLabel60.StylePriority.UseTextAlignment = false;
            this.xrLabel60.Text = "SL đã xuất";
            this.xrLabel60.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel24
            // 
            this.xrLabel24.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
            this.xrLabel24.BorderColor = System.Drawing.Color.Black;
            this.xrLabel24.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            this.xrLabel24.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrLabel24.CanGrow = false;
            this.xrLabel24.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.xrLabel24.ForeColor = System.Drawing.Color.Black;
            this.xrLabel24.LocationFloat = new DevExpress.Utils.PointFloat(150.5041F, 0.0001059638F);
            this.xrLabel24.Name = "xrLabel24";
            this.xrLabel24.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel24.SizeF = new System.Drawing.SizeF(117F, 45.62501F);
            this.xrLabel24.StylePriority.UseBackColor = false;
            this.xrLabel24.StylePriority.UseBorderColor = false;
            this.xrLabel24.StylePriority.UseBorderDashStyle = false;
            this.xrLabel24.StylePriority.UseBorders = false;
            this.xrLabel24.StylePriority.UseBorderWidth = false;
            this.xrLabel24.StylePriority.UseFont = false;
            this.xrLabel24.StylePriority.UseForeColor = false;
            this.xrLabel24.StylePriority.UsePadding = false;
            this.xrLabel24.StylePriority.UseTextAlignment = false;
            this.xrLabel24.Text = "Mã khách";
            this.xrLabel24.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel12
            // 
            this.xrLabel12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
            this.xrLabel12.BorderColor = System.Drawing.Color.Black;
            this.xrLabel12.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            this.xrLabel12.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrLabel12.CanGrow = false;
            this.xrLabel12.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.xrLabel12.ForeColor = System.Drawing.Color.Black;
            this.xrLabel12.LocationFloat = new DevExpress.Utils.PointFloat(677.1007F, 0F);
            this.xrLabel12.Multiline = true;
            this.xrLabel12.Name = "xrLabel12";
            this.xrLabel12.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel12.SizeF = new System.Drawing.SizeF(57F, 45.62501F);
            this.xrLabel12.StylePriority.UseBackColor = false;
            this.xrLabel12.StylePriority.UseBorderColor = false;
            this.xrLabel12.StylePriority.UseBorderDashStyle = false;
            this.xrLabel12.StylePriority.UseBorders = false;
            this.xrLabel12.StylePriority.UseBorderWidth = false;
            this.xrLabel12.StylePriority.UseFont = false;
            this.xrLabel12.StylePriority.UseForeColor = false;
            this.xrLabel12.StylePriority.UsePadding = false;
            this.xrLabel12.StylePriority.UseTextAlignment = false;
            this.xrLabel12.Text = "SL PO";
            this.xrLabel12.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel28
            // 
            this.xrLabel28.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
            this.xrLabel28.BorderColor = System.Drawing.Color.Black;
            this.xrLabel28.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            this.xrLabel28.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrLabel28.CanGrow = false;
            this.xrLabel28.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.xrLabel28.ForeColor = System.Drawing.Color.Black;
            this.xrLabel28.LocationFloat = new DevExpress.Utils.PointFloat(588.2609F, 0F);
            this.xrLabel28.Multiline = true;
            this.xrLabel28.Name = "xrLabel28";
            this.xrLabel28.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel28.SizeF = new System.Drawing.SizeF(88.83987F, 45.62501F);
            this.xrLabel28.StylePriority.UseBackColor = false;
            this.xrLabel28.StylePriority.UseBorderColor = false;
            this.xrLabel28.StylePriority.UseBorderDashStyle = false;
            this.xrLabel28.StylePriority.UseBorders = false;
            this.xrLabel28.StylePriority.UseBorderWidth = false;
            this.xrLabel28.StylePriority.UseFont = false;
            this.xrLabel28.StylePriority.UseForeColor = false;
            this.xrLabel28.StylePriority.UsePadding = false;
            this.xrLabel28.StylePriority.UseTextAlignment = false;
            this.xrLabel28.Text = "Đóng gói";
            this.xrLabel28.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel6
            // 
            this.xrLabel6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
            this.xrLabel6.BorderColor = System.Drawing.Color.Black;
            this.xrLabel6.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            this.xrLabel6.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrLabel6.CanGrow = false;
            this.xrLabel6.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.xrLabel6.ForeColor = System.Drawing.Color.Black;
            this.xrLabel6.LocationFloat = new DevExpress.Utils.PointFloat(267.5042F, 0F);
            this.xrLabel6.Multiline = true;
            this.xrLabel6.Name = "xrLabel6";
            this.xrLabel6.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel6.SizeF = new System.Drawing.SizeF(281.268F, 45.62501F);
            this.xrLabel6.StylePriority.UseBackColor = false;
            this.xrLabel6.StylePriority.UseBorderColor = false;
            this.xrLabel6.StylePriority.UseBorderDashStyle = false;
            this.xrLabel6.StylePriority.UseBorders = false;
            this.xrLabel6.StylePriority.UseBorderWidth = false;
            this.xrLabel6.StylePriority.UseFont = false;
            this.xrLabel6.StylePriority.UseForeColor = false;
            this.xrLabel6.StylePriority.UsePadding = false;
            this.xrLabel6.StylePriority.UseTextAlignment = false;
            this.xrLabel6.Text = "Mô tả";
            this.xrLabel6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel26
            // 
            this.xrLabel26.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
            this.xrLabel26.BorderColor = System.Drawing.Color.Black;
            this.xrLabel26.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            this.xrLabel26.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrLabel26.CanGrow = false;
            this.xrLabel26.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.xrLabel26.ForeColor = System.Drawing.Color.Black;
            this.xrLabel26.LocationFloat = new DevExpress.Utils.PointFloat(548.7722F, 0F);
            this.xrLabel26.Multiline = true;
            this.xrLabel26.Name = "xrLabel26";
            this.xrLabel26.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel26.SizeF = new System.Drawing.SizeF(39.48868F, 45.62501F);
            this.xrLabel26.StylePriority.UseBackColor = false;
            this.xrLabel26.StylePriority.UseBorderColor = false;
            this.xrLabel26.StylePriority.UseBorderDashStyle = false;
            this.xrLabel26.StylePriority.UseBorders = false;
            this.xrLabel26.StylePriority.UseBorderWidth = false;
            this.xrLabel26.StylePriority.UseFont = false;
            this.xrLabel26.StylePriority.UseForeColor = false;
            this.xrLabel26.StylePriority.UsePadding = false;
            this.xrLabel26.StylePriority.UseTextAlignment = false;
            this.xrLabel26.Text = "ĐVT";
            this.xrLabel26.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel25
            // 
            this.xrLabel25.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
            this.xrLabel25.BorderColor = System.Drawing.Color.Black;
            this.xrLabel25.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            this.xrLabel25.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrLabel25.CanGrow = false;
            this.xrLabel25.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.xrLabel25.ForeColor = System.Drawing.Color.Black;
            this.xrLabel25.LocationFloat = new DevExpress.Utils.PointFloat(33.50414F, 0F);
            this.xrLabel25.Multiline = true;
            this.xrLabel25.Name = "xrLabel25";
            this.xrLabel25.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel25.SizeF = new System.Drawing.SizeF(117F, 45.62501F);
            this.xrLabel25.StylePriority.UseBackColor = false;
            this.xrLabel25.StylePriority.UseBorderColor = false;
            this.xrLabel25.StylePriority.UseBorderDashStyle = false;
            this.xrLabel25.StylePriority.UseBorders = false;
            this.xrLabel25.StylePriority.UseBorderWidth = false;
            this.xrLabel25.StylePriority.UseFont = false;
            this.xrLabel25.StylePriority.UseForeColor = false;
            this.xrLabel25.StylePriority.UsePadding = false;
            this.xrLabel25.StylePriority.UseTextAlignment = false;
            this.xrLabel25.Text = "Mã số";
            this.xrLabel25.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel23
            // 
            this.xrLabel23.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
            this.xrLabel23.BorderColor = System.Drawing.Color.Black;
            this.xrLabel23.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            this.xrLabel23.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrLabel23.CanGrow = false;
            this.xrLabel23.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.xrLabel23.ForeColor = System.Drawing.Color.Black;
            this.xrLabel23.LocationFloat = new DevExpress.Utils.PointFloat(0F, 1.986821E-06F);
            this.xrLabel23.Name = "xrLabel23";
            this.xrLabel23.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel23.SizeF = new System.Drawing.SizeF(33.50414F, 45.62501F);
            this.xrLabel23.StylePriority.UseBackColor = false;
            this.xrLabel23.StylePriority.UseBorderColor = false;
            this.xrLabel23.StylePriority.UseBorderDashStyle = false;
            this.xrLabel23.StylePriority.UseBorders = false;
            this.xrLabel23.StylePriority.UseBorderWidth = false;
            this.xrLabel23.StylePriority.UseFont = false;
            this.xrLabel23.StylePriority.UseForeColor = false;
            this.xrLabel23.StylePriority.UsePadding = false;
            this.xrLabel23.StylePriority.UseTextAlignment = false;
            this.xrLabel23.Text = "STT";
            this.xrLabel23.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel45
            // 
            this.xrLabel45.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            this.xrLabel45.LocationFloat = new DevExpress.Utils.PointFloat(0F, 50F);
            this.xrLabel45.Multiline = true;
            this.xrLabel45.Name = "xrLabel45";
            this.xrLabel45.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel45.SizeF = new System.Drawing.SizeF(233F, 25F);
            this.xrLabel45.StylePriority.UseFont = false;
            this.xrLabel45.StylePriority.UseTextAlignment = false;
            this.xrLabel45.Text = "Người lập phiếu";
            this.xrLabel45.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel15
            // 
            this.xrLabel15.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.xrLabel15.LocationFloat = new DevExpress.Utils.PointFloat(0F, 75F);
            this.xrLabel15.Multiline = true;
            this.xrLabel15.Name = "xrLabel15";
            this.xrLabel15.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel15.SizeF = new System.Drawing.SizeF(233F, 25F);
            this.xrLabel15.StylePriority.UseFont = false;
            this.xrLabel15.StylePriority.UseTextAlignment = false;
            this.xrLabel15.Text = "Ký và ghi rõ họ tên";
            this.xrLabel15.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // ReportFooter
            // 
            this.ReportFooter.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel16,
            this.xrLabel14,
            this.xrLabel13,
            this.xrLabel11,
            this.xrLabel10,
            this.xrLabel8,
            this.xrLabel5,
            this.xrLabel3,
            this.xrTable3,
            this.xrLabel15,
            this.xrLabel45});
            this.ReportFooter.HeightF = 261.0954F;
            this.ReportFooter.KeepTogether = true;
            this.ReportFooter.Name = "ReportFooter";
            // 
            // xrLabel16
            // 
            this.xrLabel16.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.xrLabel16.LocationFloat = new DevExpress.Utils.PointFloat(936F, 75F);
            this.xrLabel16.Multiline = true;
            this.xrLabel16.Name = "xrLabel16";
            this.xrLabel16.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel16.SizeF = new System.Drawing.SizeF(233F, 25F);
            this.xrLabel16.StylePriority.UseFont = false;
            this.xrLabel16.StylePriority.UseTextAlignment = false;
            this.xrLabel16.Text = "Ký và ghi rõ họ tên";
            this.xrLabel16.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel14
            // 
            this.xrLabel14.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.xrLabel14.LocationFloat = new DevExpress.Utils.PointFloat(703F, 75F);
            this.xrLabel14.Multiline = true;
            this.xrLabel14.Name = "xrLabel14";
            this.xrLabel14.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel14.SizeF = new System.Drawing.SizeF(233F, 25F);
            this.xrLabel14.StylePriority.UseFont = false;
            this.xrLabel14.StylePriority.UseTextAlignment = false;
            this.xrLabel14.Text = "Ký và ghi rõ họ tên";
            this.xrLabel14.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel13
            // 
            this.xrLabel13.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.xrLabel13.LocationFloat = new DevExpress.Utils.PointFloat(470F, 74.99997F);
            this.xrLabel13.Multiline = true;
            this.xrLabel13.Name = "xrLabel13";
            this.xrLabel13.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel13.SizeF = new System.Drawing.SizeF(233F, 25F);
            this.xrLabel13.StylePriority.UseFont = false;
            this.xrLabel13.StylePriority.UseTextAlignment = false;
            this.xrLabel13.Text = "Ký và ghi rõ họ tên";
            this.xrLabel13.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel11
            // 
            this.xrLabel11.Font = new System.Drawing.Font("Times New Roman", 9F);
            this.xrLabel11.LocationFloat = new DevExpress.Utils.PointFloat(237F, 75F);
            this.xrLabel11.Multiline = true;
            this.xrLabel11.Name = "xrLabel11";
            this.xrLabel11.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel11.SizeF = new System.Drawing.SizeF(233F, 25F);
            this.xrLabel11.StylePriority.UseFont = false;
            this.xrLabel11.StylePriority.UseTextAlignment = false;
            this.xrLabel11.Text = "Ký và ghi rõ họ tên";
            this.xrLabel11.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel10
            // 
            this.xrLabel10.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            this.xrLabel10.LocationFloat = new DevExpress.Utils.PointFloat(936F, 49.99999F);
            this.xrLabel10.Multiline = true;
            this.xrLabel10.Name = "xrLabel10";
            this.xrLabel10.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel10.SizeF = new System.Drawing.SizeF(233F, 25F);
            this.xrLabel10.StylePriority.UseFont = false;
            this.xrLabel10.StylePriority.UseTextAlignment = false;
            this.xrLabel10.Text = "Nhà cung ứng";
            this.xrLabel10.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel8
            // 
            this.xrLabel8.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            this.xrLabel8.LocationFloat = new DevExpress.Utils.PointFloat(703F, 49.99999F);
            this.xrLabel8.Multiline = true;
            this.xrLabel8.Name = "xrLabel8";
            this.xrLabel8.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel8.SizeF = new System.Drawing.SizeF(233F, 25F);
            this.xrLabel8.StylePriority.UseFont = false;
            this.xrLabel8.StylePriority.UseTextAlignment = false;
            this.xrLabel8.Text = "KCS";
            this.xrLabel8.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel5
            // 
            this.xrLabel5.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            this.xrLabel5.LocationFloat = new DevExpress.Utils.PointFloat(470F, 49.99999F);
            this.xrLabel5.Multiline = true;
            this.xrLabel5.Name = "xrLabel5";
            this.xrLabel5.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel5.SizeF = new System.Drawing.SizeF(233F, 25F);
            this.xrLabel5.StylePriority.UseFont = false;
            this.xrLabel5.StylePriority.UseTextAlignment = false;
            this.xrLabel5.Text = "Thủ kho";
            this.xrLabel5.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel3
            // 
            this.xrLabel3.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold);
            this.xrLabel3.LocationFloat = new DevExpress.Utils.PointFloat(237F, 49.99999F);
            this.xrLabel3.Multiline = true;
            this.xrLabel3.Name = "xrLabel3";
            this.xrLabel3.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.xrLabel3.SizeF = new System.Drawing.SizeF(233F, 25F);
            this.xrLabel3.StylePriority.UseFont = false;
            this.xrLabel3.StylePriority.UseTextAlignment = false;
            this.xrLabel3.Text = "Người lên conts";
            this.xrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrTable3
            // 
            this.xrTable3.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.xrTable3.Name = "xrTable3";
            this.xrTable3.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow3,
            this.xrTableRow4});
            this.xrTable3.SizeF = new System.Drawing.SizeF(1169F, 50F);
            // 
            // xrTableRow3
            // 
            this.xrTableRow3.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell25,
            this.hdlh});
            this.xrTableRow3.Name = "xrTableRow3";
            this.xrTableRow3.Weight = 1D;
            // 
            // xrTableCell25
            // 
            this.xrTableCell25.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.xrTableCell25.Multiline = true;
            this.xrTableCell25.Name = "xrTableCell25";
            this.xrTableCell25.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 5, 5, 100F);
            this.xrTableCell25.StylePriority.UseFont = false;
            this.xrTableCell25.StylePriority.UsePadding = false;
            this.xrTableCell25.StylePriority.UseTextAlignment = false;
            this.xrTableCell25.Text = "HDLH làm hàng:";
            this.xrTableCell25.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            this.xrTableCell25.Weight = 0.32131589779401792D;
            // 
            // hdlh
            // 
            this.hdlh.CanShrink = true;
            this.hdlh.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "hdlh")});
            this.hdlh.Font = new System.Drawing.Font("Times New Roman", 11.75F);
            this.hdlh.Multiline = true;
            this.hdlh.Name = "hdlh";
            this.hdlh.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.hdlh.StylePriority.UseFont = false;
            this.hdlh.StylePriority.UsePadding = false;
            this.hdlh.StylePriority.UseTextAlignment = false;
            this.hdlh.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            this.hdlh.Weight = 2.7019599642749479D;
            // 
            // xrTableRow4
            // 
            this.xrTableRow4.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell26,
            this.hdlhchung});
            this.xrTableRow4.Name = "xrTableRow4";
            this.xrTableRow4.Weight = 1D;
            // 
            // xrTableCell26
            // 
            this.xrTableCell26.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            this.xrTableCell26.Name = "xrTableCell26";
            this.xrTableCell26.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 5, 5, 100F);
            this.xrTableCell26.StylePriority.UseFont = false;
            this.xrTableCell26.StylePriority.UsePadding = false;
            this.xrTableCell26.StylePriority.UseTextAlignment = false;
            this.xrTableCell26.Text = "HDLH Cơ bản:";
            this.xrTableCell26.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            this.xrTableCell26.Weight = 0.32131593725640345D;
            // 
            // hdlhchung
            // 
            this.hdlhchung.CanShrink = true;
            this.hdlhchung.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "hdlhchung")});
            this.hdlhchung.Font = new System.Drawing.Font("Times New Roman", 11.75F);
            this.hdlhchung.Multiline = true;
            this.hdlhchung.Name = "hdlhchung";
            this.hdlhchung.Padding = new DevExpress.XtraPrinting.PaddingInfo(4, 4, 4, 4, 100F);
            this.hdlhchung.StylePriority.UseFont = false;
            this.hdlhchung.StylePriority.UsePadding = false;
            this.hdlhchung.StylePriority.UseTextAlignment = false;
            this.hdlhchung.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            this.hdlhchung.Weight = 2.7019599248125621D;
            // 
            // rptPhieuXuatKho
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin,
            this.ReportHeader,
            this.ReportFooter,
            this.PageHeader});
            this.Landscape = true;
            this.Margins = new System.Drawing.Printing.Margins(0, 0, 2, 0);
            this.PageHeight = 827;
            this.PageWidth = 1169;
            this.PaperKind = System.Drawing.Printing.PaperKind.A4;
            this.Version = "19.1";
            ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

    }

    #endregion
	*/
}




