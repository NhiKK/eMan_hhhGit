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

public partial class PrintControllers_MD_00_MuaHangBS_donMuaHangHoa : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        EntityContext db = new EntityContext();
        donMuaHang report = new donMuaHang();
        String sql = this.CreateSql();
        this.viewReport(report, sql);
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
        string c_donmuahang_id = context.Request.QueryString["id"];
        string thanhtoan = context.Request.QueryString["thanhtoan"];
        if (thanhtoan == "tt")
            thanhtoan = "Trả trước khi nhận được hàng";
        else if (thanhtoan == "tk")
            thanhtoan = "Trả khi nhận được hàng";
        else if (thanhtoan == "ts")
            thanhtoan = "Trả sau";

        /*string sql = string.Format(@"
		select getdate() as ngay 
		, (case when  SUBSTRING(sp.ma_sanpham,10,1) != 'F' then SUBSTRING(sp.ma_sanpham,0,9) + '.jpg' else SUBSTRING(sp.ma_sanpham,0,12) + '.jpg' end) as pic
		, dtkd.ten_dtkd as doitac, dtkd.tel as dienthoai, dtkd.fax as fax, dtkd.daidien as daidien, dmh.mota as kiemtra, khmvt.ten_kehoach as khmvt
		, sp.ma_sanpham as ma, sp.mota_tiengviet as ten, dvt.ten_dvt as dvt
		, dbo.autoround(round(cdmh.sl_dadat , 2, 1), '.', ',') as SL, cdmh.dongiamua as dongia,cdmh.thanhtien as thanhtien
		, N'Số : ' + dmh.sochungtu as so, dmh.chu_tong_tatca as tienchu, dmh.donhang_thamchieu as dcht
		, dmh.ngaygiaohang as thoigian, dmh.diadiem_giaohang as diadiem
		, thue.ten_thue_sanpham as vat, (cdmh.thanhtien * thue.giatri) / 100 as tien_thue,  dmh.tong_tatca as tong_tien_hang
		, dt.ma_iso as dongtien, cdmh.mota as mota
		 from c_donmuahang dmh
		 left join c_kehoachmuavt khmvt on dmh.sctkehoach = khmvt.sochungtu
		 left join c_donmuahang_cdmh cdmh on cdmh.c_donmuahang_id = dmh.c_donmuahang_id
		 left join  c_kehoachdathang_dhncc dhncc on dhncc.c_kehoachdathang_dhncc_id = dmh.c_kehoachdathang_dhncc_id
		 left join md_sanpham sp on sp.md_sanpham_id = cdmh.md_sanpham_id
		 left join md_donvitinhsanpham dvt on dvt.md_donvitinhsanpham_id = sp.md_donvitinhsanpham_id
		 left join md_doitackinhdoanh dtkd on dtkd.md_doitackinhdoanh_id = dmh.md_doitackinhdoanh_id
		 left join md_dongtien dt on dt.md_dongtien_id = dmh.md_dongtien_id
		 left join c_danhsachdathang dsdh on dsdh.sochungtu = dmh.sctdathang
		 left join md_thue_sanpham thue on cdmh.thue = thue.md_thue_sanpham_id
		 where dmh.c_donmuahang_id = '{0}'
		 order by sp.ma_sanpham asc
		", c_donmuahang_id);*/

        string sql = string.Format(@"
		select getdate() as ngay
		, dtkd.ten_dtkd as doitac, dtkd.tel as dienthoai, dtkd.fax as fax, dtkd.daidien as nguoilienhe
		, sp.ma_sanpham as ma, sp.mota_tiengviet as ten, cdmh.mota as quycach , dvt.ten_dvt as dvt
		, cdmh.sl_dadat as SL, cdmh.dongiamua as dongia,cdmh.thanhtien as thanhtien
		, N'Số : ' + dmh.sochungtu as so, FORMAT (dmh.ngaydonhang, 'dd/MM/yyyy') as ngaytao, dmh.donhang_thamchieu as dcht, khmvt.ten_kehoach as khmvt
		, dmh.ngaygiaohang as thoigian, dmh.diadiem_giaohang as diadiem
		--, N'Kho Cty TNHH Vinh Gia - KCN Bắc Chu Lai - Tam Hiệp - Núi Thành - Quảng Nam' as diadiem_cuoi
		, N'Kho Cty TNHH  Hoàng Huy Hưng - Khu công nghiệp Bắc Chu Lai - Xã Núi Thành - Thành phố Đà Nẵng' as diadiem_cuoi
		--, thue.ten_thue_sanpham as vat
		, isnull((select sum(dh_thu.tong_tien_thue) from c_donmuahang_thue dh_thu (nolock) where dh_thu.c_donmuahang_id = dmh.c_donmuahang_id),0) as tong_thue,  dmh.tong_tatca as tong_tien_hang
		, CONVERT(nvarchar(5), isnull(thue.giatri, 0)) + '%' as vat
		, ((isnull(thue.giatri, 0)/100) * isnull(cdmh.dongiamua, 0)) * cdmh.sl_dadat as thue_dh
		, (select sum(dh_thu.tong_tien_thue) from c_donmuahang_thue dh_thu (nolock) where dh_thu.c_donmuahang_id = dmh.c_donmuahang_id) as tong_thue,  dmh.tong_tatca as tong_tien_hang
	, dt.ma_iso as dongtien, dmh.chu_tong_tatca as tienchu, N'{1}' as thanhtoan
		from c_donmuahang dmh with (nolock)
		left join c_kehoachmuavt khmvt with (nolock) on dmh.sctkehoach = khmvt.sochungtu
		left join c_donmuahang_cdmh cdmh with (nolock) on cdmh.c_donmuahang_id = dmh.c_donmuahang_id
		left join md_sanpham sp with (nolock) on sp.md_sanpham_id = cdmh.md_sanpham_id
		left join md_donvitinhsanpham dvt with (nolock) on dvt.md_donvitinhsanpham_id = sp.md_donvitinhsanpham_id
		left join md_doitackinhdoanh dtkd with (nolock) on dtkd.md_doitackinhdoanh_id = dmh.md_doitackinhdoanh_id
		left join md_dongtien dt with (nolock) on dt.md_dongtien_id = dmh.md_dongtien_id
		left join c_danhsachdathang dsdh with (nolock) on dsdh.sochungtu = dmh.sctdathang
		left join md_thue_sanpham thue with (nolock) on cdmh.thue = thue.md_thue_sanpham_id
		where dmh.c_donmuahang_id = '{0}'
		order by sp.ma_sanpham asc
		", c_donmuahang_id, thanhtoan);
        return sql;
    }
}

/// <summary>
/// Summary description for donMuaHang
/// </summary>

public class donMuaHang : DevExpress.XtraReports.UI.XtraReport
{
    private DevExpress.XtraReports.UI.DetailBand Detail;
    private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
    private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
    private ReportHeaderBand ReportHeader;
    private ReportFooterBand ReportFooter;
    private XRLabel xrLabel2;
    private XRLabel xrLabel7;
    private XRLabel xrLabel9;
    private PageHeaderBand PageHeader;
    private XRLabel xrLabel10;
    private XRLabel dienthoai;
    private XRLabel doitac;
    private XRLabel xrLabel19;
    private XRTable xrTable2;
    private XRTableRow xrTableRow2;
    private XRTableCell xrTableCell7;
    private XRTableCell xrTableCell4;
    private XRTableCell tong_sl;
    private XRTableCell tong_tien;
    private XRLabel xrLabel34;
    private XRLabel xrLabel35;
    private XRLabel diadiem;
    private XRLabel thoigian;
    private XRLabel xrLabel30;
    private XRLabel xrLabel45;
    private XRLabel xrLabel48;
    private XRLabel xrLabel13;
    private XRLabel xrLabel15;
    private XRLabel xrLabel17;
    private XRLabel xrLabel18;
    private XRLabel xrLabel20;
    private XRTable xrTable1;
    private XRTableRow xrTableRow1;
    private XRTableCell tt;
    private XRTableCell ma;
    private XRTableCell ten;
    private XRTableCell dvt;
    private XRTableCell SL;
    private XRTableCell dongia;
    private XRTableCell thanhtien;
    private XRLabel tong_tien_hang;
    private XRLabel xrLabel22;
    private XRLabel xrLabel4;
    private XRLabel so;
    private XRLabel xrLabel3;
    private XRLabel ngay;
    private XRLabel xrLabel1;
    private XRLabel nguoilienhe;
    private XRLabel xrLabel14;
    private XRLabel xrLabel16;
    private XRLabel xrLabel29;
    private XRLabel fax;
    private XRTableCell quycach;
    private XRTableCell xrTableCell1;
    private XRTableCell xrTableCell2;
    private XRLabel xrLabel5;
    private XRLabel xrLabel8;
    private XRLabel tienchu;
    private XRLabel diadiem_cuoi;
    private XRLabel xrLabel32;
    private XRLabel xrLabel31;
    private XRLabel xrLabel21;
    private XRLabel xrLabel33;
    private XRTable xrTable3;
    private XRTableRow xrTableRow3;
    private XRTableCell xrTableCell3;
    private XRTableCell xrTableCell5;
    private XRTableCell xrTableCell6;
    private XRTableCell xrTableCell8;
    private XRTableCell xrTableCell9;
    private XRTableCell xrTableCell10;
    private XRTableCell xrTableCell11;
    private XRTableCell xrTableCell12;
    private XRTableCell tienvat;
    private XRTableCell T;
    private XRTableCell vat;
    private XRTableCell xrTableCell13;
    private XRTableCell xrTableCell14;
    private XRTableCell tong_thue;
    private XRPictureBox logo;

    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    public donMuaHang()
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
        this.xrTable1 = new DevExpress.XtraReports.UI.XRTable();
        this.xrTableRow1 = new DevExpress.XtraReports.UI.XRTableRow();
        this.tt = new DevExpress.XtraReports.UI.XRTableCell();
        this.ma = new DevExpress.XtraReports.UI.XRTableCell();
        this.ten = new DevExpress.XtraReports.UI.XRTableCell();
        this.quycach = new DevExpress.XtraReports.UI.XRTableCell();
        this.dvt = new DevExpress.XtraReports.UI.XRTableCell();
        this.SL = new DevExpress.XtraReports.UI.XRTableCell();
        this.dongia = new DevExpress.XtraReports.UI.XRTableCell();
        this.thanhtien = new DevExpress.XtraReports.UI.XRTableCell();
        this.vat = new DevExpress.XtraReports.UI.XRTableCell();
        this.tienvat = new DevExpress.XtraReports.UI.XRTableCell();
        this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
        this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
        this.ReportHeader = new DevExpress.XtraReports.UI.ReportHeaderBand();
        this.xrLabel16 = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel29 = new DevExpress.XtraReports.UI.XRLabel();
        this.logo = new DevExpress.XtraReports.UI.XRPictureBox();
        this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
        this.nguoilienhe = new DevExpress.XtraReports.UI.XRLabel();
        this.so = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel3 = new DevExpress.XtraReports.UI.XRLabel();
        this.ngay = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel17 = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel18 = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel20 = new DevExpress.XtraReports.UI.XRLabel();
        this.doitac = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel19 = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel14 = new DevExpress.XtraReports.UI.XRLabel();
        this.fax = new DevExpress.XtraReports.UI.XRLabel();
        this.dienthoai = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel10 = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel9 = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel7 = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel2 = new DevExpress.XtraReports.UI.XRLabel();
        this.ReportFooter = new DevExpress.XtraReports.UI.ReportFooterBand();
        this.xrLabel35 = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel33 = new DevExpress.XtraReports.UI.XRLabel();
        this.diadiem_cuoi = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel32 = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel31 = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel21 = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel8 = new DevExpress.XtraReports.UI.XRLabel();
        this.tienchu = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel5 = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel22 = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel4 = new DevExpress.XtraReports.UI.XRLabel();
        this.tong_tien_hang = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel13 = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel15 = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel45 = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel48 = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel34 = new DevExpress.XtraReports.UI.XRLabel();
        this.diadiem = new DevExpress.XtraReports.UI.XRLabel();
        this.thoigian = new DevExpress.XtraReports.UI.XRLabel();
        this.xrLabel30 = new DevExpress.XtraReports.UI.XRLabel();
        this.xrTable2 = new DevExpress.XtraReports.UI.XRTable();
        this.xrTableRow2 = new DevExpress.XtraReports.UI.XRTableRow();
        this.xrTableCell7 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell1 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell4 = new DevExpress.XtraReports.UI.XRTableCell();
        this.tong_sl = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell2 = new DevExpress.XtraReports.UI.XRTableCell();
        this.tong_tien = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell14 = new DevExpress.XtraReports.UI.XRTableCell();
        this.tong_thue = new DevExpress.XtraReports.UI.XRTableCell();
        this.PageHeader = new DevExpress.XtraReports.UI.PageHeaderBand();
        this.xrTable3 = new DevExpress.XtraReports.UI.XRTable();
        this.xrTableRow3 = new DevExpress.XtraReports.UI.XRTableRow();
        this.xrTableCell3 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell5 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell6 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell8 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell9 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell10 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell11 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell12 = new DevExpress.XtraReports.UI.XRTableCell();
        this.xrTableCell13 = new DevExpress.XtraReports.UI.XRTableCell();
        this.T = new DevExpress.XtraReports.UI.XRTableCell();
        ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.xrTable2)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.xrTable3)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
        // 
        // Detail
        // 
        this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTable1});
        this.Detail.HeightF = 50F;
        this.Detail.Name = "Detail";
        this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
        this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
        // 
        // xrTable1
        // 
        this.xrTable1.Font = new System.Drawing.Font("Arial", 10F);
        this.xrTable1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
        this.xrTable1.Name = "xrTable1";
        this.xrTable1.Padding = new DevExpress.XtraPrinting.PaddingInfo(3, 3, 3, 3, 100F);
        this.xrTable1.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow1});
        this.xrTable1.SizeF = new System.Drawing.SizeF(1115F, 50F);
        this.xrTable1.StylePriority.UseFont = false;
        this.xrTable1.StylePriority.UsePadding = false;
        // 
        // xrTableRow1
        // 
        this.xrTableRow1.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.tt,
            this.ma,
            this.ten,
            this.quycach,
            this.dvt,
            this.SL,
            this.dongia,
            this.thanhtien,
            this.vat,
            this.tienvat});
        this.xrTableRow1.Name = "xrTableRow1";
        this.xrTableRow1.Weight = 1D;
        // 
        // tt
        // 
        this.tt.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.tt.Name = "tt";
        this.tt.StylePriority.UseBorders = false;
        this.tt.StylePriority.UseTextAlignment = false;
        xrSummary1.Func = DevExpress.XtraReports.UI.SummaryFunc.RecordNumber;
        xrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
        this.tt.Summary = xrSummary1;
        this.tt.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
        this.tt.Weight = 0.158568111586023D;
        // 
        // ma
        // 
        this.ma.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.ma.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ma")});
        this.ma.Name = "ma";
        this.ma.StylePriority.UseBorders = false;
        this.ma.StylePriority.UseTextAlignment = false;
        this.ma.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        this.ma.Weight = 0.46760504996202917D;
        // 
        // ten
        // 
        this.ten.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.ten.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ten")});
        this.ten.Multiline = true;
        this.ten.Name = "ten";
        this.ten.StylePriority.UseBorders = false;
        this.ten.StylePriority.UseTextAlignment = false;
        this.ten.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        this.ten.Weight = 1.2143797786263062D;
        // 
        // quycach
        // 
        this.quycach.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.quycach.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "quycach")});
        this.quycach.Multiline = true;
        this.quycach.Name = "quycach";
        this.quycach.StylePriority.UseBorders = false;
        this.quycach.StylePriority.UseTextAlignment = false;
        this.quycach.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        this.quycach.Weight = 0.9690546395543842D;
        // 
        // dvt
        // 
        this.dvt.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.dvt.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "dvt")});
        this.dvt.Name = "dvt";
        this.dvt.StylePriority.UseBorders = false;
        this.dvt.StylePriority.UseTextAlignment = false;
        this.dvt.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
        this.dvt.Weight = 0.27665098805426919D;
        // 
        // SL
        // 
        this.SL.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.SL.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "sl", "{0:#,#0.00}")});
        this.SL.Name = "SL";
        this.SL.StylePriority.UseBorders = false;
        this.SL.StylePriority.UseTextAlignment = false;
        this.SL.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        this.SL.Weight = 0.36668181084337981D;
        // 
        // dongia
        // 
        this.dongia.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.dongia.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "dongia", "{0:#,#0.00}")});
        this.dongia.Name = "dongia";
        this.dongia.StylePriority.UseBorders = false;
        this.dongia.StylePriority.UseTextAlignment = false;
        this.dongia.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        this.dongia.Weight = 0.66487492890014366D;
        // 
        // thanhtien
        // 
        this.thanhtien.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.thanhtien.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "thanhtien", "{0:#,#0.00}")});
        this.thanhtien.Name = "thanhtien";
        this.thanhtien.StylePriority.UseBorders = false;
        this.thanhtien.StylePriority.UseTextAlignment = false;
        this.thanhtien.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        this.thanhtien.Weight = 0.7555611604343947D;
        // 
        // vat
        // 
        this.vat.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.vat.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "vat", "{0:#,#0.00}")});
        this.vat.Multiline = true;
        this.vat.Name = "vat";
        this.vat.StylePriority.UseBorders = false;
        this.vat.StylePriority.UseTextAlignment = false;
        this.vat.Text = "vat";
        this.vat.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        this.vat.Weight = 0.31327058806118119D;
        // 
        // tienvat
        // 
        this.tienvat.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.tienvat.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "thue_dh", "{0:#,#0.00}")});
        this.tienvat.Multiline = true;
        this.tienvat.Name = "tienvat";
        this.tienvat.StylePriority.UseBorders = false;
        this.tienvat.StylePriority.UseTextAlignment = false;
        this.tienvat.Text = "tienvat";
        this.tienvat.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        this.tienvat.Weight = 0.66103327820385238D;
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
        this.BottomMargin.HeightF = 2F;
        this.BottomMargin.Name = "BottomMargin";
        this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
        this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
        // 
        // ReportHeader
        // 
        this.ReportHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel16,
            this.xrLabel29,
            this.logo,
            this.xrLabel1,
            this.nguoilienhe,
            this.so,
            this.xrLabel3,
            this.ngay,
            this.xrLabel17,
            this.xrLabel18,
            this.xrLabel20,
            this.doitac,
            this.xrLabel19,
            this.xrLabel14,
            this.fax,
            this.dienthoai,
            this.xrLabel10,
            this.xrLabel9,
            this.xrLabel7,
            this.xrLabel2});
        this.ReportHeader.HeightF = 237.9146F;
        this.ReportHeader.Name = "ReportHeader";
        // 
        // xrLabel16
        // 
        this.xrLabel16.Font = new System.Drawing.Font("Arial", 10F);
        this.xrLabel16.LocationFloat = new DevExpress.Utils.PointFloat(826.3315F, 166.7083F);
        this.xrLabel16.Name = "xrLabel16";
        this.xrLabel16.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel16.SizeF = new System.Drawing.SizeF(127.5136F, 20.99995F);
        this.xrLabel16.StylePriority.UseFont = false;
        this.xrLabel16.StylePriority.UseTextAlignment = false;
        this.xrLabel16.Text = "Ngày tạo đơn hàng:";
        this.xrLabel16.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // xrLabel29
        // 
        this.xrLabel29.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ngaytao")});
        this.xrLabel29.Font = new System.Drawing.Font("Arial", 10F);
        this.xrLabel29.LocationFloat = new DevExpress.Utils.PointFloat(953.8451F, 166.7083F);
        this.xrLabel29.Name = "xrLabel29";
        this.xrLabel29.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel29.SizeF = new System.Drawing.SizeF(157.1545F, 20.99997F);
        this.xrLabel29.StylePriority.UseFont = false;
        this.xrLabel29.StylePriority.UseTextAlignment = false;
        this.xrLabel29.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // logo
        // 
        this.logo.Borders = DevExpress.XtraPrinting.BorderSide.None;
        this.logo.ImageUrl = "~\\upload\\logo_hhh.png";
        this.logo.LocationFloat = new DevExpress.Utils.PointFloat(45.58011F, 0F);
        this.logo.Name = "logo";
        this.logo.SizeF = new System.Drawing.SizeF(125.0175F, 125.0175F);
        this.logo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.AutoSize;
        this.logo.StylePriority.UseBorders = false;
        // 
        // xrLabel1
        // 
        this.xrLabel1.Font = new System.Drawing.Font("Arial", 10F);
        this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(603.2502F, 187.7082F);
        this.xrLabel1.Name = "xrLabel1";
        this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel1.SizeF = new System.Drawing.SizeF(96.92078F, 22.99998F);
        this.xrLabel1.StylePriority.UseFont = false;
        this.xrLabel1.StylePriority.UseTextAlignment = false;
        this.xrLabel1.Text = "Người liên hệ:";
        this.xrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // nguoilienhe
        // 
        this.nguoilienhe.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "nguoilienhe")});
        this.nguoilienhe.Font = new System.Drawing.Font("Arial", 10F);
        this.nguoilienhe.LocationFloat = new DevExpress.Utils.PointFloat(700.171F, 187.7082F);
        this.nguoilienhe.Name = "nguoilienhe";
        this.nguoilienhe.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.nguoilienhe.SizeF = new System.Drawing.SizeF(414.8281F, 22.99997F);
        this.nguoilienhe.StylePriority.UseFont = false;
        this.nguoilienhe.StylePriority.UseTextAlignment = false;
        this.nguoilienhe.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // so
        // 
        this.so.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "so")});
        this.so.Font = new System.Drawing.Font("Arial", 10F);
        this.so.LocationFloat = new DevExpress.Utils.PointFloat(301.7301F, 141.7083F);
        this.so.Name = "so";
        this.so.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.so.SizeF = new System.Drawing.SizeF(509.5381F, 20.99997F);
        this.so.StylePriority.UseFont = false;
        this.so.StylePriority.UseTextAlignment = false;
        this.so.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
        // 
        // xrLabel3
        // 
        this.xrLabel3.Font = new System.Drawing.Font("Arial", 10F);
        this.xrLabel3.LocationFloat = new DevExpress.Utils.PointFloat(826.3315F, 141.7083F);
        this.xrLabel3.Name = "xrLabel3";
        this.xrLabel3.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel3.SizeF = new System.Drawing.SizeF(123.6379F, 20.99995F);
        this.xrLabel3.StylePriority.UseFont = false;
        this.xrLabel3.StylePriority.UseTextAlignment = false;
        this.xrLabel3.Text = "Ngày in:";
        this.xrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // ngay
        // 
        this.ngay.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ngay", "{0:dd/MM/yyyy}")});
        this.ngay.Font = new System.Drawing.Font("Arial", 10F);
        this.ngay.LocationFloat = new DevExpress.Utils.PointFloat(949.9694F, 141.7083F);
        this.ngay.Name = "ngay";
        this.ngay.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.ngay.SizeF = new System.Drawing.SizeF(162.1548F, 20.99997F);
        this.ngay.StylePriority.UseFont = false;
        this.ngay.StylePriority.UseTextAlignment = false;
        this.ngay.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // xrLabel17
        // 
        this.xrLabel17.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
        this.xrLabel17.ForeColor = System.Drawing.Color.Black;
        this.xrLabel17.LocationFloat = new DevExpress.Utils.PointFloat(170.5976F, 0F);
        this.xrLabel17.Multiline = true;
        this.xrLabel17.Name = "xrLabel17";
        this.xrLabel17.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel17.SizeF = new System.Drawing.SizeF(798.7069F, 38.54167F);
        this.xrLabel17.StylePriority.UseFont = false;
        this.xrLabel17.StylePriority.UseForeColor = false;
        this.xrLabel17.StylePriority.UseTextAlignment = false;
        this.xrLabel17.Text = "HOANG HUY HUNG COMPANY LIMITED";
        this.xrLabel17.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
        // 
        // xrLabel18
        // 
        this.xrLabel18.Font = new System.Drawing.Font("Arial", 11F);
        this.xrLabel18.ForeColor = System.Drawing.Color.Black;
        this.xrLabel18.LocationFloat = new DevExpress.Utils.PointFloat(170.5976F, 38.54168F);
        this.xrLabel18.Multiline = true;
        this.xrLabel18.Name = "xrLabel18";
        this.xrLabel18.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel18.SizeF = new System.Drawing.SizeF(798.7069F, 45.19783F);
        this.xrLabel18.StylePriority.UseFont = false;
        this.xrLabel18.StylePriority.UseForeColor = false;
        this.xrLabel18.StylePriority.UseTextAlignment = false;
        this.xrLabel18.Text = "Tam Hiep 2 Urban residential area,  Nui Thanh Commune, Danang City" +
