using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Xml.Linq;
using Newtonsoft.Json;
using System.Web.Script.Services;
using System.Configuration;
using System.Data.SqlClient;
using System.Collections;
using System.Web.Script.Serialization;
using Newtonsoft.Json.Linq;
using System.Data;
using System.Xml;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;
using Newtonsoft.Json.Converters;


/// <summary>
/// Summary description for api
/// </summary>
/// 
[WebService(Namespace = "http://microsoft.com/webservices/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
[System.ComponentModel.ToolboxItem(false)]
[ScriptService]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
//[System.Web.Script.Services.ScriptService]
public class api : System.Web.Services.WebService
{
    string TokenValid = ConfigurationManager.AppSettings["Token"];
    SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["databaseConnectionString"].ConnectionString);
        private string successMsg;
        private string failMsg;
    private string RootUrl = ConfigurationManager.AppSettings["RootUrl"];
    private string ApiTokenIdServer = string.Empty;
    DataTable dt = new DataTable();


    //Start Vista Variable 
    private Bigtree.VistaRemote.colAreas colA;
    private int intNoAllotedSeats;                    // No of Seats Requested By the User
    private System.Drawing.Color BCBooked;            // Booked
    private System.Drawing.Color BCHouseOrSpecial;    // House / Special
    private System.Drawing.Color BCCurrentOrder;      // Current Order
    private System.Drawing.Color BCAvailable;         // Available
    private System.Drawing.Color BCOtherArea;         // Area Other Than Current Booking
    private string strImgUrl;                         // The url of the Image for screen
    private Int16 intTableWidth;                      // The Width of table in percentage
    private string strSeatsAlloted;                   // The Seats Alloted by system
    private string strBooked;                         // Text To Display as Booked Legend
    private string strAvailable;                      // Text To Display as Available Legend
    private string strCurrentOrder;                   // Text To Display as Current Order Legend

    public string strType, strTransId, strCinemaId, strSelectedSeats;
    public long strSessId;
    private Int16 intQty;
    private Bigtree.VistaRemote.clsBook objBook = new Bigtree.VistaRemote.clsBook();
    // End Vista
       
    
    public api()
    {
        successMsg = "1";
        failMsg = "0";

       // ApiTokenIdServer = ConfigurationManager.AppSettings["ApiTokenId"].ToString();

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }
    public void WriteJson(object jsonData)
    {
        var serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
        Context.Response.ContentType = "application/json";
        serializer.MaxJsonLength = 999999999;
        Context.Response.Write(serializer.Serialize(jsonData));
    }
    //public void Authenticationfail()
    //{
    //    var jsonData = new
    //    {
    //        status = failMsg,
    //        msg = "Authentication fail"
    //    };
    //    WriteJson(jsonData);
    //}

    //public bool ValidateTokenId(string ApiTokenId)
    //{
    //    bool Valid = false;

    //    if (!string.IsNullOrEmpty(ApiTokenId) && ApiTokenIdServer == ApiTokenId.Trim())
    //    {
    //        Valid = true;
    //    }

    //    return Valid;
    //}


    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void GetAllDetails(string test)
    {
        Common objcommon = new Common();
        
        string strLicenceType = objcommon.GetLicenceType(strCinemaId);
        try
        {
            object objFilm = objcommon.GetAllFilms();
            //object objSession = objcommon.GetAllSession();
            object objtblCinema = objcommon.GetAllCinema();
            object objtblPrices = objcommon.GetAllPrices();
            object objtblPrices_Packages = objcommon.GetAllPrices_Packages();
            // object objGetAllScreen_Area = objcommon.GetAlltblScreen_Area();

            var alldata = new
            {
                Fillmlist = objFilm,
                //SessionList = objSession,
                CinemaList = objtblCinema,
                Price = objtblPrices,
                Prices_Packages = objtblPrices_Packages
            };
            var jsonData = new
            {
                Status = successMsg,
                msg = "Success",
                data = alldata
            };

            WriteJson(jsonData);

        }
        catch (Exception ex)
        {
            var jsonData = new
            {
                status = failMsg,
                ex.Message,
                ex.InnerException
            };
            WriteJson(jsonData);
        }
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void GetCinemawisefilms(string CinemaID)
    {
        Common objcommon = new Common();

        string strLicenceType = objcommon.GetLicenceType(strCinemaId);
        try
        {
            object objtblCinemawiseFilms = objcommon.GetCinemawiseFilms(CinemaID);

            var CinemawiseFilms = new
            {
                CinemawiseFilms = objtblCinemawiseFilms

            };
            var jsonData = new
            {
                Status = successMsg,
                msg = "Success",
                data = CinemawiseFilms
            };

            WriteJson(jsonData);

        }
        catch (Exception ex)
        {
            var jsonData = new
            {
                status = failMsg,
                ex.Message,
                ex.InnerException
            };
            WriteJson(jsonData);
        }
    }
    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void GetCinemawisePrice(string CinemaID)
    {
        Common objcommon = new Common();

        string strLicenceType = objcommon.GetLicenceType(strCinemaId);
        try
        {
            object objtblCinemawisePrice = objcommon.GetCinemawisePrice(CinemaID);

            var CinemawisePrice = new
            {
                CinemawisePriceList = objtblCinemawisePrice

            };
            var jsonData = new
            {
                Status = successMsg,
                msg = "Success",
                data = CinemawisePrice
            };

            WriteJson(jsonData);

        }
        catch (Exception ex)
        {
            var jsonData = new
            {
                status = failMsg,
                ex.Message,
                ex.InnerException
            };
            WriteJson(jsonData);
        }
    }
    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void GetCinemawisePricePackage(string CinemaID)
    {
        Common objcommon = new Common();

        string strLicenceType = objcommon.GetLicenceType(strCinemaId);
        try
        {
            object objCinemawisePricePackage = objcommon.GetCinemawisePricePackage(CinemaID);

            var CinemawisePricePackage = new
            {
                SessionList = objCinemawisePricePackage

            };
            var jsonData = new
            {
                Status = successMsg,
                msg = "Success",
                data = CinemawisePricePackage
            };

            WriteJson(jsonData);

        }
        catch (Exception ex)
        {
            var jsonData = new
            {
                status = failMsg,
                ex.Message,
                ex.InnerException
            };
            WriteJson(jsonData);
        }
    }
    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void GetAllSession(string test)
    {
        Common objcommon = new Common();

        string strLicenceType = objcommon.GetLicenceType(strCinemaId);
        try
        {  
            object objSession = objcommon.GetAllSession();

            var allSession = new
            {
                SessionList = objSession               
                
            };
            var jsonData = new
            {
                Status = successMsg,
                msg = "Success",
                data = allSession
            };

            WriteJson(jsonData);

        }
        catch (Exception ex)
        {
            var jsonData = new
            {
                status = failMsg,
                ex.Message,
                ex.InnerException
            };
            WriteJson(jsonData);
        }
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void GetCinemawiseSession(string CinemaID)
    {
        Common objcommon = new Common();

        string strLicenceType = objcommon.GetLicenceType(strCinemaId);
        try
        {
            object objSession = objcommon.GetCinemawiseSession(CinemaID);

            var allSession = new
            {
                SessionList = objSession

            };
            var jsonData = new
            {
                Status = successMsg,
                msg = "Success",
                data = allSession
            };

            WriteJson(jsonData);

        }
        catch (Exception ex)
        {
            var jsonData = new
            {
                status = failMsg,
                ex.Message,
                ex.InnerException
            };
            WriteJson(jsonData);
        }
    }
    public class SeatData
    {        

        public Bigtree.VistaRemote.objSeat seatData { get; set; }
        public Bigtree.VistaRemote.objArea colData { get; set; }
        public Bigtree.VistaRemote.objRow rowData { get; set; }
        //public Bigtree.VistaRemote.objRow rowData { get; set; }

    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void GetSeatLayout(string strCinemaId, string strTransId, string strSessId)
    {
        Common objcommon = new Common();
        string strLicenceType = objcommon.GetLicenceType(strCinemaId);

        objBook.blnSetSettings("ConnectionString", ConfigurationManager.ConnectionStrings["databaseConnectionString"].ConnectionString);
        objBook.blnSetSettings("LicenseType", strLicenceType);
        List<SeatData> seatArray = new List<SeatData>();
       
       
        if (objBook.blnGetSeatLayout(strCinemaId, strTransId, Convert.ToInt64(strSessId), false, "", "", true) == true)
        {
            
            Bigtree.VistaRemote.objArea objA;
            Bigtree.VistaRemote.objRow objR;
            Bigtree.VistaRemote.objSeat objS;
            Int16 intCtrArea, intCtrRow, intCtrSeats;
            colA = objBook.colA;
            bool blnShowAvailInArea;            
           
            for (int CtrArea = 1;  CtrArea <= colA.Count;  CtrArea ++)
            {
                objA = colA[CtrArea];

                for (int CtrRow = objA.colRows.Count; CtrRow >= 1; CtrRow += -1)
                {
                    blnShowAvailInArea = objA.blnHasCurrentOrder();
                    objR = objA.colRows[CtrRow];

                    for (intCtrSeats = colA.intMaxSeatId(); intCtrSeats >= colA.intMinSeatId(); intCtrSeats += -1)
                    {
                        objS = objR.colSeats.GetSeatById(intCtrSeats);

                        SeatData item = new SeatData { colData = objA, rowData = objR, seatData = objS };
                        seatArray.Add(item);
                        
                    }                    
                }
            }
        }

        var jsonData = new
        {
            Status = successMsg,
            msg = "Success",
            data = seatArray
        };

        WriteJson(jsonData);
    }


    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void  InitBooking(string strCinemaId)
    {
        Common objcommon = new Common();
        string strLicenceType = objcommon.GetLicenceType(strCinemaId);
        string strresponse, errormeg, statuscode;
        objBook.blnSetSettings("ConnectionString", ConfigurationManager.ConnectionStrings["databaseConnectionString"].ConnectionString);
        objBook.blnSetSettings("LicenseType", strLicenceType);

        if (objBook.blnInitBook(strCinemaId))
        {
            strresponse = objBook.strTransId;
            errormeg = "Success";
            statuscode = successMsg;
        }
        else
        {
            strresponse = (objBook.strException);
            errormeg = "fail";
            statuscode = failMsg;
        }
        var jsonData = new
        {
            Status = statuscode,
            msg = errormeg,
            data = strresponse
        };

        WriteJson(jsonData);
    }


    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void AddSeats(string CinemaId, string strTransId, string strSessId, string strType, string intQty)
    {
        Common objcommon = new Common();
        string strLicenceType = objcommon.GetLicenceType(strCinemaId);
        string errormeg, statuscode;
        object strresponse;
        objBook.blnSetSettings("ConnectionString", ConfigurationManager.ConnectionStrings["databaseConnectionString"].ConnectionString);
        objBook.blnSetSettings("LicenseType", strLicenceType);

        if (objBook.blnAddSeats(CinemaId, strTransId, Convert.ToInt64(strSessId), strType, Convert.ToInt16(intQty), true))
        {
            strresponse = objBook;
            errormeg = "Success";
            statuscode = successMsg;
        }
        else
        {
            if (objBook.intException == 3)
            {
                objBook.blnCancelTrans(strCinemaId, strTransId);
            }
                
            strresponse = (objBook.strException);
            errormeg = "fail";
            statuscode = failMsg;
        }
        var jsonData = new
        {
            Status = statuscode,
            msg = errormeg,
            data = strresponse
        };

        WriteJson(jsonData);
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void SetSeats(string strCinemaId, string strTransId, string lngSessionId, string strSelectedSeats)
    {
        Common objcommon = new Common();
        string strLicenceType = objcommon.GetLicenceType(strCinemaId);
        string errormeg, statuscode;
        object strresponse;
        objBook.blnSetSettings("ConnectionString", ConfigurationManager.ConnectionStrings["databaseConnectionString"].ConnectionString);
        objBook.blnSetSettings("LicenseType", strLicenceType);

        if (objBook.blnSetSeats(strCinemaId, strTransId, Convert.ToInt64(lngSessionId), strSelectedSeats))
        {
            strresponse = objBook;
            errormeg = "Success";
            statuscode = successMsg;
        }
        else
        {
            strresponse = (objBook.strException);
            errormeg = "fail";
            statuscode = failMsg;
        }
        var jsonData = new
        {
            Status = statuscode,
            msg = errormeg,
            data = strresponse
        };

        WriteJson(jsonData);
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void SetBookingFee(string strCinemaId, string strTransId, string curBookingFee, string intQty)
    {
        Common objcommon = new Common();
        string strLicenceType = objcommon.GetLicenceType(strCinemaId);
        string errormeg, statuscode;
        object strresponse;
        objBook.blnSetSettings("ConnectionString", ConfigurationManager.ConnectionStrings["databaseConnectionString"].ConnectionString);
        objBook.blnSetSettings("LicenseType", strLicenceType);

        if (objBook.blnSetBookingFee(strCinemaId, strTransId,Convert.ToDecimal(curBookingFee),Convert.ToInt16(intQty)))
        {
            strresponse = objBook;
            errormeg = "Success";
            statuscode = successMsg;
        }
        else
        {
            strresponse = (objBook.strException);
            errormeg = "fail";
            statuscode = failMsg;
        }
        var jsonData = new
        {
            Status = statuscode,
            msg = errormeg,
            data = strresponse
        };

        WriteJson(jsonData);
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void CommitBooking(string strCinemaId, string strTransId, string lngSessId, string Name,string MobileNo)
    {
        Common objcommon = new Common();
        string strLicenceType = objcommon.GetLicenceType(strCinemaId);
        string errormeg, statuscode;
        bool blnPaid = true;
        object strresponse;
        objBook.blnSetSettings("ConnectionString", ConfigurationManager.ConnectionStrings["databaseConnectionString"].ConnectionString);
        objBook.blnSetSettings("LicenseType", strLicenceType);
        //0000000004
        if (objBook.blnCommitBook(strCinemaId, strTransId, Convert.ToInt64(lngSessId), blnPaid, "1234123412341234", "0000000021", 9, 9, "123", Name, MobileNo, "TheConnplex", "pickup"))
        {
            strresponse = objBook;
            errormeg = "Success";
            statuscode = successMsg;
        }
        else
        {
            strresponse = (objBook.strException);
            errormeg = "fail";
            statuscode = failMsg;
        }
        var jsonData = new
        {
            Status = statuscode,
            msg = errormeg,
            data = strresponse
        };

        WriteJson(jsonData);
    }
    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void CommitBookingEx(string strCinemaId, string strTransId, string lngSessId, string Name, string MobileNo , string MultiPaymentDetails)
    {
        Common objcommon = new Common();
        string strLicenceType = objcommon.GetLicenceType(strCinemaId);
        string errormeg, statuscode;
        bool blnPaid = true;
        object strresponse;
        objBook.blnSetSettings("ConnectionString", ConfigurationManager.ConnectionStrings["databaseConnectionString"].ConnectionString);
        objBook.blnSetSettings("LicenseType", strLicenceType);
        //0000000004
        if (objBook.blnCommitBookEx(strCinemaId, strTransId, Convert.ToInt64(lngSessId),"1234123412341234", "0000000021", 9, 9, "123", Name, MobileNo, "TheConnplex", "pickup", MultiPaymentDetails))
        {
            strresponse = objBook;
            errormeg = "Success";
            statuscode = successMsg;
        }
        else
        {
            strresponse = (objBook.strException);
            errormeg = "fail";
            statuscode = failMsg;
        }
        var jsonData = new
        {
            Status = statuscode,
            msg = errormeg,
            data = strresponse
        };

        WriteJson(jsonData);
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void CancelTrans(string strCinemaId, string strTransId)
    {
        Common objcommon = new Common();
        string strLicenceType = objcommon.GetLicenceType(strCinemaId);
        string errormeg, statuscode;
        bool blnPaid = true;
        object strresponse;
        objBook.blnSetSettings("ConnectionString", ConfigurationManager.ConnectionStrings["databaseConnectionString"].ConnectionString);
        objBook.blnSetSettings("LicenseType", strLicenceType);

        if (objBook.blnCancelTrans(strCinemaId, strTransId))
        {
            strresponse = objBook;
            errormeg = "Success";
            statuscode = successMsg;
        }
        else
        {
            strresponse = (objBook.strException);
            errormeg = "fail";
            statuscode = failMsg;
        }
        var jsonData = new
        {
            Status = statuscode,
            msg = errormeg,
            data = strresponse
        };

        WriteJson(jsonData);
    }
    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void GetAllItems(string test)
    {
        Common objcommon = new Common();

        string strLicenceType = objcommon.GetLicenceType(strCinemaId);
        try
        {
            object objAllItems = objcommon.GetAllItems();

            var AllItems = new
            {
                Itemlist = objAllItems,

            };
            var jsonData = new
            {
                Status = successMsg,
                msg = "Success",
                data = AllItems
            };

            WriteJson(jsonData);

        }
        catch (Exception ex)
        {
            var jsonData = new
            {
                status = failMsg,
                ex.Message,
                ex.InnerException
            };
            WriteJson(jsonData);
        }
    }
    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void Get_CinemawiseItems(string strCinemaId)
    {
        Common objcommon = new Common();

        string strLicenceType = objcommon.GetLicenceType(strCinemaId);
        try
        {
            object objAllItems = objcommon.GetCinemawiseItems(strCinemaId);

            var AllItems = new
            {
                Itemlist = objAllItems,

            };
            var jsonData = new
            {
                Status = successMsg,
                msg = "Success",
                data = AllItems
            };

            WriteJson(jsonData);

        }
        catch (Exception ex)
        {
            var jsonData = new
            {
                status = failMsg,
                ex.Message,
                ex.InnerException
            };
            WriteJson(jsonData);
        }
    }
    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void UpdateCinemawebservicesURL(string strCinemaId, string strWebServiceURL)
    {
        Common objcommon = new Common();
        object strstatus = objcommon.UpdateCinemadetail(strCinemaId, strWebServiceURL);
        string errormeg, statuscode;
        bool blnPaid = true;
        object strresponse;

       // objBook.blnSetSettings("ConnectionString", ConfigurationManager.ConnectionStrings["databaseConnectionString"].ConnectionString);

        if (strstatus !=null)
        {
            strresponse = strstatus;
            errormeg = "Success";
            statuscode = successMsg;
        }
        else
        {
            strresponse = (strstatus);
            errormeg = "fail";
            statuscode = failMsg;
        }
        var jsonData = new
        {
            Status = statuscode,
            msg = errormeg,
            data = strresponse
        };

        WriteJson(jsonData);
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void DatabaseSync(string strCinemaId)
    {
        Common objcommon = new Common();
        string strLicenceType = objcommon.GetLicenceType(strCinemaId);
        string strresponse, errormeg, statuscode;
        objBook.blnSetSettings("ConnectionString", ConfigurationManager.ConnectionStrings["databaseConnectionString"].ConnectionString);
        objBook.blnSetSettings("LicenseType", strLicenceType);
       
        string[,] arrOptions = new string[,]
            {
                { "strSalesChannel", "WWW" },
                { "strStoredProcedure", "spUpdateMyTables" },
                { "blnOpenSessionsOnly", "True" }
        };

        bool result = objBook.blnSyncData(strCinemaId, arrOptions);       

       // objBook.blnSyncData(strCinemaId,"");

        if (result)
        {
            strresponse = "";
            errormeg = "Success";
            statuscode = successMsg;
        }
        else
        {
            strresponse = (objBook.strException);
            errormeg = "fail";
            statuscode = failMsg;
        }
        var jsonData = new
        {
            Status = statuscode,
            msg = errormeg,
            data = strresponse
        };

        WriteJson(jsonData);
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void RefundTrans(string strCinemaId, string lngBookingId, string strCardNumber, string strCustomerName)
    {
        Common objcommon = new Common();
        string strLicenceType = objcommon.GetLicenceType(strCinemaId);
        string errormeg, statuscode;
        bool blnPaid = true;
        object strresponse;
        objBook.blnSetSettings("ConnectionString", ConfigurationManager.ConnectionStrings["databaseConnectionString"].ConnectionString);
        objBook.blnSetSettings("LicenseType", strLicenceType);

        if (objBook.blnRefundTrans(strCinemaId, Convert.ToInt64(lngBookingId), strCardNumber, strCustomerName))
        {
            strresponse = objBook;
            errormeg = "Success";
            statuscode = successMsg;
        }
        else
        {
            strresponse = (objBook.strException);
            errormeg = "fail";
            statuscode = failMsg;
        }
        var jsonData = new
        {
            Status = statuscode,
            msg = errormeg,
            data = strresponse
        };

        WriteJson(jsonData);
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void AddMultiConcessions(string strCinemaId, string strTransId, string strCstrOrderXmlardNumber)
    {
        Common objcommon = new Common();
        string strLicenceType = objcommon.GetLicenceType(strCinemaId);
        string errormeg, statuscode;
        bool blnPaid = true;
        object strresponse;
        objBook.blnSetSettings("ConnectionString", ConfigurationManager.ConnectionStrings["databaseConnectionString"].ConnectionString);
        objBook.blnSetSettings("LicenseType", strLicenceType);

        if (objBook.blnAddMultiConcessions(strCinemaId, strTransId, strCstrOrderXmlardNumber))
        {
            strresponse = objBook;
            errormeg = "Success";
            statuscode = successMsg;
        }
        else
        {
            strresponse = (objBook.strException);
            errormeg = "fail";
            statuscode = failMsg;
        }
        var jsonData = new
        {
            Status = statuscode,
            msg = errormeg,
            data = strresponse
        };

        WriteJson(jsonData);
    }

    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void AddMultiConcessionsNew(string strCinemaId, string strTransId, string strItemsOrder)
    {
        Common objcommon = new Common();
        string strLicenceType = objcommon.GetLicenceType(strCinemaId);
        string errormeg, statuscode;
        bool blnPaid = true;
        object strresponse;
        objBook.blnSetSettings("ConnectionString", ConfigurationManager.ConnectionStrings["databaseConnectionString"].ConnectionString);
        objBook.blnSetSettings("LicenseType", strLicenceType);

        if (objBook.blnAddMultiConcessions(strCinemaId, strTransId, strItemsOrder))
        {
            strresponse = objBook;
            errormeg = "Success";
            statuscode = successMsg;
        }
        else
        {
            strresponse = (objBook.strException);
            errormeg = "fail";
            statuscode = failMsg;
        }
        var jsonData = new
        {
            Status = statuscode,
            msg = objBook.strException,
            data = strresponse
        };

        WriteJson(jsonData);
    }


    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void Session_AreaCount()
    {
        Common objcommon = new Common();

        //string strLicenceType = objcommon.GetLicenceType(strCinemaId);
        try
        {
            object objAllItems_Prices = objcommon.GetSession_AreaCount();

            var AllItemsPrices = new
            {
                ItemPrice = objAllItems_Prices,
            };
            var jsonData = new
            {
                Status = successMsg,
                msg = "Success",
                data = AllItemsPrices
            };

            WriteJson(jsonData);

        }
        catch (Exception ex)
        {
            var jsonData = new
            {
                status = failMsg,
                ex.Message,
                ex.InnerException
            };
            WriteJson(jsonData);
        }
    }
    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void UpdateCinemaLicence(string strCinemaId, string Licencecode)
    {
        Common objcommon = new Common();
        object strstatus = objcommon.UpdateCinemaLicence(strCinemaId, Licencecode);
        string errormeg, statuscode;
        bool blnPaid = true;
        object strresponse;

        if (strstatus != null)
        {
            strresponse = strstatus;
            errormeg = "Success";
            statuscode = successMsg;
        }
        else
        {
            strresponse = (strstatus);
            errormeg = "fail";
            statuscode = failMsg;
        }
        var jsonData = new
        {
            Status = statuscode,
            msg = errormeg,
            data = strresponse
        };

        WriteJson(jsonData);
    }
    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void AddCinema(string strCinemaId, string strCinemaName, string strWebServiceURL, string strLicType, string strLicCode)
    {
        Common objcommon = new Common();
        object strstatus = objcommon.AddCinemaINVista(strCinemaId, strCinemaName, strWebServiceURL,"","","", strLicType,"", strLicCode);
        string errormeg, statuscode;
        bool blnPaid = true;
        

        if (strstatus != null)
        {
          
            errormeg = "Success";
            statuscode = successMsg;
        }
        else
        {
            
            errormeg = "fail";
            statuscode = failMsg;
        }
        var jsonData = new
        {
            Status = statuscode,
            msg = errormeg
            //data = strresponse
        };

        WriteJson(jsonData);
    }
    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void GetAllcinemaDetails()
    {

        Common objcommon = new Common();

        try
        {
            object objAllCinemadetails = objcommon.GetcinemaDetails();

            var AllCinemadetails = new
            {
                ItemCinemaDetails = objAllCinemadetails,
            };
            var jsonData = new
            {
                Status = successMsg,
                msg = "Success",
                data = AllCinemadetails
            };

            WriteJson(jsonData);

        }
        catch (Exception ex)
        {
            var jsonData = new
            {
                status = failMsg,
                ex.Message,
                ex.InnerException
            };
            WriteJson(jsonData);
        }
    }
    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void BookingVerify(string strCinemaId, string strKey, string lngBookingId, string lngSessionId, string strTypeCode, string intQty, string blnPaid) 
    {
        Common objcommon = new Common();
        string strLicenceType = objcommon.GetLicenceType(strCinemaId);
        string errormeg, statuscode;
        bool blPaid = true;
        object strresponse;
        objBook.blnSetSettings("ConnectionString", ConfigurationManager.ConnectionStrings["databaseConnectionString"].ConnectionString);
        objBook.blnSetSettings("LicenseType", strLicenceType);

        if (objBook.blnBookingVerify(strCinemaId, strKey, Convert.ToInt64(lngBookingId), Convert.ToInt64(lngSessionId), strTypeCode, (short)Convert.ToInt16(intQty), blPaid))
        {
            strresponse = objBook;
            errormeg = "Success";
            statuscode = successMsg;
        }
        else
        {
            strresponse = (objBook.strException);
            errormeg = "fail";
            statuscode = failMsg;
        }
        var jsonData = new
        {
            Status = statuscode,
            msg = errormeg,
            data = strresponse
        };

        WriteJson(jsonData);

    }

    // Needs Bigtree.VistaRemote.dll 23.10.18.3 or later (blnAddSeatsEx / blnUpdateOrder).
    // Same as AddSeats, but Vista also returns strOrderData: the ticket line Ids that
    // UpdateOrder needs to change ticket prices (coupon discounts).
    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void AddSeatsEx(string CinemaId, string strTransId, string strSessId, string strType, string intQty)
    {
        Common objcommon = new Common();
        string strLicenceType = objcommon.GetLicenceType(CinemaId);
        string errormeg, statuscode;
        object strresponse;
        objBook.blnSetSettings("ConnectionString", ConfigurationManager.ConnectionStrings["databaseConnectionString"].ConnectionString);
        objBook.blnSetSettings("LicenseType", strLicenceType);

        string strOrderXml =
            "<Order><Tickets><Ticket>" +
            "<TicketTypeCode>" + System.Security.SecurityElement.Escape(strType ?? "") + "</TicketTypeCode>" +
            "<Quantity>" + Convert.ToInt16(intQty) + "</Quantity>" +
            "<Price>-1</Price>" +
            "</Ticket></Tickets></Order>";

        if (objBook.blnAddSeatsEx(CinemaId, strTransId, Convert.ToInt64(strSessId), strOrderXml, true, ""))
        {
            strresponse = objBook;
            errormeg = "Success";
            statuscode = successMsg;
        }
        else
        {
            if (objBook.intException == 3)
            {
                objBook.blnCancelTrans(CinemaId, strTransId);
            }

            strresponse = new { intException = objBook.intException, strException = objBook.strException };
            errormeg = "fail";
            statuscode = failMsg;
        }
        var jsonData = new
        {
            Status = statuscode,
            msg = errormeg,
            data = strresponse
        };

        WriteJson(jsonData);
    }

    // Changes ticket prices on an open transaction (after AddSeatsEx).
    // strTicketPrices: "Id:PriceEach|Id:PriceEach", Ids from strOrderData, PriceEach in paise
    // including tax. Passed in this form rather than XML because ASP.NET request validation
    // rejects '<' in query strings.
    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void UpdateOrder(string strCinemaId, string strTransId, string strTicketPrices)
    {
        Common objcommon = new Common();
        string strLicenceType = objcommon.GetLicenceType(strCinemaId);
        string errormeg, statuscode;
        object strresponse;

        StringBuilder sbTickets = new StringBuilder();
        string strParseError = null;
        foreach (string strLine in (strTicketPrices ?? "").Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries))
        {
            string[] arrParts = strLine.Split(':');
            long lngId, lngPriceEach;
            if (arrParts.Length != 2 || !long.TryParse(arrParts[0].Trim(), out lngId) || !long.TryParse(arrParts[1].Trim(), out lngPriceEach) || lngPriceEach < 0)
            {
                strParseError = "Invalid strTicketPrices entry: " + strLine;
                break;
            }
            sbTickets.Append("<Ticket><Id>" + lngId + "</Id><PriceEach>" + lngPriceEach + "</PriceEach></Ticket>");
        }
        if (strParseError == null && sbTickets.Length == 0)
        {
            strParseError = "strTicketPrices is empty";
        }

        if (strParseError != null)
        {
            var errorJson = new
            {
                Status = failMsg,
                msg = "fail",
                data = new { intException = -1, strException = strParseError }
            };
            WriteJson(errorJson);
            return;
        }

        objBook.blnSetSettings("ConnectionString", ConfigurationManager.ConnectionStrings["databaseConnectionString"].ConnectionString);
        objBook.blnSetSettings("LicenseType", strLicenceType);

        string strOrderXml = "<OrderData><Tickets>" + sbTickets.ToString() + "</Tickets></OrderData>";

        if (objBook.blnUpdateOrder(strCinemaId, strTransId, strOrderXml))
        {
            errormeg = "Success";
            statuscode = successMsg;
        }
        else
        {
            errormeg = "fail";
            statuscode = failMsg;
        }
        strresponse = new
        {
            intException = objBook.intException,
            strException = objBook.strException,
            curTotal = objBook.curTotal,
            curTicketsTotal = objBook.curTicketsTotal,
            strOrderXml = strOrderXml
        };
        var jsonData = new
        {
            Status = statuscode,
            msg = errormeg,
            data = strresponse
        };

        WriteJson(jsonData);
    }

    // Extends Vista's temporary seat hold for a transaction (payment-page heartbeat).
    [WebMethod(EnableSession = true)]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public void ContinueTrans(string strCinemaId, string strTransId)
    {
        Common objcommon = new Common();
        string strLicenceType = objcommon.GetLicenceType(strCinemaId);
        string errormeg, statuscode;
        objBook.blnSetSettings("ConnectionString", ConfigurationManager.ConnectionStrings["databaseConnectionString"].ConnectionString);
        objBook.blnSetSettings("LicenseType", strLicenceType);

        if (objBook.blnContinueTrans(strCinemaId, strTransId))
        {
            errormeg = "Success";
            statuscode = successMsg;
        }
        else
        {
            errormeg = "fail";
            statuscode = failMsg;
        }
        var jsonData = new
        {
            Status = statuscode,
            msg = errormeg,
            data = new { intException = objBook.intException, strException = objBook.strException }
        };

        WriteJson(jsonData);
    }

}
