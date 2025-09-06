using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TARONEAGMAREG.Models;
using ZXing;

namespace TARONEAGMAREG.Controllers
{
    public class AGMAController : Controller
    {
        // GET: Home
        public ActionResult AGMAPreReg()
        {
            return View();
        }

        [HttpPost]
        public JsonResult AGMAPreRegNow(AGMAPreRegModel agmapreregm)
        {
            object finalbc = null;

            if (postedAGMAPreRegistation(agmapreregm))
            {
                int maxid = 0;

                if (agmapreregm.MemberTypeId != 3)
                {
                    //member or non-member
                    maxid = getMaxIdByAcctNoMobileNoNameAddressVenueIdMemTypeId(agmapreregm.AccountNo, 
                        agmapreregm.MobileNo, agmapreregm.Name, agmapreregm.Address,
                        agmapreregm.VenueId, agmapreregm.MemberTypeId);
                }
                else
                {
                    //others
                    maxid = getMaxIdByNameAddressVenueMember(agmapreregm.Name, agmapreregm.Address, 
                        agmapreregm.VenueId, agmapreregm.MemberTypeId);
                }

                var barcode = getBarcodeById(maxid);
                BarcodeWriter bwriter = new BarcodeWriter() { Format = BarcodeFormat.CODE_128 };
                Image img = bwriter.Write(barcode);

                using (MemoryStream ms = new MemoryStream())
                {
                    img.Save(ms, ImageFormat.Jpeg);

                    //The Image is finally converted to Base64 string.
                    finalbc = "data:image/jpg;base64," + Convert.ToBase64String(ms.ToArray());
                }
            }

            return Json(finalbc, JsonRequestBehavior.AllowGet);
        }

        public JsonResult IsExistAccountNo(string acctno)
        {
            return Json(isExistAccountNo(acctno), JsonRequestBehavior.AllowGet);
        }

        public JsonResult IsAccountAlreadyAGMARegistered(string acctno)
        {
            return Json(isAlreadyAGMAPreRegistered(acctno), JsonRequestBehavior.AllowGet);
        }

        public JsonResult IsMobileAlreadyAGMARegistered(string mobile)
        {
            return Json(isAlreadyAGMAPreRegisteredMobile(mobile), JsonRequestBehavior.AllowGet);
        }


        public ActionResult AGMAVerifier(int vid=1)
        {
            ViewBag.Area = vid;
            return View();
        }

