using System;
using System.Linq;
using System.Collections.Generic;
using DataAcess;
using System.Data;

public class Public
{
    public string urlData { get; set; }

    public Public()
    {

    }

    public string add_px_vattu(EntityContext db, c_kehoachdathang_dhcpx_cdh cdh, int i, User_TK us)
    {
        string id_new = Helper.getNewId();
        foreach (var bom_vattu in db.md_sanpham_bom_vattu.Where(s => s.md_sanpham_bom_id == cdh.md_sanpham_bom_id & s.soluong > 0).ToList())
        {
            //kiem tra          
            var check_px = db.c_kehoachdathang_dhcpx_vattu.Where(s =>
                s.md_sanpham_id == bom_vattu.md_sanpham_id &
                s.c_kehoachdathang_dhcpx_id == cdh.c_kehoachdathang_dhcpx_id).FirstOrDefault();
            var vattu = check_px;

            var sp = db.md_sanpham.Where(s => s.md_sanpham_id == bom_vattu.md_sanpham_id).FirstOrDefault();
            if (sp.vattu == true)
            {
                if (vattu == null)
                {
                    vattu = new c_kehoachdathang_dhcpx_vattu();
                    vattu.c_kehoachdathang_dhcpx_vattu_id = Helper.getNewId();
                    vattu.soluong = (decimal)bom_vattu.soluong * cdh.soluong;
                    vattu.sl_hanngach = 0;
                }
                else
                {
                    id_new = vattu.c_kehoachdathang_dhcpx_vattu_id;
                    vattu.soluong = vattu.soluong + ((decimal)bom_vattu.soluong * cdh.soluong);
                }

                vattu.md_sanpham_id = bom_vattu.md_sanpham_id;
                vattu.c_kehoachdathang_id = cdh.c_kehoachdathang_id;
                vattu.c_kehoachdathang_dhcpx_id = cdh.c_kehoachdathang_dhcpx_id;
                vattu.md_donvitinhsanpham_id = bom_vattu.md_donvitinhsanpham_id;

                vattu.nguoitao = us.ad_user_id;
                vattu.vaitrotao = us.ad_role_id;
                vattu.bophantao = us.md_phongban_id;
                vattu.value_nguoitao = us.ma_user;
                vattu.value_vaitrotao = us.ten_role;
                vattu.value_bophantao = us.ten_phongban;
                vattu.nguoicapnhat = us.ad_user_id;
                vattu.vaitrocapnhat = us.ad_role_id;
                vattu.bophancapnhat = us.md_phongban_id;
                vattu.value_nguoicapnhat = us.ma_user;
                vattu.value_vaitrocapnhat = us.ten_role;
                vattu.value_bophancapnhat = us.ten_phongban;
                vattu.hoatdong = true;

                //Kiem tra
                if (check_px == null)
                {
                    vattu.ngaytao = DateTime.Now;
                    vattu.ngaycapnhat = DateTime.Now;
                    db.c_kehoachdathang_dhcpx_vattu.Add(vattu);
                }
                else
                {
                    vattu.ngaycapnhat = DateTime.Now;
                }
                db.SaveChanges();
            }
        }
        return id_new;
    }

    public void capnhatGiuCho_VCNB(string sct, string sctlq, string khoId, string vcnbId, string trangthai, EntityContext db)
    {
        var sctlqs = new List<string> { sct, sctlq };
        foreach (var giucho in db.md_kho_giucho.Where(s => sctlqs.Contains(s.sctlienquan) & s.md_kho_id == khoId).ToList())
        {
            var dvc = db.md_vanchuyennoibo_cdvc.Where(s =>
                s.md_vanchuyennoibo_id == vcnbId &
                s.md_sanpham_id == giucho.md_sanpham_id).FirstOrDefault();

            if (dvc != null)
            {
                if (trangthai == "SOANTHAO")
                    giucho.soluong_giucho = giucho.soluong_giucho - dvc.soluong_toida;
                else
                    giucho.soluong_giucho = giucho.soluong_giucho - dvc.soluong_dachuyen;
            }
            if (giucho.soluong_giucho <= 0)
                db.md_kho_giucho.Remove(giucho);
        }
    }

