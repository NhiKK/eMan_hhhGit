<%@ WebHandler Language="C#" Class="API_GuiNhanDonHang" %>
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using DataAcess;
using Newtonsoft.Json;

public class API_GuiNhanDonHang : IHttpHandler
{
    private EntityContext db = new EntityContext();
    public void ProcessRequest(HttpContext context)
    {
        string oper = context.Request.QueryString["oper"];
        switch (oper)
        {
            case "NhanDonHang":
                this.NhanDonHang(context);
                break;
            case "getListDSDH":
                this.getListDSDH(context);
                break;
            case "kiemTraTon":
                this.kiemTraTon(context);
                break;
            case "tragiuton":
                this.tragiuton(context);
                break;
        }
    }

    public void kiemTraTon(HttpContext context)
    {
        var giuton = context.Request.QueryString["giuton"] == "1";
        string msg = "";
        try
        {
            string strdata = context.Request.Form["data"];
            var data = JsonConvert.DeserializeObject<Dictionary<string, object>>(strdata);
            var inputs = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(data["result"] + "");
            var lst = new List<Dictionary<string, object>>();
            foreach (var input in inputs)
            {
                string msp = input["msp"] + "";
                string ncc = input["nhaCungCap"] + "";
                var slDonHang = (input["soluong"] + "").ToNullableDecimal().GetValueOrDefault(0);
                var donhangId = input["donhangId"] + "";
                var sp = db.md_sanpham.Where(s => s.ma_sanpham == msp).FirstOrDefault();
                if (sp != null)
                {
                    var bomMoiNhat = db.md_sanpham_bom.Where(s => s.md_sanpham_id == sp.md_sanpham_id & s.ngay_hieuluc <= DateTime.Now).OrderByDescending(s => s.ngay_hieuluc).Select(s => s.md_sanpham_bom_id).FirstOrDefault();
                    var hangTrus = db.md_sanpham_bom_vattu.Where(s => s.md_sanpham_bom_id == bomMoiNhat & s.soluong > 0).Take(100).Select(s => s.md_sanpham_id).ToList();
                    var hangTrongKhoServers = db.md_kho_sanpham.Where(s => hangTrus.Contains(s.md_sanpham_id) | s.md_sanpham_id == sp.md_sanpham_id).ToList();
                    var hangTrongKhos = db.md_kho_sanpham.Local.Where(s => hangTrus.Contains(s.md_sanpham_id) | s.md_sanpham_id == sp.md_sanpham_id).ToList();

                    //Hang TP ton
                    var hangTrongKhoGrps = (
                          from a in hangTrongKhos
                          join b in db.md_kho on a.md_kho_id equals b.md_kho_id
                          where
                            a.md_sanpham_id == sp.md_sanpham_id
                            & b.hangton == true
                          orderby
                            0
                          select
                            new { a, lasp = true }
                    ).ToList();
                    //Hang du tru cong doan 1
                    var hangTrongKhoGrps1 = (
                          from a in hangTrongKhos
                          join b in db.md_kho on a.md_kho_id equals b.md_kho_id
                          where
                            hangTrus.Contains(a.md_sanpham_id)
                            & b.hangdutru == true
                          orderby
                            1
                          select
                            new { a, lasp = false }
                    ).ToList();
                    //Hang du tru cong doan 2 neu cong doan 1 khong co
                    if (hangTrongKhoGrps1.Count > 0)
                    {
                        hangTrongKhoGrps.AddRange(hangTrongKhoGrps1);
                    }
                    else
                    {
                        foreach (var hangTru in hangTrus)
                        {
                            var btp = db.md_sanpham.Where(s => s.md_sanpham_id == hangTru & s.ban_thanhpham == true).FirstOrDefault();
                            if (btp != null)
                            {
                                var bomMoiNhat2 = db.md_sanpham_bom.Where(s => s.md_sanpham_id == hangTru & s.ngay_hieuluc <= DateTime.Now).OrderByDescending(s => s.ngay_hieuluc).Select(s => s.md_sanpham_bom_id).FirstOrDefault();
                                if (!string.IsNullOrWhiteSpace(bomMoiNhat2))
                                {
                                    var hangTrus2 = db.md_sanpham_bom_vattu.Where(s => s.md_sanpham_bom_id == bomMoiNhat2 & s.soluong > 0).Take(100).Select(s => s.md_sanpham_id).ToList();
                                    var hangTrongKhoServers2 = db.md_kho_sanpham.Where(s => hangTrus2.Contains(s.md_sanpham_id) | s.md_sanpham_id == sp.md_sanpham_id).ToList();
                                    var hangTrongKhos2 = db.md_kho_sanpham.Local.Where(s => hangTrus2.Contains(s.md_sanpham_id) | s.md_sanpham_id == sp.md_sanpham_id).ToList();

                                    var hangTrongKhoGrps2 = (
                                          from a in hangTrongKhos2
                                          join b in db.md_kho on a.md_kho_id equals b.md_kho_id
                                          where
                                            hangTrus2.Contains(a.md_sanpham_id)
                                            & b.hangdutru == true
                                          select
                                            new { a, lasp = false }
                                    ).ToList();

                                    hangTrongKhoGrps.AddRange(hangTrongKhoGrps2);
                                }
                            }
                        }
                    }

                    decimal soluong = 0, soluongTP = 0, soluongLT = 0;
                    string mspTru = "", idTru = "";
                    if (hangTrongKhoGrps.Count > 0)
                    {
                        soluong = hangTrongKhoGrps.Select(s => s.a.soluong.GetValueOrDefault(0) - s.a.giucho.GetValueOrDefault(0)).Sum();
                        soluongTP = hangTrongKhoGrps.Where(s => s.lasp == true).Select(s => s.a.soluong.GetValueOrDefault(0) - s.a.giucho.GetValueOrDefault(0)).Sum();
                        //soluong = soluong > slDonHang ? slDonHang : soluong;
                        //soluongTP = soluongTP > soluong ? soluong : soluongTP;
                        idTru = hangTrongKhoGrps.Where(s => s.lasp == false).Select(s => s.a.md_sanpham_id).FirstOrDefault();
                        mspTru = db.md_sanpham.Where(s => s.md_sanpham_id == idTru).Select(s => s.ma_sanpham).FirstOrDefault();

                        foreach (var a in hangTrongKhoGrps)
                        {
                            var gctkDCsServer = db.md_kho_giucho.Where(s =>
                                s.md_sanpham_id == a.a.md_sanpham_id
                                & s.md_kho_id == a.a.md_kho_id
                                & s.md_donvitinhsanpham_id == sp.md_sanpham_id
                                & s.sctlienquan == donhangId).ToList();

                            var gctkDCs = db.md_kho_giucho.Local.Where(s =>
                                s.md_sanpham_id == a.a.md_sanpham_id
                                & s.md_kho_id == a.a.md_kho_id
                                & s.md_donvitinhsanpham_id == sp.md_sanpham_id
                                & s.sctlienquan == donhangId).ToList();

                            decimal sldgc = 0;
                            foreach (var gctkDC in gctkDCs)
                            {
                                a.a.giucho = a.a.giucho.GetValueOrDefault(0) - gctkDC.soluong_giucho.GetValueOrDefault(0);
                                sldgc += gctkDC.soluong_giucho.GetValueOrDefault(0);
                                db.md_kho_giucho.Remove(gctkDC);
                            }

                            var gctkDCs2Server = db.md_kho_giucho.Where(s =>
                                s.md_sanpham_id == a.a.md_sanpham_id
                                & s.md_kho_id == a.a.md_kho_id
                                & s.md_donvitinhsanpham_id != sp.md_sanpham_id
                                & s.sctlienquan == donhangId).ToList();

                            var gctkDCs2 = db.md_kho_giucho.Local.Where(s =>
                                s.md_sanpham_id == a.a.md_sanpham_id
                                & s.md_kho_id == a.a.md_kho_id
                                & s.md_donvitinhsanpham_id != sp.md_sanpham_id
                                & s.sctlienquan == donhangId).ToList();

                            foreach (var gctkDC2 in gctkDCs2)
                            {
                                sldgc += gctkDC2.soluong_giucho.GetValueOrDefault(0);
                            }

                            soluong = soluong + sldgc;
                            if (a.lasp)
                                soluongTP = soluongTP + sldgc;

                            if (giuton & ncc == Helper.COMPANY)
                            {
                                var slcl = a.a.soluong.GetValueOrDefault(0) - a.a.giucho.GetValueOrDefault(0);
                                if (slDonHang > 0 & slcl > 0)
                                {
                                    var slgc = slDonHang > slcl ? slcl : slDonHang;
                                    //soluong += slgc;
                                    soluongLT += slgc;
                                    //if (a.lasp)
                                    //    soluongTP += slgc;
                                    //else if(idTru != a.a.md_sanpham_id)
                                    //{
                                    //    idTru = a.a.md_sanpham_id;
                                    //    mspTru = db.md_sanpham.Where(s => s.md_sanpham_id == idTru).Select(s => s.ma_sanpham).FirstOrDefault();
                                    //}
                                    a.a.giucho = a.a.giucho.GetValueOrDefault(0) + slgc;
                                    slDonHang = slDonHang - slgc;

                                    var gctk = new md_kho_giucho();
                                    gctk.md_kho_giucho_id = Helper.getNewId();
                                    gctk.md_kho_id = a.a.md_kho_id;
                                    gctk.md_sanpham_id = a.a.md_sanpham_id;
                                    gctk.md_donvitinhsanpham_id = sp.md_sanpham_id;
                                    gctk.soluong_giucho = slgc;
                                    gctk.sctlienquan = donhangId;
                                    db.md_kho_giucho.Add(gctk);
                                }
                            }
                        }
                    }
                    var item = new Dictionary<string, object>();
                    item["msp"] = msp;
                    item["mspTru"] = mspTru;
                    item["soluong"] = soluong;
                    item["soluongTP"] = soluongTP;
                    item["soluongLT"] = soluongLT;
                    lst.Add(item);
                }
            }
            msg = JsonConvert.SerializeObject(lst);

            if (giuton)
                db.SaveChanges();
        }
        catch (Exception ex)
        {
            msg = "false##" + ex.Message;
        }
        context.Response.Write(msg);
    }