        public JsonResult isAGMABarcodeExist(string barcode)
        {
            bool res = isBarcodeExist(barcode);

            return Json(new { ares = res }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult isAGMAVenueVerified(int vid, string barcode)
        {
            bool res = getRegDetailsByVenueId(barcode,vid);

            return Json(new { result = res }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult AGMAPreRegVerified(int vid, string barcode)
        {
            AGMAPreRegModel gprm = new AGMAPreRegModel();
            gprm = getRegDetailsByBarcodeIdVenueId(barcode, vid);

            return Json(new { data = gprm }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBarcodeById(int id)
        {
            string barcode = string.Empty;
            barcode = getBarcodeById(id);
            return Json(new { data = barcode }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult CheckName(string name, int venueid)
        {
            List<SearchModel> lsm = new List<SearchModel>();
            lsm = checkName(name, venueid);
            return Json(new { data = lsm }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveAGMARaffleEntry(int id)
        {
            bool res = isSaveAGMARaffleEntry(id);

            return Json(new { result = res }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult PrintPreviewRaffleTicket(int id)
        {
           
            //initialize table for report
            DataTable tblSource = new DataTable();
            tblSource = getRaffleTicket(id);

            LocalReport lr = new LocalReport();
            string p = string.Empty;

            LocalReport ls = new LocalReport();
            string q = string.Empty;

            LocalReport lt = new LocalReport();
            string r = string.Empty;

            p = Path.Combine(Server.MapPath("/Reports"), "rptRaffleTicket.rdlc");
            //p = Path.Combine(Server.MapPath("/Reports"), "rptClaimantStub.rdlc");
            //q = Path.Combine(Server.MapPath("/Reports"), "rptRaffleStub.rdlc");
            //r = Path.Combine(Server.MapPath("/Reports"), "rptFoodStub.rdlc");

            lr.ReportPath = p;
            //ls.ReportPath = q;
            //lt.ReportPath = r;

            //ReportDataSource for Header
            ReportDataSource rptdatasrc = new ReportDataSource("dsRaffleTicket", tblSource);

            lr.DataSources.Add(rptdatasrc);
            //ls.DataSources.Add(rptdatasrc);
            //lt.DataSources.Add(rptdatasrc);

            string mt, enc, f;
            string[] s;
            Warning[] w;

            //Rendering
            byte[] b = lr.Render("PDF", null, out mt, out enc, out f, out s, out w);
            //byte[] c = ls.Render("PDF", null, out mt, out enc, out f, out s, out w);
            //byte[] d = lt.Render("PDF", null, out mt, out enc, out f, out s, out w); 

            //var cl = new System.Net.WebClient();
            //cl.Headers.Add("Content-Type", "application/octet-stream");
            //cl.UploadData("http://192.168.3.12:50108/", c);

            //var cm = new System.Net.WebClient();
            //cm.Headers.Add("Content-Type", "application/octet-stream");
            //cm.UploadData("http://192.168.3.12:50108/", b);

            //var cn = new System.Net.WebClient();
            //cn.Headers.Add("Content-Type", "application/octet-stream");
            //cn.UploadData("http://192.168.3.12:50108/", d);


            return File(b, mt);

        }

        public ActionResult AGMAWalkInReg(int vid=1)
        {
            ViewBag.Area = vid;
            return View();
        }

        public JsonResult AGMAWalkInRegNow(AGMAWalkInRegModel agmawirm)
        {
            int maxid = 0;
            bool res = false;

            if (postedAGMAWalkInRegistation(agmawirm))
            {
                

                if (agmawirm.MemberTypeId != 3)
                {
                    //member or non-member
                    maxid = getMaxIdByAcctNoNameAddressVenueIdMemTypeId(agmawirm.AccountNo,
                        agmawirm.Name, agmawirm.Address,
                        agmawirm.VenueId, agmawirm.MemberTypeId);
                }
                else
                {
                    //others
                    maxid = getMaxIdByNameAddressVenueMember(agmawirm.Name, agmawirm.Address,
                        agmawirm.VenueId, agmawirm.MemberTypeId);
                }
            }
            if (maxid > 0)
            {
                res = isSaveAGMARaffleEntry(maxid);
            }

            if (res)
                return Json(new { result = maxid }, JsonRequestBehavior.AllowGet);
            else
                return Json(new { result = 0 }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDetailsOfAccountNo(string acctno)
        {
            return Json(new { data = getDetailsOfAccountNo(acctno) }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult AGMACounter()
        {
            return View();
        }

        public JsonResult AGMAGetCounter()
        {
            List<AGMACounterModel> lstagmacm = new List<AGMACounterModel>();
            lstagmacm = getAGMAEntryCounter();
            return Json(new { data = lstagmacm}, JsonRequestBehavior.AllowGet);
        }

        //--FUNCTIONS AND PROCEDURES--//

        private bool isExistAccountNo(string accountno)
        {
            bool result = false;

            string constr = ConfigurationManager.ConnectionStrings["getconnstr"].ConnectionString;

            SqlConnection con = new SqlConnection(constr);
            con.Open();
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select consumerid from tblConsumers where consumerid=@accountno;";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@accountno", accountno);
                
                    SqlDataReader rdr = cmd.ExecuteReader(CommandBehavior.SingleResult);

                    if (rdr.HasRows)
                        result = true;
                }
            }
            catch (Exception)
            {
                result = false;
            }
            finally
            {
                con.Close();
            }

            return result;
        }

        private bool isAlreadyAGMAPreRegistered(string accountno)
        {
            bool result = false;

            string constr = ConfigurationManager.ConnectionStrings["getconnstr"].ConnectionString;

            SqlConnection con = new SqlConnection(constr);
            con.Open();
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select consumerid from tblPreReg where consumerid=@accountno;";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@accountno", accountno);

                    SqlDataReader rdr = cmd.ExecuteReader(CommandBehavior.SingleResult);

                    if (rdr.HasRows)
                        result = true;
                }
            }
            catch (Exception)
            {
                result = false;
            }
            finally
            {
                con.Close();
            }


            return result;
        }

        private bool isAlreadyAGMAPreRegisteredMobile(string mobileno)
        {
            bool result = false;

            string constr = ConfigurationManager.ConnectionStrings["getconnstr"].ConnectionString;

            SqlConnection con = new SqlConnection(constr);
            con.Open();
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select mobileno from tblPreReg where mobileno=@mobileno;";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@mobileno", "0" + mobileno);

                    SqlDataReader rdr = cmd.ExecuteReader(CommandBehavior.SingleResult);

                    if (rdr.HasRows)
                        result = true;
                }
            }
            catch (Exception)
            {
                result = false;
            }
            finally
            {
                con.Close();
            }


            return result;
        }

        private bool postedAGMAPreRegistation(AGMAPreRegModel agmapregm)
        {
            bool result = true;

            string mobilno = agmapregm.MobileNo;
            if (agmapregm.MobileNo == null)
                mobilno = "";

            string consid = agmapregm.AccountNo;
            if (agmapregm.AccountNo == null)
                consid = "";

            string constr = ConfigurationManager.ConnectionStrings["getconnstr"].ConnectionString;

            SqlConnection con = new SqlConnection(constr);
            con.Open();
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "insert into tblPreReg(consumerid,name,address,venueid,memtypeid,mobileno) " +
                                      "values(@consumerid,@name,@address,@venueid,@memtypeid,@mobileno);";

                    cmd.Parameters.AddWithValue("@consumerid", consid);
                    cmd.Parameters.AddWithValue("@name", agmapregm.Name.ToUpper());
                    cmd.Parameters.AddWithValue("@address", agmapregm.Address.ToUpper());
                    cmd.Parameters.AddWithValue("@venueid", agmapregm.VenueId);
                    cmd.Parameters.AddWithValue("@memtypeid", agmapregm.MemberTypeId);
                    cmd.Parameters.AddWithValue("@mobileno", mobilno);

                    cmd.ExecuteNonQuery();

                }
            }
            catch (Exception ex)
            {
                result = false;
            }
            finally
            {
                con.Close();
            }


            return result;

        }

        private string getBarcodeByAcctNoMobileNo(string mobileno, string accountno)
        {
            string result = string.Empty;

            string constr = ConfigurationManager.ConnectionStrings["getconnstr"].ConnectionString;

            SqlConnection con = new SqlConnection(constr);
            con.Open();
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select barcodeid from tblPreReg where consumerid=@accountno and mobileno=@mobileno;";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@accountno", accountno);
                    cmd.Parameters.AddWithValue("@mobileno", mobileno);

                    SqlDataReader rdr = cmd.ExecuteReader(CommandBehavior.SingleResult);

                    if (rdr.HasRows)
                    {
                        while (rdr.Read())
                        {
                            result = rdr["barcodeid"].ToString();
                        }
                    }
                }
            }
            catch (Exception)
            {
                result = string.Empty;
            }
            finally
            {
                con.Close();
            }

            return result;
        }

        private bool getRegDetailsByVenueId(string barcodeid, int venueid)
        {
            bool result = false;

            string constr = ConfigurationManager.ConnectionStrings["getconnstr"].ConnectionString;

            SqlConnection con = new SqlConnection(constr);
            con.Open();
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select barcodeid from tblPreReg where barcodeid=@barcodeid and venueid=@venueid and ISNULL(isattended,0)=0;";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@barcodeid", barcodeid);
                    cmd.Parameters.AddWithValue("@venueid", venueid);

                    SqlDataReader rdr = cmd.ExecuteReader(CommandBehavior.SingleResult);

                    if (rdr.HasRows)
                        result = true;
                    else
                        result = false;
                }
            }
            catch (Exception)
            {
                result = false;
            }
            finally
            {
                con.Close();
            }

