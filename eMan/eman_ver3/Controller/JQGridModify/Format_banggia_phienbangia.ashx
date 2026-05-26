<%@ WebHandler Language="C#" Class="Format_banggia_phienbangia" %>
using System;
using System.Web;
using System.Linq;
using System.Collections.Generic;
using System.Data;
using Newtonsoft.Json;
using DataAcess;
public class Format_banggia_phienbangia : IHttpHandler, System.Web.SessionState.IRequiresSessionState
{
    public EntityContext db = new EntityContext();
    public User_TK userTK = null;
    public string oper = "vnn";
    public void ProcessRequest(HttpContext context)
    {
        if (Security.id_taikhoan(context) != "")
        {
            oper = context.Request.QueryString["oper"] == null ? context.Request.Form["oper"] : context.Request.QueryString["oper"];
        }
        switch (oper)
        {
            case "loadBangGia":
                this.loadBangGia(context);
                break;
            default:
                break;
        }
    }

    public void loadBangGia(HttpContext context)
    {
        var ten = context.Request.QueryString["type"];
		
		var id_NCC = db.md_doitackinhdoanh.Where(s =>s.ma_dtkd == ten).FirstOrDefault();

		var check_gia = (from a in db.md_banggia
                                         join b in db.md_phienbangia on a.md_banggia_id equals b.md_banggia_id
                                         join c in db.md_giasanpham on b.md_phienbangia_id equals c.md_phienbangia_id
										 join d in db.md_sanpham on c.md_sanpham_id equals d.md_sanpham_id
										 join f in db.md_donvitinhsanpham on c.md_donvitinhsanpham_id equals f.md_donvitinhsanpham_id
										 join thue in db.md_thue_sanpham on d.md_thue_sanpham_id equals thue.md_thue_sanpham_id
                                         where
                                         a.lienket_bg == id_NCC.ma_dtkd
										 & b.md_banggia_id == a.md_banggia_id
                                         & b.hoatdong == true
                                         select new
                                         {
											c.md_giasanpham_id,
											d.ma_sanpham,
											d.mota_tiengviet,
											f.ten_dvt,
											c.gia,
											thue.ten_thue_sanpham
                                         }
                                        );
										
		var List1 = check_gia.Select(s => new PhienBangGia_VPP
        {
            id = s.md_giasanpham_id,
            md_sanpham_id = s.ma_sanpham,
            mota_tiengviet = s.mota_tiengviet,
            md_donvitinhsanpham_id = s.ten_dvt,
            gia = s.gia,
			md_thue_sanpham_id = s.ten_thue_sanpham

        });
		
        context.Response.Write(JsonConvert.SerializeObject(List1.ToList()));
    }

    public class PhienBangGia_VPP
    {
        public string id { get; set; }
        public string md_sanpham_id { get; set; }
        public string mota_tiengviet { get; set; }
        public string md_donvitinhsanpham_id { get; set; }
        public decimal? gia { get; set; }
		public decimal? gia_mua { get; set; }
		public string md_thue_sanpham_id { get; set; }

    }

    public bool IsReusable
    {
        get { return false; }
    }
}