using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DevExpress.XtraReports.UI;
using System.Data.SqlClient;
using System.Data;
using DataAcess;

public partial class PrintControllers_MD_00_DSDHJQGS_ThongTinSanPhamGiuCho : System.Web.UI.Page
{
    public string logo = "", sothapphan = "", inPDF = "";
    public InfoPrint infoPrint = PrintAnco2.GetInfoPrint();
    public HttpContext context = HttpContext.Current;
    protected void Page_Load(object sender, EventArgs e)
    {
        var context = HttpContext.Current;
        sothapphan = PrintAnco2.GetDecimal(context.Request.QueryString["stp"], 1);
        inPDF = "2";

        string nameTemp = "Thông Tin Sản Phẩm Giữ Chỗ.xls";
        string nameRpt = "Thông Tin Sản Phẩm Giữ Chỗ";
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
		EntityContext db = new EntityContext();
		string c_danhsachdathang_id = Request.QueryString["id"];
		
		string trangthai = db.c_danhsachdathang.Where(s => s.c_danhsachdathang_id == c_danhsachdathang_id).Select(s => s.md_trangthai_id).FirstOrDefault();
		
		string sql = String.Format(@"
							declare @id varchar(32) = '{0}'      

                            SELECT
	                            dsdh.sochungtu as sct_dsdh,
	                            dsdh.so_po as sct_dh,
                                sp.ma_sanpham as ma_sp,
	                            dh.sl_dathang as sl_dh,

	                            (select sum (soluong_giucho) from md_kho_giucho 
	                            where sctlienquan = dsdh.so_po 
	                            and md_donvitinhsanpham_id = dh.md_sanpham_id) as sl_gc,

	                            (select sum (soluong_giucho) from md_kho_giucho
		                            where sctlienquan = dsdh.so_po
		                            and md_donvitinhsanpham_id = dh.md_sanpham_id
		                            and md_donvitinhsanpham_id = md_sanpham_id) as sl_tp,

	                            (select sum (soluong_giucho) from md_kho_giucho 
	                            where sctlienquan = dsdh.so_po 
	                            and md_donvitinhsanpham_id = dh.md_sanpham_id
	                            and md_donvitinhsanpham_id != md_sanpham_id) as sl_btp,
                                
                                (select case
		                                when dsdh.md_trangthai_id = 'DAXULY' then
			                                (select dh.sl_dathang - isnull (sum(vcnb_dh.soluong_dachuyen),0) from md_kho_giucho gc
				                                left join md_vanchuyennoibo vcnb on vcnb.sctdathang = dsdh.sochungtu
				                                left join md_vanchuyennoibo_cdvc vcnb_dh on vcnb_dh.md_vanchuyennoibo_id = vcnb.md_vanchuyennoibo_id
				                                where gc.md_kho_id = vcnb.tukho
					                                and vcnb.md_vanchuyennoibo_id = vcnb_dh.md_vanchuyennoibo_id
					                                and gc.sctlienquan = dsdh.so_po
					                                and (gc.md_donvitinhsanpham_id = vcnb_dh.md_sanpham_id or gc.md_sanpham_id = vcnb_dh.md_sanpham_id)
					                                and dh.md_sanpham_id = vcnb_dh.md_sanpham_id)
		                                    else
			                                (select dh.sl_dathang - sum (soluong_giucho) from md_kho_giucho 
				                                where sctlienquan = dsdh.so_po 
				                                and md_donvitinhsanpham_id = dh.md_sanpham_id)
		                                    end) as sl_sx

                            FROM c_danhsachdathang dsdh
	                            left join c_dongdsdh dh on dh.c_danhsachdathang_id = dsdh.c_danhsachdathang_id
	                            left join md_sanpham sp on sp.md_sanpham_id = dh.md_sanpham_id
                            
                            WHERE 1=1
								AND dsdh.c_danhsachdathang_id = N'{0}' ORDER BY sp.ma_sanpham asc", c_danhsachdathang_id);
        return sql;
    }
}
