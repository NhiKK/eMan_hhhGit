using System;
using System.Data;
using System.Web;
using System.Linq;
using Newtonsoft.Json;
using DataAcess;
using System.Collections.Generic;

namespace ControllerASHX
{
    public class JQGridMD_01_DonHangTruDH2Modify : IHttpHandler, System.Web.SessionState.IRequiresSessionState
    {
        public EntityContext db = new EntityContext();
        public EntityFunction entityFunc = new EntityFunction();
        User_TK userTK = null;
        public void ProcessRequest(HttpContext context)
        {
            string oper = "vnn";
            if (Security.id_taikhoan(context) != "")
            {
                oper = context.Request.QueryString["oper"] == null ? context.Request.Form["oper"] : context.Request.QueryString["oper"];
                userTK = VNN_Function.get_user(Security.id_taikhoan(context), Security.id_vaitro(context), Security.id_phongban(context), db);
            }

            switch (oper)
            {
                case "CA01UpdateDDSAncotradingMD01DDSDHJQGSMD01DDSDHTNJQGS_MD01DonHangTruDH2":
                    this.CA01UpdateDDSAncotradingMD01DDSDHJQGSMD01DDSDHTNJQGS_MD01DonHangTruDH2(context);
                    break;

                default:
                    break;
            }
        }

        public void CA01UpdateDDSAncotradingMD01DDSDHJQGSMD01DDSDHTNJQGS_MD01DonHangTruDH2(HttpContext context)
        {
            var result = JsonConvert.DeserializeObject<dynamic>(@"{ ok:false, msg:"""" }");
            var id = context.Request.Form["id"];
            var dsdh = db.c_danhsachdathang.Where(s => s.c_danhsachdathang_id == id).FirstOrDefault();
            if (dsdh == null)
            {
                result.msg = @"Không tìm thấy đơn hàng";
                goto EndEventHandler;
            }

            if (dsdh.trangthai != Helper.SOANTHAO)
            {
                result.msg = @"Đơn hàng không ở trạng thái ""Soạn Thảo""";
                goto EndEventHandler;
            }

            try
            {
                var donghangs = db.c_danhsachdathang_dh.Where(s => s.c_danhsachdathang_id == dsdh.c_danhsachdathang_id).ToList();
                db.c_dongdsdh.RemoveRange(db.c_dongdsdh.Where(s => s.c_danhsachdathang_id == dsdh.c_danhsachdathang_id));
                foreach (var donghang in donghangs)
                {
                    var bomMoiNhat = db.md_sanpham_bom.Where(s => s.md_sanpham_id == donghang.md_sanpham_id & s.ngay_hieuluc <= DateTime.Now).OrderByDescending(s => s.ngay_hieuluc).Select(s => s.md_sanpham_bom_id).FirstOrDefault();
                    var hangTrus = db.md_sanpham_bom_vattu.Where(s => s.md_sanpham_bom_id == bomMoiNhat & s.soluong > 0).Take(100).Select(s => s).ToList();
                    var hangTruIds = hangTrus.Select(s => s.md_sanpham_id).Distinct().ToList();
                    var hangTruTrongKhos = (
                              from a in db.md_kho_sanpham
                              join b in db.md_kho on a.md_kho_id equals b.md_kho_id
                              where
                                hangTruIds.Contains(a.md_sanpham_id)
                                & b.hangdutru == true
                                & b.hangton == true
                              select
                                new { a }
                        ).ToList();

                    foreach (var hangTru in hangTrus)
                    {
                        var hangTruTrongKhoFilter = hangTruTrongKhos.Where(s => s.a.md_sanpham_id == hangTru.md_sanpham_id).ToList();
                        if (hangTruTrongKhoFilter.Count > 0)
                        {
                            var soLuongHangTruTrongKho = hangTruTrongKhoFilter.Sum(
                                s => s.a.soluong.GetValueOrDefault(0) - s.a.giucho.GetValueOrDefault(0)
                                );
                            var donghangT = new c_dongdsdh();
                            donghangT.c_dongdsdh_id = Helper.getNewId();
                            donghangT.c_danhsachdathang_id = donghang.c_danhsachdathang_id;
                            donghangT.md_sanpham_id = hangTru.md_sanpham_id;
                            donghangT.md_sanpham_bom_id = bomMoiNhat;
                            donghangT.sl_dathang = donghang.sl_dathang * (decimal)hangTru.soluong;
                            donghangT.sl_cont = soLuongHangTruTrongKho;
                            donghangT = Helper.setDefaultValueWhenInsertOrUpdate(donghangT, userTK, false);
                            db.c_dongdsdh.Add(donghangT);
                        }
                    }
                }
                db.SaveChanges();
                result.ok = true;
                result.msg = "Cập nhật thành công.";
            }
            catch(Exception ex)
            {
                result.msg = ex.ToString();
            }

        EndEventHandler:;
            context.Response.Write(Newtonsoft.Json.JsonConvert.SerializeObject(result));
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}