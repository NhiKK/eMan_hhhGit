<%@ WebHandler Language="C#" Class="JQGridMD_00_DDHPXModify" %>
using System;
using System.Web;
using System.Linq;
using System.Data.Linq;
using DataAcess;
public class JQGridMD_00_DDHPXModify : IHttpHandler, System.Web.SessionState.IRequiresSessionState
{
    public void ProcessRequest(HttpContext context)
    {
        string oper = "vnn";
        if (Security.id_taikhoan(context) != "")
            oper = context.Request.QueryString["oper"] == null ? context.Request.Form["oper"] : context.Request.QueryString["oper"];
        switch (oper)
        {
            case "add":
                this.add(context);
                break;
            case "edit":
                this.edit(context);
                break;
            case "del":
                this.del(context);
                break;
            case "CA_01_TPNKPX":
                this.CA_01_TPNKPX(context);
                break;
            case "CA_01_TaoYCMVT_BPKH":
                this.CA_01_TaoYCMVT_BPKH(context);
                break;
            case "load_sanpham":
                this.load_sanpham(context);
                break;
            case "CA_01_TachDDH":
                this.CA_01_TachDDH(context);
                break;
            case "CA_01_TongHopVatTu":
                this.CA_01_TongHopVatTu(context);
                break;
            default:
                break;
        }
    }

    public static T Clone<T>(T source)
    {
        var dcs = new System.Runtime.Serialization.DataContractSerializer(typeof(T));
        using (var ms = new System.IO.MemoryStream())
        {
            dcs.WriteObject(ms, source);
            ms.Seek(0, System.IO.SeekOrigin.Begin);
            return (T)dcs.ReadObject(ms);
        }
    }