    public void getListDSDH(HttpContext context)
    {
        string msg = "";
        try
        {
            string strdata = context.Request.Form["data"];
            var data = JsonConvert.DeserializeObject<Dictionary<string, object>>(strdata);
            var result = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(data["result"] + "");
            var lst = new List<Dictionary<string, object>>();
            foreach (var a in result)
            {
                string c_dsdh_id = a["c_danhsachdathang_id"] + "";
                var dsdh = db.c_danhsachdathang.Where(s => s.c_danhsachdathang_id == c_dsdh_id).FirstOrDefault();
                if (dsdh != null)
                {
                    var item = new Dictionary<string, object>();
                    item["c_danhsachdathang_id"] = dsdh.c_danhsachdathang_id;
                    item["trangthai"] = dsdh.trangthai == "HIEULUC" ? "DAHIEULUC" : dsdh.trangthai;
                    lst.Add(item);
                }
            }
            msg = JsonConvert.SerializeObject(lst);
        }
        catch (Exception ex)
        {
            msg = "false##" + ex.Message;
        }
        context.Response.Write(msg);
    }

    public void NhanDonHang(HttpContext context)
    {
        string msg = "";
        string strdata = "";

        try
        {
            strdata = context.Request.Form["data"];
            var data = JsonConvert.DeserializeObject<Dictionary<string, object>>(strdata);
            var result = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(data["result"].ToString());

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    foreach (var a in result)
                    {
                        var item = JsonConvert.DeserializeObject<Dictionary<string, object>>(a["c_danhsachdathang"].ToString());
                        var lstItem = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(a["c_dongdsdh"].ToString());
                        var lstItem2 = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(a["c_phidathang"].ToString());
                        string c_danhsachdathang_id = item["c_danhsachdathang_id"] + "";
                        var exist = db.c_danhsachdathang.Where(s => s.c_danhsachdathang_id == c_danhsachdathang_id).FirstOrDefault();
                        if (exist == null)
                        {
                            var c_dsdh = new c_danhsachdathang();
                            c_dsdh.anco_check = true;
                            c_dsdh.check_nangluc = false;
                            c_dsdh.c_danhsachdathang_id = item["c_danhsachdathang_id"] + "";
                            c_dsdh.c_donhang_id = item["c_donhang_id"] + "";
                            c_dsdh.dg_nangluc = false;
                            c_dsdh.diachigiaohang = item["diachigiaohang"] + "";
                            c_dsdh.discount = Convert.ToDecimal(item["discount"]);
                            c_dsdh.grandtotal = Convert.ToDecimal(item["grandtotal"]);
                            c_dsdh.hangiaohang_po = Convert.ToDateTime(item["hangiaohang_po"]);
                            c_dsdh.hoatdong = true;
                            c_dsdh.huongdanlamhang = item["huongdanlamhang"].ToString();
                            c_dsdh.huongdanlamhangchung = item["huongdanlamhangchung"].ToString();
                            c_dsdh.isgui_hdlh = Convert.ToBoolean(item["isgui_hdlh"]);
                            //c_dsdh.khachhang = item["khachhang"] + "";
                            c_dsdh.md_doitackinhdoanh_id = item["md_doitackinhdoanh_id"] + "";
                            c_dsdh.md_trangthai_id = item["md_trangthai_id"] + "";
                            c_dsdh.mota = item["mota"] + "";
                            c_dsdh.ngaycapnhat = Convert.ToDateTime(item["ngaycapnhat"]);
                            c_dsdh.ngaylap = Convert.ToDateTime(item["ngaylap"]);
                            c_dsdh.ngaytao = DateTime.Now;
                            c_dsdh.ngay_tigia = null;
                            c_dsdh.nguoicapnhat = item["nguoicapnhat"] + "";
                            c_dsdh.nguoitao = item["nguoitao"] + "";
                            c_dsdh.nguoi_dathang = item["nguoi_dathang"] + "";
                            c_dsdh.nguoi_phutrach = item["nguoi_phutrach"] + "";
                            c_dsdh.sochungtu = item["sochungtu"] + "";
                            c_dsdh.so_po = item["so_po"] + "";
                            c_dsdh.total = Convert.ToDecimal(item["total"]);
                            c_dsdh.trangthai = item["trangthai"] + "";
                            db.c_danhsachdathang.Add(c_dsdh);
                            db.SaveChanges();

                            foreach (var b in lstItem)
                            {
                                string ma_sanpham = b["md_sanpham_id"] + "";
                                var c_dongdsdh = new c_dongdsdh();
                                c_dongdsdh.w2 = Convert.ToDecimal(b["w2"]);
                                c_dongdsdh.w1 = Convert.ToDecimal(b["w1"]);
                                c_dongdsdh.vn = Convert.ToDecimal(b["vn"]);
                                c_dongdsdh.vl = Convert.ToDecimal(b["vl"]);
                                c_dongdsdh.vd = Convert.ToDecimal(b["vd"]);
                                c_dongdsdh.v2 = Convert.ToDecimal(b["v2"]);
                                c_dongdsdh.tem_dan = b["tem_dan"] + ""; ;
                                c_dongdsdh.sothutu = Convert.ToInt32(b["sothutu"]);
                                c_dongdsdh.sl_outer = Convert.ToDecimal(b["sl_outer"]);
                                c_dongdsdh.dvt_outer = b["dvt_outer"] + "";
                                c_dongdsdh.sl_inner = Convert.ToDecimal(b["sl_inner"]);
                                c_dongdsdh.dvt_inner = b["dvt_inner"] + "";
                                c_dongdsdh.sl_huy = Convert.ToDecimal(b["sl_huy"]);
                                c_dongdsdh.sl_dathang = Convert.ToDecimal(b["sl_dathang"]);
                                c_dongdsdh.sl_dagiao = Convert.ToDecimal(b["sl_dagiao"]);
                                c_dongdsdh.sl_cont = Convert.ToDecimal(b["sl_cont"]);
                                c_dongdsdh.sl_conlai = Convert.ToDecimal(b["sl_conlai"]);
                                c_dongdsdh.mota = b["mota"] + "";
                                c_dongdsdh.md_sanpham_id = ma_sanpham + "";
                                c_dongdsdh.md_donggoi_id = b["md_donggoi_id"] + "";
                                c_dongdsdh.md_doitackinhdoanh_id = b["md_doitackinhdoanh_id"] + "";
                                c_dongdsdh.ma_sanpham_khach = ma_sanpham + "";
                                c_dongdsdh.ma_sanpham_khach2 = b["ma_sanpham_khach"] + "";
                                c_dongdsdh.l2 = Convert.ToDecimal(b["l2"]);
                                c_dongdsdh.l1 = Convert.ToDecimal(b["l1"]);
                                c_dongdsdh.huongdan_dathang = b["huongdan_dathang"] + "";
                                c_dongdsdh.hoatdong = true;
                                c_dongdsdh.h2 = Convert.ToDecimal(b["h2"]);
                                c_dongdsdh.h1 = Convert.ToDecimal(b["h1"]);
                                c_dongdsdh.gianhap = Convert.ToDecimal(b["gianhap"]);
                                c_dongdsdh.ghichu_vachngan = b["ghichu_vachngan"] + "";
                                c_dongdsdh.c_dongdsdh_id = b["c_dongdsdh_id"] + "";
                                c_dongdsdh.c_dongdonhang_id = b["c_dongdonhang_id"] + "";
                                c_dongdsdh.c_danhsachdathang_id = b["c_danhsachdathang_id"] + "";
                                c_dongdsdh.anco_check = true;
                                db.c_dongdsdh.Add(c_dongdsdh);
                                db.SaveChanges();
                            }

                            // foreach (var b in lstItem2)
                            // {
                            // var c_phidathang = new c_phidathang();
                            // c_phidathang.c_phidathang_id = b["c_phidathang_id"] + "";
                            // c_phidathang.c_danhsachdathang_id = b["c_danhsachdathang_id"] + "";
                            // c_phidathang.hoatdong = true;
                            // c_phidathang.isphicong = Convert.ToBoolean(b["isphicong"] + "");
                            // c_phidathang.mota = b["mota"] + "";
                            // c_phidathang.ngaytao = DateTime.Now;
                            // c_phidathang.ngaycapnhat = DateTime.Now;
                            // c_phidathang.sotien = Convert.ToDecimal(b["sotien"] + "");
                            // c_phidathang.anco_check = true;
                            // db.c_phidathang.Add(c_phidathang);
                            // db.SaveChanges();
                            // }
                        }
                    }
                }
                catch (Exception ex)
                {
                    msg += string.Format(@"
						<div style='color:red'>Có lỗi xảy ra: {0}</div>
						<div style='display:none'>{1}</div>
						<div style='display:none'>{2}</div>
						", ex.Message, strdata, ex + "");
                }

                if (msg.Length <= 0)
                    transaction.Commit();
                else
                    transaction.Rollback();
            }
        }
        catch (Exception ex)
        {
            msg += string.Format(@"
				<div style='color:red'>Có lỗi xảy ra: {0}</div>
				<div style='display:none'>{1}</div>
				<div style='display:none'>{2}</div>
				", ex.Message, strdata, ex + "");
        }

        context.Response.Write(msg);
    }