    public void capnhatGiuCho_XKVatTuTon(string sct, string sctlq, string khoId, string vcnbId, string trangthai, EntityContext db)
    {
        var sctlqs = new List<string> { sct, sctlq };
        foreach (var giucho in db.md_kho_giucho.Where(s => sctlqs.Contains(s.sctlienquan) & s.md_kho_id == khoId).ToList())
        {
            var dvc = db.md_xuatkhonb_cdh.Where(s =>
                s.md_xuatkhonb_id == vcnbId &
                s.md_sanpham_id == giucho.md_sanpham_id).FirstOrDefault();

            if (dvc != null)
            {
                if (trangthai == "SOANTHAO")
                    giucho.soluong_giucho = giucho.soluong_giucho - dvc.tong_sl_xuat;
                else
                    giucho.soluong_giucho = giucho.soluong_giucho - dvc.sl_daxuat;
            }
            if (giucho.soluong_giucho <= 0)
                db.md_kho_giucho.Remove(giucho);
        }
    }


    public DataTable TinhNangLuc(c_danhsachdathang dsdh, EntityContext db)
    {
        var tbl = new DataTable();
        tbl.Columns.Add("dauma");
        tbl.Columns.Add("hehang");
        tbl.Columns.Add("tong_cbmcandat").DataType = typeof(decimal);
        tbl.Columns.Add("cbm_candat").DataType = typeof(decimal);
        tbl.Columns.Add("thoigiandukien").DataType = typeof(DateTime);
        tbl.Columns.Add("tuanthu").DataType = typeof(int);
        tbl.Columns.Add("thoigianyeucau").DataType = typeof(DateTime);
        tbl.Columns.Add("tgantoan_dh").DataType = typeof(int);
        tbl.Columns.Add("tgnhan_dh").DataType = typeof(int);
        tbl.Columns.Add("result_nhandh").DataType = typeof(bool);
        tbl.Columns.Add("result").DataType = typeof(bool);
        tbl.Columns.Add("slconlai").DataType = typeof(decimal);
        tbl.Columns.Add("nam").DataType = typeof(int);
        bool ancoChk = dsdh.anco_check.GetValueOrDefault(false);
        var tgantoan_dh = (dsdh.hangiaohang_po - dsdh.ngaylap).Value.TotalDays;

        var nnl = from dgh in db.c_dongdsdh
                  join sp in db.md_sanpham on dgh.md_sanpham_id equals sp.md_sanpham_id
                  where dgh.c_danhsachdathang_id == dsdh.c_danhsachdathang_id
                  select new
                  {
                      nhomnangluc_id = db.md_chungloai.Where(s => s.md_chungloai_id == sp.md_nhomnangluc_id).Take(1).Select(s => s.code_cl).FirstOrDefault(),
                      cbmdat = dgh.v2
                  };
        string tenhehang = "";
        var nnl_group = nnl.GroupBy(n => n.nhomnangluc_id).Select(s => new { nhomnangluc_id = s.Key, cbmdat = s.Sum(t => t.cbmdat) });
        int tuanthu = 0, nam = 0;
        decimal? tongCBM = 0;
        var ngaydonhang = dsdh.ngaybatdau.Value;
        var ngayyeucau = dsdh.anco_check == true ? dsdh.ngayhoanthanh : dsdh.hangiaohang_po;

        foreach (var item in nnl_group.ToList())
        {
            tongCBM = item.cbmdat.GetValueOrDefault(0);

            var tuandonhang = Helper.Week_(ngayyeucau);
            tuandonhang = tuandonhang > 52 ? 52 : tuandonhang;
            nam = ngayyeucau.Value.Year;
            var tuannangluc_id = db.md_nangluc.Where(s => s.tuan == tuandonhang & s.nam == nam & s.hehang == item.nhomnangluc_id)
                .Select(s => s.md_nangluc_id).FirstOrDefault();

            tenhehang = item.nhomnangluc_id;
            tuanthu = tuandonhang;
            var ngaydukien = Helper.FirstDateOfWeekISO8601(nam, tuanthu).AddDays(7);
            var slconlai_tuan = db.md_nangluc.Where(s => s.md_nangluc_id == tuannangluc_id).Select(s => s.soluongconlai).FirstOrDefault();
            var tgnhan_dh = 0;
            var sl_dcdat = slconlai_tuan.GetValueOrDefault(0);
            var rowTT = tbl.NewRow();
            rowTT["dauma"] = tenhehang;
            rowTT["hehang"] = tenhehang;
            rowTT["tong_cbmcandat"] = tongCBM;
            rowTT["cbm_candat"] = sl_dcdat;
            rowTT["thoigiandukien"] = ngaydukien;
            rowTT["tuanthu"] = tuanthu;
            rowTT["thoigianyeucau"] = ngayyeucau;
            rowTT["tgantoan_dh"] = tgantoan_dh;
            rowTT["tgnhan_dh"] = tgnhan_dh;
            rowTT["result_nhandh"] = true;
            rowTT["result"] = sl_dcdat >= tongCBM;
            rowTT["slconlai"] = 0;
            rowTT["nam"] = nam;
            tbl.Rows.Add(rowTT);
        }

        if (tbl.Rows.Count <= 0)
        {
            var row = tbl.NewRow();
            row["dauma"] = tenhehang;
            row["hehang"] = tenhehang;
            row["tong_cbmcandat"] = tongCBM;
            row["cbm_candat"] = 0;
            row["thoigiandukien"] = ngaydonhang;
            row["tuanthu"] = tuanthu - 1;
            row["thoigianyeucau"] = ngayyeucau;
            row["tgantoan_dh"] = 0;
            row["tgnhan_dh"] = 0;
            row["result_nhandh"] = true;
            row["result"] = false;
            row["slconlai"] = 0;
            row["nam"] = nam;
            tbl.Rows.Add(row);
        }
        return tbl;
    }