    public void CA_01_TongHopVatTu(HttpContext context)
    {
        EntityContext db = new EntityContext();
        User_TK us = VNN_Function.get_user(Security.id_taikhoan(context), Security.id_vaitro(context), Security.id_phongban(context));
        string msg = "", taphop_id = "";
        bool commit = true;
        string id = context.Request.Form["id"];
        string[] nht = id.Split(',');
        string sochungtu = VNN_VariablePublic.sochungtu(db, "LXVT", 1);
        using (var transaction = db.Database.BeginTransaction())
        {
            try
            {
                var check_taphop = (from a in db.md_dondathangphanxuong
                                    where nht.Contains(a.md_dondathangphanxuong_id) & a.check_taphop == true
                                    select new { a.check_taphop }).Distinct();

                var check_phanxuong = (from a in db.md_dondathangphanxuong
                                       where nht.Contains(a.md_dondathangphanxuong_id)
                                       select new { a.md_phanxuong_id }).Distinct();

                var get_detail_ddhpx = from a in db.md_dondathangphanxuong
                                       where nht.Contains(a.md_dondathangphanxuong_id) & a.check_taphop != true
                                       select new { a.md_dondathangphanxuong_id, a.sochungtu, a.donhang_thamchieu, a.sctdathang, a.md_phanxuong_id, a.ngaytao };

                string md_dondathangphanxuong_id = "", sochungtu_ddhpx = "", donhang_thamchieu = "", sctdathang = "", md_phanxuong_id = "";
                foreach (var ddhpx in get_detail_ddhpx.OrderBy(s => s.ngaytao).ToList())
                {
                    md_dondathangphanxuong_id += ddhpx.md_dondathangphanxuong_id + ",";
                    sochungtu_ddhpx += ddhpx.sochungtu + "," + "\n";
                    donhang_thamchieu += ddhpx.donhang_thamchieu + "\n";
                    sctdathang += ddhpx.sctdathang + "," + "\n";
                    md_phanxuong_id = ddhpx.md_phanxuong_id;
                }

                //-kiem-tra-dieu-kien-xu-ly----------------
                if(check_taphop.Count() > 0)
                {
                    msg += "<div style='color:red'>Có đơn đặt hàng đã tổng hợp vật tư!</div>";
                }

                if(check_phanxuong.Count() > 1)
                {
                    msg += "<div style='color:red'>Có đơn đặt hàng không cùng phân xưởng!</div>";
                }

                if(msg.Length <= 0)
                {
                    if(get_detail_ddhpx != null)
                    {
                        string sct = sochungtu_ddhpx.TrimEnd('\n');
                        /*----Tao phieu tong hop vat tu----*/
                        //-tao-id------------------------------
                        taphop_id = Helper.getNewId();
                        //- tao phieu tap hop vat tu
                        md_tonghopvattu thvt = new md_tonghopvattu();
                        thvt.md_tonghopvattu_id = taphop_id;
                        //---------------------------------
                        thvt.sochungtu = sochungtu;
                        thvt.md_trangthai_id = "SOANTHAO";
                        //----du-lieu-chinh---------------------------
                        thvt.md_dondathangphanxuong_id = md_dondathangphanxuong_id.TrimEnd(',');
                        thvt.sochungtu_ddhpx = sct.TrimEnd(',');
                        thvt.donhang_thamchieu = donhang_thamchieu.TrimEnd('\n');
                        thvt.sctdathang = sctdathang.TrimEnd('\n');
                        thvt.md_phanxuong_id = md_phanxuong_id;
                        //thvt.yeucaumuavattu = "";
                        //-cac-truong-mac-dinh-----------------------------
                        thvt.nguoitao = us.ad_user_id;
                        thvt.vaitrotao = us.ad_role_id;
                        thvt.bophantao = us.md_phongban_id;
                        thvt.value_nguoitao = us.ma_user;
                        thvt.value_vaitrotao = us.ten_role;
                        thvt.value_bophantao = us.ten_phongban;
                        thvt.nguoicapnhat = us.ad_user_id;
                        thvt.vaitrocapnhat = us.ad_role_id;
                        thvt.bophancapnhat = us.md_phongban_id;
                        thvt.value_nguoicapnhat = us.ma_user;
                        thvt.value_vaitrocapnhat = us.ten_role;
                        thvt.value_bophancapnhat = us.ten_phongban;
                        thvt.hoatdong = true;
                        thvt.ngaytao = DateTime.Now;
                        thvt.ngaycapnhat = DateTime.Now;
                        //-them-moi----------------------------
                        db.md_tonghopvattu.Add(thvt);
                        db.SaveChanges();

                        foreach (var ddhpx in get_detail_ddhpx.OrderBy(s => s.ngaytao).ToList())
                        {
                            var get_detail_dvt =  from a in db.md_dondathangphanxuong_vattu
                                                  where a.md_dondathangphanxuong_id == ddhpx.md_dondathangphanxuong_id
                                                  select new
                                                  {
                                                      a.md_sanpham_id,
                                                      a.mota_tiengviet,
                                                      a.mota_tienganh,
                                                      a.soluong,
                                                      a.sl_hanngach,
                                                      a.sl_giamhanngach,
                                                      a.md_donvitinhsanpham_id
                                                  };

                            foreach (var cdvt in get_detail_dvt.ToList())
                            {
                                /*----Tao-cac-dong-vat-tu----*/
                                md_tonghopvattu_vtu vtu = db.md_tonghopvattu_vtu.Where(s => s.md_tonghopvattu_id == taphop_id & s.md_sanpham_id == cdvt.md_sanpham_id).Take(1).FirstOrDefault();
                                //--truong-hop-1-chua-co-dong-hang-----------------
                                if (vtu == null)
                                {
                                    vtu = new md_tonghopvattu_vtu();
                                    vtu.md_tonghopvattu_vtu_id = Helper.getNewId();
                                    //--truong-hop-2-da-co-dong-hang-----------------
                                    vtu.md_tonghopvattu_id = taphop_id;
                                    //----du-lieu-chinh--------------------------------
                                    vtu.md_sanpham_id = cdvt.md_sanpham_id;
                                    vtu.mota_tiengviet = cdvt.mota_tiengviet;
                                    vtu.mota_tienganh = cdvt.mota_tienganh;
                                    vtu.md_donvitinhsanpham_id = cdvt.md_donvitinhsanpham_id;
                                    //----so-lieu-chinh--------------------------------
                                    vtu.soluong = cdvt.soluong.GetValueOrDefault(0);
                                    vtu.sl_hanngach = cdvt.sl_hanngach.GetValueOrDefault(0);
                                    vtu.sl_giamhanngach = cdvt.sl_giamhanngach.GetValueOrDefault(0);
                                    //-cac-truong-mac-dinh-----------------------------
                                    vtu.nguoitao = us.ad_user_id;
                                    vtu.vaitrotao = us.ad_role_id;
                                    vtu.bophantao = us.md_phongban_id;
                                    vtu.value_nguoitao = us.ma_user;
                                    vtu.value_vaitrotao = us.ten_role;
                                    vtu.value_bophantao = us.ten_phongban;
                                    vtu.nguoicapnhat = us.ad_user_id;
                                    vtu.vaitrocapnhat = us.ad_role_id;
                                    vtu.bophancapnhat = us.md_phongban_id;
                                    vtu.value_nguoicapnhat = us.ma_user;
                                    vtu.value_vaitrocapnhat = us.ten_role;
                                    vtu.value_bophancapnhat = us.ten_phongban;
                                    vtu.hoatdong = true;
                                    vtu.ngaytao = DateTime.Now;
                                    vtu.ngaycapnhat = DateTime.Now;
                                    //-them-moi----------------------------
                                    db.md_tonghopvattu_vtu.Add(vtu);
                                }
                                //--truong-hop-2-da-co-dong-hang-----------------
                                else
                                {
                                    //--cap-nhat-so-lieu-chinh-san-pham------------------------------
                                    vtu.soluong += cdvt.soluong.GetValueOrDefault(0);
                                    vtu.sl_hanngach += cdvt.sl_hanngach.GetValueOrDefault(0);
                                    vtu.sl_giamhanngach += cdvt.sl_giamhanngach.GetValueOrDefault(0);
                                }
                                db.SaveChanges();
                            }

                            md_dondathangphanxuong md_ddhpx = db.md_dondathangphanxuong.Where(s => s.md_dondathangphanxuong_id == ddhpx.md_dondathangphanxuong_id).FirstOrDefault();
                            md_ddhpx.check_taphop = true;
                            db.SaveChanges();
                        }
                    }
                }
                else
                {
                    commit = false;
                }
            }
            catch (Exception ex)
            {
                msg = "<div style='color:red'> "+ ex.Message +"</div>";
                commit = false;
            }

            if (commit == true)
            {
                transaction.Commit();
                msg = "<div style='color:blue'>Tạo phiếu tổng hợp vật tư thành công.</div>";
            }
            else
            {
                transaction.Rollback();
            }
        }
        context.Response.Write(msg);
    }