    public void tragiuton(HttpContext context)
    {
        string msg = "";
        string strdata = "";

        try
        {
            strdata = context.Request.Form["data"];
            var data = JsonConvert.DeserializeObject<Dictionary<string, object>>(strdata);
            var result = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(data["result"].ToString());

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    foreach (var itemres in result)
                    {
                        var lstItem = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(itemres["c_chitietphieuhanngach"].ToString());
                        foreach (var item in lstItem)
                        {
                            string msp = item["msp"] + "";
                            var slDonHang = (item["soluong"] + "").ToNullableDecimal().GetValueOrDefault(0);
                            var sochungtu = item["sochungtu"] + "";
                            var sp = db.md_sanpham.Where(s => s.ma_sanpham == msp).FirstOrDefault();
                            if (sp != null)
                            {
                                if (slDonHang > 0)
                                {
                                    //tra giu ton kho giu cho
                                    var gctk = db.md_kho_giucho.Where(s => s.md_sanpham_id == sp.md_sanpham_id & s.sctlienquan == sochungtu).FirstOrDefault();
                                    if (gctk != null)
                                        gctk.soluong_giucho = gctk.soluong_giucho.GetValueOrDefault(0) - slDonHang;
                                    //end tra giu ton kho giu cho

                                    //tra giu cho kho hang hoa
                                    var bomMoiNhat = db.md_sanpham_bom.Where(s => s.md_sanpham_id == sp.md_sanpham_id & s.ngay_hieuluc <= DateTime.Now).OrderByDescending(s => s.ngay_hieuluc).Select(s => s.md_sanpham_bom_id).FirstOrDefault();
                                    var hangTrus = db.md_sanpham_bom_vattu.Where(s => s.md_sanpham_bom_id == bomMoiNhat & s.soluong > 0).Take(100).Select(s => s.md_sanpham_id).ToList();
                                    var hangTrongKhoServers = db.md_kho_sanpham.Where(s => hangTrus.Contains(s.md_sanpham_id) | s.md_sanpham_id == sp.md_sanpham_id).ToList();
                                    var hangTrongKhos = db.md_kho_sanpham.Local.Where(s => hangTrus.Contains(s.md_sanpham_id) | s.md_sanpham_id == sp.md_sanpham_id).ToList();

                                    var hangTrongKhoGrps = (
                                          from a in hangTrongKhos
                                          join b in db.md_kho on a.md_kho_id equals b.md_kho_id
                                          where
                                            (
                                                hangTrus.Contains(a.md_sanpham_id)
                                                & b.hangdutru == true
                                                |
                                                a.md_sanpham_id == sp.md_sanpham_id
                                            )
                                            & b.hangton == true
                                          select
                                            new { a }
                                    ).ToList();

                                    if (hangTrongKhoGrps.Count > 0)
                                    {
                                        foreach (var a in hangTrongKhoGrps)
                                        {
                                            a.a.giucho = a.a.giucho.GetValueOrDefault(0) - slDonHang;
                                        }
                                    }
                                    //end tra giu cho kho hang hoa
                                }

                                db.SaveChanges();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    msg += string.Format(@"
						<div style='color:red'>Có lỗi xảy ra: {0}</div>
						<div style='display:none'>{1}</div>
						<div style='display:none'>{2}</div>
						", ex.Message, strdata, ex + "");
                }

                if (msg.Length <= 0)
                    transaction.Commit();
                else
                    transaction.Rollback();
            }
        }
        catch (Exception ex)
        {
            msg += string.Format(@"
				<div style='color:red'>Có lỗi xảy ra: {0}</div>
				<div style='display:none'>{1}</div>
				<div style='display:none'>{2}</div>
				", ex.Message, strdata, ex + "");
        }

        context.Response.Write(msg);
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}


