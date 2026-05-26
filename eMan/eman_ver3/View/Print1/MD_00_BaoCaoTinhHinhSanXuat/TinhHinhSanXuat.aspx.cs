using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DevExpress.XtraReports.UI;
using System.Data.SqlClient;
using System.Data;
using DataAcess;

public partial class View_Print_MD_00_BaoCaoTinhHinhSanXuat_TinhHinhSanXuat : System.Web.UI.Page
{
    public string logo = "", sothapphan = "", inPDF = "";
    public InfoPrint infoPrint = PrintAnco2.GetInfoPrint();
    public HttpContext context = HttpContext.Current;
    protected void Page_Load(object sender, EventArgs e)
    {
        var context = HttpContext.Current;
        sothapphan = PrintAnco2.GetDecimal(context.Request.QueryString["stp"], 1);
        inPDF = "2";

        string nameTemp = "(SX) Báo Cáo Tình Hình Sản Xuất.xls";
        string nameRpt = "Báo Cáo Tình Hình Sản Xuất";
        string sql = CreateSql(context);
        var task = new System.Threading.Tasks.Task(() =>
        {
            viewReport(sql);
        });

        var lstSQL = new List<string>();
        lstSQL.Add(sql);
        var lstTbl = new List<int>();
        lstTbl.Add(3);
        var lstDetailTbl = new List<int>();
        lstDetailTbl.Add(3);

        ReportViewer1.Attributes["files"] = context.Request.Form["data"];
        ReportViewer1.Attributes["sql"] = string.Join("(@@)", lstSQL);
        ReportViewer1.Attributes["tablePos"] = string.Join(",", lstTbl);
        ReportViewer1.Attributes["tableDetailPos"] = string.Join(",", lstDetailTbl);
        PrintAnco2.exportDataWithType(task, sql, inPDF, nameTemp, nameRpt, ReportViewer1, true);
    }

    public void viewReport(String SqlQuery)
    {

    }

    public string CreateSql(HttpContext context)
    {
        string tungay = context.Request.QueryString["tu"];
        string denngay = context.Request.QueryString["den"];
        DateTime tu = DateTime.ParseExact(tungay, "dd-MM-yyyy", null);
        DateTime den = DateTime.ParseExact(denngay, "dd-MM-yyyy", null);

        string sql = string.Format(@"
            declare @tungay datetime = convert(datetime,N'{0} 00:00',103);
            declare @denngay datetime = convert(datetime,N'{1} 23:59',103);
            
			declare @table table
            (
                md_sanpham_id nvarchar(max),
                ma_sanpham nvarchar(max),
                sl_tonkho_toithieu decimal(18,2),
                sl_sanxuat_toithieu decimal(18,2),
                sl_kho decimal(18,2),
                slcon_phainhap decimal(18,2),
                sl_giucho decimal(18,2),
                sl_laydh decimal(18,2),
                tansuat int
            )

            insert into @table

            select
            A.md_sanpham_id,
            A.ma_sanpham,
            A.sl_tonkho_toithieu,
            A.sl_sanxuat_toithieu,
            (SUM(A.sl_kho)) as sl_kho,
            (select isnull(SUM(ddh.sl_conlai), 0) from c_danhsachdathang dsdh
                left join c_dongdsdh ddh on dsdh.c_danhsachdathang_id = ddh.c_danhsachdathang_id
                where dsdh.ngaybatdau between @tungay and @denngay
			            and ddh.md_sanpham_id = A.md_sanpham_id
		                and dsdh.donhangtru = 1
			            and dsdh.md_trangthai_id = 'HIEULUC') as slcon_phainhap,
            (SUM(A.sl_giucho)) as sl_giucho,

            (select isnull(SUM(cdvc.soluong_dichchuyen),0) from md_vanchuyennoibo vcnb
            left join md_vanchuyennoibo_cdvc cdvc on vcnb.md_vanchuyennoibo_id = cdvc.md_vanchuyennoibo_id
            where vcnb.ngaychuyen between @tungay and @denngay 
		            and cdvc.md_sanpham_id = A.md_sanpham_id
		            and vcnb.md_trangthai_id = 'HIEULUC') as sl_laydh,

            (select count(*) from md_vanchuyennoibo vcnb
				            left join md_vanchuyennoibo_cdvc cdvc on vcnb.md_vanchuyennoibo_id = cdvc.md_vanchuyennoibo_id
				            where vcnb.ngaychuyen between @tungay and @denngay 
						            and cdvc.md_sanpham_id = A.md_sanpham_id
						            and vcnb.md_trangthai_id = 'HIEULUC') as tansuat
            from 
                (select 
                    sp.md_sanpham_id,
                    sp.ma_sanpham,
                    isnull(sp.sl_tonkho_toithieu, 0) as sl_tonkho_toithieu,
                    isnull(sp.sl_sanxuat_toithieu, 0) as sl_sanxuat_toithieu,
                    isnull(khosp.soluong, 0) as sl_kho,
                    isnull(khosp.giucho, 0) as sl_giucho
                from md_kho kho
                left join md_kho_sanpham khosp on kho.md_kho_id = khosp.md_kho_id
                left join md_sanpham sp on sp.md_sanpham_id = khosp.md_sanpham_id
                where kho.hangdutru = 1 and kho.hangton = 1)A
            group by A.md_sanpham_id, A.ma_sanpham, A.sl_tonkho_toithieu, A.sl_sanxuat_toithieu, A.sl_kho, A.sl_giucho 

            select '{0}' as tungay, '{1}' as denngay, (case
			    when (sl_kho + slcon_phainhap) < sl_sanxuat_toithieu
					then 
						case when (sl_tonkho_toithieu - sl_kho - slcon_phainhap) < sl_sanxuat_toithieu  then sl_sanxuat_toithieu
							else
								(sl_tonkho_toithieu - sl_kho - slcon_phainhap)
							end
				else '0' end)
				as sl_goiy,* from @table order by ma_sanpham
		"
        , tu.ToString("dd/MM/yyyy")
        , den.ToString("dd/MM/yyyy")
        );
		return sql;
    }
}

