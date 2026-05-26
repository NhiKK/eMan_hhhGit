<%@ WebHandler Language="C#" Class="JQGridMD_01_DongKhoModify" %>
using System;
using System.Web;
using System.Linq;
using System.Data.Linq;
using DataAcess;
public class JQGridMD_01_DongKhoModify : IHttpHandler, System.Web.SessionState.IRequiresSessionState
{
    public void ProcessRequest (HttpContext context) {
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
        string msg = "",id_new = Helper.getNewId();
        string ma_module = context.Request.QueryString["ma_module"];
        try
        {
            string id = context.Request.Form["id"];
            string id_parent = context.Request.Form["id_parent"];
            string ma_sanpham = context.Request.Form["md_sanpham_id"];
            md_sanpham sp = db.md_sanpham.Where(s=>s.ma_sanpham == ma_sanpham).Take(1).FirstOrDefault();
            string ngaytinh_tonkhocuoi = context.Request.Form["ngaytinh_tonkhocuoi"];
            DateTime nttkc = VNN_Config.setDateTime(ngaytinh_tonkhocuoi);


            if(nttkc == DateTime.MinValue.AddDays(1)){
                msg = "false#Lỗi: Ngày \"" + ngaytinh_tonkhocuoi + "\" không đúng định dạng.";
            }
            else if(sp == null){
                msg = "false#Lỗi: Sản phâm \"" + ma_sanpham + "\" không tồn tại." + nttkc;
            }
            else{
                string chk_sp = db.md_kho_sanpham.Where(s=>s.md_sanpham_id == sp.md_sanpham_id & s.md_kho_id == id).Select(s=>s.md_sanpham_id).Take(1).FirstOrDefault();
                if(chk_sp != null & chk_sp != ""){
                    msg = "false#Lỗi: Mã \"" + ma_sanpham + "\" đã có trong kho này.";
                }
            }

            if (msg.Length <= 0)
            {
                if(nttkc == DateTime.MinValue){ VNN_Function.SetFormValue("ngaytinh_tonkhocuoi", null); }
                string action = "add";
                string[] column_ex = { "md_kho_id" };
                string ten_table = "md_kho_sanpham";
                VNN_Function.SetFormValue("md_kho_id", id);
                VNN_Function.SetFormValue("md_sanpham_id", sp.md_sanpham_id);
                VNN_Function.SetFormValue("md_kho_id", id_parent);
                VNN_Function.Set_DefaultvalueColumn(context, action);
                VNN_Function.Modify_Function(context, ma_module, id_new, ten_table, action, column_ex, db);
                VNN_Function.loaddulieu_Auto(db, ma_module);
                msg = "true#Thêm thành công." + "#" + id_new;
            }
        }
        catch(Exception ex)
        {
            msg = "false#" + ex.Message;
        }
        context.Response.Write(msg);
    }

    public void edit(HttpContext context)
    {
        EntityContext db = new EntityContext();
        string msg = "";
        string ma_module = context.Request.QueryString["ma_module"];
        try
        {
            string id = context.Request.Form["id"];
            string ma_sanpham = context.Request.Form["md_sanpham_id"];
            md_kho_sanpham object_ = db.md_kho_sanpham.Where(p => p.md_kho_sanpham_id == id).Take(1).FirstOrDefault();
            md_sanpham sp = db.md_sanpham.Where(s=>s.ma_sanpham == ma_sanpham).Take(1).FirstOrDefault();
            string ngaytinh_tonkhocuoi = context.Request.Form["ngaytinh_tonkhocuoi"];
            DateTime nttkc = VNN_Config.setDateTime(ngaytinh_tonkhocuoi);

            if (object_ == null)
            {
                msg = "false#Lỗi:Không tìm thấy đối tượng cần sửa ";
            }
            else if(nttkc == DateTime.MinValue.AddDays(1)){
                msg = "false#Lỗi: Ngày \"" + ngaytinh_tonkhocuoi + "\" không đúng định dạng.";
            }
            else if(sp == null){
                msg = "false#Lỗi: Sản phâm \"" + ma_sanpham + "\" không tồn tại.";
            }
            else{
                string chk_sp = db.md_kho_sanpham.Where(s=>s.md_sanpham_id == sp.md_sanpham_id & s.md_kho_id == id & s.md_sanpham_id != object_.md_sanpham_id).Select(s=>s.md_sanpham_id).Take(1).FirstOrDefault();
                if(chk_sp != null & chk_sp != ""){
                    msg = "false#Lỗi: Mã \"" + ma_sanpham + "\" đã có trong kho này.";
                }
            }

            if (msg.Length <= 0)
            {
                if(nttkc == DateTime.MinValue){ VNN_Function.SetFormValue("ngaytinh_tonkhocuoi", "null"); }
                string action = "edit";
                string[] column_ex = { };
                string ten_table = "md_kho_sanpham";
                VNN_Function.SetFormValue("md_sanpham_id", sp.md_sanpham_id);
                VNN_Function.Set_DefaultvalueColumn(context, action);
                VNN_Function.Modify_Function(context, ma_module, null, ten_table, action, column_ex, db);
                VNN_Function.loaddulieu_Auto(db, ma_module);
                msg = "true#Cập nhật thành công.";
            }
        }
        catch(Exception ex)
        {
            msg = "false#" + ex.Message;
        }
        context.Response.Write(msg);
    }

    public void del(HttpContext context)
    {
        EntityContext db = new EntityContext();
        string msg = "",  msg_del = "";
        string ma_module = context.Request.QueryString["ma_module"];
        try
        {
            var id_dels = context.Request.Form["id"].Split(',');
            foreach (var id_del in id_dels)
            {
                msg_del = "";
                var object_ = db.md_kho_sanpham.Where(p => p.md_kho_sanpham_id == id_del).Take(1).FirstOrDefault();
                if (object_ == null)
                {
                    msg_del = "Lỗi:Không tìm thấy đối tượng cần xóa " + id_del;
                    msg += msg_del + "\n";
                }

                if (msg_del.Length <= 0)
                {
                    var sp = db.md_sanpham.Where(s => s.md_sanpham_id == object_.md_sanpham_id).FirstOrDefault();
                    if (sp == null)
                    {
                        msg = "Không tìm thấy mã hàng hóa " + id_del;
                    }
                    else if (object_.soluong.GetValueOrDefault(0) > 0)
                    {
                        msg_del = string.Format(@"Lỗi: Mã hàng {0} còn số lượng ({1} > 0)", sp.ma_sanpham, object_.soluong.GetValueOrDefault(0).DropTrailingZeros());
                        msg += msg_del + "\n";
                    }
                    else if (object_.giucho.GetValueOrDefault(0) > 0)
                    {
                        msg_del = string.Format(@"Lỗi: Mã hàng {0} còn giữ chỗ ({1} > 0)", sp.ma_sanpham, object_.giucho.GetValueOrDefault(0).DropTrailingZeros());
                        msg += msg_del + "\n";
                    }

                    if (msg_del.Length <= 0)
                    {
                        db.md_kho_sanpham.Remove(object_);
                    }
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