    public void CA_01_TachDDH(HttpContext context)
    {
        string msg = "";
        EntityContext db = new EntityContext();
        string id = context.Request.Form["id"];
        string[] nht = id.Split(',');
        foreach (md_dondathangphanxuong dsdh in db.md_dondathangphanxuong.Where(s => nht.Contains(s.md_dondathangphanxuong_id)).ToList())
        {
            string sochungtu = VNN_VariablePublic.sochungtu(db, "DDHPX", 1);
            if (dsdh.md_trangthai_id == "HIEULUC")
            {
                msg = "<div style='color:red'>Lỗi:Đơn đặt hàng đã Hiệu Lực.</div>";
            }
            else
            {
                string id_new = Helper.getNewId();
                md_dondathangphanxuong dsdh_new = Clone(dsdh);
                dsdh_new.md_dondathangphanxuong_id = id_new;
                dsdh_new.sochungtu = sochungtu;
                dsdh_new.md_trangthai_id = "SOANTHAO";
                db.md_dondathangphanxuong.Add(dsdh_new);

                foreach (md_dondathangphanxuong_cdh dongdsdh in db.md_dondathangphanxuong_cdh.Where(s => s.md_dondathangphanxuong_id == dsdh.md_dondathangphanxuong_id).ToList())
                {
                    md_dondathangphanxuong_cdh dongdsdh_new = Clone(dongdsdh);
                    dongdsdh_new.md_dondathangphanxuong_cdh_id = Helper.getNewId();
                    dongdsdh_new.md_dondathangphanxuong_id = id_new;
                    dongdsdh_new.tong_sl_dat = dongdsdh.tong_sl_dat / 2;
                    dongdsdh_new.hanngach = dongdsdh.hanngach / 2;
                    //cap nhat đđhpx cũ
                    dongdsdh.tong_sl_dat = dongdsdh.tong_sl_dat / 2;
                    dongdsdh.hanngach = dongdsdh.hanngach / 2;
                    db.md_dondathangphanxuong_cdh.Add(dongdsdh_new);
                }

                foreach (md_dondathangphanxuong_vattu vattu in db.md_dondathangphanxuong_vattu.Where(s => s.md_dondathangphanxuong_id == dsdh.md_dondathangphanxuong_id).ToList())
                {
                    md_dondathangphanxuong_vattu dongdsdh_new = Clone(vattu);
                    dongdsdh_new.md_dondathangphanxuong_vattu_id = Helper.getNewId();
                    dongdsdh_new.md_dondathangphanxuong_id = id_new;
                    dongdsdh_new.soluong = vattu.soluong / 2;
                    dongdsdh_new.sl_hanngach = vattu.sl_hanngach / 2;
                    //cap nhat đđhpx cũ
                    vattu.soluong = vattu.soluong / 2;
                    vattu.sl_hanngach = vattu.sl_hanngach / 2;
                    db.md_dondathangphanxuong_vattu.Add(dongdsdh_new);
                }

                db.SaveChanges();
                msg = "<div style='color:blue'>Tạo mới kế hoạch \"" + sochungtu + "\" thành công.</div>" + "###" + id_new;
            }
            context.Response.Write(msg);
        }
    }
    public void load_sanpham(HttpContext context)
    {
        EntityContext db = new EntityContext();
        string id = context.Request.QueryString["id"];
        string html = "";
        html += "<table style='width:100%'>";
        html += "<th style='border: 1px solid #CC3;'><input type='checkbox' class='chk_tosx_all'/></th><th>Mã sản phẩm</th><th>Mã cuối</th><th>Hạn ngạch</th><th>SL nhập</th>";
        var sp_dmh = from a in db.md_dondathangphanxuong_cdh
                     join b in db.md_sanpham on a.md_sanpham_id equals b.md_sanpham_id
                     where a.md_dondathangphanxuong_id == id
                     select new { b.md_sanpham_id, b.ma_sanpham, a.macuoi, a.hanngach };

        foreach (var sp in sp_dmh.OrderBy(s => s.ma_sanpham))
        {
            html += "<tr>";
            if (sp.hanngach <= 0)
                html += "<td><input class='chk_tosx nhan_disable' disabled type='checkbox' value='" + sp.md_sanpham_id + "' /></td>";
            else
                html += "<td><input class='chk_tosx' type='checkbox' value='" + sp.md_sanpham_id + "' /></td>";

            html += "<td style='text-align:center;color:blue'>" + sp.ma_sanpham + "</td>";
            html += "<td style='text-align:center;color:blue'>" + sp.macuoi + "</td>";
            html += "<td style='text-align:center;color:blue'>" + VNN_VariablePublic.autoRound(sp.hanngach.Value, 4) + "</td>";

            html += "<td align=center><input disabled class='nhan_disable input_soluong input_" + sp.md_sanpham_id + "' style='width:120px;text-align:right;' type='text' value='" + VNN_VariablePublic.autoRound(sp.hanngach.Value, 4) + "'/></td>";
            html += "</tr>";
        }
        html += "</table>";
        context.Response.Write(html);
    }