", Viet Nam\r\nTel.: (84-235) 3567393   Fax:  (84-235) 3567494  Email: vinhg" +
"iachulai@yahoo.com\r\n";
        this.xrLabel18.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
        // 
        // xrLabel20
        // 
        this.xrLabel20.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
        this.xrLabel20.LocationFloat = new DevExpress.Utils.PointFloat(170.5976F, 83.73952F);
        this.xrLabel20.Multiline = true;
        this.xrLabel20.Name = "xrLabel20";
        this.xrLabel20.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel20.SizeF = new System.Drawing.SizeF(798.7069F, 19.42712F);
        this.xrLabel20.StylePriority.UseFont = false;
        this.xrLabel20.StylePriority.UseTextAlignment = false;
        this.xrLabel20.Text = "_______________________________________________________________________________";
        this.xrLabel20.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
        // 
        // doitac
        // 
        this.doitac.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "doitac")});
        this.doitac.Font = new System.Drawing.Font("Arial", 10F);
        this.doitac.LocationFloat = new DevExpress.Utils.PointFloat(82.13842F, 162.7083F);
        this.doitac.Name = "doitac";
        this.doitac.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.doitac.SizeF = new System.Drawing.SizeF(361.3741F, 25F);
        this.doitac.StylePriority.UseFont = false;
        this.doitac.StylePriority.UseTextAlignment = false;
        this.doitac.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // xrLabel19
        // 
        this.xrLabel19.Font = new System.Drawing.Font("Arial", 10F);
        this.xrLabel19.LocationFloat = new DevExpress.Utils.PointFloat(1.403281F, 162.7083F);
        this.xrLabel19.Name = "xrLabel19";
        this.xrLabel19.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel19.SizeF = new System.Drawing.SizeF(80.13838F, 25F);
        this.xrLabel19.StylePriority.UseFont = false;
        this.xrLabel19.StylePriority.UseTextAlignment = false;
        this.xrLabel19.Text = "Kính gửi:";
        this.xrLabel19.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // xrLabel14
        // 
        this.xrLabel14.Font = new System.Drawing.Font("Arial", 10F);
        this.xrLabel14.LocationFloat = new DevExpress.Utils.PointFloat(301.7301F, 187.7082F);
        this.xrLabel14.Name = "xrLabel14";
        this.xrLabel14.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel14.SizeF = new System.Drawing.SizeF(40.58267F, 22.99997F);
        this.xrLabel14.StylePriority.UseFont = false;
        this.xrLabel14.StylePriority.UseTextAlignment = false;
        this.xrLabel14.Text = "Fax:";
        this.xrLabel14.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // fax
        // 
        this.fax.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "fax")});
        this.fax.Font = new System.Drawing.Font("Arial", 10F);
        this.fax.LocationFloat = new DevExpress.Utils.PointFloat(342.3136F, 187.7082F);
        this.fax.Name = "fax";
        this.fax.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.fax.SizeF = new System.Drawing.SizeF(260.9366F, 22.99997F);
        this.fax.StylePriority.UseFont = false;
        this.fax.StylePriority.UseTextAlignment = false;
        this.fax.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // dienthoai
        // 
        this.dienthoai.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "dienthoai")});
        this.dienthoai.Font = new System.Drawing.Font("Arial", 10F);
        this.dienthoai.LocationFloat = new DevExpress.Utils.PointFloat(82.15338F, 187.7083F);
        this.dienthoai.Name = "dienthoai";
        this.dienthoai.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.dienthoai.SizeF = new System.Drawing.SizeF(218.5775F, 22.99997F);
        this.dienthoai.StylePriority.UseFont = false;
        this.dienthoai.StylePriority.UseTextAlignment = false;
        this.dienthoai.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // xrLabel10
        // 
        this.xrLabel10.Font = new System.Drawing.Font("Arial", 10F);
        this.xrLabel10.LocationFloat = new DevExpress.Utils.PointFloat(2.000041F, 187.7083F);
        this.xrLabel10.Name = "xrLabel10";
        this.xrLabel10.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel10.SizeF = new System.Drawing.SizeF(80.13837F, 22.99997F);
        this.xrLabel10.StylePriority.UseFont = false;
        this.xrLabel10.StylePriority.UseTextAlignment = false;
        this.xrLabel10.Text = "Điện thoại:";
        this.xrLabel10.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // xrLabel9
        // 
        this.xrLabel9.Font = new System.Drawing.Font("Arial", 10F);
        this.xrLabel9.LocationFloat = new DevExpress.Utils.PointFloat(2.000041F, 210.7082F);
        this.xrLabel9.Name = "xrLabel9";
        this.xrLabel9.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel9.SizeF = new System.Drawing.SizeF(1113F, 27.20618F);
        this.xrLabel9.StylePriority.UseFont = false;
        this.xrLabel9.StylePriority.UseTextAlignment = false;
        this.xrLabel9.Text = "Kính đề nghị quí công ty cung cấp cho chúng tôi các mặt hàng theo chi tiết sau:";
        this.xrLabel9.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // xrLabel7
        // 
        this.xrLabel7.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
        this.xrLabel7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(128)))), ((int)(((byte)(192)))));
        this.xrLabel7.LocationFloat = new DevExpress.Utils.PointFloat(170.5976F, 103.1666F);
        this.xrLabel7.Multiline = true;
        this.xrLabel7.Name = "xrLabel7";
        this.xrLabel7.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel7.SizeF = new System.Drawing.SizeF(798.7069F, 38.54167F);
        this.xrLabel7.StylePriority.UseFont = false;
        this.xrLabel7.StylePriority.UseForeColor = false;
        this.xrLabel7.StylePriority.UseTextAlignment = false;
        this.xrLabel7.Text = "PHIẾU ĐẶT MUA VẬT TƯ";
        this.xrLabel7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
        // 
        // xrLabel2
        // 
        this.xrLabel2.Font = new System.Drawing.Font("Arial", 10F);
        this.xrLabel2.LocationFloat = new DevExpress.Utils.PointFloat(969.3052F, 0F);
        this.xrLabel2.Name = "xrLabel2";
        this.xrLabel2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel2.SizeF = new System.Drawing.SizeF(145.6948F, 38.54168F);
        this.xrLabel2.StylePriority.UseFont = false;
        this.xrLabel2.StylePriority.UseTextAlignment = false;
        this.xrLabel2.Text = "Mẫu: VT-QT01-BM01";
        this.xrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        // 
        // ReportFooter
        // 
        this.ReportFooter.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel35,
            this.xrLabel33,
            this.diadiem_cuoi,
            this.xrLabel32,
            this.xrLabel31,
            this.xrLabel21,
            this.xrLabel8,
            this.tienchu,
            this.xrLabel5,
            this.xrLabel22,
            this.xrLabel4,
            this.tong_tien_hang,
            this.xrLabel13,
            this.xrLabel15,
            this.xrLabel45,
            this.xrLabel48,
            this.xrLabel34,
            this.diadiem,
            this.thoigian,
            this.xrLabel30,
            this.xrTable2});
        this.ReportFooter.HeightF = 251.0438F;
        this.ReportFooter.KeepTogether = true;
        this.ReportFooter.Name = "ReportFooter";
        // 
        // xrLabel35
        // 
        this.xrLabel35.Font = new System.Drawing.Font("Arial", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
        this.xrLabel35.LocationFloat = new DevExpress.Utils.PointFloat(0.3749847F, 174.375F);
        this.xrLabel35.Multiline = true;
        this.xrLabel35.Name = "xrLabel35";
        this.xrLabel35.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel35.SizeF = new System.Drawing.SizeF(587.7189F, 24.99997F);
        this.xrLabel35.StylePriority.UseFont = false;
        this.xrLabel35.StylePriority.UseTextAlignment = false;
        this.xrLabel35.Text = "             Yêu cầu trên tem phụ hiển thị ngày sản xuất và hạn sử dụng";
        this.xrLabel35.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // xrLabel33
        // 
        this.xrLabel33.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Italic);
        this.xrLabel33.LocationFloat = new DevExpress.Utils.PointFloat(1.903264F, 150F);
        this.xrLabel33.Multiline = true;
        this.xrLabel33.Name = "xrLabel33";
        this.xrLabel33.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel33.SizeF = new System.Drawing.SizeF(586.5656F, 24.375F);
        this.xrLabel33.StylePriority.UseFont = false;
        this.xrLabel33.StylePriority.UseTextAlignment = false;
        this.xrLabel33.Text = "*Lưu ý :Khi nhận được đơn hàng này,xin vui lòng xác nhận và fax lại cho công ty c" +
