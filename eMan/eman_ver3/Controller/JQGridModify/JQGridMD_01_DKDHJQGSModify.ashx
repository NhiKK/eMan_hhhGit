<%@ WebHandler Language="C#" Class="JQGridMD_01_DKDHJQGSModify" %>
using System;
using System.Web;
using System.Linq;
using System.Data.Linq;
using DataAcess;
using System.Collections.Generic;

public class JQGridMD_01_DKDHJQGSModify : IHttpHandler, System.Web.SessionState.IRequiresSessionState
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
            default:
                break;
        }
    }

    public void add(HttpContext context)
    {
        EntityContext db = new EntityContext();
        string msg = "", id_new = Helper.getNewId();
        string ma_module = context.Request.QueryString["ma_module"];
        try
        {
            string id = context.Request.Form["id"];
            if (msg.Length <= 0)
            {
                string action = "add";
                string[] column_ex = { };
                string ten_table = "c_doichieuhangton_dkdh";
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
        string msg = "";
        string module = context.Request.QueryString["ma_module"];
        string id = context.Request.Form["id"];
        decimal sl_datmua = decimal.Parse(context.Request.Form["sl_datmua"]);
        decimal sl_dat = decimal.Parse(context.Request.Form["sl_dat"]);
        decimal sl_conlai = decimal.Parse(context.Request.Form["sl_conlai"]);
        decimal sl_conlai2 = decimal.Parse(context.Request.Form["sl_conlai2"]);
        string ma_dtkd = context.Request.Form["md_doitackinhdoanh_id"];
        string ncu = db.md_doitackinhdoanh.Where(s => s.ma_dtkd == ma_dtkd).Select(s => s.md_doitackinhdoanh_id).FirstOrDefault();
        msg = Helper.edit_MD_01_DKDHJQGS(module, id, sl_dat, sl_conlai, sl_conlai2, sl_datmua, ncu, db);
        context.Response.Write(msg);
    }

    //public void dequyDCTHT_CDH(EntityContext db, c_doichieuhangton_dkdh objectMain)
    //{
    //    foreach (var object_ in db.c_doichieuhangton_dkdh.Where(s => s.macuoi_id.Contains(objectMain.md_sanpham_id)
    //    & s.md_sanpham_id != objectMain.md_sanpham_id
    //    & s.c_doichieuhangton_id == objectMain.c_doichieuhangton_id).ToList())
    //    {
    //        var sl_cu = object_.sl_conlai.GetValueOrDefault(0);

    //        var sp = db.md_sanpham.Where(s =>
    //            s.md_sanpham_id == object_.md_sanpham_id).FirstOrDefault();

    //        var lstMaCuoi = object_.macuoi_id.Split(',').ToList();
    //        if (sp.ma_sanpham == object_.macuoi)
    //        {
    //            var sldat2 = object_.sl_dathang_cp - object_.sl_giamhanngach.GetValueOrDefault(0);
    //            object_.sl_conlai = sldat2 >= object_.sl_conlai ? object_.sl_conlai : sldat2;

    //            object_.sl_dat = object_.sl_dathang_cp - object_.sl_giamhanngach.GetValueOrDefault(0) - object_.sl_conlai;
    //            db.SaveChanges();
    //        }
    //        else if (lstMaCuoi.Contains(sp.md_sanpham_id))
    //        {
    //            decimal sldat = 0;
    //            var dkdhMaCuoisServer = db.c_doichieuhangton_dkdh.Where(s =>
    //                    lstMaCuoi.Contains(s.md_sanpham_id)
    //                    & s.md_sanpham_id != sp.md_sanpham_id
    //                    & s.c_doichieuhangton_id == object_.c_doichieuhangton_id).ToList();

    //var dkdhMaCuois = db.c_doichieuhangton_dkdh.Local.Where(s =>
    //                    lstMaCuoi.Contains(s.md_sanpham_id)
    //                    & s.md_sanpham_id != sp.md_sanpham_id
    //                    & s.c_doichieuhangton_id == object_.c_doichieuhangton_id).ToList();

    //            var items = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(object_.phukien);
    //            foreach (var macuoi in dkdhMaCuois)
    //            {
    //                var slMC = decimal.Parse(items.Where(s => s["id"] == macuoi.md_sanpham_id).Select(s => s["soluong"]).FirstOrDefault());
    //                sldat += slMC * macuoi.sl_dat.GetValueOrDefault(0);
    //            }

    //            var sldat2 = sldat + object_.sl_dathang;
    //            object_.sl_conlai = sldat2 >= object_.sl_conlai ? object_.sl_conlai : sldat2;

    //            object_.sl_dat = sldat + object_.sl_dathang - object_.sl_conlai;
    //            //object_.sl_dat = object_.sl_dathang_cp - object_.sl_conlai;
    //            db.SaveChanges();
    //        }
    //        else
    //        {
    //            // truong hop ma cuoi
    //            //if (lstMaCuoi.Count > 0)
    //            {
    //                decimal sldat = 0;
    //                var dkdhMaCuoisServer = db.c_doichieuhangton_dkdh.Where(s =>
    //                        lstMaCuoi.Contains(s.md_sanpham_id)
    //                        & s.c_doichieuhangton_id == object_.c_doichieuhangton_id).ToList();

    //	var dkdhMaCuois = db.c_doichieuhangton_dkdh.Local.Where(s =>
    //                        lstMaCuoi.Contains(s.md_sanpham_id)
    //                        & s.c_doichieuhangton_id == object_.c_doichieuhangton_id).ToList();

    //                var items = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Dictionary<string, string>>>(object_.phukien);
    //                foreach (var macuoi in dkdhMaCuois)
    //                {
    //                    var slMC = decimal.Parse(items.Where(s => s["id"] == macuoi.md_sanpham_id).Select(s => s["soluong"]).FirstOrDefault());
    //                    sldat += slMC * macuoi.sl_dat.GetValueOrDefault(0);
    //                }

    //                var sldat2 = sldat;
    //                object_.sl_conlai = sldat2 >= object_.sl_conlai ? object_.sl_conlai : sldat2;

    //                object_.sl_dat = sldat - object_.sl_conlai;
    //                //don vi la kg
    //                if(object_.md_donvitinhsanpham_id == "00E6D6D5AF254645AD1AFAB7FF9EC7E3")
    //                {
    //                    object_.sl_dat = object_.sl_dathang_cp - object_.sl_conlai;
    //                }

    //                db.SaveChanges();
    //            }
    //        }



    //        var sl_moi = object_.sl_conlai.GetValueOrDefault(0);

    //        if (sl_moi != sl_cu)
    //        {
    //            var dklhts = db.c_doichieuhangton_dklht.Where(s => s.c_doichieuhangton_id == object_.c_doichieuhangton_id & s.md_sanpham_id == object_.md_sanpham_id).OrderBy(s => s.makho).ToList();
    //            dklhts = dklhts.OrderBy(s => s.sl_lay == sl_moi ? 0 : (s.sl_lay < sl_moi ? 1 : 2)).ToList();
    //            foreach (var item in dklhts)
    //            {
    //                if (sl_moi > 0)
    //                {
    //                    item.sl_lay = sl_moi > item.sl_conlai.GetValueOrDefault(0) ? item.sl_conlai.GetValueOrDefault(0) : sl_moi;
    //                    sl_moi = sl_moi - item.sl_lay.GetValueOrDefault(0);
    //                }
    //                else
    //                {
    //                    item.sl_lay = 0;
    //                }
    //            }
    //        }
    //        dequyDCTHT_CDH(db, object_);
    //    }
    //}

    public void del(HttpContext context)
    {
        EntityContext db = new EntityContext();
        string msg = "";
        string ma_module = context.Request.QueryString["ma_module"];

        using (var transaction = db.Database.BeginTransaction())
        {
            try
            {
                string[] id_del = context.Request.Form["id"].Split(',');
                for (int i = 0; i < id_del.Length; i++)
                {
                    var id_del_ = id_del[i];
                    var object_ = db.c_doichieuhangton_dkdh.Where(p => p.c_doichieuhangton_dkdh_id == id_del_).Take(1).FirstOrDefault();
                    if (object_ == null)
                    {
                        msg += string.Format("Lỗi dòng {1}: Không tìm thấy đối tượng cần xóa<br>", "", i + 1);
                    }
                    else
                    {
                        var dcht = db.c_doichieuhangton.Where(s => s.c_doichieuhangton_id == object_.c_doichieuhangton_id).FirstOrDefault();
                        if (dcht == null)
                        {
                            msg += string.Format("Lỗi dòng {1}: Không tìm thấy phiếu đối chiếu hàng tồn<br>", "", i + 1);
                        }
                        else if (!string.IsNullOrWhiteSpace(dcht.phieuhangton))
                        {
                            msg += string.Format("Lỗi dòng {1}: {0} Đã lập phiếu lấy hàng tồn<br>", dcht.ten_donhang, i + 1);
                        }
                        else if (!string.IsNullOrWhiteSpace(dcht.kehoach))
                        {
                            msg += string.Format("Lỗi dòng {1}: {0} Đã lập kế hoạch đặt hàng<br>", dcht.ten_donhang, i + 1);
                        }
                        else
                        {
                            db.c_doichieuhangton_dkdh.Remove(object_);
                            db.SaveChanges();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                msg = string.Format("Lỗi: {0}", ex.Message);
            }

            if (msg.Length <= 0)
            {
                transaction.Commit();
                msg = "true#Xóa thành công.";
            }
            else
            {
                transaction.Rollback();
                msg = "false#" + msg;
            }

            VNN_Function.loaddulieu_Auto(db, ma_module);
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