    public void CA_01_TPNKPX(HttpContext context)
    {
        EntityContext db = new EntityContext();
        User_TK us = VNN_Function.get_user(Security.id_taikhoan(context), Security.id_vaitro(context), Security.id_phongban(context));
        string msg = "", msg_success = "";
        string ma_module = context.Request.QueryString["ma_module"];
        string id = context.Request.Form["id"];
        string[] vnn_slchiato = context.Request.Form["value_slchiato"].Split(',');
        string[] vnn_sel = context.Request.Form["id_sel"].Split(',');
        string sochungtu = VNN_VariablePublic.sochungtu(db, "PNK", 1);
        //string[] vnn = id.Split(',');
        try
        {
            foreach (md_dondathangphanxuong dhpx in db.md_dondathangphanxuong.Where(s => s.md_dondathangphanxuong_id == id).ToList())
            {
                md_nhapkho_px px = db.md_nhapkho_px.Where(s => s.md_dondathangphanxuong_id == dhpx.md_dondathangphanxuong_id & s.donhang_thamchieu == dhpx.sochungtu).FirstOrDefault();
                if (px != null)
                {
                    msg += "<div style='color:red'>" + "Phiếu nhập kho của " + dhpx.sochungtu + " đã tồn tại!!</div>";
                }
                else if (dhpx.md_trangthai_id != "HIEULUC")
                {
                    msg += "<div style='color:red'>lỗi: Dòng \"" + dhpx.sochungtu + "\" chưa hiệu lực.</div>";
                }
                else
                {
                    //tạo phiếu
                    //md_nhapkho_px check_kho = db.md_nhapkho_px.Where(s => s.md_dondathangphanxuong_id == dhpx.md_dondathangphanxuong_id & s.md_phanxuong_id == dhpx.md_phanxuong_id).FirstOrDefault();
                    md_nhapkho_px px1 = new md_nhapkho_px();
                    // px1 = new md_nhapkho_px();
                    px1.md_nhapkho_px_id = Helper.getNewId();

                    px1.trangthai = "SOANTHAO";
                    px1.md_dondathangphanxuong_id = dhpx.md_dondathangphanxuong_id;
                    px1.md_phanxuong_id = dhpx.md_phanxuong_id;
                    px1.sochungtu = dhpx.sochungtu;
                    px1.donhang_thamchieu = dhpx.donhang_thamchieu;
                    px1.phieunhapkho = sochungtu;
                    px1.md_kho_id = " ";
                    dhpx.phieunhapkho = sochungtu;
                    px1.sctdathang = dhpx.sctdathang;

                    px1.nguoitao = us.ad_user_id;
                    px1.vaitrotao = us.ad_role_id;
                    px1.bophantao = us.md_phongban_id;
                    px1.value_nguoitao = us.ma_user;
                    px1.value_vaitrotao = us.ten_role;
                    px1.value_bophantao = us.ten_phongban;
                    px1.nguoicapnhat = us.ad_user_id;
                    px1.vaitrocapnhat = us.ad_role_id;
                    px1.bophancapnhat = us.md_phongban_id;
                    px1.value_nguoicapnhat = us.ma_user;
                    px1.value_vaitrocapnhat = us.ten_role;
                    px1.value_bophancapnhat = us.ten_phongban;
                    px1.hoatdong = true;

                    //Kiem tra
                    px1.ngaytao = DateTime.Now;
                    px1.ngaycapnhat = DateTime.Now;
                    db.md_nhapkho_px.Add(px1);

                    //--
                    for (int i = 0; i < vnn_sel.Count() - 1; i++)
                    {
                        //md_dondathangphanxuong_cdh dhpx_cdh = db.md_dondathangphanxuong_cdh.Where(s => vnn_slchiato.Contains(s.md_sanpham_id) & s.md_dondathangphanxuong_id == dhpx.md_dondathangphanxuong_id).Take(1).FirstOrDefault();
                        md_dondathangphanxuong_cdh cdh = db.md_dondathangphanxuong_cdh.Where(s => s.md_dondathangphanxuong_id == dhpx.md_dondathangphanxuong_id & vnn_sel[i] == s.md_sanpham_id).FirstOrDefault();
                        md_sanpham sp = db.md_sanpham.Where(s => s.md_sanpham_id == cdh.md_sanpham_id).FirstOrDefault();

                        decimal sl_chia = 0, sl_gioihan = cdh.hanngach.Value;

                        try { sl_chia = decimal.Parse(vnn_slchiato[i]); } catch { sl_chia = -1; }
                        if (sl_chia > sl_gioihan)
                        {
                            msg = "Lỗi: Sản phẩm \"" + sp.ma_sanpham + "\" chỉ có thể chia tối đa là: \"" + sl_gioihan + "\"";
                            break;
                        }
                        else if (sl_chia == 0)
                        {
                            msg = "Lỗi: Sản phẩm \"" + sp.ma_sanpham + "\" phải chia số lượng lớn hơn 0";
                            break;
                        }
                        else if (sl_chia < 0)
                        {
                            msg = "Lỗi: Sản phẩm \"" + sp.ma_sanpham + "\", số lượng chia không phải là số.";
                            break;
                        }

                        md_nhapkho_px_dh dh = dh = new md_nhapkho_px_dh();
                        dh.md_nhapkho_px_dh_id = Helper.getNewId();
                        dh.check_kho = false;
                        dh.md_nhapkho_px_id = px1.md_nhapkho_px_id;
                        dh.md_sanpham_id = cdh.md_sanpham_id;
                        dh.md_donvitinhsanpham_id = cdh.md_donvitinhsanpham_id;
                        dh.tong_sl_dat = sl_chia;
                        //dh.khoden = sp.khomacdinh;
                        dh.sl_nhap = 0;
                        dh.sl_danhap = 0;

                        cdh.hanngach = cdh.tong_sl_dat - sl_chia;

                        dh.nguoitao = us.ad_user_id;
                        dh.vaitrotao = us.ad_role_id;
                        dh.bophantao = us.md_phongban_id;
                        dh.value_nguoitao = us.ma_user;
                        dh.value_vaitrotao = us.ten_role;
                        dh.value_bophantao = us.ten_phongban;
                        dh.nguoicapnhat = us.ad_user_id;
                        dh.vaitrocapnhat = us.ad_role_id;
                        dh.bophancapnhat = us.md_phongban_id;
                        dh.value_nguoicapnhat = us.ma_user;
                        dh.value_vaitrocapnhat = us.ten_role;
                        dh.value_bophancapnhat = us.ten_phongban;
                        dh.hoatdong = true;
                        //Kiem tra
                        dh.ngaytao = DateTime.Now;
                        dh.ngaycapnhat = DateTime.Now;
                        db.md_nhapkho_px_dh.Add(dh);

                    }
                }
                msg_success += "<div style='color:blue'>" + "Dòng " + dhpx.sochungtu + " đã tạo phiếu nhập kho \"" + sochungtu + "\" thành công.</div>";
            }

            if (msg.Length <= 0)
            {
                msg = msg_success;
                db.SaveChanges();
            }
        }
        catch (Exception ex)
        {
            msg = "false#" + ex.Message;
        }
        context.Response.Write(msg);
    }