"húng tôi";
        this.xrLabel33.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // diadiem_cuoi
        // 
        this.diadiem_cuoi.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "diadiem_cuoi")});
        this.diadiem_cuoi.Font = new System.Drawing.Font("Arial", 10F);
        this.diadiem_cuoi.LocationFloat = new DevExpress.Utils.PointFloat(290.7305F, 125F);
        this.diadiem_cuoi.Name = "diadiem_cuoi";
        this.diadiem_cuoi.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.diadiem_cuoi.SizeF = new System.Drawing.SizeF(814.2694F, 25.00002F);
        this.diadiem_cuoi.StylePriority.UseFont = false;
        this.diadiem_cuoi.StylePriority.UseTextAlignment = false;
        this.diadiem_cuoi.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // xrLabel32
        // 
        this.xrLabel32.Font = new System.Drawing.Font("Arial", 10F);
        this.xrLabel32.LocationFloat = new DevExpress.Utils.PointFloat(0F, 125F);
        this.xrLabel32.Name = "xrLabel32";
        this.xrLabel32.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel32.SizeF = new System.Drawing.SizeF(290.7305F, 25F);
        this.xrLabel32.StylePriority.UseFont = false;
        this.xrLabel32.StylePriority.UseTextAlignment = false;
        this.xrLabel32.Text = "Địa điểm nhận hàng và kiểm tra cuối cùng :";
        this.xrLabel32.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // xrLabel31
        // 
        this.xrLabel31.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "thanhtoan")});
        this.xrLabel31.Font = new System.Drawing.Font("Arial", 10F);
        this.xrLabel31.LocationFloat = new DevExpress.Utils.PointFloat(453.9102F, 74.99998F);
        this.xrLabel31.Name = "xrLabel31";
        this.xrLabel31.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel31.SizeF = new System.Drawing.SizeF(169.34F, 25F);
        this.xrLabel31.StylePriority.UseFont = false;
        this.xrLabel31.StylePriority.UseTextAlignment = false;
        this.xrLabel31.Text = "Trả sau";
        this.xrLabel31.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // xrLabel21
        // 
        this.xrLabel21.Font = new System.Drawing.Font("Arial", 10F);
        this.xrLabel21.LocationFloat = new DevExpress.Utils.PointFloat(350.9454F, 74.99998F);
        this.xrLabel21.Name = "xrLabel21";
        this.xrLabel21.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel21.SizeF = new System.Drawing.SizeF(102.9648F, 24.99991F);
        this.xrLabel21.StylePriority.UseFont = false;
        this.xrLabel21.StylePriority.UseTextAlignment = false;
        this.xrLabel21.Text = "Thanh toán:";
        this.xrLabel21.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // xrLabel8
        // 
        this.xrLabel8.Font = new System.Drawing.Font("Arial", 10F);
        this.xrLabel8.LocationFloat = new DevExpress.Utils.PointFloat(0F, 50.00001F);
        this.xrLabel8.Name = "xrLabel8";
        this.xrLabel8.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel8.SizeF = new System.Drawing.SizeF(150.3441F, 24.99998F);
        this.xrLabel8.StylePriority.UseFont = false;
        this.xrLabel8.StylePriority.UseTextAlignment = false;
        this.xrLabel8.Text = "Thành tiền:(bằng chữ): ";
        this.xrLabel8.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // tienchu
        // 
        this.tienchu.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "tienchu")});
        this.tienchu.Font = new System.Drawing.Font("Arial", 10F);
        this.tienchu.LocationFloat = new DevExpress.Utils.PointFloat(150.3441F, 50.00001F);
        this.tienchu.Name = "tienchu";
        this.tienchu.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.tienchu.SizeF = new System.Drawing.SizeF(662.0851F, 24.99997F);
        this.tienchu.StylePriority.UseFont = false;
        this.tienchu.StylePriority.UseTextAlignment = false;
        this.tienchu.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // xrLabel5
        // 
        this.xrLabel5.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
        this.xrLabel5.LocationFloat = new DevExpress.Utils.PointFloat(568.3F, 25F);
        this.xrLabel5.Name = "xrLabel5";
        this.xrLabel5.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel5.SizeF = new System.Drawing.SizeF(218.1073F, 25F);
        this.xrLabel5.StylePriority.UseFont = false;
        this.xrLabel5.StylePriority.UseTextAlignment = false;
        this.xrLabel5.Text = "Tổng tiền hàng (đã có VAT) : ";
        this.xrLabel5.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // xrLabel22
        // 
        this.xrLabel22.Font = new System.Drawing.Font("Arial", 10F);
        this.xrLabel22.LocationFloat = new DevExpress.Utils.PointFloat(744F, 224.375F);
        this.xrLabel22.Multiline = true;
        this.xrLabel22.Name = "xrLabel22";
        this.xrLabel22.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel22.SizeF = new System.Drawing.SizeF(371F, 25F);
        this.xrLabel22.StylePriority.UseFont = false;
        this.xrLabel22.StylePriority.UseTextAlignment = false;
        this.xrLabel22.Text = "(Ký, họ tên)";
        this.xrLabel22.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
        // 
        // xrLabel4
        // 
        this.xrLabel4.Font = new System.Drawing.Font("Arial", 10F);
        this.xrLabel4.LocationFloat = new DevExpress.Utils.PointFloat(373F, 224.375F);
        this.xrLabel4.Multiline = true;
        this.xrLabel4.Name = "xrLabel4";
        this.xrLabel4.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel4.SizeF = new System.Drawing.SizeF(371F, 25F);
        this.xrLabel4.StylePriority.UseFont = false;
        this.xrLabel4.StylePriority.UseTextAlignment = false;
        this.xrLabel4.Text = "(Ký, họ tên)";
        this.xrLabel4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
        // 
        // tong_tien_hang
        // 
        this.tong_tien_hang.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "tong_tien_hang", "{0:#,#0.00}")});
        this.tong_tien_hang.Font = new System.Drawing.Font("Arial", 11F);
        this.tong_tien_hang.LocationFloat = new DevExpress.Utils.PointFloat(786.4073F, 25F);
        this.tong_tien_hang.Name = "tong_tien_hang";
        this.tong_tien_hang.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.tong_tien_hang.SizeF = new System.Drawing.SizeF(141.8185F, 25F);
        this.tong_tien_hang.StylePriority.UseFont = false;
        this.tong_tien_hang.StylePriority.UseTextAlignment = false;
        this.tong_tien_hang.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        // 
        // xrLabel13
        // 
        this.xrLabel13.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
        this.xrLabel13.LocationFloat = new DevExpress.Utils.PointFloat(744F, 199.375F);
        this.xrLabel13.Multiline = true;
        this.xrLabel13.Name = "xrLabel13";
        this.xrLabel13.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel13.SizeF = new System.Drawing.SizeF(371F, 25F);
        this.xrLabel13.StylePriority.UseFont = false;
        this.xrLabel13.StylePriority.UseTextAlignment = false;
        this.xrLabel13.Text = "Xác nhận nhà cung cấp";
        this.xrLabel13.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
        // 
        // xrLabel15
        // 
        this.xrLabel15.Font = new System.Drawing.Font("Arial", 10F);
        this.xrLabel15.LocationFloat = new DevExpress.Utils.PointFloat(0F, 224.375F);
        this.xrLabel15.Multiline = true;
        this.xrLabel15.Name = "xrLabel15";
        this.xrLabel15.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel15.SizeF = new System.Drawing.SizeF(371F, 25F);
        this.xrLabel15.StylePriority.UseFont = false;
        this.xrLabel15.StylePriority.UseTextAlignment = false;
        this.xrLabel15.Text = "(Ký, họ tên)";
        this.xrLabel15.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
        // 
        // xrLabel45
        // 
        this.xrLabel45.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
        this.xrLabel45.LocationFloat = new DevExpress.Utils.PointFloat(0F, 199.375F);
        this.xrLabel45.Multiline = true;
        this.xrLabel45.Name = "xrLabel45";
        this.xrLabel45.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel45.SizeF = new System.Drawing.SizeF(371F, 25F);
        this.xrLabel45.StylePriority.UseFont = false;
        this.xrLabel45.StylePriority.UseTextAlignment = false;
        this.xrLabel45.Text = "Người đặt hàng";
        this.xrLabel45.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
        // 
        // xrLabel48
        // 
        this.xrLabel48.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
        this.xrLabel48.LocationFloat = new DevExpress.Utils.PointFloat(373F, 199.375F);
        this.xrLabel48.Multiline = true;
        this.xrLabel48.Name = "xrLabel48";
        this.xrLabel48.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel48.SizeF = new System.Drawing.SizeF(371F, 25F);
        this.xrLabel48.StylePriority.UseFont = false;
        this.xrLabel48.StylePriority.UseTextAlignment = false;
        this.xrLabel48.Text = "TP Vật tư";
        this.xrLabel48.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
        // 
        // xrLabel34
        // 
        this.xrLabel34.Font = new System.Drawing.Font("Arial", 10F);
        this.xrLabel34.LocationFloat = new DevExpress.Utils.PointFloat(0F, 99.99998F);
        this.xrLabel34.Name = "xrLabel34";
        this.xrLabel34.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel34.SizeF = new System.Drawing.SizeF(150.34F, 25F);
        this.xrLabel34.StylePriority.UseFont = false;
        this.xrLabel34.StylePriority.UseTextAlignment = false;
        this.xrLabel34.Text = "Địa điểm giao hàng :";
        this.xrLabel34.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // diadiem
        // 
        this.diadiem.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "diadiem")});
        this.diadiem.Font = new System.Drawing.Font("Arial", 10F);
        this.diadiem.LocationFloat = new DevExpress.Utils.PointFloat(150.34F, 99.99998F);
        this.diadiem.Name = "diadiem";
        this.diadiem.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.diadiem.SizeF = new System.Drawing.SizeF(954.6598F, 25.00002F);
        this.diadiem.StylePriority.UseFont = false;
        this.diadiem.StylePriority.UseTextAlignment = false;
        this.diadiem.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // thoigian
        // 
        this.thoigian.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "thoigian", "{0:dd/MM/yyyy}")});
        this.thoigian.Font = new System.Drawing.Font("Arial", 10F);
        this.thoigian.LocationFloat = new DevExpress.Utils.PointFloat(150.3441F, 74.99998F);
        this.thoigian.Name = "thoigian";
        this.thoigian.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.thoigian.SizeF = new System.Drawing.SizeF(200.6013F, 24.99991F);
        this.thoigian.StylePriority.UseFont = false;
        this.thoigian.StylePriority.UseTextAlignment = false;
        this.thoigian.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // xrLabel30
        // 
        this.xrLabel30.Font = new System.Drawing.Font("Arial", 10F);
        this.xrLabel30.LocationFloat = new DevExpress.Utils.PointFloat(0.0001011473F, 74.99998F);
        this.xrLabel30.Name = "xrLabel30";
        this.xrLabel30.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
        this.xrLabel30.SizeF = new System.Drawing.SizeF(150.34F, 25F);
        this.xrLabel30.StylePriority.UseFont = false;
        this.xrLabel30.StylePriority.UseTextAlignment = false;
        this.xrLabel30.Text = "Thời gian giao hàng :";
        this.xrLabel30.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
        // 
        // xrTable2
        // 
        this.xrTable2.Font = new System.Drawing.Font("Arial", 10F);
        this.xrTable2.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
        this.xrTable2.Name = "xrTable2";
        this.xrTable2.Padding = new DevExpress.XtraPrinting.PaddingInfo(3, 3, 3, 3, 100F);
        this.xrTable2.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow2});
        this.xrTable2.SizeF = new System.Drawing.SizeF(1115F, 25F);
        this.xrTable2.StylePriority.UseFont = false;
        this.xrTable2.StylePriority.UsePadding = false;
        // 
        // xrTableRow2
        // 
        this.xrTableRow2.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell7,
            this.xrTableCell1,
            this.xrTableCell4,
            this.tong_sl,
            this.xrTableCell2,
            this.tong_tien,
            this.xrTableCell14,
            this.tong_thue});
        this.xrTableRow2.Name = "xrTableRow2";
        this.xrTableRow2.Weight = 1D;
        // 
        // xrTableCell7
        // 
        this.xrTableCell7.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell7.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
        this.xrTableCell7.Name = "xrTableCell7";
        this.xrTableCell7.StylePriority.UseBorders = false;
        this.xrTableCell7.StylePriority.UseFont = false;
        this.xrTableCell7.StylePriority.UseTextAlignment = false;
        this.xrTableCell7.Text = "Tổng cộng :";
        this.xrTableCell7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
        this.xrTableCell7.Weight = 1.371636267544698D;
        // 
        // xrTableCell1
        // 
        this.xrTableCell1.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell1.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
        this.xrTableCell1.Multiline = true;
        this.xrTableCell1.Name = "xrTableCell1";
        this.xrTableCell1.StylePriority.UseBorders = false;
        this.xrTableCell1.StylePriority.UseFont = false;
        this.xrTableCell1.StylePriority.UseTextAlignment = false;
        this.xrTableCell1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
        this.xrTableCell1.Weight = 0.71903317031111269D;
        // 
        // xrTableCell4
        // 
        this.xrTableCell4.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell4.Name = "xrTableCell4";
        this.xrTableCell4.StylePriority.UseBorders = false;
        this.xrTableCell4.Weight = 0.20749565047110652D;
        // 
        // tong_sl
        // 
        this.tong_sl.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.tong_sl.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
        this.tong_sl.Name = "tong_sl";
        this.tong_sl.StylePriority.UseBorders = false;
        this.tong_sl.StylePriority.UseFont = false;
        this.tong_sl.StylePriority.UseTextAlignment = false;
        this.tong_sl.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        this.tong_sl.Weight = 0.273494929025663D;
        // 
        // xrTableCell2
        // 
        this.xrTableCell2.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell2.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
        this.xrTableCell2.Multiline = true;
        this.xrTableCell2.Name = "xrTableCell2";
        this.xrTableCell2.StylePriority.UseBorders = false;
        this.xrTableCell2.StylePriority.UseFont = false;
        this.xrTableCell2.StylePriority.UseTextAlignment = false;
        this.xrTableCell2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        this.xrTableCell2.Weight = 0.49561446908838591D;
        // 
        // tong_tien
        // 
        this.tong_tien.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.tong_tien.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "thanhtien")});
        this.tong_tien.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
        this.tong_tien.Name = "tong_tien";
        this.tong_tien.StylePriority.UseBorders = false;
        this.tong_tien.StylePriority.UseFont = false;
        this.tong_tien.StylePriority.UseTextAlignment = false;
        xrSummary2.FormatString = "{0:#,#0.00}";
        xrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
        this.tong_tien.Summary = xrSummary2;
        this.tong_tien.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        this.tong_tien.Weight = 0.55775299309751281D;
        this.tong_tien.SummaryGetResult += new DevExpress.XtraReports.UI.SummaryGetResultHandler(this.tong_tien_SummaryGetResult);
        this.tong_tien.SummaryReset += new System.EventHandler(this.tong_tien_SummaryReset);
        this.tong_tien.SummaryRowChanged += new System.EventHandler(this.tong_tien_SummaryRowChanged);
        // 
        // xrTableCell14
        // 
        this.xrTableCell14.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.xrTableCell14.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
        this.xrTableCell14.Multiline = true;
        this.xrTableCell14.Name = "xrTableCell14";
        this.xrTableCell14.StylePriority.UseBorders = false;
        this.xrTableCell14.StylePriority.UseFont = false;
        this.xrTableCell14.StylePriority.UseTextAlignment = false;
        this.xrTableCell14.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        this.xrTableCell14.Weight = 0.23488540828005394D;
        // 
        // tong_thue
        // 
        this.tong_thue.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.tong_thue.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "tong_thue", "{0:#,#0.00}")});
        this.tong_thue.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
        this.tong_thue.Multiline = true;
        this.tong_thue.Name = "tong_thue";
        this.tong_thue.StylePriority.UseBorders = false;
        this.tong_thue.StylePriority.UseFont = false;
        this.tong_thue.StylePriority.UseTextAlignment = false;
        this.tong_thue.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
        this.tong_thue.Weight = 0.49452948327190932D;
        // 
        // PageHeader
        // 
        this.PageHeader.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top)
        | DevExpress.XtraPrinting.BorderSide.Right)
        | DevExpress.XtraPrinting.BorderSide.Bottom)));
        this.PageHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTable3});
        this.PageHeader.HeightF = 25F;
        this.PageHeader.Name = "PageHeader";
        this.PageHeader.StylePriority.UseBorders = false;
        // 
        // xrTable3
        // 
        this.xrTable3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
        this.xrTable3.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
        this.xrTable3.LocationFloat = new DevExpress.Utils.PointFloat(0.0001011473F, 0F);
        this.xrTable3.Name = "xrTable3";
        this.xrTable3.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow3});
        this.xrTable3.SizeF = new System.Drawing.SizeF(1115F, 25F);
        this.xrTable3.StylePriority.UseBackColor = false;
        this.xrTable3.StylePriority.UseFont = false;
        this.xrTable3.StylePriority.UseTextAlignment = false;
        this.xrTable3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
        // 
        // xrTableRow3
        // 
        this.xrTableRow3.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell3,
            this.xrTableCell5,
            this.xrTableCell6,
            this.xrTableCell8,
            this.xrTableCell9,
            this.xrTableCell10,
            this.xrTableCell11,
            this.xrTableCell12,
            this.xrTableCell13,
            this.T});
        this.xrTableRow3.Name = "xrTableRow3";
        this.xrTableRow3.Weight = 1D;
        // 
        // xrTableCell3
        // 
        this.xrTableCell3.Name = "xrTableCell3";
        this.xrTableCell3.Text = "STT";
        this.xrTableCell3.Weight = 0.45580001776314633D;
        // 
        // xrTableCell5
        // 
        this.xrTableCell5.Name = "xrTableCell5";
        this.xrTableCell5.Text = "Mã Vật Tư ";
        this.xrTableCell5.Weight = 1.3147000122070314D;
        // 
        // xrTableCell6
        // 
        this.xrTableCell6.Name = "xrTableCell6";
        this.xrTableCell6.Text = "Tên Vật Tư";
        this.xrTableCell6.Weight = 3.4110049342905877D;
        // 
        // xrTableCell8
        // 
        this.xrTableCell8.Name = "xrTableCell8";
        this.xrTableCell8.Text = "Quy Cách";
        this.xrTableCell8.Weight = 2.7232230522943253D;
        // 
        // xrTableCell9
        // 
        this.xrTableCell9.Name = "xrTableCell9";
        this.xrTableCell9.Text = "ĐVT";
        this.xrTableCell9.Weight = 0.76690482028302709D;
        // 
        // xrTableCell10
        // 
        this.xrTableCell10.Name = "xrTableCell10";
        this.xrTableCell10.Text = "Số lượng";
        this.xrTableCell10.Weight = 1.0302243660245294D;
        // 
        // xrTableCell11
        // 
        this.xrTableCell11.Name = "xrTableCell11";
        this.xrTableCell11.Text = "Đơn giá";
        this.xrTableCell11.Weight = 1.8669187685397017D;
        // 
        // xrTableCell12
        // 
        this.xrTableCell12.Name = "xrTableCell12";
        this.xrTableCell12.Text = "Thành tiền";
        this.xrTableCell12.Weight = 2.1058432099946813D;
        // 
        // xrTableCell13
        // 
        this.xrTableCell13.Multiline = true;
        this.xrTableCell13.Name = "xrTableCell13";
        this.xrTableCell13.Text = "VAT";
        this.xrTableCell13.Weight = 0.87993360309587354D;
        // 
        // T
        // 
        this.T.Multiline = true;
        this.T.Name = "T";
        this.T.Text = "Tiền VAT";
        this.T.Weight = 1.8481277672148435D;
        // 
        // donMuaHang
        // 
        this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin,
            this.ReportHeader,
            this.ReportFooter,
            this.PageHeader});
        this.Landscape = true;
        this.Margins = new System.Drawing.Printing.Margins(28, 26, 0, 2);
        this.PageHeight = 827;
        this.PageWidth = 1169;
        this.PaperKind = System.Drawing.Printing.PaperKind.A4;
        this.Version = "21.2";
        ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.xrTable2)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.xrTable3)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

    }

    #endregion

    decimal totalUnits = 0;
    decimal totalUnits1 = 0;
    decimal totalUnits2 = 0;

    private void tong_tien_SummaryRowChanged(object sender, EventArgs e)
    {
        //totalUnits += Convert.ToDecimal(GetCurrentColumnValue("thanhtien"));
    }

    private void tong_tien_SummaryReset(object sender, EventArgs e)
    {
        //totalUnits = 0;
    }

    private void tong_tien_SummaryGetResult(object sender, SummaryGetResultEventArgs e)
    {
        //e.Result = VNN_VariablePublic.autoRound(totalUnits, 4);
        // e.Handled = true;
    }

    private void tong_tien_thue_SummaryRowChanged(object sender, EventArgs e)
    {
        // totalUnits1 += Convert.ToDecimal(GetCurrentColumnValue("thanhtien"));
    }

    private void tong_tien_thue_SummaryReset(object sender, EventArgs e)
    {
        //totalUnits1 = 0;
    }

    private void tong_tien_thue_SummaryGetResult(object sender, SummaryGetResultEventArgs e)
    {
        // e.Result = VNN_VariablePublic.autoRound(totalUnits, 4);
        //   e.Handled = true;
    }


    /*public class donMuaHang : DevExpress.XtraReports.UI.XtraReport
    {
        private DevExpress.XtraReports.UI.DetailBand Detail;
        private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        private ReportHeaderBand ReportHeader;
        private ReportFooterBand ReportFooter;
        private XRLabel xrLabel2;
        private XRLabel xrLabel7;
        private XRLabel xrLabel9;
        private PageHeaderBand PageHeader;
        private XRLabel xrLabel10;
        private XRLabel dienthoai;
        private XRLabel doitac;
        private XRLabel xrLabel19;
        private XRTable xrTable2;
        private XRTableRow xrTableRow2;
        private XRTableCell xrTableCell7;
        private XRTableCell xrTableCell4;
        private XRTableCell tong_sl;
        private XRTableCell tong_tien;
        private XRLabel xrLabel34;
        private XRLabel xrLabel35;
        private XRLabel diadiem;
        private XRLabel thoigian;
        private XRLabel xrLabel30;
        private XRLabel xrLabel45;
        private XRLabel xrLabel48;
        private XRLabel xrLabel13;
        private XRLabel xrLabel15;
        private XRLabel xrLabel17;
        private XRLabel xrLabel18;
        private XRLabel xrLabel20;
        private XRTable xrTable1;
        private XRTableRow xrTableRow1;
        private XRTableCell tt;
        private XRTableCell ma;
        private XRTableCell ten;
        private XRTableCell dvt;
        private XRTableCell SL;
        private XRTableCell dongia;
        private XRTableCell thanhtien;
        private XRLabel xrLabel27;
        private XRLabel tong_tien_hang;
        private XRLabel xrLabel22;
        private XRLabel xrLabel4;
        private XRLabel so;
        private XRLabel xrLabel3;
        private XRLabel ngay;
        private XRLabel xrLabel1;
        private XRLabel nguoilienhe;
        private XRLabel xrLabel14;
        private XRLabel xrLabel16;
        private XRLabel xrLabel29;
        private XRLabel fax;
        private XRTableCell quycach;
        private XRTableCell xrTableCell1;
        private XRTableCell xrTableCell2;
        private XRLabel tong_thue;
        private XRLabel xrLabel5;
        private XRLabel xrLabel8;
        private XRLabel tienchu;
        private XRLabel diadiem_cuoi;
        private XRLabel xrLabel32;
        private XRLabel xrLabel31;
        private XRLabel xrLabel21;
        private XRLabel xrLabel33;
        private XRTable xrTable3;
        private XRTableRow xrTableRow3;
        private XRTableCell xrTableCell3;
        private XRTableCell xrTableCell5;
        private XRTableCell xrTableCell6;
        private XRTableCell xrTableCell8;
        private XRTableCell xrTableCell9;
        private XRTableCell xrTableCell10;
        private XRTableCell xrTableCell11;
        private XRTableCell xrTableCell12;
        private XRPictureBox logo;

        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        public donMuaHang()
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
            this.xrTable1 = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRow1 = new DevExpress.XtraReports.UI.XRTableRow();
            this.tt = new DevExpress.XtraReports.UI.XRTableCell();
            this.ma = new DevExpress.XtraReports.UI.XRTableCell();
            this.ten = new DevExpress.XtraReports.UI.XRTableCell();
            this.quycach = new DevExpress.XtraReports.UI.XRTableCell();
            this.dvt = new DevExpress.XtraReports.UI.XRTableCell();
            this.SL = new DevExpress.XtraReports.UI.XRTableCell();
            this.dongia = new DevExpress.XtraReports.UI.XRTableCell();
            this.thanhtien = new DevExpress.XtraReports.UI.XRTableCell();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.ReportHeader = new DevExpress.XtraReports.UI.ReportHeaderBand();
            this.xrLabel16 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel29 = new DevExpress.XtraReports.UI.XRLabel();
            this.logo = new DevExpress.XtraReports.UI.XRPictureBox();
            this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
            this.nguoilienhe = new DevExpress.XtraReports.UI.XRLabel();
            this.so = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel3 = new DevExpress.XtraReports.UI.XRLabel();
            this.ngay = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel17 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel18 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel20 = new DevExpress.XtraReports.UI.XRLabel();
            this.doitac = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel19 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel14 = new DevExpress.XtraReports.UI.XRLabel();
            this.fax = new DevExpress.XtraReports.UI.XRLabel();
            this.dienthoai = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel10 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel9 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel7 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel2 = new DevExpress.XtraReports.UI.XRLabel();
            this.ReportFooter = new DevExpress.XtraReports.UI.ReportFooterBand();
            this.xrLabel35 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel33 = new DevExpress.XtraReports.UI.XRLabel();
            this.diadiem_cuoi = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel32 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel31 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel21 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel8 = new DevExpress.XtraReports.UI.XRLabel();
            this.tienchu = new DevExpress.XtraReports.UI.XRLabel();
            this.tong_thue = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel5 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel22 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel4 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel27 = new DevExpress.XtraReports.UI.XRLabel();
            this.tong_tien_hang = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel13 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel15 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel45 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel48 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel34 = new DevExpress.XtraReports.UI.XRLabel();
            this.diadiem = new DevExpress.XtraReports.UI.XRLabel();
            this.thoigian = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel30 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrTable2 = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRow2 = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCell7 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell1 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell4 = new DevExpress.XtraReports.UI.XRTableCell();
            this.tong_sl = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell2 = new DevExpress.XtraReports.UI.XRTableCell();
            this.tong_tien = new DevExpress.XtraReports.UI.XRTableCell();
            this.PageHeader = new DevExpress.XtraReports.UI.PageHeaderBand();
            this.xrTable3 = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRow3 = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCell3 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell5 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell6 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell8 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell9 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell10 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell11 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell12 = new DevExpress.XtraReports.UI.XRTableCell();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTable1});
            this.Detail.HeightF = 50F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // xrTable1
            // 
            this.xrTable1.Font = new System.Drawing.Font("Arial", 10F);
            this.xrTable1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.xrTable1.Name = "xrTable1";
            this.xrTable1.Padding = new DevExpress.XtraPrinting.PaddingInfo(3, 3, 3, 3, 100F);
            this.xrTable1.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow1});
            this.xrTable1.SizeF = new System.Drawing.SizeF(1115F, 50F);
            this.xrTable1.StylePriority.UseFont = false;
            this.xrTable1.StylePriority.UsePadding = false;
            // 
            // xrTableRow1
            // 
            this.xrTableRow1.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.tt,
            this.ma,
            this.ten,
            this.quycach,
            this.dvt,
            this.SL,
            this.dongia,
            this.thanhtien});
            this.xrTableRow1.Name = "xrTableRow1";
            this.xrTableRow1.Weight = 1D;
            // 
            // tt
            // 
            this.tt.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.tt.Name = "tt";
            this.tt.StylePriority.UseBorders = false;
            this.tt.StylePriority.UseTextAlignment = false;
            xrSummary1.Func = DevExpress.XtraReports.UI.SummaryFunc.RecordNumber;
            xrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
            this.tt.Summary = xrSummary1;
            this.tt.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.tt.Weight = 0.158568111586023D;
            // 
            // ma
            // 
            this.ma.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.ma.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ma")});
            this.ma.Name = "ma";
            this.ma.StylePriority.UseBorders = false;
            this.ma.StylePriority.UseTextAlignment = false;
            this.ma.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.ma.Weight = 0.46760504996202917D;
            // 
            // ten
            // 
            this.ten.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.ten.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ten")});
            this.ten.Multiline = true;
            this.ten.Name = "ten";
            this.ten.StylePriority.UseBorders = false;
            this.ten.StylePriority.UseTextAlignment = false;
            this.ten.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.ten.Weight = 0.76784666835198068D;
            // 
            // quycach
            // 
            this.quycach.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.quycach.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "quycach")});
            this.quycach.Multiline = true;
            this.quycach.Name = "quycach";
            this.quycach.StylePriority.UseBorders = false;
            this.quycach.StylePriority.UseTextAlignment = false;
            this.quycach.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.quycach.Weight = 0.69992395729566215D;
            // 
            // dvt
            // 
            this.dvt.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.dvt.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "dvt")});
            this.dvt.Name = "dvt";
            this.dvt.StylePriority.UseBorders = false;
            this.dvt.StylePriority.UseTextAlignment = false;
            this.dvt.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.dvt.Weight = 0.25969690890551345D;
            // 
            // SL
            // 
            this.SL.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.SL.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "sl", "{0:#,#0.00}")});
            this.SL.Name = "SL";
            this.SL.StylePriority.UseBorders = false;
            this.SL.StylePriority.UseTextAlignment = false;
            this.SL.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.SL.Weight = 0.535900716911064D;
            // 
            // dongia
            // 
            this.dongia.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.dongia.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "dongia", "{0:#,#0.00}")});
            this.dongia.Name = "dongia";
            this.dongia.StylePriority.UseBorders = false;
            this.dongia.StylePriority.UseTextAlignment = false;
            this.dongia.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.dongia.Weight = 0.540242140559466D;
            // 
            // thanhtien
            // 
            this.thanhtien.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.thanhtien.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "thanhtien", "{0:#,#0.00}")});
            this.thanhtien.Name = "thanhtien";
            this.thanhtien.StylePriority.UseBorders = false;
            this.thanhtien.StylePriority.UseTextAlignment = false;
            this.thanhtien.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.thanhtien.Weight = 0.5359015460479446D;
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
            this.BottomMargin.HeightF = 1.666641F;
            this.BottomMargin.Name = "BottomMargin";
            this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // ReportHeader
            // 
            this.ReportHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel16,
            this.xrLabel29,
            this.logo,
            this.xrLabel1,
            this.nguoilienhe,
            this.so,
            this.xrLabel3,
            this.ngay,
            this.xrLabel17,
            this.xrLabel18,
            this.xrLabel20,
            this.doitac,
            this.xrLabel19,
            this.xrLabel14,
            this.fax,
            this.dienthoai,
            this.xrLabel10,
            this.xrLabel9,
            this.xrLabel7,
            this.xrLabel2});
            this.ReportHeader.HeightF = 237.9146F;
            this.ReportHeader.Name = "ReportHeader";
            // 
            // xrLabel16
            // 
            this.xrLabel16.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel16.LocationFloat = new DevExpress.Utils.PointFloat(826.3315F, 166.7083F);
            this.xrLabel16.Name = "xrLabel16";
            this.xrLabel16.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel16.SizeF = new System.Drawing.SizeF(127.5136F, 20.99995F);
            this.xrLabel16.StylePriority.UseFont = false;
            this.xrLabel16.StylePriority.UseTextAlignment = false;
            this.xrLabel16.Text = "Ngày tạo đơn hàng:";
            this.xrLabel16.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel29
            // 
            this.xrLabel29.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ngaytao")});
            this.xrLabel29.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel29.LocationFloat = new DevExpress.Utils.PointFloat(953.8451F, 166.7083F);
            this.xrLabel29.Name = "xrLabel29";
            this.xrLabel29.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel29.SizeF = new System.Drawing.SizeF(157.1545F, 20.99997F);
            this.xrLabel29.StylePriority.UseFont = false;
            this.xrLabel29.StylePriority.UseTextAlignment = false;
            this.xrLabel29.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // logo
            // 
            this.logo.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.logo.ImageUrl = "http://eman2019.vinhgia.com/eman_new/upload/2d329184c2344d11b5fa218f5490b12e1.png" +
    "";
            this.logo.LocationFloat = new DevExpress.Utils.PointFloat(45.58011F, 0F);
            this.logo.Name = "logo";
            this.logo.SizeF = new System.Drawing.SizeF(125.0175F, 125.0175F);
            this.logo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.AutoSize;
            this.logo.StylePriority.UseBorders = false;
            // 
            // xrLabel1
            // 
            this.xrLabel1.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(603.2502F, 187.7082F);
            this.xrLabel1.Name = "xrLabel1";
            this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel1.SizeF = new System.Drawing.SizeF(96.92078F, 22.99998F);
            this.xrLabel1.StylePriority.UseFont = false;
            this.xrLabel1.StylePriority.UseTextAlignment = false;
            this.xrLabel1.Text = "Người liên hệ:";
            this.xrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // nguoilienhe
            // 
            this.nguoilienhe.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "nguoilienhe")});
            this.nguoilienhe.Font = new System.Drawing.Font("Arial", 10F);
            this.nguoilienhe.LocationFloat = new DevExpress.Utils.PointFloat(700.171F, 187.7082F);
            this.nguoilienhe.Name = "nguoilienhe";
            this.nguoilienhe.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.nguoilienhe.SizeF = new System.Drawing.SizeF(414.8281F, 22.99997F);
            this.nguoilienhe.StylePriority.UseFont = false;
            this.nguoilienhe.StylePriority.UseTextAlignment = false;
            this.nguoilienhe.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // so
            // 
            this.so.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "so")});
            this.so.Font = new System.Drawing.Font("Arial", 10F);
            this.so.LocationFloat = new DevExpress.Utils.PointFloat(301.7301F, 141.7083F);
            this.so.Name = "so";
            this.so.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.so.SizeF = new System.Drawing.SizeF(509.5381F, 20.99997F);
            this.so.StylePriority.UseFont = false;
            this.so.StylePriority.UseTextAlignment = false;
            this.so.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel3
            // 
            this.xrLabel3.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel3.LocationFloat = new DevExpress.Utils.PointFloat(826.3315F, 141.7083F);
            this.xrLabel3.Name = "xrLabel3";
            this.xrLabel3.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel3.SizeF = new System.Drawing.SizeF(123.6379F, 20.99995F);
            this.xrLabel3.StylePriority.UseFont = false;
            this.xrLabel3.StylePriority.UseTextAlignment = false;
            this.xrLabel3.Text = "Ngày in:";
            this.xrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // ngay
            // 
            this.ngay.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ngay", "{0:dd/MM/yyyy}")});
            this.ngay.Font = new System.Drawing.Font("Arial", 10F);
            this.ngay.LocationFloat = new DevExpress.Utils.PointFloat(949.9694F, 141.7083F);
            this.ngay.Name = "ngay";
            this.ngay.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.ngay.SizeF = new System.Drawing.SizeF(162.1548F, 20.99997F);
            this.ngay.StylePriority.UseFont = false;
            this.ngay.StylePriority.UseTextAlignment = false;
            this.ngay.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel17
            // 
            this.xrLabel17.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.xrLabel17.ForeColor = System.Drawing.Color.Black;
            this.xrLabel17.LocationFloat = new DevExpress.Utils.PointFloat(170.5976F, 0F);
            this.xrLabel17.Multiline = true;
            this.xrLabel17.Name = "xrLabel17";
            this.xrLabel17.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel17.SizeF = new System.Drawing.SizeF(798.7069F, 38.54167F);
            this.xrLabel17.StylePriority.UseFont = false;
            this.xrLabel17.StylePriority.UseForeColor = false;
            this.xrLabel17.StylePriority.UseTextAlignment = false;
            this.xrLabel17.Text = "VINH GIA COMPANY LIMITED";
            this.xrLabel17.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel18
            // 
            this.xrLabel18.Font = new System.Drawing.Font("Arial", 11F);
            this.xrLabel18.ForeColor = System.Drawing.Color.Black;
            this.xrLabel18.LocationFloat = new DevExpress.Utils.PointFloat(170.5976F, 38.54168F);
            this.xrLabel18.Multiline = true;
            this.xrLabel18.Name = "xrLabel18";
            this.xrLabel18.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel18.SizeF = new System.Drawing.SizeF(798.7069F, 45.19783F);
            this.xrLabel18.StylePriority.UseFont = false;
            this.xrLabel18.StylePriority.UseForeColor = false;
            this.xrLabel18.StylePriority.UseTextAlignment = false;
            this.xrLabel18.Text = "Northern Chu Lai Industrial Zone, Tam Hiep Community, Nui Thanh Ward, Quang Nam P" +
    "rovince, Viet Nam\r\nTel.: (84-235) 3567393   Fax:  (84-235) 3567494  Email: vinhg" +
    "iachulai@yahoo.com\r\n";
            this.xrLabel18.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // xrLabel20
            // 
            this.xrLabel20.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrLabel20.LocationFloat = new DevExpress.Utils.PointFloat(170.5976F, 83.73952F);
            this.xrLabel20.Multiline = true;
            this.xrLabel20.Name = "xrLabel20";
            this.xrLabel20.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel20.SizeF = new System.Drawing.SizeF(798.7069F, 19.42712F);
            this.xrLabel20.StylePriority.UseFont = false;
            this.xrLabel20.StylePriority.UseTextAlignment = false;
            this.xrLabel20.Text = "_______________________________________________________________________________";
            this.xrLabel20.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // doitac
            // 
            this.doitac.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "doitac")});
            this.doitac.Font = new System.Drawing.Font("Arial", 10F);
            this.doitac.LocationFloat = new DevExpress.Utils.PointFloat(82.13842F, 162.7083F);
            this.doitac.Name = "doitac";
            this.doitac.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.doitac.SizeF = new System.Drawing.SizeF(361.3741F, 25F);
            this.doitac.StylePriority.UseFont = false;
            this.doitac.StylePriority.UseTextAlignment = false;
            this.doitac.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel19
            // 
            this.xrLabel19.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel19.LocationFloat = new DevExpress.Utils.PointFloat(1.403281F, 162.7083F);
            this.xrLabel19.Name = "xrLabel19";
            this.xrLabel19.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel19.SizeF = new System.Drawing.SizeF(80.13838F, 25F);
            this.xrLabel19.StylePriority.UseFont = false;
            this.xrLabel19.StylePriority.UseTextAlignment = false;
            this.xrLabel19.Text = "Kính gửi:";
            this.xrLabel19.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel14
            // 
            this.xrLabel14.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel14.LocationFloat = new DevExpress.Utils.PointFloat(301.7301F, 187.7082F);
            this.xrLabel14.Name = "xrLabel14";
            this.xrLabel14.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel14.SizeF = new System.Drawing.SizeF(40.58267F, 22.99997F);
            this.xrLabel14.StylePriority.UseFont = false;
            this.xrLabel14.StylePriority.UseTextAlignment = false;
            this.xrLabel14.Text = "Fax:";
            this.xrLabel14.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // fax
            // 
            this.fax.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "fax")});
            this.fax.Font = new System.Drawing.Font("Arial", 10F);
            this.fax.LocationFloat = new DevExpress.Utils.PointFloat(342.3136F, 187.7082F);
            this.fax.Name = "fax";
            this.fax.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.fax.SizeF = new System.Drawing.SizeF(260.9366F, 22.99997F);
            this.fax.StylePriority.UseFont = false;
            this.fax.StylePriority.UseTextAlignment = false;
            this.fax.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // dienthoai
            // 
            this.dienthoai.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "dienthoai")});
            this.dienthoai.Font = new System.Drawing.Font("Arial", 10F);
            this.dienthoai.LocationFloat = new DevExpress.Utils.PointFloat(82.15338F, 187.7083F);
            this.dienthoai.Name = "dienthoai";
            this.dienthoai.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.dienthoai.SizeF = new System.Drawing.SizeF(218.5775F, 22.99997F);
            this.dienthoai.StylePriority.UseFont = false;
            this.dienthoai.StylePriority.UseTextAlignment = false;
            this.dienthoai.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel10
            // 
            this.xrLabel10.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel10.LocationFloat = new DevExpress.Utils.PointFloat(2.000041F, 187.7083F);
            this.xrLabel10.Name = "xrLabel10";
            this.xrLabel10.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel10.SizeF = new System.Drawing.SizeF(80.13837F, 22.99997F);
            this.xrLabel10.StylePriority.UseFont = false;
            this.xrLabel10.StylePriority.UseTextAlignment = false;
            this.xrLabel10.Text = "Điện thoại:";
            this.xrLabel10.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel9
            // 
            this.xrLabel9.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel9.LocationFloat = new DevExpress.Utils.PointFloat(2.000041F, 210.7082F);
            this.xrLabel9.Name = "xrLabel9";
            this.xrLabel9.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel9.SizeF = new System.Drawing.SizeF(1113F, 27.20618F);
            this.xrLabel9.StylePriority.UseFont = false;
            this.xrLabel9.StylePriority.UseTextAlignment = false;
            this.xrLabel9.Text = "Kính đề nghị quí công ty cung cấp cho chúng tôi các mặt hàng theo chi tiết sau:";
            this.xrLabel9.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel7
            // 
            this.xrLabel7.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.xrLabel7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(128)))), ((int)(((byte)(192)))));
            this.xrLabel7.LocationFloat = new DevExpress.Utils.PointFloat(170.5976F, 103.1666F);
            this.xrLabel7.Multiline = true;
            this.xrLabel7.Name = "xrLabel7";
            this.xrLabel7.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel7.SizeF = new System.Drawing.SizeF(798.7069F, 38.54167F);
            this.xrLabel7.StylePriority.UseFont = false;
            this.xrLabel7.StylePriority.UseForeColor = false;
            this.xrLabel7.StylePriority.UseTextAlignment = false;
            this.xrLabel7.Text = "PHIẾU ĐẶT MUA VẬT TƯ";
            this.xrLabel7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel2
            // 
            this.xrLabel2.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel2.LocationFloat = new DevExpress.Utils.PointFloat(969.3052F, 0F);
            this.xrLabel2.Name = "xrLabel2";
            this.xrLabel2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel2.SizeF = new System.Drawing.SizeF(145.6948F, 38.54168F);
            this.xrLabel2.StylePriority.UseFont = false;
            this.xrLabel2.StylePriority.UseTextAlignment = false;
            this.xrLabel2.Text = "Mẫu: 01/VT";
            this.xrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // ReportFooter
            // 
            this.ReportFooter.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel35,
            this.xrLabel33,
            this.diadiem_cuoi,
            this.xrLabel32,
            this.xrLabel31,
            this.xrLabel21,
            this.xrLabel8,
            this.tienchu,
            this.tong_thue,
            this.xrLabel5,
            this.xrLabel22,
            this.xrLabel4,
            this.xrLabel27,
            this.tong_tien_hang,
            this.xrLabel13,
            this.xrLabel15,
            this.xrLabel45,
            this.xrLabel48,
            this.xrLabel34,
            this.diadiem,
            this.thoigian,
            this.xrLabel30,
            this.xrTable2});
            this.ReportFooter.HeightF = 274.375F;
            this.ReportFooter.KeepTogether = true;
            this.ReportFooter.Name = "ReportFooter";
            // 
            // xrLabel35
            // 
            this.xrLabel35.Font = new System.Drawing.Font("Arial", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.xrLabel35.LocationFloat = new DevExpress.Utils.PointFloat(0.3749847F, 199.375F);
            this.xrLabel35.Multiline = true;
            this.xrLabel35.Name = "xrLabel35";
            this.xrLabel35.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel35.SizeF = new System.Drawing.SizeF(587.7189F, 24.99997F);
            this.xrLabel35.StylePriority.UseFont = false;
            this.xrLabel35.StylePriority.UseTextAlignment = false;
            this.xrLabel35.Text = "             Yêu cầu trên tem phụ hiển thị ngày sản xuất và hạn sử dụng";
            this.xrLabel35.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel33
            // 
            this.xrLabel33.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Italic);
            this.xrLabel33.LocationFloat = new DevExpress.Utils.PointFloat(1.903264F, 175F);
            this.xrLabel33.Multiline = true;
            this.xrLabel33.Name = "xrLabel33";
            this.xrLabel33.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel33.SizeF = new System.Drawing.SizeF(586.5656F, 24.375F);
            this.xrLabel33.StylePriority.UseFont = false;
            this.xrLabel33.StylePriority.UseTextAlignment = false;
            this.xrLabel33.Text = "*Lưu ý :Khi nhận được đơn hàng này,xin vui lòng xác nhận và fax lại cho công ty c" +
    "húng tôi";
            this.xrLabel33.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // diadiem_cuoi
            // 
            this.diadiem_cuoi.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "diadiem_cuoi")});
            this.diadiem_cuoi.Font = new System.Drawing.Font("Arial", 10F);
            this.diadiem_cuoi.LocationFloat = new DevExpress.Utils.PointFloat(290.7305F, 150F);
            this.diadiem_cuoi.Name = "diadiem_cuoi";
            this.diadiem_cuoi.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.diadiem_cuoi.SizeF = new System.Drawing.SizeF(814.2694F, 25.00002F);
            this.diadiem_cuoi.StylePriority.UseFont = false;
            this.diadiem_cuoi.StylePriority.UseTextAlignment = false;
            this.diadiem_cuoi.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel32
            // 
            this.xrLabel32.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel32.LocationFloat = new DevExpress.Utils.PointFloat(0F, 150F);
            this.xrLabel32.Name = "xrLabel32";
            this.xrLabel32.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel32.SizeF = new System.Drawing.SizeF(290.7305F, 25F);
            this.xrLabel32.StylePriority.UseFont = false;
            this.xrLabel32.StylePriority.UseTextAlignment = false;
            this.xrLabel32.Text = "Địa điểm nhận hàng và kiểm tra cuối cùng :";
            this.xrLabel32.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel31
            // 
            this.xrLabel31.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "thanhtoan")});
            this.xrLabel31.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel31.LocationFloat = new DevExpress.Utils.PointFloat(453.9102F, 100F);
            this.xrLabel31.Name = "xrLabel31";
            this.xrLabel31.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel31.SizeF = new System.Drawing.SizeF(169.34F, 25F);
            this.xrLabel31.StylePriority.UseFont = false;
            this.xrLabel31.StylePriority.UseTextAlignment = false;
            this.xrLabel31.Text = "Trả sau";
            this.xrLabel31.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel21
            // 
            this.xrLabel21.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel21.LocationFloat = new DevExpress.Utils.PointFloat(350.9454F, 100F);
            this.xrLabel21.Name = "xrLabel21";
            this.xrLabel21.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel21.SizeF = new System.Drawing.SizeF(102.9648F, 24.99991F);
            this.xrLabel21.StylePriority.UseFont = false;
            this.xrLabel21.StylePriority.UseTextAlignment = false;
            this.xrLabel21.Text = "Thanh toán:";
            this.xrLabel21.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel8
            // 
            this.xrLabel8.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel8.LocationFloat = new DevExpress.Utils.PointFloat(0F, 75.00002F);
            this.xrLabel8.Name = "xrLabel8";
            this.xrLabel8.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel8.SizeF = new System.Drawing.SizeF(150.3441F, 24.99998F);
            this.xrLabel8.StylePriority.UseFont = false;
            this.xrLabel8.StylePriority.UseTextAlignment = false;
            this.xrLabel8.Text = "Thành tiền:(bằng chữ): ";
            this.xrLabel8.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // tienchu
            // 
            this.tienchu.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "tienchu")});
            this.tienchu.Font = new System.Drawing.Font("Arial", 10F);
            this.tienchu.LocationFloat = new DevExpress.Utils.PointFloat(150.3441F, 75.00002F);
            this.tienchu.Name = "tienchu";
            this.tienchu.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.tienchu.SizeF = new System.Drawing.SizeF(662.0851F, 24.99997F);
            this.tienchu.StylePriority.UseFont = false;
            this.tienchu.StylePriority.UseTextAlignment = false;
            this.tienchu.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // tong_thue
            // 
            this.tong_thue.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "tong_thue", "{0:#,#0.00}")});
            this.tong_thue.Font = new System.Drawing.Font("Arial", 11F);
            this.tong_thue.LocationFloat = new DevExpress.Utils.PointFloat(964.3248F, 25.00002F);
            this.tong_thue.Name = "tong_thue";
            this.tong_thue.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.tong_thue.SizeF = new System.Drawing.SizeF(150.6741F, 25F);
            this.tong_thue.StylePriority.UseFont = false;
            this.tong_thue.StylePriority.UseTextAlignment = false;
            this.tong_thue.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // xrLabel5
            // 
            this.xrLabel5.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.xrLabel5.LocationFloat = new DevExpress.Utils.PointFloat(812.5413F, 50.00001F);
            this.xrLabel5.Name = "xrLabel5";
            this.xrLabel5.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel5.SizeF = new System.Drawing.SizeF(151.7838F, 25F);
            this.xrLabel5.StylePriority.UseFont = false;
            this.xrLabel5.StylePriority.UseTextAlignment = false;
            this.xrLabel5.Text = "Tổng tiền hàng : ";
            this.xrLabel5.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel22
            // 
            this.xrLabel22.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel22.LocationFloat = new DevExpress.Utils.PointFloat(744F, 249.375F);
            this.xrLabel22.Multiline = true;
            this.xrLabel22.Name = "xrLabel22";
            this.xrLabel22.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel22.SizeF = new System.Drawing.SizeF(371F, 25F);
            this.xrLabel22.StylePriority.UseFont = false;
            this.xrLabel22.StylePriority.UseTextAlignment = false;
            this.xrLabel22.Text = "(Ký, họ tên)";
            this.xrLabel22.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel4
            // 
            this.xrLabel4.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel4.LocationFloat = new DevExpress.Utils.PointFloat(373F, 249.375F);
            this.xrLabel4.Multiline = true;
            this.xrLabel4.Name = "xrLabel4";
            this.xrLabel4.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel4.SizeF = new System.Drawing.SizeF(371F, 25F);
            this.xrLabel4.StylePriority.UseFont = false;
            this.xrLabel4.StylePriority.UseTextAlignment = false;
            this.xrLabel4.Text = "(Ký, họ tên)";
            this.xrLabel4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel27
            // 
            this.xrLabel27.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.xrLabel27.LocationFloat = new DevExpress.Utils.PointFloat(812.541F, 25F);
            this.xrLabel27.Name = "xrLabel27";
            this.xrLabel27.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel27.SizeF = new System.Drawing.SizeF(151.7838F, 25F);
            this.xrLabel27.StylePriority.UseFont = false;
            this.xrLabel27.StylePriority.UseTextAlignment = false;
            this.xrLabel27.Text = "VAT :";
            this.xrLabel27.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // tong_tien_hang
            // 
            this.tong_tien_hang.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "tong_tien_hang", "{0:#,#0.00}")});
            this.tong_tien_hang.Font = new System.Drawing.Font("Arial", 11F);
            this.tong_tien_hang.LocationFloat = new DevExpress.Utils.PointFloat(964.3248F, 50.00001F);
            this.tong_tien_hang.Name = "tong_tien_hang";
            this.tong_tien_hang.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.tong_tien_hang.SizeF = new System.Drawing.SizeF(150.6741F, 25F);
            this.tong_tien_hang.StylePriority.UseFont = false;
            this.tong_tien_hang.StylePriority.UseTextAlignment = false;
            this.tong_tien_hang.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // xrLabel13
            // 
            this.xrLabel13.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrLabel13.LocationFloat = new DevExpress.Utils.PointFloat(744F, 224.375F);
            this.xrLabel13.Multiline = true;
            this.xrLabel13.Name = "xrLabel13";
            this.xrLabel13.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel13.SizeF = new System.Drawing.SizeF(371F, 25F);
            this.xrLabel13.StylePriority.UseFont = false;
            this.xrLabel13.StylePriority.UseTextAlignment = false;
            this.xrLabel13.Text = "Xác nhận nhà cung cấp";
            this.xrLabel13.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel15
            // 
            this.xrLabel15.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel15.LocationFloat = new DevExpress.Utils.PointFloat(0F, 249.375F);
            this.xrLabel15.Multiline = true;
            this.xrLabel15.Name = "xrLabel15";
            this.xrLabel15.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel15.SizeF = new System.Drawing.SizeF(371F, 25F);
            this.xrLabel15.StylePriority.UseFont = false;
            this.xrLabel15.StylePriority.UseTextAlignment = false;
            this.xrLabel15.Text = "(Ký, họ tên)";
            this.xrLabel15.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel45
            // 
            this.xrLabel45.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrLabel45.LocationFloat = new DevExpress.Utils.PointFloat(0F, 224.375F);
            this.xrLabel45.Multiline = true;
            this.xrLabel45.Name = "xrLabel45";
            this.xrLabel45.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel45.SizeF = new System.Drawing.SizeF(371F, 25F);
            this.xrLabel45.StylePriority.UseFont = false;
            this.xrLabel45.StylePriority.UseTextAlignment = false;
            this.xrLabel45.Text = "Người đặt hàng";
            this.xrLabel45.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel48
            // 
            this.xrLabel48.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrLabel48.LocationFloat = new DevExpress.Utils.PointFloat(373F, 224.375F);
            this.xrLabel48.Multiline = true;
            this.xrLabel48.Name = "xrLabel48";
            this.xrLabel48.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel48.SizeF = new System.Drawing.SizeF(371F, 25F);
            this.xrLabel48.StylePriority.UseFont = false;
            this.xrLabel48.StylePriority.UseTextAlignment = false;
            this.xrLabel48.Text = "TP Vật tư";
            this.xrLabel48.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel34
            // 
            this.xrLabel34.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel34.LocationFloat = new DevExpress.Utils.PointFloat(0F, 125F);
            this.xrLabel34.Name = "xrLabel34";
            this.xrLabel34.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel34.SizeF = new System.Drawing.SizeF(150.34F, 25F);
            this.xrLabel34.StylePriority.UseFont = false;
            this.xrLabel34.StylePriority.UseTextAlignment = false;
            this.xrLabel34.Text = "Địa điểm giao hàng :";
            this.xrLabel34.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // diadiem
            // 
            this.diadiem.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "diadiem")});
            this.diadiem.Font = new System.Drawing.Font("Arial", 10F);
            this.diadiem.LocationFloat = new DevExpress.Utils.PointFloat(150.34F, 125F);
            this.diadiem.Name = "diadiem";
            this.diadiem.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.diadiem.SizeF = new System.Drawing.SizeF(954.6598F, 25.00002F);
            this.diadiem.StylePriority.UseFont = false;
            this.diadiem.StylePriority.UseTextAlignment = false;
            this.diadiem.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // thoigian
            // 
            this.thoigian.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "thoigian", "{0:dd/MM/yyyy}")});
            this.thoigian.Font = new System.Drawing.Font("Arial", 10F);
            this.thoigian.LocationFloat = new DevExpress.Utils.PointFloat(150.3441F, 100F);
            this.thoigian.Name = "thoigian";
            this.thoigian.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.thoigian.SizeF = new System.Drawing.SizeF(200.6013F, 24.99991F);
            this.thoigian.StylePriority.UseFont = false;
            this.thoigian.StylePriority.UseTextAlignment = false;
            this.thoigian.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel30
            // 
            this.xrLabel30.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel30.LocationFloat = new DevExpress.Utils.PointFloat(0.0001011473F, 100F);
            this.xrLabel30.Name = "xrLabel30";
            this.xrLabel30.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel30.SizeF = new System.Drawing.SizeF(150.34F, 25F);
            this.xrLabel30.StylePriority.UseFont = false;
            this.xrLabel30.StylePriority.UseTextAlignment = false;
            this.xrLabel30.Text = "Thời gian giao hàng :";
            this.xrLabel30.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrTable2
            // 
            this.xrTable2.Font = new System.Drawing.Font("Arial", 10F);
            this.xrTable2.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.xrTable2.Name = "xrTable2";
            this.xrTable2.Padding = new DevExpress.XtraPrinting.PaddingInfo(3, 3, 3, 3, 100F);
            this.xrTable2.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow2});
            this.xrTable2.SizeF = new System.Drawing.SizeF(1115F, 25F);
            this.xrTable2.StylePriority.UseFont = false;
            this.xrTable2.StylePriority.UsePadding = false;
            // 
            // xrTableRow2
            // 
            this.xrTableRow2.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell7,
            this.xrTableCell1,
            this.xrTableCell4,
            this.tong_sl,
            this.xrTableCell2,
            this.tong_tien});
            this.xrTableRow2.Name = "xrTableRow2";
            this.xrTableRow2.Weight = 1D;
            // 
            // xrTableCell7
            // 
            this.xrTableCell7.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrTableCell7.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrTableCell7.Name = "xrTableCell7";
            this.xrTableCell7.StylePriority.UseBorders = false;
            this.xrTableCell7.StylePriority.UseFont = false;
            this.xrTableCell7.StylePriority.UseTextAlignment = false;
            this.xrTableCell7.Text = "Tổng cộng :";
            this.xrTableCell7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.xrTableCell7.Weight = 1.205001109722585D;
            // 
            // xrTableCell1
            // 
            this.xrTableCell1.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrTableCell1.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrTableCell1.Multiline = true;
            this.xrTableCell1.Name = "xrTableCell1";
            this.xrTableCell1.StylePriority.UseBorders = false;
            this.xrTableCell1.StylePriority.UseFont = false;
            this.xrTableCell1.StylePriority.UseTextAlignment = false;
            this.xrTableCell1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.xrTableCell1.Weight = 0.60611536184158588D;
            // 
            // xrTableCell4
            // 
            this.xrTableCell4.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrTableCell4.Name = "xrTableCell4";
            this.xrTableCell4.StylePriority.UseBorders = false;
            this.xrTableCell4.Weight = 0.22423871672314188D;
            // 
            // tong_sl
            // 
            this.tong_sl.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.tong_sl.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.tong_sl.Name = "tong_sl";
            this.tong_sl.StylePriority.UseBorders = false;
            this.tong_sl.StylePriority.UseFont = false;
            this.tong_sl.StylePriority.UseTextAlignment = false;
            this.tong_sl.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.tong_sl.Weight = 0.46272959796544139D;
            // 
            // xrTableCell2
            // 
            this.xrTableCell2.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrTableCell2.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrTableCell2.Multiline = true;
            this.xrTableCell2.Name = "xrTableCell2";
            this.xrTableCell2.StylePriority.UseBorders = false;
            this.xrTableCell2.StylePriority.UseFont = false;
            this.xrTableCell2.StylePriority.UseTextAlignment = false;
            this.xrTableCell2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrTableCell2.Weight = 0.46664595946744536D;
            // 
            // tong_tien
            // 
            this.tong_tien.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.tong_tien.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "thanhtien")});
            this.tong_tien.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.tong_tien.Name = "tong_tien";
            this.tong_tien.StylePriority.UseBorders = false;
            this.tong_tien.StylePriority.UseFont = false;
            this.tong_tien.StylePriority.UseTextAlignment = false;
            xrSummary2.FormatString = "{0:#,#0.00}";
            xrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
            this.tong_tien.Summary = xrSummary2;
            this.tong_tien.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.tong_tien.Weight = 0.46323720845674754D;
            this.tong_tien.SummaryGetResult += new DevExpress.XtraReports.UI.SummaryGetResultHandler(this.tong_tien_SummaryGetResult);
            this.tong_tien.SummaryReset += new System.EventHandler(this.tong_tien_SummaryReset);
            this.tong_tien.SummaryRowChanged += new System.EventHandler(this.tong_tien_SummaryRowChanged);
            // 
            // PageHeader
            // 
            this.PageHeader.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.PageHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTable3});
            this.PageHeader.HeightF = 25F;
            this.PageHeader.Name = "PageHeader";
            this.PageHeader.StylePriority.UseBorders = false;
            // 
            // xrTable3
            // 
            this.xrTable3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
            this.xrTable3.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrTable3.LocationFloat = new DevExpress.Utils.PointFloat(0.0001011473F, 0F);
            this.xrTable3.Name = "xrTable3";
            this.xrTable3.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow3});
            this.xrTable3.SizeF = new System.Drawing.SizeF(1115F, 25F);
            this.xrTable3.StylePriority.UseBackColor = false;
            this.xrTable3.StylePriority.UseFont = false;
            this.xrTable3.StylePriority.UseTextAlignment = false;
            this.xrTable3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrTableRow3
            // 
            this.xrTableRow3.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell3,
            this.xrTableCell5,
            this.xrTableCell6,
            this.xrTableCell8,
            this.xrTableCell9,
            this.xrTableCell10,
            this.xrTableCell11,
            this.xrTableCell12});
            this.xrTableRow3.Name = "xrTableRow3";
            this.xrTableRow3.Weight = 1D;
            // 
            // xrTableCell3
            // 
            this.xrTableCell3.Name = "xrTableCell3";
            this.xrTableCell3.Text = "STT";
            this.xrTableCell3.Weight = 0.45580001776314633D;
            // 
            // xrTableCell5
            // 
            this.xrTableCell5.Name = "xrTableCell5";
            this.xrTableCell5.Text = "Mã Vật Tư ";
            this.xrTableCell5.Weight = 1.3147000122070314D;
            // 
            // xrTableCell6
            // 
            this.xrTableCell6.Name = "xrTableCell6";
            this.xrTableCell6.Text = "Tên Vật Tư";
            this.xrTableCell6.Weight = 2.1588998413086018D;
            // 
            // xrTableCell8
            // 
            this.xrTableCell8.Name = "xrTableCell8";
            this.xrTableCell8.Text = "Quy Cách";
            this.xrTableCell8.Weight = 1.9679002380370918D;
            // 
            // xrTableCell9
            // 
            this.xrTableCell9.Name = "xrTableCell9";
            this.xrTableCell9.Text = "ĐVT";
            this.xrTableCell9.Weight = 0.73019950866701289D;
            // 
            // xrTableCell10
            // 
            this.xrTableCell10.Name = "xrTableCell10";
            this.xrTableCell10.Text = "Số lượng";
            this.xrTableCell10.Weight = 1.5067003631591549D;
            // 
            // xrTableCell11
            // 
            this.xrTableCell11.Name = "xrTableCell11";
            this.xrTableCell11.Text = "Đơn giá";
            this.xrTableCell11.Weight = 1.5190000915527266D;
            // 
            // xrTableCell12
            // 
            this.xrTableCell12.Name = "xrTableCell12";
            this.xrTableCell12.Text = "Thành tiền";
            this.xrTableCell12.Weight = 1.4967993169536673D;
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
            this.Margins = new System.Drawing.Printing.Margins(28, 26, 0, 2);
            this.PageHeight = 827;
            this.PageWidth = 1169;
            this.PaperKind = System.Drawing.Printing.PaperKind.A4;
            this.Version = "21.2";
            ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        decimal totalUnits = 0;
        decimal totalUnits1 = 0;
        decimal totalUnits2 = 0;

        private void tong_tien_SummaryRowChanged(object sender, EventArgs e)
        {
            //totalUnits += Convert.ToDecimal(GetCurrentColumnValue("thanhtien"));
        }

        private void tong_tien_SummaryReset(object sender, EventArgs e)
        {
            //totalUnits = 0;
        }

        private void tong_tien_SummaryGetResult(object sender, SummaryGetResultEventArgs e)
        {
            //e.Result = VNN_VariablePublic.autoRound(totalUnits, 4);
            // e.Handled = true;
        }

        private void tong_tien_thue_SummaryRowChanged(object sender, EventArgs e)
        {
            // totalUnits1 += Convert.ToDecimal(GetCurrentColumnValue("thanhtien"));
        }

        private void tong_tien_thue_SummaryReset(object sender, EventArgs e)
        {
            //totalUnits1 = 0;
        }

        private void tong_tien_thue_SummaryGetResult(object sender, SummaryGetResultEventArgs e)
        {
            // e.Result = VNN_VariablePublic.autoRound(totalUnits, 4);
            //   e.Handled = true;
        }*/

    /*private DevExpress.XtraReports.UI.DetailBand Detail;
	private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
	private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
	private ReportHeaderBand ReportHeader;
	private ReportFooterBand ReportFooter;
	private XRLabel xrLabel2;
	private XRLabel xrLabel7;
	private XRLabel xrLabel9;
	private PageHeaderBand PageHeader;
	private XRLabel xrLabel10;
	private XRLabel dienthoai;
	private XRLabel doitac;
	private XRLabel xrLabel19;
	private XRTable xrTable2;
	private XRTableRow xrTableRow2;
	private XRTableCell xrTableCell7;
	private XRTableCell xrTableCell4;
	private XRTableCell tong_sl;
	private XRTableCell tong_tien;
	private XRLabel xrLabel34;
	private XRLabel xrLabel35;
	private XRLabel diadiem;
	private XRLabel thoigian;
	private XRLabel xrLabel30;
	private XRLabel xrLabel45;
	private XRLabel xrLabel48;
	private XRLabel xrLabel13;
	private XRLabel xrLabel15;
	private XRLabel xrLabel17;
	private XRLabel xrLabel18;
	private XRLabel xrLabel20;
	private XRTable xrTable1;
	private XRTableRow xrTableRow1;
	private XRTableCell tt;
	private XRTableCell ma;
	private XRTableCell ten;
	private XRTableCell dvt;
	private XRTableCell SL;
	private XRTableCell dongia;
	private XRTableCell thanhtien;
	private XRLabel xrLabel27;
	private XRLabel tong_tien_hang;
	private XRLabel xrLabel22;
	private XRLabel xrLabel4;
	private XRLabel so;
	private XRLabel xrLabel3;
	private XRLabel ngay;
	private XRLabel xrLabel1;
	private XRLabel nguoilienhe;
	private XRLabel xrLabel14;
	private XRLabel xrLabel16;
	private XRLabel xrLabel29;
	private XRLabel fax;
	private XRTableCell quycach;
	private XRTableCell xrTableCell1;
	private XRTableCell xrTableCell2;
	private XRLabel tong_thue;
	private XRLabel xrLabel5;
	private XRLabel xrLabel8;
	private XRLabel tienchu;
	private XRLabel diadiem_cuoi;
	private XRLabel xrLabel32;
	private XRLabel xrLabel31;
	private XRLabel xrLabel21;
	private XRLabel xrLabel33;
	private XRTable xrTable3;
	private XRTableRow xrTableRow3;
	private XRTableCell xrTableCell3;
	private XRTableCell xrTableCell5;
	private XRTableCell xrTableCell6;
	private XRTableCell xrTableCell8;
	private XRTableCell xrTableCell9;
	private XRTableCell xrTableCell10;
	private XRTableCell xrTableCell11;
	private XRTableCell xrTableCell12;
	private XRPictureBox logo;

	/// <summary>
	/// Required designer variable.
	/// </summary>
	private System.ComponentModel.IContainer components = null;

	public donMuaHang()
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
		this.xrTable1 = new DevExpress.XtraReports.UI.XRTable();
		this.xrTableRow1 = new DevExpress.XtraReports.UI.XRTableRow();
		this.tt = new DevExpress.XtraReports.UI.XRTableCell();
		this.ma = new DevExpress.XtraReports.UI.XRTableCell();
		this.ten = new DevExpress.XtraReports.UI.XRTableCell();
		this.quycach = new DevExpress.XtraReports.UI.XRTableCell();
		this.dvt = new DevExpress.XtraReports.UI.XRTableCell();
		this.SL = new DevExpress.XtraReports.UI.XRTableCell();
		this.dongia = new DevExpress.XtraReports.UI.XRTableCell();
		this.thanhtien = new DevExpress.XtraReports.UI.XRTableCell();
		this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
		this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
		this.ReportHeader = new DevExpress.XtraReports.UI.ReportHeaderBand();
		this.xrLabel16 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel29 = new DevExpress.XtraReports.UI.XRLabel();
		this.logo = new DevExpress.XtraReports.UI.XRPictureBox();
		this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
		this.nguoilienhe = new DevExpress.XtraReports.UI.XRLabel();
		this.so = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel3 = new DevExpress.XtraReports.UI.XRLabel();
		this.ngay = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel17 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel18 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel20 = new DevExpress.XtraReports.UI.XRLabel();
		this.doitac = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel19 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel14 = new DevExpress.XtraReports.UI.XRLabel();
		this.fax = new DevExpress.XtraReports.UI.XRLabel();
		this.dienthoai = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel10 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel9 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel7 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel2 = new DevExpress.XtraReports.UI.XRLabel();
		this.ReportFooter = new DevExpress.XtraReports.UI.ReportFooterBand();
		this.xrLabel35 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel33 = new DevExpress.XtraReports.UI.XRLabel();
		this.diadiem_cuoi = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel32 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel31 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel21 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel8 = new DevExpress.XtraReports.UI.XRLabel();
		this.tienchu = new DevExpress.XtraReports.UI.XRLabel();
		this.tong_thue = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel5 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel22 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel4 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel27 = new DevExpress.XtraReports.UI.XRLabel();
		this.tong_tien_hang = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel13 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel15 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel45 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel48 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel34 = new DevExpress.XtraReports.UI.XRLabel();
		this.diadiem = new DevExpress.XtraReports.UI.XRLabel();
		this.thoigian = new DevExpress.XtraReports.UI.XRLabel();
		this.xrLabel30 = new DevExpress.XtraReports.UI.XRLabel();
		this.xrTable2 = new DevExpress.XtraReports.UI.XRTable();
		this.xrTableRow2 = new DevExpress.XtraReports.UI.XRTableRow();
		this.xrTableCell7 = new DevExpress.XtraReports.UI.XRTableCell();
		this.xrTableCell1 = new DevExpress.XtraReports.UI.XRTableCell();
		this.xrTableCell4 = new DevExpress.XtraReports.UI.XRTableCell();
		this.tong_sl = new DevExpress.XtraReports.UI.XRTableCell();
		this.xrTableCell2 = new DevExpress.XtraReports.UI.XRTableCell();
		this.tong_tien = new DevExpress.XtraReports.UI.XRTableCell();
		this.PageHeader = new DevExpress.XtraReports.UI.PageHeaderBand();
		this.xrTable3 = new DevExpress.XtraReports.UI.XRTable();
		this.xrTableRow3 = new DevExpress.XtraReports.UI.XRTableRow();
		this.xrTableCell3 = new DevExpress.XtraReports.UI.XRTableCell();
		this.xrTableCell5 = new DevExpress.XtraReports.UI.XRTableCell();
		this.xrTableCell6 = new DevExpress.XtraReports.UI.XRTableCell();
		this.xrTableCell8 = new DevExpress.XtraReports.UI.XRTableCell();
		this.xrTableCell9 = new DevExpress.XtraReports.UI.XRTableCell();
		this.xrTableCell10 = new DevExpress.XtraReports.UI.XRTableCell();
		this.xrTableCell11 = new DevExpress.XtraReports.UI.XRTableCell();
		this.xrTableCell12 = new DevExpress.XtraReports.UI.XRTableCell();
		((System.ComponentModel.ISupportInitialize)(this.xrTable1)).BeginInit();
		((System.ComponentModel.ISupportInitialize)(this.xrTable2)).BeginInit();
		((System.ComponentModel.ISupportInitialize)(this.xrTable3)).BeginInit();
		((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
		// 
		// Detail
		// 
		this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
		this.xrTable1});
		this.Detail.Dpi = 100F;
		this.Detail.HeightF = 50F;
		this.Detail.Name = "Detail";
		this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
		this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
		// 
		// xrTable1
		// 
		this.xrTable1.Dpi = 100F;
		this.xrTable1.Font = new System.Drawing.Font("Arial", 10F);
		this.xrTable1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
		this.xrTable1.Name = "xrTable1";
		this.xrTable1.Padding = new DevExpress.XtraPrinting.PaddingInfo(3, 3, 3, 3, 100F);
		this.xrTable1.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
		this.xrTableRow1});
		this.xrTable1.SizeF = new System.Drawing.SizeF(1115F, 50F);
		this.xrTable1.StylePriority.UseFont = false;
		this.xrTable1.StylePriority.UsePadding = false;
		// 
		// xrTableRow1
		// 
		this.xrTableRow1.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
		this.tt,
		this.ma,
		this.ten,
		this.quycach,
		this.dvt,
		this.SL,
		this.dongia,
		this.thanhtien});
		this.xrTableRow1.Dpi = 100F;
		this.xrTableRow1.Name = "xrTableRow1";
		this.xrTableRow1.Weight = 1D;
		// 
		// tt
		// 
		this.tt.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.tt.Dpi = 100F;
		this.tt.Name = "tt";
		this.tt.StylePriority.UseBorders = false;
		this.tt.StylePriority.UseTextAlignment = false;
		xrSummary1.Func = DevExpress.XtraReports.UI.SummaryFunc.RecordNumber;
		xrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
		this.tt.Summary = xrSummary1;
		this.tt.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		this.tt.Weight = 0.158568111586023D;
		// 
		// ma
		// 
		this.ma.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.ma.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "ma")});
		this.ma.Dpi = 100F;
		this.ma.Name = "ma";
		this.ma.StylePriority.UseBorders = false;
		this.ma.StylePriority.UseTextAlignment = false;
		this.ma.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		this.ma.Weight = 0.46760504996202917D;
		// 
		// ten
		// 
		this.ten.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.ten.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "ten")});
		this.ten.Dpi = 100F;
		this.ten.Multiline = true;
		this.ten.Name = "ten";
		this.ten.StylePriority.UseBorders = false;
		this.ten.StylePriority.UseTextAlignment = false;
		this.ten.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		this.ten.Weight = 0.76784666835198068D;
		// 
		// quycach
		// 
		this.quycach.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.quycach.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "quycach")});
		this.quycach.Dpi = 100F;
		this.quycach.Multiline = true;
		this.quycach.Name = "quycach";
		this.quycach.StylePriority.UseBorders = false;
		this.quycach.StylePriority.UseTextAlignment = false;
		this.quycach.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		this.quycach.Weight = 0.69992395729566215D;
		// 
		// dvt
		// 
		this.dvt.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.dvt.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "dvt")});
		this.dvt.Dpi = 100F;
		this.dvt.Name = "dvt";
		this.dvt.StylePriority.UseBorders = false;
		this.dvt.StylePriority.UseTextAlignment = false;
		this.dvt.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		this.dvt.Weight = 0.25969690890551345D;
		// 
		// SL
		// 
		this.SL.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.SL.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "sl", "{0:#,#0.00}")});
		this.SL.Dpi = 100F;
		this.SL.Name = "SL";
		this.SL.StylePriority.UseBorders = false;
		this.SL.StylePriority.UseTextAlignment = false;
		this.SL.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
		this.SL.Weight = 0.535900716911064D;
		// 
		// dongia
		// 
		this.dongia.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.dongia.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "dongia", "{0:#,#0.00}")});
		this.dongia.Dpi = 100F;
		this.dongia.Name = "dongia";
		this.dongia.StylePriority.UseBorders = false;
		this.dongia.StylePriority.UseTextAlignment = false;
		this.dongia.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
		this.dongia.Weight = 0.540242140559466D;
		// 
		// thanhtien
		// 
		this.thanhtien.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right) 
		| DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.thanhtien.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "thanhtien", "{0:#,#0.00}")});
		this.thanhtien.Dpi = 100F;
		this.thanhtien.Name = "thanhtien";
		this.thanhtien.StylePriority.UseBorders = false;
		this.thanhtien.StylePriority.UseTextAlignment = false;
		this.thanhtien.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
		this.thanhtien.Weight = 0.5359015460479446D;
		// 
		// TopMargin
		// 
		this.TopMargin.Dpi = 100F;
		this.TopMargin.HeightF = 0F;
		this.TopMargin.Name = "TopMargin";
		this.TopMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
		this.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
		// 
		// BottomMargin
		// 
		this.BottomMargin.Dpi = 100F;
		this.BottomMargin.HeightF = 1.666641F;
		this.BottomMargin.Name = "BottomMargin";
		this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
		this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
		// 
		// ReportHeader
		// 
		this.ReportHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
		this.xrLabel16,
		this.xrLabel29,
		this.logo,
		this.xrLabel1,
		this.nguoilienhe,
		this.so,
		this.xrLabel3,
		this.ngay,
		this.xrLabel17,
		this.xrLabel18,
		this.xrLabel20,
		this.doitac,
		this.xrLabel19,
		this.xrLabel14,
		this.fax,
		this.dienthoai,
		this.xrLabel10,
		this.xrLabel9,
		this.xrLabel7,
		this.xrLabel2});
		this.ReportHeader.Dpi = 100F;
		this.ReportHeader.HeightF = 237.9146F;
		this.ReportHeader.Name = "ReportHeader";
		// 
		// xrLabel16
		// 
		this.xrLabel16.Dpi = 100F;
		this.xrLabel16.Font = new System.Drawing.Font("Arial", 10F);
		this.xrLabel16.LocationFloat = new DevExpress.Utils.PointFloat(826.3315F, 166.7083F);
		this.xrLabel16.Name = "xrLabel16";
		this.xrLabel16.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel16.SizeF = new System.Drawing.SizeF(127.5136F, 20.99995F);
		this.xrLabel16.StylePriority.UseFont = false;
		this.xrLabel16.StylePriority.UseTextAlignment = false;
		this.xrLabel16.Text = "Ngày tạo đơn hàng:";
		this.xrLabel16.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// xrLabel29
		// 
		this.xrLabel29.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "ngaytao")});
		this.xrLabel29.Dpi = 100F;
		this.xrLabel29.Font = new System.Drawing.Font("Arial", 10F);
		this.xrLabel29.LocationFloat = new DevExpress.Utils.PointFloat(953.8451F, 166.7083F);
		this.xrLabel29.Name = "xrLabel29";
		this.xrLabel29.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel29.SizeF = new System.Drawing.SizeF(157.1545F, 20.99997F);
		this.xrLabel29.StylePriority.UseFont = false;
		this.xrLabel29.StylePriority.UseTextAlignment = false;
		this.xrLabel29.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// logo
		// 
		this.logo.Borders = DevExpress.XtraPrinting.BorderSide.None;
		this.logo.Dpi = 100F;
		//this.logo.ImageUrl = "http://eman2019.vinhgia.com/eman/upload/2d329184c2344d11b5fa218f5490b12e1.png";
		this.logo.ImageUrl = "http://eman2019.vinhgia.com/eman_new/upload/2d329184c2344d11b5fa218f5490b12e1.png";
		this.logo.LocationFloat = new DevExpress.Utils.PointFloat(9.999998F, 0F);
		this.logo.Name = "logo";
		this.logo.SizeF = new System.Drawing.SizeF(123.9583F, 31.25F);
		this.logo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.AutoSize;
		this.logo.StylePriority.UseBorders = false;
		// 
		// xrLabel1
		// 
		this.xrLabel1.Dpi = 100F;
		this.xrLabel1.Font = new System.Drawing.Font("Arial", 10F);
		this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(603.2502F, 187.7082F);
		this.xrLabel1.Name = "xrLabel1";
		this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel1.SizeF = new System.Drawing.SizeF(96.92078F, 22.99998F);
		this.xrLabel1.StylePriority.UseFont = false;
		this.xrLabel1.StylePriority.UseTextAlignment = false;
		this.xrLabel1.Text = "Người liên hệ:";
		this.xrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// nguoilienhe
		// 
		this.nguoilienhe.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "nguoilienhe")});
		this.nguoilienhe.Dpi = 100F;
		this.nguoilienhe.Font = new System.Drawing.Font("Arial", 10F);
		this.nguoilienhe.LocationFloat = new DevExpress.Utils.PointFloat(700.171F, 187.7082F);
		this.nguoilienhe.Name = "nguoilienhe";
		this.nguoilienhe.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.nguoilienhe.SizeF = new System.Drawing.SizeF(414.8281F, 22.99997F);
		this.nguoilienhe.StylePriority.UseFont = false;
		this.nguoilienhe.StylePriority.UseTextAlignment = false;
		this.nguoilienhe.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// so
		// 
		this.so.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "so")});
		this.so.Dpi = 100F;
		this.so.Font = new System.Drawing.Font("Arial", 10F);
		this.so.LocationFloat = new DevExpress.Utils.PointFloat(301.7301F, 141.7083F);
		this.so.Name = "so";
		this.so.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.so.SizeF = new System.Drawing.SizeF(509.5381F, 20.99997F);
		this.so.StylePriority.UseFont = false;
		this.so.StylePriority.UseTextAlignment = false;
		this.so.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel3
		// 
		this.xrLabel3.Dpi = 100F;
		this.xrLabel3.Font = new System.Drawing.Font("Arial", 10F);
		this.xrLabel3.LocationFloat = new DevExpress.Utils.PointFloat(826.3315F, 141.7083F);
		this.xrLabel3.Name = "xrLabel3";
		this.xrLabel3.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel3.SizeF = new System.Drawing.SizeF(123.6379F, 20.99995F);
		this.xrLabel3.StylePriority.UseFont = false;
		this.xrLabel3.StylePriority.UseTextAlignment = false;
		this.xrLabel3.Text = "Ngày in:";
		this.xrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// ngay
		// 
		this.ngay.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "ngay", "{0:dd/MM/yyyy}")});
		this.ngay.Dpi = 100F;
		this.ngay.Font = new System.Drawing.Font("Arial", 10F);
		this.ngay.LocationFloat = new DevExpress.Utils.PointFloat(949.9694F, 141.7083F);
		this.ngay.Name = "ngay";
		this.ngay.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.ngay.SizeF = new System.Drawing.SizeF(162.1548F, 20.99997F);
		this.ngay.StylePriority.UseFont = false;
		this.ngay.StylePriority.UseTextAlignment = false;
		this.ngay.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// xrLabel17
		// 
		this.xrLabel17.Dpi = 100F;
		this.xrLabel17.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
		this.xrLabel17.ForeColor = System.Drawing.Color.Black;
		this.xrLabel17.LocationFloat = new DevExpress.Utils.PointFloat(195.1533F, 0F);
		this.xrLabel17.Multiline = true;
		this.xrLabel17.Name = "xrLabel17";
		this.xrLabel17.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel17.SizeF = new System.Drawing.SizeF(774.1511F, 38.54167F);
		this.xrLabel17.StylePriority.UseFont = false;
		this.xrLabel17.StylePriority.UseForeColor = false;
		this.xrLabel17.StylePriority.UseTextAlignment = false;
		this.xrLabel17.Text = "VINH GIA COMPANY LIMITED";
		this.xrLabel17.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel18
		// 
		this.xrLabel18.Dpi = 100F;
		this.xrLabel18.Font = new System.Drawing.Font("Arial", 11F);
		this.xrLabel18.ForeColor = System.Drawing.Color.Black;
		this.xrLabel18.LocationFloat = new DevExpress.Utils.PointFloat(0F, 38.54168F);
		this.xrLabel18.Multiline = true;
		this.xrLabel18.Name = "xrLabel18";
		this.xrLabel18.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel18.SizeF = new System.Drawing.SizeF(1115F, 45.19783F);
		this.xrLabel18.StylePriority.UseFont = false;
		this.xrLabel18.StylePriority.UseForeColor = false;
		this.xrLabel18.StylePriority.UseTextAlignment = false;
		this.xrLabel18.Text = "Northern Chu Lai Industrial Zone, Tam Hiep Community, Nui Thanh Ward, Quang Nam P" +
"rovince, Viet Nam\r\nTel.: (84-235) 3567393   Fax:  (84-235) 3567494  Email: vinhg" +
"iachulai@yahoo.com\r\n";
		this.xrLabel18.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
		// 
		// xrLabel20
		// 
		this.xrLabel20.Dpi = 100F;
		this.xrLabel20.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
		this.xrLabel20.LocationFloat = new DevExpress.Utils.PointFloat(0F, 83.73952F);
		this.xrLabel20.Multiline = true;
		this.xrLabel20.Name = "xrLabel20";
		this.xrLabel20.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel20.SizeF = new System.Drawing.SizeF(1115F, 19.42712F);
		this.xrLabel20.StylePriority.UseFont = false;
		this.xrLabel20.StylePriority.UseTextAlignment = false;
		this.xrLabel20.Text = "_______________________________________________________________________________";
		this.xrLabel20.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
		// 
		// doitac
		// 
		this.doitac.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "doitac")});
		this.doitac.Dpi = 100F;
		this.doitac.Font = new System.Drawing.Font("Arial", 10F);
		this.doitac.LocationFloat = new DevExpress.Utils.PointFloat(82.13842F, 162.7083F);
		this.doitac.Name = "doitac";
		this.doitac.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.doitac.SizeF = new System.Drawing.SizeF(361.3741F, 25F);
		this.doitac.StylePriority.UseFont = false;
		this.doitac.StylePriority.UseTextAlignment = false;
		this.doitac.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// xrLabel19
		// 
		this.xrLabel19.Dpi = 100F;
		this.xrLabel19.Font = new System.Drawing.Font("Arial", 10F);
		this.xrLabel19.LocationFloat = new DevExpress.Utils.PointFloat(1.403281F, 162.7083F);
		this.xrLabel19.Name = "xrLabel19";
		this.xrLabel19.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel19.SizeF = new System.Drawing.SizeF(80.13838F, 25F);
		this.xrLabel19.StylePriority.UseFont = false;
		this.xrLabel19.StylePriority.UseTextAlignment = false;
		this.xrLabel19.Text = "Kính gửi:";
		this.xrLabel19.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// xrLabel14
		// 
		this.xrLabel14.Dpi = 100F;
		this.xrLabel14.Font = new System.Drawing.Font("Arial", 10F);
		this.xrLabel14.LocationFloat = new DevExpress.Utils.PointFloat(301.7301F, 187.7082F);
		this.xrLabel14.Name = "xrLabel14";
		this.xrLabel14.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel14.SizeF = new System.Drawing.SizeF(40.58267F, 22.99997F);
		this.xrLabel14.StylePriority.UseFont = false;
		this.xrLabel14.StylePriority.UseTextAlignment = false;
		this.xrLabel14.Text = "Fax:";
		this.xrLabel14.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// fax
		// 
		this.fax.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "fax")});
		this.fax.Dpi = 100F;
		this.fax.Font = new System.Drawing.Font("Arial", 10F);
		this.fax.LocationFloat = new DevExpress.Utils.PointFloat(342.3136F, 187.7082F);
		this.fax.Name = "fax";
		this.fax.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.fax.SizeF = new System.Drawing.SizeF(260.9366F, 22.99997F);
		this.fax.StylePriority.UseFont = false;
		this.fax.StylePriority.UseTextAlignment = false;
		this.fax.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// dienthoai
		// 
		this.dienthoai.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "dienthoai")});
		this.dienthoai.Dpi = 100F;
		this.dienthoai.Font = new System.Drawing.Font("Arial", 10F);
		this.dienthoai.LocationFloat = new DevExpress.Utils.PointFloat(82.15338F, 187.7083F);
		this.dienthoai.Name = "dienthoai";
		this.dienthoai.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.dienthoai.SizeF = new System.Drawing.SizeF(218.5775F, 22.99997F);
		this.dienthoai.StylePriority.UseFont = false;
		this.dienthoai.StylePriority.UseTextAlignment = false;
		this.dienthoai.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// xrLabel10
		// 
		this.xrLabel10.Dpi = 100F;
		this.xrLabel10.Font = new System.Drawing.Font("Arial", 10F);
		this.xrLabel10.LocationFloat = new DevExpress.Utils.PointFloat(2.000041F, 187.7083F);
		this.xrLabel10.Name = "xrLabel10";
		this.xrLabel10.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel10.SizeF = new System.Drawing.SizeF(80.13837F, 22.99997F);
		this.xrLabel10.StylePriority.UseFont = false;
		this.xrLabel10.StylePriority.UseTextAlignment = false;
		this.xrLabel10.Text = "Điện thoại:";
		this.xrLabel10.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// xrLabel9
		// 
		this.xrLabel9.Dpi = 100F;
		this.xrLabel9.Font = new System.Drawing.Font("Arial", 10F);
		this.xrLabel9.LocationFloat = new DevExpress.Utils.PointFloat(2.000041F, 210.7082F);
		this.xrLabel9.Name = "xrLabel9";
		this.xrLabel9.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel9.SizeF = new System.Drawing.SizeF(1113F, 27.20618F);
		this.xrLabel9.StylePriority.UseFont = false;
		this.xrLabel9.StylePriority.UseTextAlignment = false;
		this.xrLabel9.Text = "Kính đề nghị quí công ty cung cấp cho chúng tôi các mặt hàng theo chi tiết sau:";
		this.xrLabel9.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// xrLabel7
		// 
		this.xrLabel7.Dpi = 100F;
		this.xrLabel7.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
		this.xrLabel7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(128)))), ((int)(((byte)(192)))));
		this.xrLabel7.LocationFloat = new DevExpress.Utils.PointFloat(0F, 103.1666F);
		this.xrLabel7.Multiline = true;
		this.xrLabel7.Name = "xrLabel7";
		this.xrLabel7.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel7.SizeF = new System.Drawing.SizeF(1115F, 38.54168F);
		this.xrLabel7.StylePriority.UseFont = false;
		this.xrLabel7.StylePriority.UseForeColor = false;
		this.xrLabel7.StylePriority.UseTextAlignment = false;
		this.xrLabel7.Text = "PHIẾU ĐẶT MUA VẬT TƯ";
		this.xrLabel7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel2
		// 
		this.xrLabel2.Dpi = 100F;
		this.xrLabel2.Font = new System.Drawing.Font("Arial", 10F);
		this.xrLabel2.LocationFloat = new DevExpress.Utils.PointFloat(969.3052F, 0F);
		this.xrLabel2.Name = "xrLabel2";
		this.xrLabel2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel2.SizeF = new System.Drawing.SizeF(145.6948F, 38.54168F);
		this.xrLabel2.StylePriority.UseFont = false;
		this.xrLabel2.StylePriority.UseTextAlignment = false;
		this.xrLabel2.Text = "Mẫu: 01/VT";
		this.xrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
		// 
		// ReportFooter
		// 
		this.ReportFooter.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
		this.xrLabel35,
		this.xrLabel33,
		this.diadiem_cuoi,
		this.xrLabel32,
		this.xrLabel31,
		this.xrLabel21,
		this.xrLabel8,
		this.tienchu,
		this.tong_thue,
		this.xrLabel5,
		this.xrLabel22,
		this.xrLabel4,
		this.xrLabel27,
		this.tong_tien_hang,
		this.xrLabel13,
		this.xrLabel15,
		this.xrLabel45,
		this.xrLabel48,
		this.xrLabel34,
		this.diadiem,
		this.thoigian,
		this.xrLabel30,
		this.xrTable2});
		this.ReportFooter.Dpi = 100F;
		this.ReportFooter.HeightF = 274.375F;
		this.ReportFooter.KeepTogether = true;
		this.ReportFooter.Name = "ReportFooter";
		// 
		// xrLabel35
		// 
		this.xrLabel35.Dpi = 100F;
		this.xrLabel35.Font = new System.Drawing.Font("Arial", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
		this.xrLabel35.LocationFloat = new DevExpress.Utils.PointFloat(0.3749847F, 199.375F);
		this.xrLabel35.Multiline = true;
		this.xrLabel35.Name = "xrLabel35";
		this.xrLabel35.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel35.SizeF = new System.Drawing.SizeF(587.7189F, 24.99997F);
		this.xrLabel35.StylePriority.UseFont = false;
		this.xrLabel35.StylePriority.UseTextAlignment = false;
		this.xrLabel35.Text = "             Yêu cầu trên tem phụ hiển thị ngày sản xuất và hạn sử dụng";
		this.xrLabel35.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// xrLabel33
		// 
		this.xrLabel33.Dpi = 100F;
		this.xrLabel33.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Italic);
		this.xrLabel33.LocationFloat = new DevExpress.Utils.PointFloat(1.903264F, 175F);
		this.xrLabel33.Multiline = true;
		this.xrLabel33.Name = "xrLabel33";
		this.xrLabel33.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel33.SizeF = new System.Drawing.SizeF(586.5656F, 24.375F);
		this.xrLabel33.StylePriority.UseFont = false;
		this.xrLabel33.StylePriority.UseTextAlignment = false;
		this.xrLabel33.Text = "*Lưu ý :Khi nhận được đơn hàng này,xin vui lòng xác nhận và fax lại cho công ty c" +
"húng tôi";
		this.xrLabel33.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// diadiem_cuoi
		// 
		this.diadiem_cuoi.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "diadiem_cuoi")});
		this.diadiem_cuoi.Dpi = 100F;
		this.diadiem_cuoi.Font = new System.Drawing.Font("Arial", 10F);
		this.diadiem_cuoi.LocationFloat = new DevExpress.Utils.PointFloat(290.7305F, 150F);
		this.diadiem_cuoi.Name = "diadiem_cuoi";
		this.diadiem_cuoi.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.diadiem_cuoi.SizeF = new System.Drawing.SizeF(814.2694F, 25.00002F);
		this.diadiem_cuoi.StylePriority.UseFont = false;
		this.diadiem_cuoi.StylePriority.UseTextAlignment = false;
		this.diadiem_cuoi.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// xrLabel32
		// 
		this.xrLabel32.Dpi = 100F;
		this.xrLabel32.Font = new System.Drawing.Font("Arial", 10F);
		this.xrLabel32.LocationFloat = new DevExpress.Utils.PointFloat(0F, 150F);
		this.xrLabel32.Name = "xrLabel32";
		this.xrLabel32.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel32.SizeF = new System.Drawing.SizeF(290.7305F, 25F);
		this.xrLabel32.StylePriority.UseFont = false;
		this.xrLabel32.StylePriority.UseTextAlignment = false;
		this.xrLabel32.Text = "Địa điểm nhận hàng và kiểm tra cuối cùng :";
		this.xrLabel32.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// xrLabel31
		// 
		this.xrLabel31.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "thanhtoan")});
		this.xrLabel31.Dpi = 100F;
		this.xrLabel31.Font = new System.Drawing.Font("Arial", 10F);
		this.xrLabel31.LocationFloat = new DevExpress.Utils.PointFloat(453.9102F, 100F);
		this.xrLabel31.Name = "xrLabel31";
		this.xrLabel31.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel31.SizeF = new System.Drawing.SizeF(169.34F, 25F);
		this.xrLabel31.StylePriority.UseFont = false;
		this.xrLabel31.StylePriority.UseTextAlignment = false;
		this.xrLabel31.Text = "Trả sau";
		this.xrLabel31.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// xrLabel21
		// 
		this.xrLabel21.Dpi = 100F;
		this.xrLabel21.Font = new System.Drawing.Font("Arial", 10F);
		this.xrLabel21.LocationFloat = new DevExpress.Utils.PointFloat(350.9454F, 100F);
		this.xrLabel21.Name = "xrLabel21";
		this.xrLabel21.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel21.SizeF = new System.Drawing.SizeF(102.9648F, 24.99991F);
		this.xrLabel21.StylePriority.UseFont = false;
		this.xrLabel21.StylePriority.UseTextAlignment = false;
		this.xrLabel21.Text = "Thanh toán:";
		this.xrLabel21.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// xrLabel8
		// 
		this.xrLabel8.Dpi = 100F;
		this.xrLabel8.Font = new System.Drawing.Font("Arial", 10F);
		this.xrLabel8.LocationFloat = new DevExpress.Utils.PointFloat(0F, 75.00002F);
		this.xrLabel8.Name = "xrLabel8";
		this.xrLabel8.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel8.SizeF = new System.Drawing.SizeF(150.3441F, 24.99998F);
		this.xrLabel8.StylePriority.UseFont = false;
		this.xrLabel8.StylePriority.UseTextAlignment = false;
		this.xrLabel8.Text = "Thành tiền:(bằng chữ): ";
		this.xrLabel8.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// tienchu
		// 
		this.tienchu.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "tienchu")});
		this.tienchu.Dpi = 100F;
		this.tienchu.Font = new System.Drawing.Font("Arial", 10F);
		this.tienchu.LocationFloat = new DevExpress.Utils.PointFloat(150.3441F, 75.00002F);
		this.tienchu.Name = "tienchu";
		this.tienchu.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.tienchu.SizeF = new System.Drawing.SizeF(662.0851F, 24.99997F);
		this.tienchu.StylePriority.UseFont = false;
		this.tienchu.StylePriority.UseTextAlignment = false;
		this.tienchu.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// tong_thue
		// 
		this.tong_thue.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "tong_thue", "{0:#,#0.00}")});
		this.tong_thue.Dpi = 100F;
		this.tong_thue.Font = new System.Drawing.Font("Arial", 11F);
		this.tong_thue.LocationFloat = new DevExpress.Utils.PointFloat(964.3248F, 25.00002F);
		this.tong_thue.Name = "tong_thue";
		this.tong_thue.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.tong_thue.SizeF = new System.Drawing.SizeF(150.6741F, 25F);
		this.tong_thue.StylePriority.UseFont = false;
		this.tong_thue.StylePriority.UseTextAlignment = false;
		this.tong_thue.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
		// 
		// xrLabel5
		// 
		this.xrLabel5.Dpi = 100F;
		this.xrLabel5.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
		this.xrLabel5.LocationFloat = new DevExpress.Utils.PointFloat(812.5413F, 50.00001F);
		this.xrLabel5.Name = "xrLabel5";
		this.xrLabel5.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel5.SizeF = new System.Drawing.SizeF(151.7838F, 25F);
		this.xrLabel5.StylePriority.UseFont = false;
		this.xrLabel5.StylePriority.UseTextAlignment = false;
		this.xrLabel5.Text = "Tổng tiền hàng : ";
		this.xrLabel5.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// xrLabel22
		// 
		this.xrLabel22.Dpi = 100F;
		this.xrLabel22.Font = new System.Drawing.Font("Arial", 10F);
		this.xrLabel22.LocationFloat = new DevExpress.Utils.PointFloat(744F, 249.375F);
		this.xrLabel22.Multiline = true;
		this.xrLabel22.Name = "xrLabel22";
		this.xrLabel22.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel22.SizeF = new System.Drawing.SizeF(371F, 25F);
		this.xrLabel22.StylePriority.UseFont = false;
		this.xrLabel22.StylePriority.UseTextAlignment = false;
		this.xrLabel22.Text = "(Ký, họ tên)";
		this.xrLabel22.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel4
		// 
		this.xrLabel4.Dpi = 100F;
		this.xrLabel4.Font = new System.Drawing.Font("Arial", 10F);
		this.xrLabel4.LocationFloat = new DevExpress.Utils.PointFloat(373F, 249.375F);
		this.xrLabel4.Multiline = true;
		this.xrLabel4.Name = "xrLabel4";
		this.xrLabel4.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel4.SizeF = new System.Drawing.SizeF(371F, 25F);
		this.xrLabel4.StylePriority.UseFont = false;
		this.xrLabel4.StylePriority.UseTextAlignment = false;
		this.xrLabel4.Text = "(Ký, họ tên)";
		this.xrLabel4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel27
		// 
		this.xrLabel27.Dpi = 100F;
		this.xrLabel27.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
		this.xrLabel27.LocationFloat = new DevExpress.Utils.PointFloat(812.541F, 25F);
		this.xrLabel27.Name = "xrLabel27";
		this.xrLabel27.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel27.SizeF = new System.Drawing.SizeF(151.7838F, 25F);
		this.xrLabel27.StylePriority.UseFont = false;
		this.xrLabel27.StylePriority.UseTextAlignment = false;
		this.xrLabel27.Text = "VAT :";
		this.xrLabel27.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// tong_tien_hang
		// 
		this.tong_tien_hang.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "tong_tien_hang", "{0:#,#0.00}")});
		this.tong_tien_hang.Dpi = 100F;
		this.tong_tien_hang.Font = new System.Drawing.Font("Arial", 11F);
		this.tong_tien_hang.LocationFloat = new DevExpress.Utils.PointFloat(964.3248F, 50.00001F);
		this.tong_tien_hang.Name = "tong_tien_hang";
		this.tong_tien_hang.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.tong_tien_hang.SizeF = new System.Drawing.SizeF(150.6741F, 25F);
		this.tong_tien_hang.StylePriority.UseFont = false;
		this.tong_tien_hang.StylePriority.UseTextAlignment = false;
		this.tong_tien_hang.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
		// 
		// xrLabel13
		// 
		this.xrLabel13.Dpi = 100F;
		this.xrLabel13.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
		this.xrLabel13.LocationFloat = new DevExpress.Utils.PointFloat(744F, 224.375F);
		this.xrLabel13.Multiline = true;
		this.xrLabel13.Name = "xrLabel13";
		this.xrLabel13.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel13.SizeF = new System.Drawing.SizeF(371F, 25F);
		this.xrLabel13.StylePriority.UseFont = false;
		this.xrLabel13.StylePriority.UseTextAlignment = false;
		this.xrLabel13.Text = "Xác nhận nhà cung cấp";
		this.xrLabel13.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel15
		// 
		this.xrLabel15.Dpi = 100F;
		this.xrLabel15.Font = new System.Drawing.Font("Arial", 10F);
		this.xrLabel15.LocationFloat = new DevExpress.Utils.PointFloat(0F, 249.375F);
		this.xrLabel15.Multiline = true;
		this.xrLabel15.Name = "xrLabel15";
		this.xrLabel15.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel15.SizeF = new System.Drawing.SizeF(371F, 25F);
		this.xrLabel15.StylePriority.UseFont = false;
		this.xrLabel15.StylePriority.UseTextAlignment = false;
		this.xrLabel15.Text = "(Ký, họ tên)";
		this.xrLabel15.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel45
		// 
		this.xrLabel45.Dpi = 100F;
		this.xrLabel45.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
		this.xrLabel45.LocationFloat = new DevExpress.Utils.PointFloat(0F, 224.375F);
		this.xrLabel45.Multiline = true;
		this.xrLabel45.Name = "xrLabel45";
		this.xrLabel45.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel45.SizeF = new System.Drawing.SizeF(371F, 25F);
		this.xrLabel45.StylePriority.UseFont = false;
		this.xrLabel45.StylePriority.UseTextAlignment = false;
		this.xrLabel45.Text = "Người đặt hàng";
		this.xrLabel45.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel48
		// 
		this.xrLabel48.Dpi = 100F;
		this.xrLabel48.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
		this.xrLabel48.LocationFloat = new DevExpress.Utils.PointFloat(373F, 224.375F);
		this.xrLabel48.Multiline = true;
		this.xrLabel48.Name = "xrLabel48";
		this.xrLabel48.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel48.SizeF = new System.Drawing.SizeF(371F, 25F);
		this.xrLabel48.StylePriority.UseFont = false;
		this.xrLabel48.StylePriority.UseTextAlignment = false;
		this.xrLabel48.Text = "TP Vật tư";
		this.xrLabel48.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrLabel34
		// 
		this.xrLabel34.Dpi = 100F;
		this.xrLabel34.Font = new System.Drawing.Font("Arial", 10F);
		this.xrLabel34.LocationFloat = new DevExpress.Utils.PointFloat(0F, 125F);
		this.xrLabel34.Name = "xrLabel34";
		this.xrLabel34.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel34.SizeF = new System.Drawing.SizeF(150.34F, 25F);
		this.xrLabel34.StylePriority.UseFont = false;
		this.xrLabel34.StylePriority.UseTextAlignment = false;
		this.xrLabel34.Text = "Địa điểm giao hàng :";
		this.xrLabel34.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// diadiem
		// 
		this.diadiem.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "diadiem")});
		this.diadiem.Dpi = 100F;
		this.diadiem.Font = new System.Drawing.Font("Arial", 10F);
		this.diadiem.LocationFloat = new DevExpress.Utils.PointFloat(150.34F, 125F);
		this.diadiem.Name = "diadiem";
		this.diadiem.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.diadiem.SizeF = new System.Drawing.SizeF(954.6598F, 25.00002F);
		this.diadiem.StylePriority.UseFont = false;
		this.diadiem.StylePriority.UseTextAlignment = false;
		this.diadiem.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// thoigian
		// 
		this.thoigian.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "thoigian", "{0:dd/MM/yyyy}")});
		this.thoigian.Dpi = 100F;
		this.thoigian.Font = new System.Drawing.Font("Arial", 10F);
		this.thoigian.LocationFloat = new DevExpress.Utils.PointFloat(150.3441F, 100F);
		this.thoigian.Name = "thoigian";
		this.thoigian.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.thoigian.SizeF = new System.Drawing.SizeF(200.6013F, 24.99991F);
		this.thoigian.StylePriority.UseFont = false;
		this.thoigian.StylePriority.UseTextAlignment = false;
		this.thoigian.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// xrLabel30
		// 
		this.xrLabel30.Dpi = 100F;
		this.xrLabel30.Font = new System.Drawing.Font("Arial", 10F);
		this.xrLabel30.LocationFloat = new DevExpress.Utils.PointFloat(0.0001011473F, 100F);
		this.xrLabel30.Name = "xrLabel30";
		this.xrLabel30.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
		this.xrLabel30.SizeF = new System.Drawing.SizeF(150.34F, 25F);
		this.xrLabel30.StylePriority.UseFont = false;
		this.xrLabel30.StylePriority.UseTextAlignment = false;
		this.xrLabel30.Text = "Thời gian giao hàng :";
		this.xrLabel30.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
		// 
		// xrTable2
		// 
		this.xrTable2.Dpi = 100F;
		this.xrTable2.Font = new System.Drawing.Font("Arial", 10F);
		this.xrTable2.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
		this.xrTable2.Name = "xrTable2";
		this.xrTable2.Padding = new DevExpress.XtraPrinting.PaddingInfo(3, 3, 3, 3, 100F);
		this.xrTable2.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
		this.xrTableRow2});
		this.xrTable2.SizeF = new System.Drawing.SizeF(1115F, 25F);
		this.xrTable2.StylePriority.UseFont = false;
		this.xrTable2.StylePriority.UsePadding = false;
		// 
		// xrTableRow2
		// 
		this.xrTableRow2.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
		this.xrTableCell7,
		this.xrTableCell1,
		this.xrTableCell4,
		this.tong_sl,
		this.xrTableCell2,
		this.tong_tien});
		this.xrTableRow2.Dpi = 100F;
		this.xrTableRow2.Name = "xrTableRow2";
		this.xrTableRow2.Weight = 1D;
		// 
		// xrTableCell7
		// 
		this.xrTableCell7.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.xrTableCell7.Dpi = 100F;
		this.xrTableCell7.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
		this.xrTableCell7.Name = "xrTableCell7";
		this.xrTableCell7.StylePriority.UseBorders = false;
		this.xrTableCell7.StylePriority.UseFont = false;
		this.xrTableCell7.StylePriority.UseTextAlignment = false;
		this.xrTableCell7.Text = "Tổng cộng :";
		this.xrTableCell7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		this.xrTableCell7.Weight = 1.205001109722585D;
		// 
		// xrTableCell1
		// 
		this.xrTableCell1.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.xrTableCell1.Dpi = 100F;
		this.xrTableCell1.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
		this.xrTableCell1.Multiline = true;
		this.xrTableCell1.Name = "xrTableCell1";
		this.xrTableCell1.StylePriority.UseBorders = false;
		this.xrTableCell1.StylePriority.UseFont = false;
		this.xrTableCell1.StylePriority.UseTextAlignment = false;
		this.xrTableCell1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		this.xrTableCell1.Weight = 0.60611536184158588D;
		// 
		// xrTableCell4
		// 
		this.xrTableCell4.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.xrTableCell4.Dpi = 100F;
		this.xrTableCell4.Name = "xrTableCell4";
		this.xrTableCell4.StylePriority.UseBorders = false;
		this.xrTableCell4.Weight = 0.22423871672314188D;
		// 
		// tong_sl
		// 
		this.tong_sl.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.tong_sl.Dpi = 100F;
		this.tong_sl.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
		this.tong_sl.Name = "tong_sl";
		this.tong_sl.StylePriority.UseBorders = false;
		this.tong_sl.StylePriority.UseFont = false;
		this.tong_sl.StylePriority.UseTextAlignment = false;
		this.tong_sl.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
		this.tong_sl.Weight = 0.46272959796544139D;
		// 
		// xrTableCell2
		// 
		this.xrTableCell2.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.xrTableCell2.Dpi = 100F;
		this.xrTableCell2.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
		this.xrTableCell2.Multiline = true;
		this.xrTableCell2.Name = "xrTableCell2";
		this.xrTableCell2.StylePriority.UseBorders = false;
		this.xrTableCell2.StylePriority.UseFont = false;
		this.xrTableCell2.StylePriority.UseTextAlignment = false;
		this.xrTableCell2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
		this.xrTableCell2.Weight = 0.46664595946744536D;
		// 
		// tong_tien
		// 
		this.tong_tien.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right) 
		| DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.tong_tien.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
		new DevExpress.XtraReports.UI.XRBinding("Text", null, "thanhtien")});
		this.tong_tien.Dpi = 100F;
		this.tong_tien.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
		this.tong_tien.Name = "tong_tien";
		this.tong_tien.StylePriority.UseBorders = false;
		this.tong_tien.StylePriority.UseFont = false;
		this.tong_tien.StylePriority.UseTextAlignment = false;
		xrSummary2.FormatString = "{0:#,#0.00}";
		xrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
		this.tong_tien.Summary = xrSummary2;
		this.tong_tien.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
		this.tong_tien.Weight = 0.46323720845674754D;
		this.tong_tien.SummaryGetResult += new DevExpress.XtraReports.UI.SummaryGetResultHandler(this.tong_tien_SummaryGetResult);
		this.tong_tien.SummaryReset += new System.EventHandler(this.tong_tien_SummaryReset);
		this.tong_tien.SummaryRowChanged += new System.EventHandler(this.tong_tien_SummaryRowChanged);
		// 
		// PageHeader
		// 
		this.PageHeader.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
		| DevExpress.XtraPrinting.BorderSide.Right) 
		| DevExpress.XtraPrinting.BorderSide.Bottom)));
		this.PageHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
		this.xrTable3});
		this.PageHeader.Dpi = 100F;
		this.PageHeader.HeightF = 25F;
		this.PageHeader.Name = "PageHeader";
		this.PageHeader.StylePriority.UseBorders = false;
		// 
		// xrTable3
		// 
		this.xrTable3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
		this.xrTable3.Dpi = 100F;
		this.xrTable3.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
		this.xrTable3.LocationFloat = new DevExpress.Utils.PointFloat(0.0001011473F, 0F);
		this.xrTable3.Name = "xrTable3";
		this.xrTable3.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
		this.xrTableRow3});
		this.xrTable3.SizeF = new System.Drawing.SizeF(1115F, 25F);
		this.xrTable3.StylePriority.UseBackColor = false;
		this.xrTable3.StylePriority.UseFont = false;
		this.xrTable3.StylePriority.UseTextAlignment = false;
		this.xrTable3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
		// 
		// xrTableRow3
		// 
		this.xrTableRow3.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
		this.xrTableCell3,
		this.xrTableCell5,
		this.xrTableCell6,
		this.xrTableCell8,
		this.xrTableCell9,
		this.xrTableCell10,
		this.xrTableCell11,
		this.xrTableCell12});
		this.xrTableRow3.Dpi = 100F;
		this.xrTableRow3.Name = "xrTableRow3";
		this.xrTableRow3.Weight = 1D;
		// 
		// xrTableCell3
		// 
		this.xrTableCell3.Dpi = 100F;
		this.xrTableCell3.Name = "xrTableCell3";
		this.xrTableCell3.Text = "STT";
		this.xrTableCell3.Weight = 0.45580001776314633D;
		// 
		// xrTableCell5
		// 
		this.xrTableCell5.Dpi = 100F;
		this.xrTableCell5.Name = "xrTableCell5";
		this.xrTableCell5.Text = "Mã Vật Tư ";
		this.xrTableCell5.Weight = 1.3147000122070314D;
		// 
		// xrTableCell6
		// 
		this.xrTableCell6.Dpi = 100F;
		this.xrTableCell6.Name = "xrTableCell6";
		this.xrTableCell6.Text = "Tên Vật Tư";
		this.xrTableCell6.Weight = 2.1588998413086018D;
		// 
		// xrTableCell8
		// 
		this.xrTableCell8.Dpi = 100F;
		this.xrTableCell8.Name = "xrTableCell8";
		this.xrTableCell8.Text = "Quy Cách";
		this.xrTableCell8.Weight = 1.9679002380370918D;
		// 
		// xrTableCell9
		// 
		this.xrTableCell9.Dpi = 100F;
		this.xrTableCell9.Name = "xrTableCell9";
		this.xrTableCell9.Text = "ĐVT";
		this.xrTableCell9.Weight = 0.73019950866701289D;
		// 
		// xrTableCell10
		// 
		this.xrTableCell10.Dpi = 100F;
		this.xrTableCell10.Name = "xrTableCell10";
		this.xrTableCell10.Text = "Số lượng";
		this.xrTableCell10.Weight = 1.5067003631591549D;
		// 
		// xrTableCell11
		// 
		this.xrTableCell11.Dpi = 100F;
		this.xrTableCell11.Name = "xrTableCell11";
		this.xrTableCell11.Text = "Đơn giá";
		this.xrTableCell11.Weight = 1.5190000915527266D;
		// 
		// xrTableCell12
		// 
		this.xrTableCell12.Dpi = 100F;
		this.xrTableCell12.Name = "xrTableCell12";
		this.xrTableCell12.Text = "Thành tiền";
		this.xrTableCell12.Weight = 1.4967993169536673D;
		// 
		// donMuaHang
		// 
		this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
		this.Detail,
		this.TopMargin,
		this.BottomMargin,
		this.ReportHeader,
		this.ReportFooter,
		this.PageHeader});
		this.Landscape = true;
		this.Margins = new System.Drawing.Printing.Margins(28, 26, 0, 2);
		this.PageHeight = 827;
		this.PageWidth = 1169;
		this.PaperKind = System.Drawing.Printing.PaperKind.A4;
		this.Version = "19.1";
		((System.ComponentModel.ISupportInitialize)(this.xrTable1)).EndInit();
		((System.ComponentModel.ISupportInitialize)(this.xrTable2)).EndInit();
		((System.ComponentModel.ISupportInitialize)(this.xrTable3)).EndInit();
		((System.ComponentModel.ISupportInitialize)(this)).EndInit();

	}

	#endregion

	decimal totalUnits = 0;
	decimal totalUnits1 = 0;
	decimal totalUnits2 = 0;

	private void tong_tien_SummaryRowChanged(object sender, EventArgs e)
	{
		//totalUnits += Convert.ToDecimal(GetCurrentColumnValue("thanhtien"));
	}

	private void tong_tien_SummaryReset(object sender, EventArgs e)
	{
		//totalUnits = 0;
	}

	private void tong_tien_SummaryGetResult(object sender, SummaryGetResultEventArgs e)
	{
		//e.Result = VNN_VariablePublic.autoRound(totalUnits, 4);
		// e.Handled = true;
	}

	private void tong_tien_thue_SummaryRowChanged(object sender, EventArgs e)
	{
		// totalUnits1 += Convert.ToDecimal(GetCurrentColumnValue("thanhtien"));
	}

	private void tong_tien_thue_SummaryReset(object sender, EventArgs e)
	{
		//totalUnits1 = 0;
	}

	private void tong_tien_thue_SummaryGetResult(object sender, SummaryGetResultEventArgs e)
	{
		// e.Result = VNN_VariablePublic.autoRound(totalUnits, 4);
		//   e.Handled = true;
	}*/
}
/*public class donMuaHang : DevExpress.XtraReports.UI.XtraReport
{
    private DevExpress.XtraReports.UI.DetailBand Detail;
    private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
    private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
    private ReportHeaderBand ReportHeader;
    private ReportFooterBand ReportFooter;
    private XRLabel xrLabel2;
    private XRLabel xrLabel7;
    private XRLabel xrLabel9;
    private PageHeaderBand PageHeader;
    private XRLabel xrLabel11;
    private XRLabel xrLabel12;
    private XRLabel xrLabel28;
    private XRLabel xrLabel26;
    private XRLabel xrLabel25;
    private XRLabel xrLabel24;
    private XRLabel xrLabel23;
    private XRLabel xrLabel10;
    private XRLabel dienthoai;
    private XRLabel doitac;
    private XRLabel xrLabel19;
    private XRTable xrTable2;
    private XRTableRow xrTableRow2;
    private XRTableCell xrTableCell7;
    private XRTableCell xrTableCell4;
    private XRTableCell tong_sl;
    private XRTableCell tong_tien;
    private XRLabel xrLabel34;
    private XRLabel diadiem;
    private XRLabel thoigian;
    private XRLabel xrLabel30;
    private XRLabel xrLabel45;
    private XRLabel xrLabel48;
    private XRLabel xrLabel13;
    private XRLabel xrLabel15;
    private XRLabel xrLabel17;
    private XRLabel xrLabel18;
    private XRLabel xrLabel20;
    private XRTable xrTable1;
    private XRTableRow xrTableRow1;
    private XRTableCell tt;
    private XRTableCell ma;
    private XRTableCell ten;
    private XRTableCell dvt;
    private XRTableCell SL;
    private XRTableCell dongia;
    private XRTableCell thanhtien;
    private XRLabel xrLabel27;
    private XRLabel tong_tien_hang;
    private XRLabel xrLabel22;
    private XRLabel xrLabel4;
    private XRLabel so;
    private XRLabel xrLabel3;
    private XRLabel ngay;
    private XRLabel xrLabel1;
    private XRLabel nguoilienhe;
    private XRLabel xrLabel14;
    private XRLabel fax;
    private XRTableCell quycach;
    private XRTableCell xrTableCell1;
    private XRTableCell xrTableCell2;
    private XRLabel xrLabel6;
    private XRLabel tong_thue;
    private XRLabel xrLabel5;
    private XRLabel xrLabel8;
    private XRLabel tienchu;
    private XRLabel diadiem_cuoi;
    private XRLabel xrLabel32;
    private XRLabel xrLabel31;
    private XRLabel xrLabel21;
    private XRLabel xrLabel33;
    private XRPictureBox logo;

    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    public donMuaHang()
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
            DevExpress.XtraReports.UI.XRSummary xrSummary3 = new DevExpress.XtraReports.UI.XRSummary();
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.xrTable1 = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRow1 = new DevExpress.XtraReports.UI.XRTableRow();
            this.tt = new DevExpress.XtraReports.UI.XRTableCell();
            this.ma = new DevExpress.XtraReports.UI.XRTableCell();
            this.ten = new DevExpress.XtraReports.UI.XRTableCell();
            this.quycach = new DevExpress.XtraReports.UI.XRTableCell();
            this.dvt = new DevExpress.XtraReports.UI.XRTableCell();
            this.SL = new DevExpress.XtraReports.UI.XRTableCell();
            this.dongia = new DevExpress.XtraReports.UI.XRTableCell();
            this.thanhtien = new DevExpress.XtraReports.UI.XRTableCell();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.ReportHeader = new DevExpress.XtraReports.UI.ReportHeaderBand();
            this.logo = new DevExpress.XtraReports.UI.XRPictureBox();
            this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
            this.nguoilienhe = new DevExpress.XtraReports.UI.XRLabel();
            this.so = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel3 = new DevExpress.XtraReports.UI.XRLabel();
            this.ngay = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel17 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel18 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel20 = new DevExpress.XtraReports.UI.XRLabel();
            this.doitac = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel19 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel14 = new DevExpress.XtraReports.UI.XRLabel();
            this.fax = new DevExpress.XtraReports.UI.XRLabel();
            this.dienthoai = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel10 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel9 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel7 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel2 = new DevExpress.XtraReports.UI.XRLabel();
            this.ReportFooter = new DevExpress.XtraReports.UI.ReportFooterBand();
            this.xrLabel33 = new DevExpress.XtraReports.UI.XRLabel();
            this.diadiem_cuoi = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel32 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel31 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel21 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel8 = new DevExpress.XtraReports.UI.XRLabel();
            this.tienchu = new DevExpress.XtraReports.UI.XRLabel();
            this.tong_thue = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel5 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel22 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel4 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel27 = new DevExpress.XtraReports.UI.XRLabel();
            this.tong_tien_hang = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel13 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel15 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel45 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel48 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel34 = new DevExpress.XtraReports.UI.XRLabel();
            this.diadiem = new DevExpress.XtraReports.UI.XRLabel();
            this.thoigian = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel30 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrTable2 = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRow2 = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCell7 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell1 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell4 = new DevExpress.XtraReports.UI.XRTableCell();
            this.tong_sl = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell2 = new DevExpress.XtraReports.UI.XRTableCell();
            this.tong_tien = new DevExpress.XtraReports.UI.XRTableCell();
            this.PageHeader = new DevExpress.XtraReports.UI.PageHeaderBand();
            this.xrLabel12 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel28 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel6 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel26 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel25 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel24 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel23 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel11 = new DevExpress.XtraReports.UI.XRLabel();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTable1});
            this.Detail.HeightF = 50F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // xrTable1
            // 
            this.xrTable1.Font = new System.Drawing.Font("Arial", 10F);
            this.xrTable1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.xrTable1.Name = "xrTable1";
            this.xrTable1.Padding = new DevExpress.XtraPrinting.PaddingInfo(3, 3, 3, 3, 100F);
            this.xrTable1.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow1});
            this.xrTable1.SizeF = new System.Drawing.SizeF(1115F, 50F);
            this.xrTable1.StylePriority.UseFont = false;
            this.xrTable1.StylePriority.UsePadding = false;
            // 
            // xrTableRow1
            // 
            this.xrTableRow1.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.tt,
            this.ma,
            this.ten,
            this.quycach,
            this.dvt,
            this.SL,
            this.dongia,
            this.thanhtien});
            this.xrTableRow1.Name = "xrTableRow1";
            this.xrTableRow1.Weight = 1D;
            // 
            // tt
            // 
            this.tt.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.tt.Name = "tt";
            this.tt.StylePriority.UseBorders = false;
            this.tt.StylePriority.UseTextAlignment = false;
            xrSummary1.Func = DevExpress.XtraReports.UI.SummaryFunc.RecordNumber;
            xrSummary1.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
            this.tt.Summary = xrSummary1;
            this.tt.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.tt.Weight = 0.158568111586023D;
            // 
            // ma
            // 
            this.ma.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.ma.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ma")});
            this.ma.Name = "ma";
            this.ma.StylePriority.UseBorders = false;
            this.ma.StylePriority.UseTextAlignment = false;
            this.ma.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.ma.Weight = 0.46760504996202917D;
            // 
            // ten
            // 
            this.ten.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.ten.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ten")});
            this.ten.Multiline = true;
            this.ten.Name = "ten";
            this.ten.StylePriority.UseBorders = false;
            this.ten.StylePriority.UseTextAlignment = false;
            this.ten.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.ten.Weight = 0.76784666835198068D;
            // 
            // quycach
            // 
            this.quycach.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.quycach.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "quycach")});
            this.quycach.Multiline = true;
            this.quycach.Name = "quycach";
            this.quycach.StylePriority.UseBorders = false;
            this.quycach.StylePriority.UseTextAlignment = false;
            this.quycach.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.quycach.Weight = 0.69992395729566215D;
            // 
            // dvt
            // 
            this.dvt.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.dvt.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "dvt")});
            this.dvt.Name = "dvt";
            this.dvt.StylePriority.UseBorders = false;
            this.dvt.StylePriority.UseTextAlignment = false;
            this.dvt.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.dvt.Weight = 0.25969690890551345D;
            // 
            // SL
            // 
            this.SL.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.SL.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "sl", "{0:0.#}")});
            this.SL.Name = "SL";
            this.SL.StylePriority.UseBorders = false;
            this.SL.StylePriority.UseTextAlignment = false;
            this.SL.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.SL.Weight = 0.535900716911064D;
            // 
            // dongia
            // 
            this.dongia.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.dongia.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "dongia", "{0:#,#0.00}")});
            this.dongia.Name = "dongia";
            this.dongia.StylePriority.UseBorders = false;
            this.dongia.StylePriority.UseTextAlignment = false;
            this.dongia.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.dongia.Weight = 0.540242140559466D;
            // 
            // thanhtien
            // 
            this.thanhtien.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.thanhtien.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "thanhtien", "{0:#,#0.00}")});
            this.thanhtien.Name = "thanhtien";
            this.thanhtien.StylePriority.UseBorders = false;
            this.thanhtien.StylePriority.UseTextAlignment = false;
            this.thanhtien.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.thanhtien.Weight = 0.5359015460479446D;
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
            this.logo,
            this.xrLabel1,
            this.nguoilienhe,
            this.so,
            this.xrLabel3,
            this.ngay,
            this.xrLabel17,
            this.xrLabel18,
            this.xrLabel20,
            this.doitac,
            this.xrLabel19,
            this.xrLabel14,
            this.fax,
            this.dienthoai,
            this.xrLabel10,
            this.xrLabel9,
            this.xrLabel7,
            this.xrLabel2});
            this.ReportHeader.HeightF = 237.9146F;
            this.ReportHeader.Name = "ReportHeader";
            // 
            // logo
            // 
            this.logo.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.logo.ImageUrl = "http://eman2019.vinhgia.com/eman/upload/2d329184c2344d11b5fa218f5490b12e1.png";
            this.logo.LocationFloat = new DevExpress.Utils.PointFloat(9.999998F, 0F);
            this.logo.Name = "logo";
            this.logo.SizeF = new System.Drawing.SizeF(123.9583F, 31.25F);
            this.logo.Sizing = DevExpress.XtraPrinting.ImageSizeMode.AutoSize;
            this.logo.StylePriority.UseBorders = false;
            // 
            // xrLabel1
            // 
            this.xrLabel1.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(603.2502F, 187.7082F);
            this.xrLabel1.Name = "xrLabel1";
            this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel1.SizeF = new System.Drawing.SizeF(96.92078F, 22.99998F);
            this.xrLabel1.StylePriority.UseFont = false;
            this.xrLabel1.StylePriority.UseTextAlignment = false;
            this.xrLabel1.Text = "Người liên hệ:";
            this.xrLabel1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // nguoilienhe
            // 
            this.nguoilienhe.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "nguoilienhe")});
            this.nguoilienhe.Font = new System.Drawing.Font("Arial", 10F);
            this.nguoilienhe.LocationFloat = new DevExpress.Utils.PointFloat(700.171F, 187.7082F);
            this.nguoilienhe.Name = "nguoilienhe";
            this.nguoilienhe.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.nguoilienhe.SizeF = new System.Drawing.SizeF(414.8281F, 22.99997F);
            this.nguoilienhe.StylePriority.UseFont = false;
            this.nguoilienhe.StylePriority.UseTextAlignment = false;
            this.nguoilienhe.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // so
            // 
            this.so.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "so")});
            this.so.Font = new System.Drawing.Font("Arial", 10F);
            this.so.LocationFloat = new DevExpress.Utils.PointFloat(236.5851F, 141.7083F);
            this.so.Name = "so";
            this.so.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.so.SizeF = new System.Drawing.SizeF(641.8298F, 20.99997F);
            this.so.StylePriority.UseFont = false;
            this.so.StylePriority.UseTextAlignment = false;
            this.so.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel3
            // 
            this.xrLabel3.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel3.LocationFloat = new DevExpress.Utils.PointFloat(878.4141F, 141.7083F);
            this.xrLabel3.Name = "xrLabel3";
            this.xrLabel3.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel3.SizeF = new System.Drawing.SizeF(71.4303F, 20.99995F);
            this.xrLabel3.StylePriority.UseFont = false;
            this.xrLabel3.StylePriority.UseTextAlignment = false;
            this.xrLabel3.Text = "Ngày:";
            this.xrLabel3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // ngay
            // 
            this.ngay.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "ngay", "{0:dd/MM/yyyy}")});
            this.ngay.Font = new System.Drawing.Font("Arial", 10F);
            this.ngay.LocationFloat = new DevExpress.Utils.PointFloat(949.8451F, 141.7083F);
            this.ngay.Name = "ngay";
            this.ngay.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.ngay.SizeF = new System.Drawing.SizeF(165.1548F, 20.99997F);
            this.ngay.StylePriority.UseFont = false;
            this.ngay.StylePriority.UseTextAlignment = false;
            this.ngay.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel17
            // 
            this.xrLabel17.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.xrLabel17.ForeColor = System.Drawing.Color.Black;
            this.xrLabel17.LocationFloat = new DevExpress.Utils.PointFloat(195.1533F, 0F);
            this.xrLabel17.Multiline = true;
            this.xrLabel17.Name = "xrLabel17";
            this.xrLabel17.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel17.SizeF = new System.Drawing.SizeF(774.1511F, 38.54167F);
            this.xrLabel17.StylePriority.UseFont = false;
            this.xrLabel17.StylePriority.UseForeColor = false;
            this.xrLabel17.StylePriority.UseTextAlignment = false;
            this.xrLabel17.Text = "VINH GIA COMPANY LIMITED";
            this.xrLabel17.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel18
            // 
            this.xrLabel18.Font = new System.Drawing.Font("Arial", 11F);
            this.xrLabel18.ForeColor = System.Drawing.Color.Black;
            this.xrLabel18.LocationFloat = new DevExpress.Utils.PointFloat(0F, 38.54168F);
            this.xrLabel18.Multiline = true;
            this.xrLabel18.Name = "xrLabel18";
            this.xrLabel18.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel18.SizeF = new System.Drawing.SizeF(1115F, 45.19783F);
            this.xrLabel18.StylePriority.UseFont = false;
            this.xrLabel18.StylePriority.UseForeColor = false;
            this.xrLabel18.StylePriority.UseTextAlignment = false;
            this.xrLabel18.Text = "Northern Chu Lai Industrial Zone, Tam Hiep Community, Nui Thanh Ward, Quang Nam P" +
    "rovince, Viet Nam\r\nTel.: (84-235) 3567393   Fax:  (84-235) 3567494  Email: vinhg" +
    "iachulai@yahoo.com\r\n";
            this.xrLabel18.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // xrLabel20
            // 
            this.xrLabel20.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrLabel20.LocationFloat = new DevExpress.Utils.PointFloat(0F, 83.73952F);
            this.xrLabel20.Multiline = true;
            this.xrLabel20.Name = "xrLabel20";
            this.xrLabel20.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel20.SizeF = new System.Drawing.SizeF(1115F, 19.42712F);
            this.xrLabel20.StylePriority.UseFont = false;
            this.xrLabel20.StylePriority.UseTextAlignment = false;
            this.xrLabel20.Text = "_______________________________________________________________________________";
            this.xrLabel20.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // doitac
            // 
            this.doitac.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "doitac")});
            this.doitac.Font = new System.Drawing.Font("Arial", 10F);
            this.doitac.LocationFloat = new DevExpress.Utils.PointFloat(82.13842F, 162.7083F);
            this.doitac.Name = "doitac";
            this.doitac.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.doitac.SizeF = new System.Drawing.SizeF(361.3741F, 25F);
            this.doitac.StylePriority.UseFont = false;
            this.doitac.StylePriority.UseTextAlignment = false;
            this.doitac.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel19
            // 
            this.xrLabel19.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel19.LocationFloat = new DevExpress.Utils.PointFloat(1.403281F, 162.7083F);
            this.xrLabel19.Name = "xrLabel19";
            this.xrLabel19.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel19.SizeF = new System.Drawing.SizeF(80.13838F, 25F);
            this.xrLabel19.StylePriority.UseFont = false;
            this.xrLabel19.StylePriority.UseTextAlignment = false;
            this.xrLabel19.Text = "Kính gửi:";
            this.xrLabel19.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel14
            // 
            this.xrLabel14.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel14.LocationFloat = new DevExpress.Utils.PointFloat(301.7301F, 187.7082F);
            this.xrLabel14.Name = "xrLabel14";
            this.xrLabel14.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel14.SizeF = new System.Drawing.SizeF(40.58267F, 22.99997F);
            this.xrLabel14.StylePriority.UseFont = false;
            this.xrLabel14.StylePriority.UseTextAlignment = false;
            this.xrLabel14.Text = "Fax:";
            this.xrLabel14.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // fax
            // 
            this.fax.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "fax")});
            this.fax.Font = new System.Drawing.Font("Arial", 10F);
            this.fax.LocationFloat = new DevExpress.Utils.PointFloat(342.3136F, 187.7082F);
            this.fax.Name = "fax";
            this.fax.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.fax.SizeF = new System.Drawing.SizeF(260.9366F, 22.99997F);
            this.fax.StylePriority.UseFont = false;
            this.fax.StylePriority.UseTextAlignment = false;
            this.fax.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // dienthoai
            // 
            this.dienthoai.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "dienthoai")});
            this.dienthoai.Font = new System.Drawing.Font("Arial", 10F);
            this.dienthoai.LocationFloat = new DevExpress.Utils.PointFloat(82.15338F, 187.7083F);
            this.dienthoai.Name = "dienthoai";
            this.dienthoai.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.dienthoai.SizeF = new System.Drawing.SizeF(219.5775F, 22.99997F);
            this.dienthoai.StylePriority.UseFont = false;
            this.dienthoai.StylePriority.UseTextAlignment = false;
            this.dienthoai.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel10
            // 
            this.xrLabel10.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel10.LocationFloat = new DevExpress.Utils.PointFloat(2.000041F, 187.7083F);
            this.xrLabel10.Name = "xrLabel10";
            this.xrLabel10.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel10.SizeF = new System.Drawing.SizeF(80.13837F, 22.99997F);
            this.xrLabel10.StylePriority.UseFont = false;
            this.xrLabel10.StylePriority.UseTextAlignment = false;
            this.xrLabel10.Text = "Điện thoại:";
            this.xrLabel10.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel9
            // 
            this.xrLabel9.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel9.LocationFloat = new DevExpress.Utils.PointFloat(2.000041F, 210.7082F);
            this.xrLabel9.Name = "xrLabel9";
            this.xrLabel9.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel9.SizeF = new System.Drawing.SizeF(1113F, 27.20618F);
            this.xrLabel9.StylePriority.UseFont = false;
            this.xrLabel9.StylePriority.UseTextAlignment = false;
            this.xrLabel9.Text = "Kính đề nghị quí công ty cung cấp cho chúng tôi các mặt hàng theo chi tiết sau:";
            this.xrLabel9.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel7
            // 
            this.xrLabel7.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.xrLabel7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(128)))), ((int)(((byte)(192)))));
            this.xrLabel7.LocationFloat = new DevExpress.Utils.PointFloat(0F, 103.1666F);
            this.xrLabel7.Multiline = true;
            this.xrLabel7.Name = "xrLabel7";
            this.xrLabel7.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel7.SizeF = new System.Drawing.SizeF(1115F, 38.54168F);
            this.xrLabel7.StylePriority.UseFont = false;
            this.xrLabel7.StylePriority.UseForeColor = false;
            this.xrLabel7.StylePriority.UseTextAlignment = false;
            this.xrLabel7.Text = "PHIẾU ĐẶT MUA VẬT TƯ";
            this.xrLabel7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel2
            // 
            this.xrLabel2.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel2.LocationFloat = new DevExpress.Utils.PointFloat(969.3052F, 0F);
            this.xrLabel2.Name = "xrLabel2";
            this.xrLabel2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel2.SizeF = new System.Drawing.SizeF(145.6948F, 38.54168F);
            this.xrLabel2.StylePriority.UseFont = false;
            this.xrLabel2.StylePriority.UseTextAlignment = false;
            this.xrLabel2.Text = "Mẫu: 01/VT";
            this.xrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // ReportFooter
            // 
            this.ReportFooter.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel33,
            this.diadiem_cuoi,
            this.xrLabel32,
            this.xrLabel31,
            this.xrLabel21,
            this.xrLabel8,
            this.tienchu,
            this.tong_thue,
            this.xrLabel5,
            this.xrLabel22,
            this.xrLabel4,
            this.xrLabel27,
            this.tong_tien_hang,
            this.xrLabel13,
            this.xrLabel15,
            this.xrLabel45,
            this.xrLabel48,
            this.xrLabel34,
            this.diadiem,
            this.thoigian,
            this.xrLabel30,
            this.xrTable2});
            this.ReportFooter.HeightF = 250F;
            this.ReportFooter.KeepTogether = true;
            this.ReportFooter.Name = "ReportFooter";
            // 
            // xrLabel33
            // 
            this.xrLabel33.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Italic);
            this.xrLabel33.LocationFloat = new DevExpress.Utils.PointFloat(0F, 175F);
            this.xrLabel33.Name = "xrLabel33";
            this.xrLabel33.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel33.SizeF = new System.Drawing.SizeF(812.4293F, 25F);
            this.xrLabel33.StylePriority.UseFont = false;
            this.xrLabel33.StylePriority.UseTextAlignment = false;
            this.xrLabel33.Text = "*Lưu ý :Khi nhận được đơn hàng này,xin vui lòng xác nhận và fax lại cho công ty c" +
    "húng tôi";
            this.xrLabel33.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // diadiem_cuoi
            // 
            this.diadiem_cuoi.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "diadiem_cuoi")});
            this.diadiem_cuoi.Font = new System.Drawing.Font("Arial", 10F);
            this.diadiem_cuoi.LocationFloat = new DevExpress.Utils.PointFloat(290.7305F, 150F);
            this.diadiem_cuoi.Name = "diadiem_cuoi";
            this.diadiem_cuoi.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.diadiem_cuoi.SizeF = new System.Drawing.SizeF(814.2694F, 25.00002F);
            this.diadiem_cuoi.StylePriority.UseFont = false;
            this.diadiem_cuoi.StylePriority.UseTextAlignment = false;
            this.diadiem_cuoi.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel32
            // 
            this.xrLabel32.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel32.LocationFloat = new DevExpress.Utils.PointFloat(0F, 150F);
            this.xrLabel32.Name = "xrLabel32";
            this.xrLabel32.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel32.SizeF = new System.Drawing.SizeF(290.7305F, 25F);
            this.xrLabel32.StylePriority.UseFont = false;
            this.xrLabel32.StylePriority.UseTextAlignment = false;
            this.xrLabel32.Text = "Địa điểm nhận hàng và kiểm tra cuối cùng :";
            this.xrLabel32.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel31
            //
			this.xrLabel31.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "thanhtoan")});			
            this.xrLabel31.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel31.LocationFloat = new DevExpress.Utils.PointFloat(453.9102F, 100F);
            this.xrLabel31.Name = "xrLabel31";
            this.xrLabel31.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel31.SizeF = new System.Drawing.SizeF(169.34F, 25F);
            this.xrLabel31.StylePriority.UseFont = false;
            this.xrLabel31.StylePriority.UseTextAlignment = false;
            this.xrLabel31.Text = "Trả sau";
            this.xrLabel31.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel21
            // 
            this.xrLabel21.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel21.LocationFloat = new DevExpress.Utils.PointFloat(350.9454F, 100F);
            this.xrLabel21.Name = "xrLabel21";
            this.xrLabel21.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel21.SizeF = new System.Drawing.SizeF(102.9648F, 24.99991F);
            this.xrLabel21.StylePriority.UseFont = false;
            this.xrLabel21.StylePriority.UseTextAlignment = false;
            this.xrLabel21.Text = "Thanh toán:";
            this.xrLabel21.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel8
            // 
            this.xrLabel8.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel8.LocationFloat = new DevExpress.Utils.PointFloat(0F, 75.00002F);
            this.xrLabel8.Name = "xrLabel8";
            this.xrLabel8.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel8.SizeF = new System.Drawing.SizeF(150.3441F, 24.99998F);
            this.xrLabel8.StylePriority.UseFont = false;
            this.xrLabel8.StylePriority.UseTextAlignment = false;
            this.xrLabel8.Text = "Thành tiền:(bằng chữ): ";
            this.xrLabel8.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // tienchu
            // 
            this.tienchu.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "tienchu")});
            this.tienchu.Font = new System.Drawing.Font("Arial", 10F);
            this.tienchu.LocationFloat = new DevExpress.Utils.PointFloat(150.3441F, 75.00002F);
            this.tienchu.Name = "tienchu";
            this.tienchu.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.tienchu.SizeF = new System.Drawing.SizeF(662.0851F, 24.99997F);
            this.tienchu.StylePriority.UseFont = false;
            this.tienchu.StylePriority.UseTextAlignment = false;
            this.tienchu.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // tong_thue
            // 
            this.tong_thue.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "tong_thue", "{0:#,#0.00}")});
            this.tong_thue.Font = new System.Drawing.Font("Arial", 11F);
            this.tong_thue.LocationFloat = new DevExpress.Utils.PointFloat(964.3248F, 25.00002F);
            this.tong_thue.Name = "tong_thue";
            this.tong_thue.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.tong_thue.SizeF = new System.Drawing.SizeF(150.6741F, 25F);
            this.tong_thue.StylePriority.UseFont = false;
            this.tong_thue.StylePriority.UseTextAlignment = false;
            this.tong_thue.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // xrLabel5
            // 
            this.xrLabel5.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.xrLabel5.LocationFloat = new DevExpress.Utils.PointFloat(812.5413F, 50.00001F);
            this.xrLabel5.Name = "xrLabel5";
            this.xrLabel5.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel5.SizeF = new System.Drawing.SizeF(151.7838F, 25F);
            this.xrLabel5.StylePriority.UseFont = false;
            this.xrLabel5.StylePriority.UseTextAlignment = false;
            this.xrLabel5.Text = "Tổng tiền hàng : ";
            this.xrLabel5.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel22
            // 
            this.xrLabel22.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel22.LocationFloat = new DevExpress.Utils.PointFloat(744F, 225F);
            this.xrLabel22.Multiline = true;
            this.xrLabel22.Name = "xrLabel22";
            this.xrLabel22.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel22.SizeF = new System.Drawing.SizeF(371F, 25F);
            this.xrLabel22.StylePriority.UseFont = false;
            this.xrLabel22.StylePriority.UseTextAlignment = false;
            this.xrLabel22.Text = "(Ký, họ tên)";
            this.xrLabel22.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel4
            // 
            this.xrLabel4.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel4.LocationFloat = new DevExpress.Utils.PointFloat(373F, 225F);
            this.xrLabel4.Multiline = true;
            this.xrLabel4.Name = "xrLabel4";
            this.xrLabel4.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel4.SizeF = new System.Drawing.SizeF(371F, 25F);
            this.xrLabel4.StylePriority.UseFont = false;
            this.xrLabel4.StylePriority.UseTextAlignment = false;
            this.xrLabel4.Text = "(Ký, họ tên)";
            this.xrLabel4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel27
            // 
            this.xrLabel27.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.xrLabel27.LocationFloat = new DevExpress.Utils.PointFloat(812.541F, 25F);
            this.xrLabel27.Name = "xrLabel27";
            this.xrLabel27.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel27.SizeF = new System.Drawing.SizeF(151.7838F, 25F);
            this.xrLabel27.StylePriority.UseFont = false;
            this.xrLabel27.StylePriority.UseTextAlignment = false;
            this.xrLabel27.Text = "VAT :";
            this.xrLabel27.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // tong_tien_hang
            // 
            this.tong_tien_hang.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "tong_tien_hang", "{0:#,#0.00}")});
            this.tong_tien_hang.Font = new System.Drawing.Font("Arial", 11F);
            this.tong_tien_hang.LocationFloat = new DevExpress.Utils.PointFloat(964.3248F, 50.00001F);
            this.tong_tien_hang.Name = "tong_tien_hang";
            this.tong_tien_hang.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.tong_tien_hang.SizeF = new System.Drawing.SizeF(150.6741F, 25F);
            this.tong_tien_hang.StylePriority.UseFont = false;
            this.tong_tien_hang.StylePriority.UseTextAlignment = false;
            this.tong_tien_hang.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // xrLabel13
            // 
            this.xrLabel13.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrLabel13.LocationFloat = new DevExpress.Utils.PointFloat(744F, 200F);
            this.xrLabel13.Multiline = true;
            this.xrLabel13.Name = "xrLabel13";
            this.xrLabel13.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel13.SizeF = new System.Drawing.SizeF(371F, 25F);
            this.xrLabel13.StylePriority.UseFont = false;
            this.xrLabel13.StylePriority.UseTextAlignment = false;
            this.xrLabel13.Text = "Xác nhận nhà cung cấp";
            this.xrLabel13.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel15
            // 
            this.xrLabel15.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel15.LocationFloat = new DevExpress.Utils.PointFloat(0F, 225F);
            this.xrLabel15.Multiline = true;
            this.xrLabel15.Name = "xrLabel15";
            this.xrLabel15.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel15.SizeF = new System.Drawing.SizeF(371F, 25F);
            this.xrLabel15.StylePriority.UseFont = false;
            this.xrLabel15.StylePriority.UseTextAlignment = false;
            this.xrLabel15.Text = "(Ký, họ tên)";
            this.xrLabel15.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel45
            // 
            this.xrLabel45.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrLabel45.LocationFloat = new DevExpress.Utils.PointFloat(0F, 200F);
            this.xrLabel45.Multiline = true;
            this.xrLabel45.Name = "xrLabel45";
            this.xrLabel45.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel45.SizeF = new System.Drawing.SizeF(371F, 25F);
            this.xrLabel45.StylePriority.UseFont = false;
            this.xrLabel45.StylePriority.UseTextAlignment = false;
            this.xrLabel45.Text = "Người đặt hàng";
            this.xrLabel45.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel48
            // 
            this.xrLabel48.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrLabel48.LocationFloat = new DevExpress.Utils.PointFloat(373F, 200F);
            this.xrLabel48.Multiline = true;
            this.xrLabel48.Name = "xrLabel48";
            this.xrLabel48.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel48.SizeF = new System.Drawing.SizeF(371F, 25F);
            this.xrLabel48.StylePriority.UseFont = false;
            this.xrLabel48.StylePriority.UseTextAlignment = false;
            this.xrLabel48.Text = "TP Vật tư";
            this.xrLabel48.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel34
            // 
            this.xrLabel34.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel34.LocationFloat = new DevExpress.Utils.PointFloat(0F, 125F);
            this.xrLabel34.Name = "xrLabel34";
            this.xrLabel34.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel34.SizeF = new System.Drawing.SizeF(150.34F, 25F);
            this.xrLabel34.StylePriority.UseFont = false;
            this.xrLabel34.StylePriority.UseTextAlignment = false;
            this.xrLabel34.Text = "Địa điểm giao hàng :";
            this.xrLabel34.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // diadiem
            // 
            this.diadiem.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "diadiem")});
            this.diadiem.Font = new System.Drawing.Font("Arial", 10F);
            this.diadiem.LocationFloat = new DevExpress.Utils.PointFloat(150.34F, 125F);
            this.diadiem.Name = "diadiem";
            this.diadiem.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.diadiem.SizeF = new System.Drawing.SizeF(954.6598F, 25.00002F);
            this.diadiem.StylePriority.UseFont = false;
            this.diadiem.StylePriority.UseTextAlignment = false;
            this.diadiem.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // thoigian
            // 
            this.thoigian.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "thoigian", "{0:dd/MM/yyyy}")});
            this.thoigian.Font = new System.Drawing.Font("Arial", 10F);
            this.thoigian.LocationFloat = new DevExpress.Utils.PointFloat(150.3441F, 100F);
            this.thoigian.Name = "thoigian";
            this.thoigian.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.thoigian.SizeF = new System.Drawing.SizeF(200.6013F, 24.99991F);
            this.thoigian.StylePriority.UseFont = false;
            this.thoigian.StylePriority.UseTextAlignment = false;
            this.thoigian.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrLabel30
            // 
            this.xrLabel30.Font = new System.Drawing.Font("Arial", 10F);
            this.xrLabel30.LocationFloat = new DevExpress.Utils.PointFloat(0.0001011473F, 100F);
            this.xrLabel30.Name = "xrLabel30";
            this.xrLabel30.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel30.SizeF = new System.Drawing.SizeF(150.34F, 25F);
            this.xrLabel30.StylePriority.UseFont = false;
            this.xrLabel30.StylePriority.UseTextAlignment = false;
            this.xrLabel30.Text = "Thời gian giao hàng :";
            this.xrLabel30.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // xrTable2
            // 
            this.xrTable2.Font = new System.Drawing.Font("Arial", 10F);
            this.xrTable2.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.xrTable2.Name = "xrTable2";
            this.xrTable2.Padding = new DevExpress.XtraPrinting.PaddingInfo(3, 3, 3, 3, 100F);
            this.xrTable2.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow2});
            this.xrTable2.SizeF = new System.Drawing.SizeF(1115F, 25F);
            this.xrTable2.StylePriority.UseFont = false;
            this.xrTable2.StylePriority.UsePadding = false;
            // 
            // xrTableRow2
            // 
            this.xrTableRow2.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell7,
            this.xrTableCell1,
            this.xrTableCell4,
            this.tong_sl,
            this.xrTableCell2,
            this.tong_tien});
            this.xrTableRow2.Name = "xrTableRow2";
            this.xrTableRow2.Weight = 1D;
            // 
            // xrTableCell7
            // 
            this.xrTableCell7.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrTableCell7.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrTableCell7.Name = "xrTableCell7";
            this.xrTableCell7.StylePriority.UseBorders = false;
            this.xrTableCell7.StylePriority.UseFont = false;
            this.xrTableCell7.StylePriority.UseTextAlignment = false;
            this.xrTableCell7.Text = "Tổng cộng :";
            this.xrTableCell7.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.xrTableCell7.Weight = 1.205001109722585D;
            // 
            // xrTableCell1
            // 
            this.xrTableCell1.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrTableCell1.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrTableCell1.Multiline = true;
            this.xrTableCell1.Name = "xrTableCell1";
            this.xrTableCell1.StylePriority.UseBorders = false;
            this.xrTableCell1.StylePriority.UseFont = false;
            this.xrTableCell1.StylePriority.UseTextAlignment = false;
            this.xrTableCell1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            this.xrTableCell1.Weight = 0.60304090420856626D;
            // 
            // xrTableCell4
            // 
            this.xrTableCell4.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrTableCell4.Name = "xrTableCell4";
            this.xrTableCell4.StylePriority.UseBorders = false;
            this.xrTableCell4.Weight = 0.22423871672314188D;
            // 
            // tong_sl
            // 
            this.tong_sl.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.tong_sl.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
			this.tong_sl.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "sl")});
			this.tong_sl.Name = "tong_sl";
            this.tong_sl.StylePriority.UseBorders = false;
            this.tong_sl.StylePriority.UseFont = false;
            this.tong_sl.StylePriority.UseTextAlignment = false;
            xrSummary3.IgnoreNullValues = true;
            xrSummary3.FormatString = "{0:#,#0.00}";
			xrSummary3.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
            this.tong_sl.Summary = xrSummary3;
            this.tong_sl.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.tong_sl.Weight = 0.46272959796544139D;
            // 
            // xrTableCell2
            // 
            this.xrTableCell2.Borders = ((DevExpress.XtraPrinting.BorderSide)((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrTableCell2.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrTableCell2.Multiline = true;
            this.xrTableCell2.Name = "xrTableCell2";
            this.xrTableCell2.StylePriority.UseBorders = false;
            this.xrTableCell2.StylePriority.UseFont = false;
            this.xrTableCell2.StylePriority.UseTextAlignment = false;
            this.xrTableCell2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrTableCell2.Weight = 0.46972041710046497D;
            // 
            // tong_tien
            // 
            this.tong_tien.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.tong_tien.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "thanhtien")});
            this.tong_tien.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.tong_tien.Name = "tong_tien";
            this.tong_tien.StylePriority.UseBorders = false;
            this.tong_tien.StylePriority.UseFont = false;
            this.tong_tien.StylePriority.UseTextAlignment = false;
            xrSummary2.FormatString = "{0:#,#0.00}";
            xrSummary2.Running = DevExpress.XtraReports.UI.SummaryRunning.Report;
            this.tong_tien.Summary = xrSummary2;
            this.tong_tien.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.tong_tien.Weight = 0.46323720845674754D;
            this.tong_tien.SummaryGetResult += new DevExpress.XtraReports.UI.SummaryGetResultHandler(this.tong_tien_SummaryGetResult);
            this.tong_tien.SummaryReset += new System.EventHandler(this.tong_tien_SummaryReset);
            this.tong_tien.SummaryRowChanged += new System.EventHandler(this.tong_tien_SummaryRowChanged);
            // 
            // PageHeader
            // 
            this.PageHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel12,
            this.xrLabel28,
            this.xrLabel6,
            this.xrLabel26,
            this.xrLabel25,
            this.xrLabel24,
            this.xrLabel23,
            this.xrLabel11});
            this.PageHeader.HeightF = 30.625F;
            this.PageHeader.Name = "PageHeader";
            // 
            // xrLabel12
            // 
            this.xrLabel12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
            this.xrLabel12.BorderColor = System.Drawing.Color.Black;
            this.xrLabel12.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            this.xrLabel12.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrLabel12.CanGrow = false;
            this.xrLabel12.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrLabel12.ForeColor = System.Drawing.Color.Black;
            this.xrLabel12.LocationFloat = new DevExpress.Utils.PointFloat(812.5413F, 0F);
            this.xrLabel12.Multiline = true;
            this.xrLabel12.Name = "xrLabel12";
            this.xrLabel12.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel12.SizeF = new System.Drawing.SizeF(151.7831F, 30.625F);
            this.xrLabel12.StylePriority.UseBackColor = false;
            this.xrLabel12.StylePriority.UseBorderColor = false;
            this.xrLabel12.StylePriority.UseBorderDashStyle = false;
            this.xrLabel12.StylePriority.UseBorders = false;
            this.xrLabel12.StylePriority.UseBorderWidth = false;
            this.xrLabel12.StylePriority.UseFont = false;
            this.xrLabel12.StylePriority.UseForeColor = false;
            this.xrLabel12.StylePriority.UsePadding = false;
            this.xrLabel12.StylePriority.UseTextAlignment = false;
            this.xrLabel12.Text = "Đơn giá";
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
            this.xrLabel28.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrLabel28.ForeColor = System.Drawing.Color.Black;
            this.xrLabel28.LocationFloat = new DevExpress.Utils.PointFloat(661.7544F, 0F);
            this.xrLabel28.Multiline = true;
            this.xrLabel28.Name = "xrLabel28";
            this.xrLabel28.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel28.SizeF = new System.Drawing.SizeF(150.7861F, 30.625F);
            this.xrLabel28.StylePriority.UseBackColor = false;
            this.xrLabel28.StylePriority.UseBorderColor = false;
            this.xrLabel28.StylePriority.UseBorderDashStyle = false;
            this.xrLabel28.StylePriority.UseBorders = false;
            this.xrLabel28.StylePriority.UseBorderWidth = false;
            this.xrLabel28.StylePriority.UseFont = false;
            this.xrLabel28.StylePriority.UseForeColor = false;
            this.xrLabel28.StylePriority.UsePadding = false;
            this.xrLabel28.StylePriority.UseTextAlignment = false;
            this.xrLabel28.Text = "Số lượng";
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
            this.xrLabel6.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrLabel6.ForeColor = System.Drawing.Color.Black;
            this.xrLabel6.LocationFloat = new DevExpress.Utils.PointFloat(391.9454F, 0F);
            this.xrLabel6.Multiline = true;
            this.xrLabel6.Name = "xrLabel6";
            this.xrLabel6.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel6.SizeF = new System.Drawing.SizeF(196.7921F, 30.625F);
            this.xrLabel6.StylePriority.UseBackColor = false;
            this.xrLabel6.StylePriority.UseBorderColor = false;
            this.xrLabel6.StylePriority.UseBorderDashStyle = false;
            this.xrLabel6.StylePriority.UseBorders = false;
            this.xrLabel6.StylePriority.UseBorderWidth = false;
            this.xrLabel6.StylePriority.UseFont = false;
            this.xrLabel6.StylePriority.UseForeColor = false;
            this.xrLabel6.StylePriority.UsePadding = false;
            this.xrLabel6.StylePriority.UseTextAlignment = false;
            this.xrLabel6.Text = "Quy Cách";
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
            this.xrLabel26.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrLabel26.ForeColor = System.Drawing.Color.Black;
            this.xrLabel26.LocationFloat = new DevExpress.Utils.PointFloat(588.7375F, 0F);
            this.xrLabel26.Multiline = true;
            this.xrLabel26.Name = "xrLabel26";
            this.xrLabel26.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel26.SizeF = new System.Drawing.SizeF(73.01697F, 30.625F);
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
            this.xrLabel25.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrLabel25.ForeColor = System.Drawing.Color.Black;
            this.xrLabel25.LocationFloat = new DevExpress.Utils.PointFloat(176.0561F, 0F);
            this.xrLabel25.Multiline = true;
            this.xrLabel25.Name = "xrLabel25";
            this.xrLabel25.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel25.SizeF = new System.Drawing.SizeF(215.8893F, 30.625F);
            this.xrLabel25.StylePriority.UseBackColor = false;
            this.xrLabel25.StylePriority.UseBorderColor = false;
            this.xrLabel25.StylePriority.UseBorderDashStyle = false;
            this.xrLabel25.StylePriority.UseBorders = false;
            this.xrLabel25.StylePriority.UseBorderWidth = false;
            this.xrLabel25.StylePriority.UseFont = false;
            this.xrLabel25.StylePriority.UseForeColor = false;
            this.xrLabel25.StylePriority.UsePadding = false;
            this.xrLabel25.StylePriority.UseTextAlignment = false;
            this.xrLabel25.Text = "Tên Vật Tư";
            this.xrLabel25.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel24
            // 
            this.xrLabel24.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
            this.xrLabel24.BorderColor = System.Drawing.Color.Black;
            this.xrLabel24.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            this.xrLabel24.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrLabel24.CanGrow = false;
            this.xrLabel24.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrLabel24.ForeColor = System.Drawing.Color.Black;
            this.xrLabel24.LocationFloat = new DevExpress.Utils.PointFloat(44.58332F, 0F);
            this.xrLabel24.Name = "xrLabel24";
            this.xrLabel24.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel24.SizeF = new System.Drawing.SizeF(131.4728F, 30.625F);
            this.xrLabel24.StylePriority.UseBackColor = false;
            this.xrLabel24.StylePriority.UseBorderColor = false;
            this.xrLabel24.StylePriority.UseBorderDashStyle = false;
            this.xrLabel24.StylePriority.UseBorders = false;
            this.xrLabel24.StylePriority.UseBorderWidth = false;
            this.xrLabel24.StylePriority.UseFont = false;
            this.xrLabel24.StylePriority.UseForeColor = false;
            this.xrLabel24.StylePriority.UsePadding = false;
            this.xrLabel24.StylePriority.UseTextAlignment = false;
            this.xrLabel24.Text = "Mã Vật Tư";
            this.xrLabel24.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrLabel23
            // 
            this.xrLabel23.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
            this.xrLabel23.BorderColor = System.Drawing.Color.Black;
            this.xrLabel23.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            this.xrLabel23.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrLabel23.CanGrow = false;
            this.xrLabel23.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrLabel23.ForeColor = System.Drawing.Color.Black;
            this.xrLabel23.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.xrLabel23.Name = "xrLabel23";
            this.xrLabel23.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel23.SizeF = new System.Drawing.SizeF(44.58333F, 30.625F);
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
            // xrLabel11
            // 
            this.xrLabel11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
            this.xrLabel11.BorderColor = System.Drawing.Color.Black;
            this.xrLabel11.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            this.xrLabel11.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrLabel11.CanGrow = false;
            this.xrLabel11.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.xrLabel11.ForeColor = System.Drawing.Color.Black;
            this.xrLabel11.LocationFloat = new DevExpress.Utils.PointFloat(964.3241F, 0F);
            this.xrLabel11.Multiline = true;
            this.xrLabel11.Name = "xrLabel11";
            this.xrLabel11.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel11.SizeF = new System.Drawing.SizeF(150.6741F, 30.625F);
            this.xrLabel11.StylePriority.UseBackColor = false;
            this.xrLabel11.StylePriority.UseBorderColor = false;
            this.xrLabel11.StylePriority.UseBorderDashStyle = false;
            this.xrLabel11.StylePriority.UseBorders = false;
            this.xrLabel11.StylePriority.UseBorderWidth = false;
            this.xrLabel11.StylePriority.UseFont = false;
            this.xrLabel11.StylePriority.UseForeColor = false;
            this.xrLabel11.StylePriority.UsePadding = false;
            this.xrLabel11.StylePriority.UseTextAlignment = false;
            this.xrLabel11.Text = "Thành tiền";
            this.xrLabel11.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // donMuaHang
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin,
            this.ReportHeader,
            this.ReportFooter,
            this.PageHeader});
            this.Landscape = true;
            this.Margins = new System.Drawing.Printing.Margins(28, 26, 0, 0);
            this.PageHeight = 827;
            this.PageWidth = 1169;
            this.PaperKind = System.Drawing.Printing.PaperKind.A4;
            this.Version = "19.1";
            ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

    }

    #endregion

    decimal totalUnits = 0;
    decimal totalUnits1 = 0;
    decimal totalUnits2 = 0;

    private void tong_tien_SummaryRowChanged(object sender, EventArgs e)
    {
        //totalUnits += Convert.ToDecimal(GetCurrentColumnValue("thanhtien"));
    }

    private void tong_tien_SummaryReset(object sender, EventArgs e)
    {
        //totalUnits = 0;
    }

    private void tong_tien_SummaryGetResult(object sender, SummaryGetResultEventArgs e)
    {
        //e.Result = VNN_VariablePublic.autoRound(totalUnits, 4);
        // e.Handled = true;
    }

    private void tong_tien_thue_SummaryRowChanged(object sender, EventArgs e)
    {
        // totalUnits1 += Convert.ToDecimal(GetCurrentColumnValue("thanhtien"));
    }

    private void tong_tien_thue_SummaryReset(object sender, EventArgs e)
    {
        //totalUnits1 = 0;
    }

    private void tong_tien_thue_SummaryGetResult(object sender, SummaryGetResultEventArgs e)
    {
        // e.Result = VNN_VariablePublic.autoRound(totalUnits, 4);
        //   e.Handled = true;
    }
}*/