    public string getBOMHieuLuc(string spId, EntityContext db)
    {
        string bomId = (from a in db.md_sanpham_bom
                        where a.md_sanpham_id == spId
                        & string.IsNullOrEmpty(a.md_phanxuong_id)
                        & string.IsNullOrEmpty(a.md_to_id)
                        & (a.bom_donggoi == null | a.bom_donggoi == false)
                        orderby a.ngay_hieuluc descending
                        select a.md_sanpham_bom_id).FirstOrDefault();
        return bomId;
    }

    public string taoLenhSanXuat(EntityContext db, string sochungtu, md_dondathangphanxuong ddh, int so_ngay, User_TK userTK, string lsxid)
    {
        string msg = "";
        var dsdhId = db.c_danhsachdathang.Where(s => s.sochungtu == ddh.sctdathang).Select(s => s.c_danhsachdathang_id).FirstOrDefault();
        var lsx = new md_lenhsanxuat();
        lsx.md_lenhsanxuat_id = lsxid;
        lsx.md_dondathangphanxuong_id = ddh.md_dondathangphanxuong_id;
        lsx.md_phanxuong_id = ddh.md_phanxuong_id;
        lsx.md_trangthai_id = "CHUAHOANTHANH";
        lsx.sochungtu = sochungtu;
        lsx.ngaylap = DateTime.Now;
        lsx.ngayketthuc = ddh.ngayketthuc;
        lsx.phieuXK = dsdhId;
        lsx = Helper.setDefaultValueWhenInsertOrUpdate(lsx, userTK, false);

        int i = 0;
        string n = "";
        var px_to_ = db.md_phanxuong_to.Where(s => s.md_phanxuong_id == ddh.md_phanxuong_id);
        if (px_to_.Count() == 1)
        {
            lsx.md_trangthai_id = "CHUAHOANTHANH";
        }
        //--end
        db.md_lenhsanxuat.Add(lsx);
        string ex_sanpham = "";
        foreach (var px_to in px_to_.ToList())
        {
            i++;
            var tosx = new md_lenhsanxuat_tosx();
            tosx.md_lenhsanxuat_tosx_id = Helper.getNewId();
            tosx.md_lenhsanxuat_id = lsx.md_lenhsanxuat_id;
            tosx.md_phanxuong_to_id = px_to.md_to_id;
            tosx.md_phanxuong_id = px_to.md_phanxuong_id;
            tosx.ngaydkht = lsx.ngayketthuc;
            tosx.check_hoanthanh = false;
            tosx = Helper.setDefaultValueWhenInsertOrUpdate(tosx, userTK, false);
            n = tosx.md_lenhsanxuat_tosx_id;
            db.md_lenhsanxuat_tosx.Add(tosx);
        }

        var dhpxDHs = db.md_dondathangphanxuong_cdh.Where(s => s.md_dondathangphanxuong_id == ddh.md_dondathangphanxuong_id).ToList();
        foreach (var dhpx_cdh in dhpxDHs)
        {
            var sp = db.md_sanpham.Where(s => s.md_sanpham_id == dhpx_cdh.md_sanpham_id).FirstOrDefault();
            var slsxtt = sp.sl_sanxuat_toithieu.GetValueOrDefault(0) == 0 ? int.MaxValue : sp.sl_sanxuat_toithieu.GetValueOrDefault(0);
            var sltktt = sp.sl_tonkho_toithieu == null ? int.MaxValue : sp.sl_tonkho_toithieu.GetValueOrDefault(0);
            var sltd = dhpx_cdh.tong_sl_dat.GetValueOrDefault(0) - dhpx_cdh.sl_chiato.GetValueOrDefault(0);
            //var slctsx = sltd > slsxtt ? slsxtt : sltd;
            //var sltk = (
            //    from a in db.md_kho
            //    join b in db.md_kho_sanpham on a.md_kho_id equals b.md_kho_id
            //    where
            //        b.md_sanpham_id == sp.md_sanpham_id
            //        & a.hangdutru == true
            //    select b
            //).ToList().Sum(s => s.soluong.GetValueOrDefault(0));
            //var slconthieutrongkho = sltktt - sltk;
            //slctsx = slconthieutrongkho < 0 ? 0 : (slconthieutrongkho >= slctsx ? slctsx : slconthieutrongkho);
            var slctsx = sltd;
            if (slctsx > 0)
            {
                var bomSP = db.md_sanpham_bom
                    .Where(s => s.md_sanpham_id == dhpx_cdh.md_sanpham_id)
                    .OrderByDescending(s => s.ngay_hieuluc).FirstOrDefault();

                string bomSPID = bomSP == null ? "" : bomSP.md_sanpham_id;
                var bom = (from a in db.md_sanpham_bom
                           where a.md_sanpham_id == bomSPID
                           select new { a.md_sanpham_bom_id }).FirstOrDefault();


                var bom_vattus = (from a in db.md_sanpham_bom_vattu
                                 join b in db.md_sanpham on a.md_sanpham_id equals b.md_sanpham_id
                                 where a.md_sanpham_bom_id == bom.md_sanpham_bom_id
                                 select new { a.md_sanpham_id, a.soluong, b.khuon, b.md_donvitinhsanpham_id }).ToList();

                foreach(var vt in bom_vattus.Where(s=>s.khuon.GetValueOrDefault(false) == false))
                {
                    var lsxVTServer = db.md_lenhsanxuat_vattu.Where(s => s.md_lenhsanxuat_tosx_id == n & s.md_sanpham_id == vt.md_sanpham_id).FirstOrDefault();
                    var lsxVT = db.md_lenhsanxuat_vattu.Local.Where(s => s.md_lenhsanxuat_tosx_id == n & s.md_sanpham_id == vt.md_sanpham_id).FirstOrDefault();
                    var add = lsxVT == null;
                    if (add)
                    {
                        lsxVT = new md_lenhsanxuat_vattu();
                        lsxVT.md_lenhsanxuat_vattu_id = Helper.getNewId();
                        lsxVT.md_dondathangphanxuong_id = dhpx_cdh.md_dondathangphanxuong_id;
                        lsxVT.md_lenhsanxuat_id = lsxid;
                        lsxVT.md_lenhsanxuat_tosx_id = n;
                        lsxVT.md_sanpham_id = vt.md_sanpham_id;
                        lsxVT.sl_canxuat = slctsx * (decimal)vt.soluong;
                        lsxVT.md_donvitinhsanpham_id = vt.md_donvitinhsanpham_id;
                        lsxVT.soluong = lsxVT.sl_canxuat;
                        lsxVT = Helper.setDefaultValueWhenInsertOrUpdate(lsxVT, userTK, false);
                        db.md_lenhsanxuat_vattu.Add(lsxVT);
                    }
                    else
                    {
                        lsxVT.sl_canxuat = lsxVT.sl_canxuat.GetValueOrDefault(0) + slctsx * (decimal)vt.soluong;
                        lsxVT.soluong = lsxVT.sl_canxuat;
                    }
                }

                var sl_khuon = bom_vattus.Where(s=>s.khuon == true).Sum(s=>(decimal)s.soluong * slctsx);
                decimal sl_tatca = 0;
                ex_sanpham = dhpx_cdh.md_sanpham_id;
                int nht = 1;
                if (ex_sanpham != dhpx_cdh.md_sanpham_id)
                {
                    nht = 1;
                }

                for (nht = 1; nht <= so_ngay; nht++)
                {
                    decimal sl_giamhannagch = 0;
                    if (dhpx_cdh.sl_giamhanngach != null)
                        sl_giamhannagch = dhpx_cdh.sl_giamhanngach.Value;

                    decimal sl_canlam = slctsx;
                    decimal sl_ngay = Math.Ceiling(sl_canlam / so_ngay);

                    if (sl_canlam - sl_tatca <= 0)
                    {
                        sl_ngay = 0;
                    }
                    else if (sl_tatca + sl_ngay > sl_canlam)
                    {
                        sl_ngay = sl_canlam - sl_tatca;
                        sl_tatca += sl_ngay;
                    }
                    else
                    {
                        sl_tatca += sl_ngay;
                    }
                    
                    var lsx_ddsx = new md_lenhsanxuat_ddsx()
                    {
                        md_lenhsanxuat_ddsx_id = Helper.getNewId(),
                        md_lenhsanxuat_id = lsx.md_lenhsanxuat_id,
                        md_sanpham_id = dhpx_cdh.md_sanpham_id,
                        songay = nht,
                        sl_dukien = sl_ngay,
                        sl_canlam = sl_ngay,
                        sl_dk_khuon = sl_khuon,
                        sl_khuon = 0,
                        check_hoanthanh = false,
                    };
                    lsx_ddsx = Helper.setDefaultValueWhenInsertOrUpdate(lsx_ddsx, userTK, false);
                    db.md_lenhsanxuat_ddsx.Add(lsx_ddsx);
                    db.SaveChanges();
                }

                var lsx_tosx_cdh = new md_lenhsanxuat_tosx_cdh()
                {
                    md_lenhsanxuat_tosx_cdh_id = Helper.getNewId(),
                    md_lenhsanxuat_tosx_id = n,
                    md_sanpham_id = dhpx_cdh.md_sanpham_id,
                    noigiaohang = dhpx_cdh.noigiaohang,
                    md_lenhsanxuat_id = lsx.md_lenhsanxuat_id,
                    sl_dat = slctsx,
                    sl_chiato = slctsx,
                    sl_tinhvattu = slctsx,
                    sl_hoanthanh = 0,
                    sl_dahoanthanh = 0,
                    sl_nhapkho = 0,
                    sl_danhapkho = 0,
                    macuoi = dhpx_cdh.macuoi,
                    md_donvitinhsanpham_id = sp.md_donvitinhsanpham_id,
                    c_danhsachdathang_id = dsdhId
                };
                lsx_tosx_cdh = Helper.setDefaultValueWhenInsertOrUpdate(lsx_tosx_cdh, userTK, false);
                db.md_lenhsanxuat_tosx_cdh.Add(lsx_tosx_cdh);
                dhpx_cdh.sl_chiato = dhpx_cdh.sl_chiato.GetValueOrDefault(0) + slctsx;
            }
        }

        if (db.md_lenhsanxuat_tosx_cdh.Local.Count <= 0)
            msg = "Không có dòng hàng nào được tạo.";

        return msg;
    }

    //
    public string check_dongmoky(DateTime ngaychuyen)
    {
        string msg = "";
        EntityContext db = new EntityContext();
        //check mo dong ky
        int nam = ngaychuyen.Year;
        int thang = ngaychuyen.Month;
        var check_dongmoky = db.md_modongky.Where(s => s.nam == nam & s.ky == thang & s.ky_hoatdong == "Đóng kỳ" & s.hieuluc == true).FirstOrDefault();
        if (check_dongmoky != null)
        {
            msg = "<div style='color:red'>Lỗi: Kỳ \"" + check_dongmoky.ky + "\" của năm \"" + check_dongmoky.nam + "\" đã đóng không thể hiệu lực.</div>";
        }
        return msg;
    }
}