    public void CA_01_TaoYCMVT_BPKH(HttpContext context)
    {
        EntityContext db = new EntityContext();
        User_TK us = VNN_Function.get_user(Security.id_taikhoan(context), Security.id_vaitro(context), Security.id_phongban(context));
        string sochungtu = VNN_VariablePublic.sochungtu(db, "YCM", 1);
        string msg = "";
        string[] vnn = context.Request.Form["id"].Split(',');
        c_yeucaumuavt ycmvt = new c_yeucaumuavt()
        {
            c_yeucaumuavt_id = Helper.getNewId(),
            c_nhucauvattu_id = " ",
            c_kehoachmuavt_id = " ",
            md_trangthai_id = "SOANTHAO",
            sochungtu = sochungtu,
            nguoiyeucau = "",
            ngaycan = DateTime.Now,
            nguoitao = us.ad_user_id,
            vaitrotao = us.ad_role_id,
            bophantao = us.md_phongban_id,
            value_nguoitao = us.ma_user,
            value_vaitrotao = us.ten_role,
            value_bophantao = us.ten_phongban,
            nguoicapnhat = us.ad_user_id,
            vaitrocapnhat = us.ad_role_id,
            bophancapnhat = us.md_phongban_id,
            value_nguoicapnhat = us.ma_user,
            value_vaitrocapnhat = us.ten_role,
            value_bophancapnhat = us.ten_phongban,
            ngaytao = DateTime.Now,
            ngaycapnhat = DateTime.Now,
            mota = "",
            hoatdong = true
        };
        db.c_yeucaumuavt.Add(ycmvt);

        foreach (md_dondathangphanxuong dhpx in db.md_dondathangphanxuong.Where(s => vnn.Contains(s.md_dondathangphanxuong_id)).ToList())
        {
            if (dhpx.md_trangthai_id != "HIEULUC")
                msg += "<div style='color:red'>" + "Dòng \"" + dhpx.sochungtu + "\" chưa hiệu lực.</div>";
            else
            {
                dhpx.yeucaumuavattu = sochungtu;
                foreach (md_dondathangphanxuong_vattu dhpx_vt in db.md_dondathangphanxuong_vattu.Where(s => s.md_dondathangphanxuong_id == dhpx.md_dondathangphanxuong_id).ToList())
                {
                    md_sanpham sp = db.md_sanpham.Where(s => s.md_sanpham_id == dhpx_vt.md_sanpham_id).FirstOrDefault();
                    c_yeucaumuavt_cdh ycmvt_cdh = new c_yeucaumuavt_cdh()
                    {
                        c_yeucaumuavt_cdh_id = Helper.getNewId(),
                        c_yeucaumuavt_id = ycmvt.c_yeucaumuavt_id,
                        md_sanpham_id = dhpx_vt.md_sanpham_id,
                        soluong_yeucau = (decimal)dhpx_vt.soluong.Value,
                        nguoitao = us.ad_user_id,
                        vaitrotao = us.ad_role_id,
                        bophantao = us.md_phongban_id,
                        value_nguoitao = us.ma_user,
                        value_vaitrotao = us.ten_role,
                        value_bophantao = us.ten_phongban,
                        nguoicapnhat = us.ad_user_id,
                        vaitrocapnhat = us.ad_role_id,
                        bophancapnhat = us.md_phongban_id,
                        value_nguoicapnhat = us.ma_user,
                        value_vaitrocapnhat = us.ten_role,
                        value_bophancapnhat = us.ten_phongban,
                        ngaytao = DateTime.Now,
                        ngaycapnhat = DateTime.Now,
                        mota = "",
                        hoatdong = true
                    };

                    if (sp.khuon != true)
                    {
                        db.c_yeucaumuavt_cdh.Add(ycmvt_cdh);
                    }
                }
            }
        }

        if (msg.Length <= 0)
        {
            db.SaveChanges();
            msg = "<div style='color:blue'>" + "Tạo yêu cầu mua vật tư \"" + sochungtu + "\" thành công.</div>";
            string id_notdel = "";
            var c_yeucaumuavt_cdh = db.c_yeucaumuavt_cdh.Where(s => s.c_yeucaumuavt_id == ycmvt.c_yeucaumuavt_id);
            foreach (string md_sanpham_id in c_yeucaumuavt_cdh.Select(s => s.md_sanpham_id).Distinct().ToList())
            {
                c_yeucaumuavt_cdh ycmvt_cdh = c_yeucaumuavt_cdh.Where(s => s.md_sanpham_id == md_sanpham_id).Take(1).FirstOrDefault();
                ycmvt_cdh.soluong_yeucau = c_yeucaumuavt_cdh.Where(s => s.md_sanpham_id == md_sanpham_id).Select(s => s.soluong_yeucau).Sum();
                id_notdel += ycmvt_cdh.c_yeucaumuavt_cdh_id + ",";
            }
            string[] arr_id_notdel = id_notdel.Split(',');
            foreach (c_yeucaumuavt_cdh ycmvt_cdh_del in c_yeucaumuavt_cdh.Where(s => !arr_id_notdel.Contains(s.c_yeucaumuavt_cdh_id)).ToList())
            {
                db.c_yeucaumuavt_cdh.Remove(ycmvt_cdh_del);
            }
            db.SaveChanges();
        }

        context.Response.Write(msg);
    }