            return result;
        }

        private AGMAPreRegModel getRegDetailsByBarcodeIdVenueId(string barcodeid, int venueid)
        {
            AGMAPreRegModel result = new AGMAPreRegModel();

            string constr = ConfigurationManager.ConnectionStrings["getconnstr"].ConnectionString;

            SqlConnection con = new SqlConnection(constr);
            con.Open();
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select id,barcodeid,consumerid,name,address,mobileno from tblPreReg where barcodeid=@barcodeid and venueid=@venueid and ISNULL(isattended,0)=0;";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@barcodeid", barcodeid);
                    cmd.Parameters.AddWithValue("@venueid", venueid);

                    SqlDataReader rdr = cmd.ExecuteReader(CommandBehavior.SingleResult);

                    if (rdr.HasRows)
                    {
                        while (rdr.Read())
                        {
                            result.Id = Convert.ToInt32(rdr["id"]);
                            result.AccountNo = rdr["consumerid"].ToString();
                            result.Name = rdr["name"].ToString();
                            result.Address = rdr["address"].ToString();
                            result.MobileNo = rdr["mobileno"].ToString();
                        }
                    }
                    else
                        result = null;
                }
            }
            catch (Exception)
            {
                result = null;
            }
            finally
            {
                con.Close();
            }

            return result;
        }

        private bool isBarcodeExist(string barcode)
        {
            bool result = false;

            string constr = ConfigurationManager.ConnectionStrings["getconnstr"].ConnectionString;

            SqlConnection con = new SqlConnection(constr);
            con.Open();
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select barcodeid from tblPreReg where barcodeid=@barcodeid;";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@barcodeid", barcode);

                    SqlDataReader rdr = cmd.ExecuteReader(CommandBehavior.SingleResult);

                    if (rdr.HasRows)
                        result = true;
                }
            }
            catch (Exception)
            {
                result = false;
            }
            finally
            {
                con.Close();
            }


            return result;
        }

        private bool isSaveAGMARaffleEntry(int id)
        {
            bool result = true;

            string constr = ConfigurationManager.ConnectionStrings["getconnstr"].ConnectionString;

            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlTransaction trans = con.BeginTransaction();
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Transaction = trans;
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "update tblPreReg " +
                                      "set isattended=1, attendedon=getdate(), raffleno=cast(venueid as varchar(2))+RIGHT('00000'+cast(id as varchar(8)),5) " +
                                      "where id=@id;";

                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    trans.Commit();
                }
            }
            catch (Exception ex)
            {
                trans.Rollback();
                result = false;
            }
            finally
            {
                trans.Dispose();
                con.Close();
            }


            return result;
        }

        private DataTable getRaffleTicket(int id)
        {
            DataTable dt = new DataTable();

            string constr = ConfigurationManager.ConnectionStrings["getconnstr"].ConnectionString;

            SqlConnection con = new SqlConnection(constr);
            con.Open();
            try
            {
                using (SqlDataAdapter da = new SqlDataAdapter())
                {
                    da.SelectCommand = new SqlCommand();
                    da.SelectCommand.Connection = con;
                    da.SelectCommand.CommandType = CommandType.Text;
                    da.SelectCommand.CommandText = "select consumerid [AccountNo], raffleno [RaffleNo], name [Name], address [Address] " +
                                                   "from tblPreReg where id=@id;";

                    da.SelectCommand.Parameters.AddWithValue("@id", id);

                    da.Fill(dt);
                    
                }
            }
            catch (Exception ex)
            {
                dt = null;
            }
            finally
            {
                con.Close();
            }

            return dt;
        }

        private string getBarcodeById(int id)
        {
            string result = string.Empty;

            string constr = ConfigurationManager.ConnectionStrings["getconnstr"].ConnectionString;

            SqlConnection con = new SqlConnection(constr);
            con.Open();
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select barcodeid from tblPreReg where id=@id;";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@id", id);
                    
                    SqlDataReader rdr = cmd.ExecuteReader(CommandBehavior.SingleResult);

                    if (rdr.HasRows)
                        while (rdr.Read())
                        {
                            result = rdr["barcodeid"].ToString();
                        }
                        
                    else
                        result = string.Empty;
                }
            }
            catch (Exception ex)
            {
                result = string.Empty;
            }
            finally
            {
                con.Close();
            }

            return result;
        }

        private List<SearchModel> checkName(string name, int venueid)
        {
            List<SearchModel> lstsm = new List<SearchModel>();

            DataTable dt = new DataTable();

            string constr = ConfigurationManager.ConnectionStrings["getconnstr"].ConnectionString;

            SqlConnection con = new SqlConnection(constr);
            con.Open();
            try
            {
                using (SqlDataAdapter da = new SqlDataAdapter())
                {
                    da.SelectCommand = new SqlCommand();
                    da.SelectCommand.Connection = con;
                    da.SelectCommand.CommandType = CommandType.Text;
                    da.SelectCommand.CommandText = "select id [Id],consumerid [AccountNo], name [Name], address [Address] " +
                                                   "from tblPreReg where name like '%'+@name+'%' and venueid=@venueid;";

                    da.SelectCommand.Parameters.AddWithValue("@name", name);
                    da.SelectCommand.Parameters.AddWithValue("@venueid", venueid);

                    da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        foreach(DataRow dr in dt.Rows)
                        {
                            lstsm.Add(new SearchModel {
                                Id = Convert.ToInt32(dr["Id"]),
                                AccountNo = dr["AccountNo"].ToString(),
                                Name = dr["Name"].ToString(),
                                Address = dr["Address"].ToString()
                            });
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                lstsm = null;
            }
            finally
            {
                con.Close();
            }

            return lstsm;
        }

        private AccountDetailModel getDetailsOfAccountNo(string acctnum)
        {
            AccountDetailModel result = new AccountDetailModel();

            string constr = ConfigurationManager.ConnectionStrings["getconnstr"].ConnectionString;

            SqlConnection con = new SqlConnection(constr);
            con.Open();
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select consumerid,name,address from tblConsumers where consumerid=@consumerid;";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@consumerid", acctnum);

                    SqlDataReader rdr = cmd.ExecuteReader(CommandBehavior.SingleResult);

                    if (rdr.HasRows)
                    {
                        while (rdr.Read())
                        {
                            result.AccountNo = rdr["consumerid"].ToString();
                            result.Name = rdr["name"].ToString();
                            result.Address = rdr["address"].ToString();
                        }
                    }
                    else
                        result = null;
                }
            }
            catch (Exception)
            {
                result = null;
            }
            finally
            {
                con.Close();
            }

            return result;
        }

        private int getMaxIdByNameAddressVenueMember(string name, string address, int venueid, int memtypeid)
        {
            int result = 0;

            string constr = ConfigurationManager.ConnectionStrings["getconnstr"].ConnectionString;

            SqlConnection con = new SqlConnection(constr);
            con.Open();
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select max(id) id from tblPreReg where name=@name and address=@address and venueid=@venueid and memtypeid=@memtypeid;";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@address", address);
                    cmd.Parameters.AddWithValue("@venueid", venueid);
                    cmd.Parameters.AddWithValue("@memtypeid", memtypeid);

                    SqlDataReader rdr = cmd.ExecuteReader(CommandBehavior.SingleResult);

                    if (rdr.HasRows)
                    {
                        while (rdr.Read())
                        {
                            result = Convert.ToInt32(rdr["id"]);
                        }
                    }
                }
            }
            catch (Exception)
            {
                result = 0;
            }
            finally
            {
                con.Close();
            }

            return result;
        }

        private int getMaxIdByAcctNoMobileNoNameAddressVenueIdMemTypeId(string acctno, string mobileno, string name, string address, int venid, int memtypeid)
        {
            int result = 0;

            if (mobileno == null)
                mobileno = "";

            string constr = ConfigurationManager.ConnectionStrings["getconnstr"].ConnectionString;

            SqlConnection con = new SqlConnection(constr);
            con.Open();
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select max(id) id from tblPreReg where consumerid=@consumerid and mobileno=@mobileno and address=@address and name=@name and venueid=@venueid and memtypeid=@memtypeid;";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@consumerid", acctno);
                    cmd.Parameters.AddWithValue("@mobileno", mobileno);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@address", address);
                    cmd.Parameters.AddWithValue("@venueid", venid);
                    cmd.Parameters.AddWithValue("@memtypeid", memtypeid);

                    SqlDataReader rdr = cmd.ExecuteReader(CommandBehavior.SingleResult);

                    if (rdr.HasRows)
                    {
                        while (rdr.Read())
                        {
                            result = Convert.ToInt32(rdr["id"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result = 0;
            }
            finally
            {
                con.Close();
            }

            return result;
        }

        private bool postedAGMAWalkInRegistation(AGMAWalkInRegModel agmawirm)
        {
            bool result = true;

            string consid = agmawirm.AccountNo;
            if (agmawirm.AccountNo == null)
                consid = "";

            string constr = ConfigurationManager.ConnectionStrings["getconnstr"].ConnectionString;

            SqlConnection con = new SqlConnection(constr);
            con.Open();
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "insert into tblPreReg(consumerid,name,address,venueid,memtypeid,isattended,attendedon) " +
                                      "values(@consumerid,@name,@address,@venueid,@memtypeid,1,getdate());";

                    cmd.Parameters.AddWithValue("@consumerid", consid);
                    cmd.Parameters.AddWithValue("@name", agmawirm.Name.ToUpper());
                    cmd.Parameters.AddWithValue("@address", agmawirm.Address.ToUpper());
                    cmd.Parameters.AddWithValue("@venueid", agmawirm.VenueId);
                    cmd.Parameters.AddWithValue("@memtypeid", agmawirm.MemberTypeId);

                    cmd.ExecuteNonQuery();

                }
            }
            catch (Exception ex)
            {
                result = false;
            }
            finally
            {
                con.Close();
            }


            return result;

        }

        private int getMaxIdByAcctNoNameAddressVenueIdMemTypeId(string acctno, string name, string address, int venid, int memtypeid)
        {
            int result = 0;

            string constr = ConfigurationManager.ConnectionStrings["getconnstr"].ConnectionString;

            SqlConnection con = new SqlConnection(constr);
            con.Open();
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "select max(id) id from tblPreReg where consumerid=@consumerid and address=@address and name=@name and venueid=@venueid and memtypeid=@memtypeid;";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@consumerid", acctno);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@address", address);
                    cmd.Parameters.AddWithValue("@venueid", venid);
                    cmd.Parameters.AddWithValue("@memtypeid", memtypeid);

                    SqlDataReader rdr = cmd.ExecuteReader(CommandBehavior.SingleResult);

                    if (rdr.HasRows)
                    {
                        while (rdr.Read())
                        {
                            result = Convert.ToInt32(rdr["id"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result = 0;
            }
            finally
            {
                con.Close();
            }

            return result;
        }

        private List<AGMACounterModel> getAGMAEntryCounter()
        {
            List<AGMACounterModel> lstacm = new List<AGMACounterModel>();

            string constr = ConfigurationManager.ConnectionStrings["getconnstr"].ConnectionString;

            SqlConnection con = new SqlConnection(constr);
            con.Open();

            DataTable dt = new DataTable();

            try
            {
                using (SqlDataAdapter da = new SqlDataAdapter())
                {
                    da.SelectCommand = new SqlCommand();
                    da.SelectCommand.Connection = con;
                    da.SelectCommand.CommandType = CommandType.Text;
                    da.SelectCommand.CommandText = "select venueid,venue,count(*)[ctr] from tblPreReg inner join tblVenues on tblPreReg.venueid=tblVenues.id group by venueid,venue;";

                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        foreach(DataRow dr in dt.Rows)
                        {
                            lstacm.Add(new AGMACounterModel {
                                VenueID = Convert.ToInt32(dr["venueid"]),
                                Venue = dr["venue"].ToString(),
                                CTR = Convert.ToInt32(dr["ctr"])
                            });
                        }
                    }
                    
                }
            }
            catch (Exception ex)
            {
                lstacm = null;
            }
            finally
            {
                con.Close();
            }

            return lstacm;
        }

    }
}