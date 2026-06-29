using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for Common
/// </summary>
public class Common
{
    SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["databaseConnectionString"].ConnectionString);
    public Common()
    {
        //
        // TODO: Add constructor logic here

        //
    }
    public object GetAllFilms()
    {
        conn.Open();
        SqlCommand cmd = new SqlCommand("select * from SYN_tblFilm", conn);
        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        da.Fill(dt);
        int result = cmd.ExecuteNonQuery();

        List<Dictionary<string, object>> FilmList = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            FilmList.Add(row);
        }
        conn.Close();

        return FilmList;
    }
    public object GetCinemawiseFilms(string strCinemaId)
    {
        conn.Open();
        SqlCommand cmd = new SqlCommand("Select * from SYN_tblSession where Film_strCode in (SELECT DISTINCT S.Film_strCode FROM SYN_tblSession AS s) and Film_strCode like '%" + strCinemaId + "%'", conn);
        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        da.Fill(dt);
        int result = cmd.ExecuteNonQuery();

        List<Dictionary<string, object>> FilmList = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            FilmList.Add(row);
        }
        conn.Close();

        return FilmList;
    }
    public object GetAllSession()
    {
        conn.Open();
        SqlCommand cmd = new SqlCommand("Select * from SYN_tblSession", conn);
        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        da.Fill(dt);
        int result = cmd.ExecuteNonQuery();

        List<Dictionary<string, object>> SessionList = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            SessionList.Add(row);
        }
        conn.Close();
        return SessionList;
    }
    public object GetCinemawiseSession(string strCinemaId)
    {
        conn.Open();
        SqlCommand cmd = new SqlCommand("Select * from SYN_tblSession where Cinema_strID ='"+strCinemaId +"'", conn);
        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        da.Fill(dt);
        int result = cmd.ExecuteNonQuery();

        List<Dictionary<string, object>> SessionList = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            SessionList.Add(row);
        }
        conn.Close();
        return SessionList;
    }
    public object GetAllItems()
    {
        conn.Open();
        SqlCommand cmd = new SqlCommand("Select * from SYN_tblItems", conn);
        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        da.Fill(dt);
        int result = cmd.ExecuteNonQuery();

        List<Dictionary<string, object>> ItemsList = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            ItemsList.Add(row);
        }
        conn.Close();
        return ItemsList;
    }
    public object GetCinemawiseItems(string strCinemaId)
    {
        conn.Open();
        SqlCommand cmd = new SqlCommand("Select * from SYN_tblItems  where Cinema_strID ='"+strCinemaId +"'", conn);
        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        da.Fill(dt);
        int result = cmd.ExecuteNonQuery();

        List<Dictionary<string, object>> ItemsList = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            ItemsList.Add(row);
        }
        conn.Close();
        return ItemsList;
    }
    public object GetAllCinema()
    {
        conn.Open();
        SqlCommand cmd = new SqlCommand("Select * from tblCinema", conn);
        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        da.Fill(dt);
        int result = cmd.ExecuteNonQuery();

        List<Dictionary<string, object>> CinemaList = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            CinemaList.Add(row);
        }
        conn.Close();
        return CinemaList;
    }
    public object GetCinemawisePrice(string strCinemaId)
    {
        conn.Open();
        SqlCommand cmd = new SqlCommand("Select * from SYN_tblPrices where Cinema_strID ='" + strCinemaId + "'", conn);
        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        da.Fill(dt);
        int result = cmd.ExecuteNonQuery();

        List<Dictionary<string, object>> PricesList = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            PricesList.Add(row);
        }
        conn.Close();
        return PricesList;
    }
    public object GetCinemawisePricePackage(string strCinemaId)
    {
        conn.Open();
        SqlCommand cmd = new SqlCommand("Select * from SYN_tblPrices_Packages where Cinema_strID ='" + strCinemaId + "'", conn);
        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        da.Fill(dt);
        int result = cmd.ExecuteNonQuery();

        List<Dictionary<string, object>> PricesList = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            PricesList.Add(row);
        }
        conn.Close();
        return PricesList;
    }
    public string GetLicenceType(string strCinemaId)
    {
        conn.Open();
        SqlCommand cmd = new SqlCommand("Select License_strType from tblLicenses", conn);
        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        da.Fill(dt);
        int result = cmd.ExecuteNonQuery();

        string GetLicenceTypevalue = dt.Rows[0]["License_strType"].ToString();
        conn.Close();
        return GetLicenceTypevalue;
    }

    public object GetAllPrices()
    {
        conn.Open();
        SqlCommand cmd = new SqlCommand("Select * from SYN_tblPrices", conn);
        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        da.Fill(dt);
        int result = cmd.ExecuteNonQuery();

        List<Dictionary<string, object>> PricesList = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            PricesList.Add(row);
        }
        conn.Close();
        return PricesList;
    }
    public object GetAllitemPrices()
    {
        conn.Open();
        SqlCommand cmd = new SqlCommand("Select * from SYN_tblItem_Prices", conn);
        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        da.Fill(dt);
        int result = cmd.ExecuteNonQuery();

        List<Dictionary<string, object>> PricesList = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            PricesList.Add(row);
        }
        conn.Close();
        return PricesList;
    }

    public object GetAllPrices_Packages()
    {
        conn.Open();
        SqlCommand cmd = new SqlCommand("Select * from SYN_tblPrices_Packages", conn);
        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        da.Fill(dt);
        int result = cmd.ExecuteNonQuery();

        List<Dictionary<string, object>> Prices_PackagesList = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            Prices_PackagesList.Add(row);
        }
        conn.Close();
        return Prices_PackagesList;
    }
    public object SignUpMember(string Name, string DOB, string MobileNo, string Password, string EmailId, string AgencyName, string ClientName)
    {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = conn;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "InsertMemberSignup";
                cmd.CommandTimeout = 0;
                cmd.Parameters.AddWithValue("@Name", Name);
                cmd.Parameters.AddWithValue("@DOB", DOB);
                cmd.Parameters.AddWithValue("@MobileNo", MobileNo);
                cmd.Parameters.AddWithValue("@Password", Password);
                cmd.Parameters.AddWithValue("@EmailId", EmailId);
                cmd.Parameters.AddWithValue("@AgencyName", AgencyName);
                cmd.Parameters.AddWithValue("@ClientName", ClientName);                
                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                } 
               
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                conn.Close();
            }     

            return dt;
    }
    public object AddCinemaINVista(string strCinemaId, string strCinemaName, string strWebServiceURL, string strWebServiceLogin, string strWebServicePWD, string strWebServiceDomain, string strLicType, string strPayType, string strLicCode)
    {
        DataTable dt = new DataTable();
        using (SqlCommand cmd = new SqlCommand())
        {
            cmd.Connection = conn;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "sp_addCinemas";
            cmd.CommandTimeout = 0;
            cmd.Parameters.AddWithValue("@strCinemaId", strCinemaId);
            cmd.Parameters.AddWithValue("@strCinemaName", strCinemaName);
            cmd.Parameters.AddWithValue("@strWebServiceURL", strWebServiceURL);
            cmd.Parameters.AddWithValue("@strWebServiceLogin", strWebServiceLogin);
            cmd.Parameters.AddWithValue("@strWebServicePWD", strWebServicePWD);
            cmd.Parameters.AddWithValue("@strWebServiceDomain", strWebServiceDomain);
            cmd.Parameters.AddWithValue("@strLicType", strLicType);
            cmd.Parameters.AddWithValue("@strPayType", strPayType);
            cmd.Parameters.AddWithValue("@strLicCode", strLicCode);
            if (conn.State != ConnectionState.Open)
            {
                conn.Open();
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            conn.Close();
        }

        return dt;
    }
    public object UpdateCinemadetail(string strCinemaId, string strWebServiceURL)
    {
        conn.Open();
        DataTable dt = new DataTable();
        SqlCommand cmd = new SqlCommand("Update tblCinema set Cinema_strWebServiceURL='" + strWebServiceURL + "' where Cinema_strID='" + strCinemaId + "'", conn);
        cmd.ExecuteNonQuery();

      
        SqlCommand cmd1 = new SqlCommand("Select * from tblCinema where Cinema_strID='" + strCinemaId + "'", conn);
        DataTable dt1 = new DataTable();
        SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
        da1.Fill(dt1);
        int result = cmd1.ExecuteNonQuery();

        List<Dictionary<string, object>> CinemaList = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr1 in dt1.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt1.Columns)
            {
                row.Add(col.ColumnName, dr1[col]);
            }
            CinemaList.Add(row);
        }
        conn.Close();
        return CinemaList;
    }
    public object GetSession_AreaCount()
    {
        conn.Open();
        SqlCommand cmd = new SqlCommand("Select * from SYN_tblSession_AreaCount", conn);
        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        da.Fill(dt);
        int result = cmd.ExecuteNonQuery();

        List<Dictionary<string, object>> Prices_PackagesList = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            Prices_PackagesList.Add(row);
        }
        conn.Close();
        return Prices_PackagesList;
    }
    public string UpdateCinemaLicence(string strCinemaId, string Licencecode)
    {
        conn.Open();
        DataTable dt = new DataTable();
        SqlCommand cmd = new SqlCommand("Update tblLicenses set License_strCode='" + Licencecode + "' where Cinema_strID='" + strCinemaId + "'", conn);
        cmd.ExecuteNonQuery();

        conn.Close();
        return Licencecode;
    }

    public object GetcinemaDetails()
    {
        conn.Open();
        SqlCommand cmd = new SqlCommand("Select C.Cinema_strName,C.Cinema_strID,L.License_strCode From tblCinema C INNER JOIN tblLicenses L ON C.Cinema_strID= L.Cinema_strID", conn);
        DataTable dt = new DataTable();
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        da.Fill(dt);
        int result = cmd.ExecuteNonQuery();

        List<Dictionary<string, object>> Cinemadetails = new List<Dictionary<string, object>>();
        Dictionary<string, object> row;
        foreach (DataRow dr in dt.Rows)
        {
            row = new Dictionary<string, object>();
            foreach (DataColumn col in dt.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            Cinemadetails.Add(row);
        }
        conn.Close();
        return Cinemadetails;
    }
}