    public void add(HttpContext context)
    {
        EntityContext db = new EntityContext();
        string msg = "", id_new = Helper.getNewId();
        string ma_module = context.Request.QueryString["ma_module"];
        try
        {
            string id_parent = context.Request.Form["id_parent"];
            if (msg.Length <= 0)
            {
                string action = "add";
                string[] column_ex = { };
                string ten_table = "md_dondathangphanxuong";
                VNN_Function.Set_DefaultvalueColumn(context, action);
                VNN_Function.Modify_Function(context, ma_module, id_new, ten_table, action, column_ex, db);
                VNN_Function.loaddulieu_Auto(db, ma_module);
                msg = "true#Thêm thành công." + "#" + id_new;
            }
        }
        catch (Exception ex)
        {
            msg = "false#" + ex.Message;
        }
        context.Response.Write(msg);
    }

    public void edit(HttpContext context)
    {
        EntityContext db = new EntityContext();
        User_TK us = VNN_Function.get_user(Security.id_taikhoan(context), Security.id_vaitro(context), Security.id_phongban(context));
        string msg = "";
        string ma_module = context.Request.QueryString["ma_module"];
        string md_trangthai_id = context.Request.Form["md_trangthai_id"];
        string sctdathang = "", donhang_thamchieu = "";
        bool commit = true;
        using (var transaction = db.Database.BeginTransaction())
        {
            try
            {
                DateTime? ngay_hieuluc = VNN_Config.setDateTime(context.Request.Form["ngay_hieuluc"]);
                var ngayhoanthanh = VNN_Config.setDateTime(context.Request.Form["ngayhoanthanh"]);
                string sochungtu = VNN_VariablePublic.sochungtu(db, "LSX", 1);
                string id_parent = context.Request.Form["id_parent"];
                string id = context.Request.Form["id"];
                var object_ = db.md_dondathangphanxuong.Where(p => p.md_dondathangphanxuong_id == id).Take(1).FirstOrDefault();
                var dsdh = db.c_danhsachdathang.FirstOrDefault(s => s.sochungtu == object_.sctdathang);
                if (object_ == null)
                {
                    msg = "false#Lỗi:Không tìm thấy đối tượng cần sửa ";
                }
                else if (object_.md_trangthai_id == "SOANTHAO" & md_trangthai_id == "HUY")
                {
                    msg = "false#Lỗi: Dòng " + object_.sochungtu + " không thể hủy.";
                }
                else if (object_.md_trangthai_id == "SOANTHAO" & md_trangthai_id == "KETTHUC")
                {
                    msg = "false#Lỗi: Dòng " + object_.sochungtu + " không thể kết thúc.";
                }
                else if (object_.md_trangthai_id == "HIEULUC" & md_trangthai_id == "SOANTHAO")
                {
                    msg = "false#Lỗi: Dòng " + object_.sochungtu + " đã Hiệu lực.";
                }
                else if (object_.md_trangthai_id == "KETTHUC" & md_trangthai_id == "HUY")
                {
                    msg = "false#Lỗi: Dòng " + object_.sochungtu + " không thể hủy.";
                }
                else if (object_.md_trangthai_id == "HUY" & md_trangthai_id == "HIEULUC")
                {
                    msg = "false#Lỗi: Dòng " + object_.sochungtu + " đã Hủy không thể Hiệu lực lại.";
                }
                else if (ngayhoanthanh.IsDate() == false)
                {
                    msg = "false#Lỗi: Ngày hoàn thành không đúng định dạng.";
                }

                int so_ngay = 0;
                if (md_trangthai_id == "HIEULUC" & (object_.md_trangthai_id != "KETTHUC" | object_.md_trangthai_id != "HUY"))
                {
                    var ngaydksxes = from a in db.md_dondathangphanxuong_cdh
                                     join b in db.md_sanpham on a.md_sanpham_id equals b.md_sanpham_id
                                     join c in db.md_chungloai on b.md_nhomnangluc_id equals c.md_chungloai_id
                                     where a.md_dondathangphanxuong_id == object_.md_dondathangphanxuong_id
                                     select new { c.songaysx };

                    if (object_.donhang_thamchieu.Contains("_SR-"))
                    {
                        if (ngay_hieuluc.Value.IsDate() == false)
                            ngay_hieuluc = object_.ngayhoanthanh.Value.AddDays(0 - 15);
                    }
                    else
                    {
                        if (ngaydksxes.Count() > 0)
                        {
                            foreach (var dsnsx in ngaydksxes.OrderByDescending(s => s.songaysx).Take(1).ToList())
                            {
                                if (ngay_hieuluc.Value.IsDate() == false)
                                    ngay_hieuluc = object_.ngayhoanthanh.Value.AddDays(0 - dsnsx.songaysx.Value);
                                so_ngay = dsnsx.songaysx.Value;
                            }
                        }
                        else
                        {
                            int songay = 40;
                            if (ngay_hieuluc.Value.IsDate() == false)
                                ngay_hieuluc = object_.ngayhoanthanh.Value.AddDays(0 - songay);
                        }
                    }
                }
                else
                {
                    ngay_hieuluc = object_.ngay_hieuluc;
                }

                if (msg.Length <= 0)
                {
                    sctdathang = object_.sctdathang;
                    donhang_thamchieu = object_.donhang_thamchieu;
                    string old_trangthai_id = object_.md_trangthai_id;

                    object_.ngay_hieuluc = ngay_hieuluc;
                    object_.ngayhoanthanh = ngayhoanthanh;
                    object_.md_trangthai_id = md_trangthai_id;
                    object_.hdlh = context.Request.Form["hdlh"];
                    object_.hdlhchung = context.Request.Form["hdlhchung"];
                    object_.ngaycapnhat = DateTime.Now;
                    db.SaveChanges();

                    if (md_trangthai_id == "HIEULUC" & old_trangthai_id == "SOANTHAO")
                    {
                        var pub = new Public();
                        string sochungtuLSX = VNN_VariablePublic.sochungtu(db, "LSX", 1);
                        msg = pub.taoLenhSanXuat(db, sochungtuLSX, object_, so_ngay, us, Helper.getNewId());
                    }
                }

                if (msg.Length <= 0)
                {
                    if (md_trangthai_id == "HUY" & object_.md_trangthai_id == "HIEULUC")
                    {
                        var lsx_2 = db.md_lenhsanxuat.Where(s => s.md_dondathangphanxuong_id == object_.md_dondathangphanxuong_id).FirstOrDefault();
                        lsx_2.md_trangthai_id = "KETTHUC";
                    }
                    db.SaveChanges();
                    msg = "true#Cập nhật thành công.";

                    var a = db.md_dondathangphanxuong.Where(s => s.sctdathang == sctdathang & s.donhang_thamchieu == donhang_thamchieu);
                    var c = db.c_danhsachdathang.Where(s => s.sochungtu == sctdathang & s.so_po == donhang_thamchieu).FirstOrDefault();
                    c.ngaybatdau = a.OrderBy(s => s.ngay_hieuluc).Select(s => s.ngay_hieuluc).FirstOrDefault();
                }
                else
                {
                    commit = false;
                }
            }

            catch (Exception ex)
            {
                msg = "false#" + ex.Message;
                commit = false;
            }

            if (commit == true)
            {
                transaction.Commit();
                VNN_Function.loaddulieu_Auto(db, ma_module);
            }
            else
            {
                transaction.Rollback();
            }
        }
        context.Response.Write(msg);
    }

    public void del(HttpContext context)
    {
        EntityContext db = new EntityContext();
        string msg = "", msg_del = "";
        string ma_module = context.Request.QueryString["ma_module"];
        try
        {
            string ten_table = "md_dondathangphanxuong";
            int count = context.Request.Form["id"].Split(',').Count();
            string[] id_del = new string[count];
            id_del = context.Request.Form["id"].Split(',');
            for (int i = 0; i < count; i++)
            {
                msg_del = "";
                var id_del_ = id_del[i];
                var object_ = db.md_dondathangphanxuong.Where(p => p.md_dondathangphanxuong_id == id_del_).Take(1).FirstOrDefault();
                if (object_ == null)
                {
                    msg_del = "Lỗi:Không tìm thấy đối tượng cần xóa " + i;
                    msg += msg_del + "\n";
                }
                else if (object_.md_trangthai_id != "SOANTHAO")
                {
                    msg_del = "Lỗi: Dòng \"" + object_.sochungtu + "\" không ở trạng thái soạn thảo, không thể xóa";
                    msg += msg_del + "\n";
                }
                else
                {
                    int countPXTo = db.md_hanngachPXTo
                            .Where(s => s.md_dondathangphanxuong_id == object_.md_dondathangphanxuong_id).Count();
                    if (countPXTo > 0)
                    {
                        msg_del += string.Format(@"Lỗi: Đơn đặt hàng PX ""{0}"" đã tạo phiếu giảm hạn ngạch", object_.sochungtu);
                        msg += msg_del + "\n";
                    }
                }

                if (msg_del.Length <= 0)
                {
                    var dhcpx = db.c_kehoachdathang_dhcpx.Where(s => s.c_kehoachdathang_dhcpx_id == object_.c_kehoachdathang_dhcpx_id).FirstOrDefault();
                    if (dhcpx != null)
                    {
                        dhcpx.dongdathang = "";
                    }

                    db.md_dondathangphanxuong.Remove(object_);
                    db.SaveChanges();

                    var c_kehoachdathang_dhcpxes = db.c_kehoachdathang_dhcpx.Where(s => s.c_kehoachdathang_id == dhcpx.c_kehoachdathang_id);
                    var c_kehoachdathang_dhnccs = db.c_kehoachdathang_dhncc.Where(s => s.c_kehoachdathang_id == dhcpx.c_kehoachdathang_id);
                    if (
                        c_kehoachdathang_dhcpxes.Count() == c_kehoachdathang_dhcpxes.Where(s => s.dongdathang == " ").Count() &
                        c_kehoachdathang_dhnccs.Count() == c_kehoachdathang_dhnccs.Where(s => s.chungtu == " ").Count()
                    )
                    {
                        var khdh = db.c_kehoachdathang.Where(s => s.c_kehoachdathang_id == dhcpx.c_kehoachdathang_id).FirstOrDefault();
                        if (khdh != null)
                            khdh.trangthai = "SOANTHAO";
                    }

                    //
                    foreach (c_kehoachdathang_dhcpx dhcpx_ in db.c_kehoachdathang_dhcpx.Where(s => s.c_kehoachdathang_dhcpx_id == object_.c_kehoachdathang_dhcpx_id).ToList())
                    {
                        c_kehoachdathang khdh_ = db.c_kehoachdathang.Where(s => s.c_kehoachdathang_id == dhcpx_.c_kehoachdathang_id).FirstOrDefault();
                        // dem SL don dat hang chua tao
                        int dem_SLPX = db.c_kehoachdathang_dhcpx.Where(s => s.dongdathang == " " & s.c_kehoachdathang_id == khdh_.c_kehoachdathang_id).Count();
                        int dem_SLCC = db.c_kehoachdathang_dhncc.Where(s => s.chungtu == " " & s.c_kehoachdathang_id == khdh_.c_kehoachdathang_id).Count();
                        // dem tong SL don hang
                        int dem_SLPX_ = db.c_kehoachdathang_dhcpx.Where(s => s.c_kehoachdathang_id == khdh_.c_kehoachdathang_id).Count();
                        int dem_SLCC_ = db.c_kehoachdathang_dhncc.Where(s => s.c_kehoachdathang_id == khdh_.c_kehoachdathang_id).Count();

                        int dem_SL = dem_SLPX + dem_SLCC;
                        //
                        int dem_SL_ = dem_SLPX_ + dem_SLCC_;
                        if (dem_SL == dem_SL_)
                        {
                            khdh_.trangthai = "SOANTHAO";
                            khdh_.mota = " ";
                        }
                        else if (dem_SL > 0)
                        {
                            khdh_.mota = "Còn \"" + dem_SL + "\" đơn hàng chưa đặt cho PX hoặc chưa cho NCC";
                            khdh_.trangthai = "CHUAHET";
                        }
                        /*else
                        {
                            khdh_.mota = "";
                            khdh_.trangthai = "DAHET";
                        }*/
                    }
                    db.SaveChanges();
                }
            }

            if (msg.Length <= 0)
            {
                VNN_Function.loaddulieu_Auto(db, ma_module);
                msg = "true#Xóa thành công.";
            }
            else
            {
                msg = "false#" + msg;
            }
        }
        catch (Exception ex)
        {
            if (ex.Message.ToUpper().Contains("REFERENCE"))
            {
                msg = "false#Lỗi: Đang được sử dụng, không thể xóa";
            }
            else
            {
                msg = "false#Lỗi: " + ex.Message;
            }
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