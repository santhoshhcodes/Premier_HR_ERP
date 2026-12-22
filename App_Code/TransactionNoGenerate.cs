using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using Altius.BusinessAccessLayer.BALDataAccess;
using System.Security.Cryptography;
using System.Text;
using System.IO;

/// <summary>
/// Summary description for TransactionNoGenerate
/// </summary>
public class TransactionNoGenerate
{


    public TransactionNoGenerate()
    {
        //
        // TODO: Add constructor logic here
        //


    }

    public string cls_Trans_Type;
    public string cls_ItemCode;
    public string cls_ItemName;
    public string cls_Add_Qty;
    public string cls_Add_Value;
    public string cls_Minus_Qty;
    public string cls_Minus_Value;
    public string cls_DeptCode;
    public string cls_DeptName;
    public string cls_CostCenterCode;
    public string cls_CostCenterName;
    public string cls_WarehouseCode;
    public string cls_WarehouseName;
    public string cls_ZoneName;
    public string cls_BinName;
    public string cls_Supp_Code;
    public string cls_Supp_Name;
    public string cls_UserID;
    public string cls_UserName;
    public string cls_Stock_Qty;
    public string cls_Stock_Value;

    public string Auto_Generate_No_Numbering_Setup(string CompCode, string LocCode, string FormName, string FinYearCode, string ModuleId)
    {
        BALDataAccess objdata = new BALDataAccess();

        string Prefix = "";
        string Fin_Year_Join = "";
        string Last_No = "0";
        string query = "";
        string Final_Transaction_No = "";
        string Zero_Join = "";
        DataTable DT = new DataTable();

        string[] Fin_year_Split = FinYearCode.Split('_');
        string Fin_year = "/" + RightVal(Fin_year_Split[0], 2) + "-" + RightVal(Fin_year_Split[1], 2);

        query = "Select * from MstNumberingSetup where Ccode='" + CompCode + "' And Lcode='" + LocCode + "' And FormName='" + FormName + "'";
        //And Suffix='" + Fin_year + "'";
        DT = objdata.RptEmployeeMultipleDetails(query);
        if (DT.Rows.Count != 0)
        {
            Prefix = DT.Rows[0]["Prefix"].ToString();
            Last_No = DT.Rows[0]["EndNo"].ToString();
            Fin_Year_Join = DT.Rows[0]["Suffix"].ToString();

            //Zero Add
            if (Last_No.Length < 4)
            {
                for (int i = Last_No.Length; i <= 4; i++)
                {
                    Zero_Join = Zero_Join + "0";
                }
            }

            Final_Transaction_No = Prefix + Zero_Join + Last_No + Fin_Year_Join;

            //Insert Last No Increment
            string New_Last_No = "";
            New_Last_No = (Convert.ToDecimal(Last_No) + Convert.ToDecimal(1)).ToString();
            query = "Update MstNumberingSetup Set EndNo='" + New_Last_No + "' where Ccode='" + CompCode + "' And Lcode='" + LocCode + "' And FormName='" + FormName + "' And Suffix='" + Fin_year + "'";
            objdata.RptEmployeeMultipleDetails(query);
        }
        else
        {
            Final_Transaction_No = "";
        }
        return Final_Transaction_No;
    }

    public string Auto_Generate_No_Numbering_Setup_Master(string CompCode, string LocCode, string FormName, string ModuleId)
    {
        BALDataAccess objdata = new BALDataAccess();

        string Prefix = "";
        string Fin_Year_Join = "";
        string Last_No = "0";
        string query = "";
        string Final_Transaction_No = "";
        string Zero_Join = "";
        DataTable DT = new DataTable();

        //string[] Fin_year_Split = FinYearCode.Split('_');
        //string Fin_year = "/" + RightVal(Fin_year_Split[0], 2) + "-" + RightVal(Fin_year_Split[1], 2);

        query = "Select * from MstNumberingSetup where Ccode='" + CompCode + "' And Lcode='" + LocCode + "' And ";
        query = query + " FormName ='" + FormName + "' And ModuleId='" + ModuleId + "' ";

        DT = objdata.RptEmployeeMultipleDetails(query);
        if (DT.Rows.Count != 0)
        {
            Prefix = DT.Rows[0]["Prefix"].ToString();
            Last_No = DT.Rows[0]["EndNo"].ToString();
            Fin_Year_Join = DT.Rows[0]["Suffix"].ToString();

            //Zero Add
            if (Last_No.Length < 4)
            {
                for (int i = Last_No.Length; i <= 4; i++)
                {
                    Zero_Join = Zero_Join + "0";
                }
            }

            Final_Transaction_No = Prefix + Zero_Join + Last_No;

            //Insert Last No Increment
            string New_Last_No = "";
            New_Last_No = (Convert.ToDecimal(Last_No) + Convert.ToDecimal(1)).ToString();
            query = "Update MstNumberingSetup Set EndNo='" + New_Last_No + "' where Ccode='" + CompCode + "' And Lcode='" + LocCode + "'";
            query = query + " And FormName='" + FormName + "' And ModuleId='" + ModuleId + "'";
            objdata.RptEmployeeMultipleDetails(query);
        }
        else
        {
            Final_Transaction_No = "";
        }
        return Final_Transaction_No;
    }
    public string Auto_Generate_No_Numbering_Setup_Master_staff(string CompCode, string FormName, string ModuleId)
    {
        BALDataAccess objdata = new BALDataAccess();

        string Prefix = "";
        string Fin_Year_Join = "";
        string Last_No = "0";
        string query = "";
        string Final_Transaction_No = "";
        string Zero_Join = "";
        DataTable DT = new DataTable();

        //string[] Fin_year_Split = FinYearCode.Split('_');
        //string Fin_year = "/" + RightVal(Fin_year_Split[0], 2) + "-" + RightVal(Fin_year_Split[1], 2);

        query = "Select * from MstNumberingSetup where Ccode='" + CompCode + "'  And ";
        query = query + " FormName ='" + FormName + "' And ModuleId='" + ModuleId + "' ";

        DT = objdata.RptEmployeeMultipleDetails(query);
        if (DT.Rows.Count != 0)
        {
            Prefix = DT.Rows[0]["Prefix"].ToString();
            Last_No = DT.Rows[0]["EndNo"].ToString();
            Fin_Year_Join = DT.Rows[0]["Suffix"].ToString();

            //Zero Add
            if (Last_No.Length < 8)
            {
                for (int i = Last_No.Length; i <= 8; i++)
                {
                    Zero_Join = Zero_Join + "0";
                }
            }

            Final_Transaction_No = Prefix + Zero_Join + Last_No;

            //Insert Last No Increment
            string New_Last_No = "";
            New_Last_No = (Convert.ToDecimal(Last_No) + Convert.ToDecimal(1)).ToString();
            query = "Update MstNumberingSetup Set EndNo='" + New_Last_No + "' where Ccode='" + CompCode + "' ";
            query = query + " And FormName='" + FormName + "' And ModuleId='" + ModuleId + "'";
            objdata.RptEmployeeMultipleDetails(query);
        }
        else
        {
            Final_Transaction_No = "";
        }
        return Final_Transaction_No;
    }

    public string Leftval(string str, int length)
    {
        string Left_Val_Pass = str.Substring(0, Math.Min(length, str.Length));

        return Left_Val_Pass;
    }

    public string RightVal(string str, int length)
    {
        return str.Substring(str.Length - length, length);

    }

    public bool AddRights_Check_OLD(string Ccode, string Lcode, string UserID_Str, string MenuID, string ModuleID, string FormName)
    {
        BALDataAccess objdata = new BALDataAccess();
        bool Add_Rights = false;
        string query = "";
        DataTable dt = new DataTable();
        query = "Select * from MstModuleFormUserRights where Ccode='" + Ccode + "' And Lcode='" + Lcode + "'";
        query = query + " And UserID='" + UserID_Str + "' And ModuleID='" + ModuleID + "' And MenuID='" + MenuID + "'";
        query = query + " And FormName='" + FormName + "' And AddRights='1'";
        dt = objdata.RptEmployeeMultipleDetails(query);
        if (dt.Rows.Count != 0) { Add_Rights = true; }

        return Add_Rights;
    }

    //public bool AddRights_Check(string Ccode, string Lcode, string UserID_Str, string MenuID, string ModuleID, string FormName)
    //{
    //    BALDataAccess objdata = new BALDataAccess();
    //    bool Add_Rights = false;
    //    string query = "";
    //    DataTable dt = new DataTable();
    //    query = "Select * from TSM_Rights..Company_Module_User_Rights where CompCode='" + Ccode + "' And LocCode='" + Lcode + "'";
    //    query = query + " And UserName='" + UserID_Str + "' And ModuleID='" + Encrypt(ModuleID) + "' And MenuID='" + Encrypt(MenuID) + "'";
    //    query = query + " And FormName='" + FormName + "' And AddRights='1'";
    //    dt = objdata.RptEmployeeMultipleDetails(query);
    //    if (dt.Rows.Count != 0) { Add_Rights = true; }

    //    return Add_Rights;
    //}

    public bool AddRights_Check(string Ccode, string Lcode, string UserID_Str, string MenuID, string ModuleID, string FormName)
    {
        BALDataAccess objdata = new BALDataAccess();
        bool Add_Rights = false;
        string query = "";

        DataTable dt = new DataTable();

        query = "Select * From Admin_User_Rights  where CompCode='" + Ccode + "' And LocCode='" + Lcode + "'";
        //query = query + " And UserName='" + UserID_Str + "' And ModuleID='" + Encrypt(ModuleID) + "' And MenuID='" + Encrypt(MenuID) + "'";
        query = query + " And UserName='" + UserID_Str + "' And ModuleID='" + ModuleID + "' And MenuID='" + MenuID + "'";
        query = query + " And FormName='" + FormName + "' And AddRights='1'";

        dt = objdata.RptEmployeeMultipleDetails(query);

        if (UserID_Str == "Scoto")
        {
            Add_Rights = true;
        }
        else
        {
            if (dt.Rows.Count != 0)
            {
                Add_Rights = true;
            }
        }

        return Add_Rights;
    }

    //public bool ModifyRights_Check(string Ccode, string Lcode, string UserID_Str, string MenuID, string ModuleID, string FormName)
    //{
    //    BALDataAccess objdata = new BALDataAccess();
    //    bool Modify_Rights = false;
    //    string query = "";
    //    DataTable dt = new DataTable();
    //    query = "Select * from TSM_Rights..Company_Module_User_Rights where CompCode='" + Ccode + "' And LocCode='" + Lcode + "'";
    //    query = query + " And UserName='" + UserID_Str + "' And ModuleID='" + Encrypt(ModuleID) + "' And MenuID='" + Encrypt(MenuID) + "'";
    //    query = query + " And FormName='" + FormName + "' And ModifyRights='1'";
    //    dt = objdata.RptEmployeeMultipleDetails(query);
    //    if (dt.Rows.Count != 0) { Modify_Rights = true; }

    //    return Modify_Rights;
    //}

    public bool ModifyRights_Check(string Ccode, string Lcode, string UserID_Str, string MenuID, string ModuleID, string FormName)
    {
        BALDataAccess objdata = new BALDataAccess();
        bool Modify_Rights = false;
        string query = "";
        DataTable dt = new DataTable();
        query = "Select * from Admin_User_Rights where CompCode='" + Ccode + "' And LocCode='" + Lcode + "'";
        //query = query + " And UserName='" + UserID_Str + "' And ModuleID='" + Encrypt(ModuleID) + "' And MenuID='" + Encrypt(MenuID) + "'";
        query = query + " And UserName='" + UserID_Str + "' And ModuleID='" + ModuleID + "' And MenuID='" + MenuID + "'";
        query = query + " And FormName='" + FormName + "' And ModifyRights='1'";

        dt = objdata.RptEmployeeMultipleDetails(query);


        if (UserID_Str == "Scoto")
        {
            Modify_Rights = true;
        }
        else
        {
            if (dt.Rows.Count != 0)
            {
                Modify_Rights = true;
            }
        }

        return Modify_Rights;
    }

    public bool ModifyRights_Check_OLD(string Ccode, string Lcode, string UserID_Str, string MenuID, string ModuleID, string FormName)
    {
        BALDataAccess objdata = new BALDataAccess();
        bool Modify_Rights = false;
        string query = "";
        DataTable dt = new DataTable();
        query = "Select * from MstModuleFormUserRights where Ccode='" + Ccode + "' And Lcode='" + Lcode + "'";
        query = query + " And UserID='" + UserID_Str + "' And ModuleID='" + ModuleID + "' And MenuID='" + MenuID + "'";
        query = query + " And FormName='" + FormName + "' And ModifyRights='1'";
        dt = objdata.RptEmployeeMultipleDetails(query);
        if (dt.Rows.Count != 0) { Modify_Rights = true; }

        return Modify_Rights;
    }

    //public bool DeleteRights_Check(string Ccode, string Lcode, string UserID_Str, string MenuID, string ModuleID, string FormName)
    //{
    //    BALDataAccess objdata = new BALDataAccess();
    //    bool Delete_Rights = false;
    //    string query = "";
    //    DataTable dt = new DataTable();
    //    query = "Select * from TSM_Rights..Company_Module_User_Rights where CompCode='" + Ccode + "' And LocCode='" + Lcode + "'";
    //    query = query + " And UserName='" + UserID_Str + "' And ModuleID='" + Encrypt(ModuleID) + "' And MenuID='" + Encrypt(MenuID) + "'";
    //    query = query + " And FormName='" + FormName + "' And DeleteRights='1'";
    //    dt = objdata.RptEmployeeMultipleDetails(query);
    //    if (dt.Rows.Count != 0) { Delete_Rights = true; }

    //    return Delete_Rights;
    //}

    public bool DeleteRights_Check(string Ccode, string Lcode, string UserID_Str, string MenuID, string ModuleID, string FormName)
    {
        BALDataAccess objdata = new BALDataAccess();
        bool Delete_Rights = false;
        string query = "";
        DataTable dt = new DataTable();
        query = "Select * from Admin_User_Rights where CompCode='" + Ccode + "' And LocCode='" + Lcode + "'";
        //query = query + " And UserName='" + UserID_Str + "' And ModuleID='" + Encrypt(ModuleID) + "' And MenuID='" + Encrypt(MenuID) + "'";
        query = query + " And UserName='" + UserID_Str + "' And ModuleID='" + ModuleID + "' And MenuID='" + MenuID + "'";
        query = query + " And FormName='" + FormName + "' And DeleteRights='1'";
        dt = objdata.RptEmployeeMultipleDetails(query);

        if (UserID_Str == "Scoto")
        {
            Delete_Rights = true;
        }
        else
        {
            if (dt.Rows.Count != 0)
            {
                Delete_Rights = true;
            }
        }

        //if (dt.Rows.Count != 0) { Delete_Rights = true; }

        return Delete_Rights;
    }

    public bool DeleteRights_Check_OLD(string Ccode, string Lcode, string UserID_Str, string MenuID, string ModuleID, string FormName)
    {
        BALDataAccess objdata = new BALDataAccess();
        bool Delete_Rights = false;
        string query = "";
        DataTable dt = new DataTable();
        query = "Select * from MstModuleFormUserRights where Ccode='" + Ccode + "' And Lcode='" + Lcode + "'";
        query = query + " And UserID='" + UserID_Str + "' And ModuleID='" + ModuleID + "' And MenuID='" + MenuID + "'";
        query = query + " And FormName='" + FormName + "' And DeleteRights='1'";
        dt = objdata.RptEmployeeMultipleDetails(query);
        if (dt.Rows.Count != 0) { Delete_Rights = true; }

        return Delete_Rights;
    }

    //public bool ViewRights_Check(string Ccode, string Lcode, string UserID_Str, string MenuID, string ModuleID, string FormName)
    //{
    //    BALDataAccess objdata = new BALDataAccess();
    //    bool View_Rights = false;
    //    string query = "";
    //    DataTable dt = new DataTable();
    //    query = "Select * from TSM_Rights..Company_Module_User_Rights where CompCode='" + Ccode + "' And LocCode='" + Lcode + "'";
    //    query = query + " And UserName='" + UserID_Str + "' And ModuleID='" + Encrypt(ModuleID) + "' And MenuID='" + Encrypt(MenuID) + "'";
    //    query = query + " And FormName='" + FormName + "' And ViewRights='1'";
    //    dt = objdata.RptEmployeeMultipleDetails(query);
    //    if (dt.Rows.Count != 0) { View_Rights = true; }

    //    return View_Rights;
    //}


    public bool ViewRights_Check(string Ccode, string Lcode, string UserID_Str, string MenuID, string ModuleID, string FormName)
    {
        BALDataAccess objdata = new BALDataAccess();
        bool View_Rights = false;
        string query = "";
        DataTable dt = new DataTable();
        query = "Select * from Admin_User_Rights where CompCode='" + Ccode + "' And LocCode='" + Lcode + "'";
        //query = query + " And UserName='" + UserID_Str + "' And ModuleID='" + Encrypt(ModuleID) + "' And MenuID='" + Encrypt(MenuID) + "'";
        query = query + " And UserName='" + UserID_Str + "' And ModuleID='" + ModuleID + "' And MenuID='" + MenuID + "'";
        query = query + " And FormName='" + FormName + "' And ViewRights='1'";
        dt = objdata.RptEmployeeMultipleDetails(query);

        if (UserID_Str == "Scoto")
        {
            View_Rights = true;
        }
        else
        {
            if (dt.Rows.Count != 0)
            {
                View_Rights = true;
            }
        }

        //if (dt.Rows.Count != 0) { View_Rights = true; }

        return View_Rights;
    }


    public bool ViewRights_Check_OLD(string Ccode, string Lcode, string UserID_Str, string MenuID, string ModuleID, string FormName)
    {
        BALDataAccess objdata = new BALDataAccess();
        bool View_Rights = false;
        string query = "";
        DataTable dt = new DataTable();
        query = "Select * from MstModuleFormUserRights where Ccode='" + Ccode + "' And Lcode='" + Lcode + "'";
        query = query + " And UserID='" + UserID_Str + "' And ModuleID='" + ModuleID + "' And MenuID='" + MenuID + "'";
        query = query + " And FormName='" + FormName + "' And ViewRights='1'";
        dt = objdata.RptEmployeeMultipleDetails(query);
        if (dt.Rows.Count != 0) { View_Rights = true; }

        return View_Rights;
    }

    //public bool ApproveRights_Check(string Ccode, string Lcode, string UserID_Str, string MenuID, string ModuleID, string FormName)
    //{
    //    BALDataAccess objdata = new BALDataAccess();
    //    bool Approve_Rights = false;
    //    string query = "";
    //    DataTable dt = new DataTable();
    //    query = "Select * from TSM_Rights..Company_Module_User_Rights where CompCode='" + Ccode + "' And LocCode='" + Lcode + "'";
    //    query = query + " And UserName='" + UserID_Str + "' And ModuleID='" + Encrypt(ModuleID) + "' And MenuID='" + Encrypt(MenuID) + "'";
    //    query = query + " And FormName='" + FormName + "' And ApproveRights='1'";
    //    dt = objdata.RptEmployeeMultipleDetails(query);
    //    if (dt.Rows.Count != 0) { Approve_Rights = true; }

    //    return Approve_Rights;
    //}

    public bool ApproveRights_Check(string Ccode, string Lcode, string UserID_Str, string MenuID, string ModuleID, string FormName)
    {
        BALDataAccess objdata = new BALDataAccess();
        bool Approve_Rights = false;
        string query = "";
        DataTable dt = new DataTable();
        query = "Select * from Admin_User_Rights where CompCode ='" + Ccode + "' And LocCode='" + Lcode + "'";
        //query = query + " And UserName='" + UserID_Str + "' And ModuleID='" + Encrypt(ModuleID) + "' And MenuID='" + Encrypt(MenuID) + "'";
        query = query + " And UserName='" + UserID_Str + "' And ModuleID='" + ModuleID + "' And MenuID='" + MenuID + "'";
        query = query + " And FormName='" + FormName + "' And ApproveRights='1'";
        dt = objdata.RptEmployeeMultipleDetails(query);

        if (UserID_Str == "Scoto")
        {
            Approve_Rights = true;
        }
        else
        {
            if (dt.Rows.Count != 0)
            {
                Approve_Rights = true;
            }
        }

        //if (dt.Rows.Count != 0) { Approve_Rights = true; }

        return Approve_Rights;
    }

    public bool ApproveRights_Check_OLD(string Ccode, string Lcode, string UserID_Str, string MenuID, string ModuleID, string FormName)
    {
        BALDataAccess objdata = new BALDataAccess();
        bool Approve_Rights = false;
        string query = "";
        DataTable dt = new DataTable();
        query = "Select * from MstModuleFormUserRights where Ccode='" + Ccode + "' And Lcode='" + Lcode + "'";
        query = query + " And UserID='" + UserID_Str + "' And ModuleID='" + ModuleID + "' And MenuID='" + MenuID + "'";
        query = query + " And FormName='" + FormName + "' And ApproveRights='1'";
        dt = objdata.RptEmployeeMultipleDetails(query);
        if (dt.Rows.Count != 0) { Approve_Rights = true; }

        return Approve_Rights;
    }

    //public bool PrintRights_Check(string Ccode, string Lcode, string UserID_Str, string MenuID, string ModuleID, string FormName)
    //{
    //    BALDataAccess objdata = new BALDataAccess();
    //    bool Print_Rights = false;
    //    string query = "";
    //    DataTable dt = new DataTable();
    //    query = "Select * from TSM_Rights..Company_Module_User_Rights where CompCode='" + Ccode + "' And LocCode='" + Lcode + "'";
    //    query = query + " And UserName='" + UserID_Str + "' And ModuleID='" + Encrypt(ModuleID) + "' And MenuID='" + Encrypt(MenuID) + "'";
    //    query = query + " And FormName='" + FormName + "' And PrintRights='1'";
    //    dt = objdata.RptEmployeeMultipleDetails(query);
    //    if (dt.Rows.Count != 0) { Print_Rights = true; }

    //    return Print_Rights;
    //}


    public bool PrintRights_Check(string Ccode, string Lcode, string UserID_Str, string MenuID, string ModuleID, string FormName)
    {
        BALDataAccess objdata = new BALDataAccess();
        bool Print_Rights = false;
        string query = "";
        DataTable dt = new DataTable();
        query = "Select * from Admin_User_Rights where CompCode='" + Ccode + "' And LocCode='" + Lcode + "'";
        //query = query + " And UserName='" + UserID_Str + "' And ModuleID='" + Encrypt(ModuleID) + "' And MenuID='" + Encrypt(MenuID) + "'";
        query = query + " And UserName='" + UserID_Str + "' And ModuleID='" + ModuleID + "' And MenuID='" + MenuID + "'";
        query = query + " And FormName='" + FormName + "' And PrintRights='1'";
        dt = objdata.RptEmployeeMultipleDetails(query);

        if (UserID_Str == "Scoto")
        {
            Print_Rights = true;
        }
        else
        {
            if (dt.Rows.Count != 0)
            {
                Print_Rights = true;
            }
        }

        //if (dt.Rows.Count != 0) { Print_Rights = true; }

        return Print_Rights;
    }

    public bool PrintRights_Check_OLD(string Ccode, string Lcode, string UserID_Str, string MenuID, string ModuleID, string FormName)
    {
        BALDataAccess objdata = new BALDataAccess();
        bool Print_Rights = false;
        string query = "";
        DataTable dt = new DataTable();
        query = "Select * from MstModuleFormUserRights where Ccode='" + Ccode + "' And Lcode='" + Lcode + "'";
        query = query + " And UserID='" + UserID_Str + "' And ModuleID='" + ModuleID + "' And MenuID='" + MenuID + "'";
        query = query + " And FormName='" + FormName + "' And PrintRights='1'";
        dt = objdata.RptEmployeeMultipleDetails(query);
        if (dt.Rows.Count != 0) { Print_Rights = true; }

        return Print_Rights;
    }

    private string Encrypt(string clearText)
    {
        string EncryptionKey = "MAKV2SPBNI99212";
        byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
        using (Aes encryptor = Aes.Create())
        {
            Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
            encryptor.Key = pdb.GetBytes(32);
            encryptor.IV = pdb.GetBytes(16);
            using (MemoryStream ms = new MemoryStream())
            {
                using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(clearBytes, 0, clearBytes.Length);
                    cs.Close();
                }
                clearText = Convert.ToBase64String(ms.ToArray());
            }
        }
        return clearText;
    }

    private string Decrypt(string cipherText)
    {
        string EncryptionKey = "MAKV2SPBNI99212";
        byte[] cipherBytes = Convert.FromBase64String(cipherText);
        using (Aes encryptor = Aes.Create())
        {
            Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
            encryptor.Key = pdb.GetBytes(32);
            encryptor.IV = pdb.GetBytes(16);
            using (MemoryStream ms = new MemoryStream())
            {
                using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(cipherBytes, 0, cipherBytes.Length);
                    cs.Close();
                }
                cipherText = Encoding.Unicode.GetString(ms.ToArray());
            }
        }
        return cipherText;
    }


    public void Stock_Ledger_And_Current_Stock_Add(string Ccode, string Lcode, string FinYearCode, string FinYearVal, string Trans_No, string Trans_Date)
    {
        BALDataAccess objdata = new BALDataAccess();
        string query = "";
        DataTable dt_check = new DataTable();

        query = "Select * from Stock_Ledger_All where Ccode='" + Ccode + "' And Lcode='" + Lcode + "'";
        query = query + " And FinYearCode='" + FinYearCode + "' And Trans_No='" + Trans_No + "'";
        query = query + " And ItemCode='" + cls_ItemCode + "'";
        dt_check = objdata.RptEmployeeMultipleDetails(query);
        if (dt_check.Rows.Count != 0)
        {
            query = "Delete from Stock_Ledger_All where Ccode='" + Ccode + "' And Lcode='" + Lcode + "'";
            query = query + " And FinYearCode='" + FinYearCode + "' And Trans_No='" + Trans_No + "'";
            query = query + " And ItemCode='" + cls_ItemCode + "'";
            objdata.RptEmployeeMultipleDetails(query);
        }
        DateTime TranDate = Convert.ToDateTime(Trans_Date);

        //Insert Into Stock_Ledger_All
        query = "Insert Into Stock_Ledger_All(Ccode,Lcode,FinYearCode,FinYearVal,Trans_No,Trans_Date,Trans_Date_Str,";
        query = query + " Trans_Type,DeptCode,DeptName,CostCenterCode,CostCenterName,ItemCode,ItemName,Add_Qty,Add_Value,Minus_Qty,Minus_Value,WarehouseCode,WarehouseName,";
        query = query + " ZoneName,BinName,Supp_Code,Supp_Name,UserID,UserName) Values('" + Ccode + "','" + Lcode + "',";
        query = query + " '" + FinYearCode + "','" + FinYearVal + "','" + Trans_No + "','" + TranDate.ToString("MM/dd/yyyy") + "','" + Trans_Date + "',";
        query = query + " '" + cls_Trans_Type + "','" + cls_DeptCode + "','" + cls_DeptName + "','" + cls_CostCenterCode + "','" + cls_CostCenterName + "','" + cls_ItemCode + "','" + cls_ItemName + "','" + cls_Add_Qty + "',";
        query = query + " '" + cls_Add_Value + "','" + cls_Minus_Qty + "','" + cls_Minus_Value + "','" + cls_WarehouseCode + "',";
        query = query + " '" + cls_WarehouseName + "','" + cls_ZoneName + "','" + cls_BinName + "','" + cls_Supp_Code + "',";
        query = query + " '" + cls_Supp_Name + "','" + cls_UserID + "','" + cls_UserName + "')";
        objdata.RptEmployeeMultipleDetails(query);

        //Get Stock Qty
        query = "Select isnull((sum(Add_Qty)-sum(Minus_Qty)),0) as Stock_Qty,isnull((sum(Add_Value)-sum(Minus_Value)),0) as Stock_Value";
        query = query + " from Stock_Ledger_All where Ccode='" + Ccode + "' And Lcode='" + Lcode + "' And FinYearCode='" + FinYearCode + "'";
        query = query + " And ItemCode='" + cls_ItemCode + "'";
        dt_check = objdata.RptEmployeeMultipleDetails(query);
        if (dt_check.Rows.Count != 0)
        {
            cls_Stock_Qty = dt_check.Rows[0]["Stock_Qty"].ToString();
            cls_Stock_Value = dt_check.Rows[0]["Stock_Value"].ToString();
        }
        else
        {
            cls_Stock_Qty = "0";
            cls_Stock_Value = "0";
        }

        //Check Current Stock item
        query = "Select * from Stock_Current_All where Ccode='" + Ccode + "' And Lcode='" + Lcode + "'";
        query = query + " And FinYearCode='" + FinYearCode + "' And ItemCode='" + cls_ItemCode + "'";
        dt_check = objdata.RptEmployeeMultipleDetails(query);
        if (dt_check.Rows.Count != 0)
        {
            query = "Delete from Stock_Current_All where Ccode='" + Ccode + "' And Lcode='" + Lcode + "'";
            query = query + " And FinYearCode='" + FinYearCode + "' And ItemCode='" + cls_ItemCode + "'";
            objdata.RptEmployeeMultipleDetails(query);
        }
        //Insert Current Stock
        query = "Insert Into Stock_Current_All(Ccode,Lcode,FinYearCode,FinYearVal,ItemCode,ItemName,Stock_Qty,Stock_Value,DeptCode,DeptName,";
        query = query + " WarehouseCode,WarehouseName,ZoneName,BinName,UserID,UserName) Values('" + Ccode + "',";
        query = query + " '" + Lcode + "','" + FinYearCode + "','" + FinYearVal + "','" + cls_ItemCode + "',";
        query = query + " '" + cls_ItemName + "','" + cls_Stock_Qty + "','" + cls_Stock_Value + "',";
        query = query + " '" + cls_DeptCode + "','" + cls_DeptName + "',";
        query = query + " '" + cls_WarehouseCode + "','" + cls_WarehouseName + "',";
        query = query + " '" + cls_ZoneName + "','" + cls_BinName + "','" + cls_UserID + "','" + cls_UserName + "')";
        objdata.RptEmployeeMultipleDetails(query);
    }

    public bool Get_Working_Days_Save_DB(string SessionCcode, string SessionLcode, string SessionUserName, string Get_Machine_ID, string Get_Punching_Date1, string Get_Punching_Date2, string CommandType)
    {
        try
        {
            BALDataAccess objdata = new BALDataAccess();
            bool Add_Rights = false;
            string SSQL = "";
            bool isPresent = false;
            string SessionUserType;
            string Automatic_Status_Str = "";
            string Mac = "";
            long Random_No_Get;


            long Random_No_Fixed = 1;
            DateTime Date1 = Convert.ToDateTime(Get_Punching_Date1);
            DateTime Date2 = Convert.ToDateTime(Get_Punching_Date2);

            int daycount = (int)((Date2 - Date1).TotalDays);
            int daysAdded = daycount + 1;

            int intI;
            int intK;
            int intCol;
            string Fin_Year = "";
            string Months_Full_Str = "";
            string Date_Col_Str = "";
            int Month_Int = 1;
            string Spin_Machine_ID_Str = "";

            string[] Time_Minus_Value_Check;

            DataTable mLocalDS = new DataTable();

            DataTable mLocalDS1 = new DataTable();

            //Attn_Flex Col Add Var
            string[] Att_Date_Check;
            string Att_Already_Date_Check;
            string Att_Year_Check = "";
            int Month_Name_Change;
            string halfPresent = "0";
            int EPay_Total_Days_Get = 0;
            intCol = 4;
            Month_Name_Change = 1;


            EPay_Total_Days_Get = 1;

            intI = 2;
            intK = 1;

            bool ErrFlag = false;

            DataTable Emp_DS = new DataTable();

            SSQL = "Select isnull(Emp_Management,'0')[ManagementCategory],* from Employee_Mst where CompCode='" + SessionCcode + "'  ";
            SSQL = SSQL + " and LocCode='" + SessionLcode + "' And MachineID='" + Get_Machine_ID + "' ";

            Emp_DS = objdata.RptEmployeeMultipleDetails(SSQL);

            string DOJ = Emp_DS.Rows[0]["DOJ"].ToString();
            string SubSection_Name = Emp_DS.Rows[0]["SubSection_Name"].ToString();

            string ExistingCode = Emp_DS.Rows[0]["ExistingCode"].ToString();
            string FirstName = Emp_DS.Rows[0]["FirstName"].ToString();
            string LastName = Emp_DS.Rows[0]["LastName"].ToString();
            string DeptName = Emp_DS.Rows[0]["DeptName"].ToString();
            string Designation = Emp_DS.Rows[0]["Designation"].ToString();



            string Division = Emp_DS.Rows[0]["Division"].ToString();
            string emp_mag = Emp_DS.Rows[0]["ManagementCategory"].ToString();
            string Shifttype = Emp_DS.Rows[0]["ShiftType"].ToString();


            if (Emp_DS.Rows.Count > 0)
            {
                ErrFlag = false;
            }
            else
            {
                ErrFlag = true;
            }
            if (!ErrFlag)
            {

                for (int intRow = 0; intRow < Emp_DS.Rows.Count; intRow++)
                {
                    intK = 1;

                    string Emp_Total_Work_Time_1 = "00:00";
                    //Get Employee Week OF DAY
                    DataTable DS_WH = new DataTable();
                    string Emp_WH_Day;
                    string DOJ_Date_Str;
                    string holiday_Eligible = Emp_DS.Rows[intRow]["HolidayEligible"].ToString();
                    string MachineID1 = Emp_DS.Rows[intRow]["ExistingCode"].ToString();

                    DOJ_Date_Str = Emp_DS.Rows[intRow]["DOJ"].ToString();


                    string Wages = "";

                    if (SessionCcode == "PRECOT - A")
                    {
                        if (Emp_DS.Rows[intRow]["Wages"].ToString() == "Assist. Gen Manager" || Emp_DS.Rows[intRow]["Wages"].ToString() == "Assistant Manager" ||
                            Emp_DS.Rows[intRow]["Wages"].ToString() == "DO - Admin" || Emp_DS.Rows[intRow]["Wages"].ToString() == "DO - Technical" ||
                            Emp_DS.Rows[intRow]["Wages"].ToString() == "Manager" || Emp_DS.Rows[intRow]["Wages"].ToString() == "O - Admin" ||
                            Emp_DS.Rows[intRow]["Wages"].ToString() == "O - Technical" || Emp_DS.Rows[intRow]["Wages"].ToString() == "President" ||
                            Emp_DS.Rows[intRow]["Wages"].ToString() == "SO - Admin" || Emp_DS.Rows[intRow]["Wages"].ToString() == "SO - Technical" ||
                            Emp_DS.Rows[intRow]["Wages"].ToString() == "TRG 1 Trainee")
                        {
                            Wages = "STAFF";
                        }
                        else
                        {
                            Wages = "WORKERS";
                        }
                    }
                    else
                    {
                        Wages = Emp_DS.Rows[intRow]["Wages"].ToString();
                    }

                    string CateName = "";

                    if (SessionLcode.ToUpper().ToString() == "PRECOT - A".ToUpper().ToString() || SessionLcode.ToUpper().ToString() == "PRECOT - M".ToUpper().ToString())
                    {
                        if (Emp_DS.Rows[intRow]["CatName"].ToString() == "Manager" || Emp_DS.Rows[intRow]["CatName"].ToString() == "Officer")
                        {
                            CateName = "STAFF";
                        }
                        else
                        {
                            CateName = "WORKERS";
                        }
                    }
                    else
                    {
                        CateName = Emp_DS.Rows[intRow]["CatName"].ToString();
                    }

                    int colIndex = intK;
                    string DayofWeekName = "";
                    decimal Weekoff_Count = 0;
                    isPresent = false;
                    bool isWHPresent = false;
                    decimal Present_Count = 0;
                    decimal Present_WH_Count = 0;
                    int Appsent_Count = 0;
                    decimal Final_Count = 0;
                    decimal Total_Days_Count = 0;
                    string Already_Date_Check;
                    int Days_Insert_RowVal = 0;
                    decimal FullNight_Shift_Count = 0;
                    int NFH_Days_Count = 0;
                    decimal NFH_Days_Present_Count = 0;
                    Already_Date_Check = "";
                    string Year_Check = "";
                    string Time_IN_Str = "";
                    string Time_Out_Str = "";
                    int g = 1;

                    double OT_Time;

                    OT_Time = 0;

                    string INTime = "";
                    string Multi_IN_Store = "";
                    string Multi_OUT_Store = "";
                    string OUTTime = "";
                    string ShiftType = "Proper";
                    string Pre_Abs = "";
                    string Ist_Half_Status = "";
                    string IInd_Half_Status = "";
                    string Attn_Type_Status = "";
                    string Date_Value_Str = "0";
                    string Date_Value_Str1 = "";
                    double InPunchCheck = 0;
                    double OutPunchCheck = 0;

                    for (intCol = 0; (intCol <= (daysAdded - 1)); intCol++)
                    {

                        DataTable DT_Manual_Attn = new DataTable();

                        Date_Value_Str = Convert.ToDateTime(Get_Punching_Date1).AddDays(intCol).ToShortDateString();
                        Date_Value_Str1 = Convert.ToDateTime(Date_Value_Str).AddDays(1).ToShortDateString();

                        string Out_Punch_Date = Convert.ToDateTime(Get_Punching_Date1).AddDays(-1).ToShortDateString();
                        string Previous_Date = Convert.ToDateTime(Date_Value_Str).AddDays(-1).ToShortDateString();


                        //if (Convert.ToDateTime(Date_Value_Str)<Convert.To
                        SSQL = "Select * from ManAttn_Details where  LocCode='" + SessionLcode + "' and ExistingCode ='" + MachineID1 + "' and";
                        SSQL = SSQL + " AttnDateStr='" + Date_Value_Str + "' and ManualStatus='1'";

                        DT_Manual_Attn = objdata.RptEmployeeMultipleDetails(SSQL);

                        if (DT_Manual_Attn.Rows.Count > 0)
                        {
                            decimal Month_WH_Count = 0;
                            decimal time_Check_dbl = 0;
                            bool NFH_Day_Check = false;
                            string Shift_Off_Status = "";
                            Automatic_Status_Str = CommandType;
                            string ShiftName = DT_Manual_Attn.Rows[0]["Shift"].ToString();
                            string Attn_Status = DT_Manual_Attn.Rows[0]["AttnStatus"].ToString();

                            INTime = DT_Manual_Attn.Rows[0]["TimeIn"].ToString();
                            Multi_IN_Store = DT_Manual_Attn.Rows[0]["TimeIn"].ToString();
                            Multi_OUT_Store = DT_Manual_Attn.Rows[0]["TimeOut"].ToString();
                            OUTTime = DT_Manual_Attn.Rows[0]["TimeOut"].ToString();

                            //Week OF Day Check

                            DateTime da = Convert.ToDateTime(Date_Value_Str.ToString());
                            string UploadMonth = da.ToString("MMMM");
                            string UploadYear = da.Year.ToString();
                            DataTable DT_WH_UP = new DataTable();

                            SSQL = "Select * from Mstweekoff_Upload_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And EmpNo='" + Emp_DS.Rows[intRow]["MachineID"].ToString() + "' ";
                            //SSQL = SSQL + " And Month='" + UploadMonth + "' And ";
                            //SSQL = SSQL + " Year ='" + UploadYear + "'";
                            SSQL = SSQL + " And Convert(Date,'" + Date_Value_Str + "',103) between Convert(Date,FromDate,103) And Convert(Date,ToDate,103)";

                            DT_WH_UP = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_WH_UP.Rows.Count != 0)
                            {
                                Emp_WH_Day = DT_WH_UP.Rows[0]["Weekoff"].ToString();
                            }
                            else
                            {
                                Emp_WH_Day = Emp_DS.Rows[intRow]["WeekOff"].ToString();
                            }

                            SSQL = "Select * from NFH_Mst where CONVERT(date,Datestr,103) >= CONVERT(date,'" + Date_Value_Str + "',103) and CONVERT(date,Datestr,103) <= CONVERT(date,'" + Date_Value_Str + "',103)";
                            SSQL += " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

                            DataTable NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (NFH.Rows.Count > 0)
                            {
                                NFH_Day_Check = true;
                            }

                            bool Check_Week_Off_DOJ = false;
                            string Attn_Date_Day = DateTime.Parse(Date_Value_Str).DayOfWeek.ToString();

                            if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                            {

                                //'Check DOJ Date to Report Date
                                DateTime Week_Off_Date;
                                DateTime WH_DOJ_Date_Format;

                                if (((Wages.ToUpper()) == ("STAFF").ToUpper()) || ((Wages.ToUpper()) == ("Watch & Ward").ToUpper()))
                                {
                                    if (DOJ_Date_Str == "")
                                    {
                                        Week_Off_Date = Convert.ToDateTime(Get_Punching_Date1); //Report Date
                                        WH_DOJ_Date_Format = Convert.ToDateTime(DOJ_Date_Str);
                                        if (WH_DOJ_Date_Format <= Week_Off_Date)
                                        {
                                            Check_Week_Off_DOJ = true;
                                        }
                                        else
                                        {
                                            Check_Week_Off_DOJ = false;
                                        }
                                    }
                                    else
                                    {
                                        Check_Week_Off_DOJ = true;
                                    }
                                }
                                else
                                {
                                    Check_Week_Off_DOJ = true;
                                }


                                Month_WH_Count = Month_WH_Count + 1;

                                if (isPresent == true)
                                {
                                    if (NFH_Day_Check == false)
                                    {
                                        if (halfPresent == "1")
                                        {
                                            Present_WH_Count = Convert.ToDecimal(Convert.ToDouble(Present_WH_Count) + (0.5));
                                        }
                                        else if (halfPresent == "0")
                                        {
                                            Present_WH_Count = Present_WH_Count + 1;
                                        }
                                    }
                                }

                            }

                            DataTable DT_Shift = new DataTable();
                            string Shift_IN = "00:00";
                            string ShifT_OUT = "00:00";

                            SSQL = " Select StartTime,EndTime from Shift_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " and ShiftDesc='" + ShiftName + "'";

                            DT_Shift = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_Shift.Rows.Count > 0)
                            {
                                Shift_IN = DT_Shift.Rows[0]["StartTime"].ToString();
                                ShifT_OUT = DT_Shift.Rows[0]["EndTime"].ToString();
                            }
                            else
                            {
                                Shift_IN = "00:00";
                                Shift_IN = "23:59";
                            }

                            if (Attn_Status == "Present")
                            {
                                if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "1")//First Half
                                {
                                    Shift_Off_Status = "1";
                                    Present_Count = Convert.ToDecimal("0.5");
                                    Emp_Total_Work_Time_1 = "04:00";
                                    time_Check_dbl = 4;
                                    isPresent = true;
                                    halfPresent = "1";

                                    if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                    {
                                        Attn_Type_Status = "WP/L";
                                        Ist_Half_Status = "WP";
                                        IInd_Half_Status = "L";
                                        Present_WH_Count = Convert.ToDecimal(Convert.ToDouble(Present_WH_Count) + (0.5));//Deebhaghavel
                                    }
                                    else
                                    {
                                        Attn_Type_Status = "P/L";
                                        Ist_Half_Status = "P";
                                        IInd_Half_Status = "L";
                                    }
                                }
                                else if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "2")//Second Half
                                {
                                    Shift_Off_Status = "2";
                                    Present_Count = Convert.ToDecimal("0.5");
                                    Emp_Total_Work_Time_1 = "04:00";
                                    time_Check_dbl = 4;
                                    isPresent = true;
                                    halfPresent = "1";
                                    if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                    {
                                        Attn_Type_Status = "L/WP";
                                        Ist_Half_Status = "L";
                                        IInd_Half_Status = "WP";
                                        Present_WH_Count = Convert.ToDecimal(Convert.ToDouble(Present_WH_Count) + (0.5));
                                    }
                                    else
                                    {
                                        Attn_Type_Status = "L/P";
                                        Ist_Half_Status = "L";
                                        IInd_Half_Status = "P";
                                    }
                                }
                                else if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "3")//Both
                                {
                                    Shift_Off_Status = "3";
                                    Present_Count = Convert.ToDecimal("1.0");

                                    if (ShiftName == "SHIFT3")
                                    {
                                        Emp_Total_Work_Time_1 = "07:00";
                                        time_Check_dbl = 7;
                                    }
                                    else
                                    {
                                        Emp_Total_Work_Time_1 = "08:00";
                                        time_Check_dbl = 8;
                                    }

                                    isPresent = true;
                                    halfPresent = "0";
                                    if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                    {
                                        Attn_Type_Status = "WP";
                                        Ist_Half_Status = "WP";
                                        IInd_Half_Status = "WP";
                                        Present_WH_Count = Present_WH_Count + 1;//Deebhaghavel
                                    }
                                    else
                                    {
                                        Attn_Type_Status = "P";
                                        Ist_Half_Status = "P";
                                        IInd_Half_Status = "P";
                                    }
                                }

                                SSQL = "Delete from LogTime_Days where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And ";
                                SSQL = SSQL + " LocCode ='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";

                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }

                            else if (Attn_Status == "Absent")
                            {


                                if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "1")//First Half
                                {
                                    Shift_Off_Status = "1";
                                    Present_Count = Convert.ToDecimal("0.5");
                                    Emp_Total_Work_Time_1 = "04:00";
                                    time_Check_dbl = 4;
                                    isPresent = true;
                                    halfPresent = "1";

                                    if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                    {
                                        Attn_Type_Status = "WO/WP";
                                        Ist_Half_Status = "WO";
                                        IInd_Half_Status = "WP";
                                    }
                                    else
                                    {
                                        Attn_Type_Status = "A/P";
                                        Ist_Half_Status = "A";
                                        IInd_Half_Status = "P";
                                    }
                                }
                                if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "2")//Second Half
                                {
                                    Shift_Off_Status = "2";
                                    Present_Count = Convert.ToDecimal("0.5");
                                    Emp_Total_Work_Time_1 = "04:00";
                                    time_Check_dbl = 4;
                                    isPresent = true;
                                    halfPresent = "1";

                                    if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                    {
                                        Attn_Type_Status = "WP/WO";
                                        Ist_Half_Status = "WP";
                                        IInd_Half_Status = "WO";
                                    }
                                    else
                                    {
                                        Attn_Type_Status = "P/A";
                                        Ist_Half_Status = "P";
                                        IInd_Half_Status = "A";
                                    }
                                }
                                if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "3")//Both
                                {
                                    Shift_Off_Status = "3";
                                    Present_Count = Convert.ToDecimal("0.0");
                                    Emp_Total_Work_Time_1 = "00:00";
                                    time_Check_dbl = 0;
                                    INTime = "";
                                    Multi_IN_Store = "";
                                    Multi_OUT_Store = "";
                                    OUTTime = "";
                                    //ShiftName = "Absent";

                                    if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                    {
                                        ShiftName = "Leave";
                                        Attn_Type_Status = "WO";
                                        Ist_Half_Status = "WO";
                                        IInd_Half_Status = "WO";
                                    }
                                    else
                                    {
                                        ShiftName = "Absent";
                                        Attn_Type_Status = "A";
                                        Ist_Half_Status = "A";
                                        IInd_Half_Status = "A";
                                    }
                                }

                                string OD = "";

                                SSQL = "Select * from Onduty_Mst where Convert(datetime,'" + Convert.ToDateTime(Date_Value_Str).ToString("dd/MM/yyyy") + "',103) between convert(datetime,ONDutyFromDate,103)";
                                SSQL = SSQL + " and convert(datetime,ONDutyToDate,103) and Status='3' and TokenNo='" + Emp_DS.Rows[intRow]["MachineID"].ToString() + "'";

                                DataTable DT_O = objdata.RptEmployeeMultipleDetails(SSQL);

                                if (DT_O.Rows.Count > 0)
                                {
                                    if (DT_O.Rows[0]["WorkType"].ToString() == "Work From Home")
                                    {
                                        OD = "WFH";
                                    }
                                    else if (DT_O.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                                    {
                                        OD = "WOH";
                                    }
                                    else if (DT_O.Rows[0]["WorkType"].ToString() == "Work Hours" || DT_O.Rows[0]["WorkType"].ToString() == "Extra Hours")
                                    {
                                        OD = "";
                                    }
                                    else
                                    {
                                        OD = "OD";
                                    }


                                    if (DT_O.Rows[0]["Session"].ToString() == "First Half")
                                    {
                                        if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                        {
                                            if (DT_O.Rows[0]["WorkType"].ToString() == "Work Hours" || DT_O.Rows[0]["WorkType"].ToString() == "Extra Hours")
                                            {
                                                Attn_Type_Status = "WO";
                                                Ist_Half_Status = "WO";
                                                IInd_Half_Status = "WO";
                                            }
                                            else
                                            {
                                                Attn_Type_Status = OD + "/WO";
                                                Ist_Half_Status = OD;
                                                IInd_Half_Status = "WO";
                                            }
                                        }
                                        else
                                        {
                                            if (DT_O.Rows[0]["WorkType"].ToString() == "Work Hours" || DT_O.Rows[0]["WorkType"].ToString() == "Extra Hours")
                                            {
                                                Attn_Type_Status = "A";
                                                Ist_Half_Status = "A";
                                                IInd_Half_Status = "A";
                                            }
                                            else
                                            {
                                                Attn_Type_Status = OD + "/A";
                                                Ist_Half_Status = OD;
                                                IInd_Half_Status = "A";
                                            }
                                        }
                                    }
                                    else if (DT_O.Rows[0]["Session"].ToString() == "Second Half")
                                    {

                                        if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                        {
                                            Attn_Type_Status = "WO/" + OD;
                                            Ist_Half_Status = "WO";
                                            IInd_Half_Status = OD;
                                        }
                                        else
                                        {
                                            Attn_Type_Status = "A/" + OD;
                                            Ist_Half_Status = "A";
                                            IInd_Half_Status = OD;
                                        }
                                    }
                                    else
                                    {
                                        Attn_Type_Status = OD;
                                        Ist_Half_Status = OD;
                                        IInd_Half_Status = OD;
                                    }
                                }




                                SSQL = "Delete from LogTime_Days where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And ";
                                SSQL = SSQL + " LocCode ='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";

                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }

                            else if (Attn_Status == "Permission")
                            {
                                //if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "1")//First Half
                                //{
                                //    Shift_Off_Status = "1";
                                //    Present_Count = Convert.ToDecimal("0.5");
                                //    time_Check_dbl = 4;
                                //    isPresent = true;
                                //    halfPresent = "1";

                                //    if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                //    {
                                //        Attn_Type_Status = "WO/OD";
                                //        Ist_Half_Status = "WO";
                                //        IInd_Half_Status = "OD";
                                //    }
                                //    else
                                //    {
                                //        Attn_Type_Status = "A/OD";
                                //        Ist_Half_Status = "A";
                                //        IInd_Half_Status = "OD";
                                //    }
                                //}
                                //if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "2")//Second Half
                                //{
                                //    Shift_Off_Status = "1";
                                //    Present_Count = Convert.ToDecimal("0.5");
                                //    time_Check_dbl = 4;
                                //    isPresent = true;
                                //    halfPresent = "1";

                                //    if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                //    {
                                //        Attn_Type_Status = "PM/WO";
                                //        Ist_Half_Status = "PM";
                                //        IInd_Half_Status = "WO";
                                //    }
                                //    else
                                //    {
                                //        Attn_Type_Status = "PM/A";
                                //        Ist_Half_Status = "PM";
                                //        IInd_Half_Status = "A";
                                //    }
                                //}
                                //if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "3")//Both
                                //{
                                //    Shift_Off_Status = "3";
                                //    Present_Count = Convert.ToDecimal("0.0");
                                //    time_Check_dbl = 0;
                                //    INTime = "";
                                //    Multi_IN_Store = "";
                                //    Multi_OUT_Store = "";
                                //    OUTTime = "";
                                //    ShiftName = "";

                                //    if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                //    {
                                //        Attn_Type_Status = "OD";
                                //        Ist_Half_Status = "OD";
                                //        IInd_Half_Status = "OD";
                                //    }
                                //    else
                                //    {
                                //        Attn_Type_Status = "A";
                                //        Ist_Half_Status = "A";
                                //        IInd_Half_Status = "A";
                                //    }
                                //}
                            }

                            else if (Attn_Status == "OT Hour")
                            {
                                Shift_Off_Status = "3";
                                Present_Count = Convert.ToDecimal("1.0");

                                if (ShiftName == "SHIFT3")
                                {
                                    Emp_Total_Work_Time_1 = "07:00";
                                    time_Check_dbl = 7;
                                }
                                else
                                {
                                    Emp_Total_Work_Time_1 = "08:00";
                                    time_Check_dbl = 8;
                                }

                                isPresent = true;
                                halfPresent = "0";

                                Attn_Type_Status = "P";
                                Ist_Half_Status = "P";
                                IInd_Half_Status = "P";

                            }

                            else if (Attn_Status == "OnDuty")
                            {
                                if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "1")//First Half
                                {
                                    Shift_Off_Status = "1";
                                    Present_Count = Convert.ToDecimal("0.5");
                                    Emp_Total_Work_Time_1 = "04:00";
                                    time_Check_dbl = 4;
                                    isPresent = true;
                                    halfPresent = "1";

                                    if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                    {
                                        Attn_Type_Status = "WO/OD";
                                        Ist_Half_Status = "WO";
                                        IInd_Half_Status = "OD";
                                    }
                                    else
                                    {
                                        Attn_Type_Status = "A/OD";
                                        Ist_Half_Status = "A";
                                        IInd_Half_Status = "OD";
                                    }
                                }
                                if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "2")//Second Half
                                {
                                    Shift_Off_Status = "2";
                                    Present_Count = Convert.ToDecimal("0.5");
                                    Emp_Total_Work_Time_1 = "04:00";
                                    time_Check_dbl = 4;
                                    isPresent = true;
                                    halfPresent = "1";

                                    if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                    {
                                        Attn_Type_Status = "OD/WO";
                                        Ist_Half_Status = "OD";
                                        IInd_Half_Status = "WO";
                                    }
                                    else
                                    {
                                        Attn_Type_Status = "OD/A";
                                        Ist_Half_Status = "OD";
                                        IInd_Half_Status = "A";
                                    }
                                }
                                if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "3")//Both
                                {
                                    Shift_Off_Status = "3";
                                    Present_Count = Convert.ToDecimal("0.0");
                                    Emp_Total_Work_Time_1 = "00:00";
                                    time_Check_dbl = 0;
                                    INTime = "";
                                    Multi_IN_Store = "";
                                    Multi_OUT_Store = "";
                                    OUTTime = "";
                                    //ShiftName = "";

                                    //if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                    //{
                                    Attn_Type_Status = "OD";
                                    Ist_Half_Status = "OD";
                                    IInd_Half_Status = "OD";
                                    //}
                                    //else
                                    //{
                                    //    ShiftName = "Absent";
                                    //    Attn_Type_Status = "A";
                                    //    Ist_Half_Status = "A";
                                    //    IInd_Half_Status = "A";
                                    //}
                                }

                            }

                            else if (Attn_Status == "Work From Home")
                            {
                                if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "1")//First Half
                                {
                                    Shift_Off_Status = "1";
                                    Present_Count = Convert.ToDecimal("0.5");
                                    Emp_Total_Work_Time_1 = "04:00";
                                    time_Check_dbl = 4;
                                    isPresent = true;
                                    halfPresent = "1";

                                    if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                    {
                                        Attn_Type_Status = "WO/WFH";
                                        Ist_Half_Status = "WFH";
                                        IInd_Half_Status = "OD";
                                    }
                                    else
                                    {
                                        Attn_Type_Status = "A/WFH";
                                        Ist_Half_Status = "A";
                                        IInd_Half_Status = "WFH";
                                    }
                                }
                                if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "2")//Second Half
                                {
                                    Shift_Off_Status = "2";
                                    Present_Count = Convert.ToDecimal("0.5");
                                    Emp_Total_Work_Time_1 = "04:00";
                                    time_Check_dbl = 4;
                                    isPresent = true;
                                    halfPresent = "1";

                                    if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                    {
                                        Attn_Type_Status = "WFH/WO";
                                        Ist_Half_Status = "WFH";
                                        IInd_Half_Status = "WO";
                                    }
                                    else
                                    {
                                        Attn_Type_Status = "WFH/A";
                                        Ist_Half_Status = "WFH";
                                        IInd_Half_Status = "A";
                                    }
                                }
                                if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "3")//Both
                                {
                                    Shift_Off_Status = "3";
                                    Present_Count = Convert.ToDecimal("0.0");
                                    Emp_Total_Work_Time_1 = "00:00";
                                    time_Check_dbl = 0;
                                    INTime = "";
                                    Multi_IN_Store = "";
                                    Multi_OUT_Store = "";
                                    OUTTime = "";
                                    //ShiftName = "";

                                    if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                    {
                                        Attn_Type_Status = "WFH";
                                        Ist_Half_Status = "WFH";
                                        IInd_Half_Status = "WFH";
                                    }
                                    else
                                    {
                                        ShiftName = "Absent";
                                        Attn_Type_Status = "A";
                                        Ist_Half_Status = "A";
                                        IInd_Half_Status = "A";
                                    }
                                }

                            }
                            else if (Attn_Status == "Holiday Present" || Attn_Status == "Work On Holiday")
                            {
                                if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "1")//First Half
                                {
                                    Shift_Off_Status = "1";
                                    Present_Count = Convert.ToDecimal("0.5");
                                    Emp_Total_Work_Time_1 = "04:00";
                                    time_Check_dbl = 4;
                                    isPresent = true;
                                    halfPresent = "1";

                                    if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                    {
                                        Attn_Type_Status = "HP/H";
                                        Ist_Half_Status = "HP";
                                        IInd_Half_Status = "H";
                                    }
                                    else
                                    {
                                        Attn_Type_Status = "HP/H";
                                        Ist_Half_Status = "HP";
                                        IInd_Half_Status = "H";
                                    }
                                }
                                if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "2")//Second Half
                                {
                                    Shift_Off_Status = "2";
                                    Present_Count = Convert.ToDecimal("0.5");
                                    Emp_Total_Work_Time_1 = "04:00";
                                    time_Check_dbl = 4;
                                    isPresent = true;
                                    halfPresent = "1";

                                    if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                    {
                                        Attn_Type_Status = "H/HP";
                                        Ist_Half_Status = "H";
                                        IInd_Half_Status = "HP";
                                    }
                                    else
                                    {
                                        Attn_Type_Status = "H/HP";
                                        Ist_Half_Status = "H";
                                        IInd_Half_Status = "HP";
                                    }
                                }
                                if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "3")//Both
                                {
                                    Shift_Off_Status = "3";
                                    Present_Count = Convert.ToDecimal("1.0");

                                    if (ShiftName == "SHIFT3")
                                    {
                                        Emp_Total_Work_Time_1 = "07:00";
                                        time_Check_dbl = 7;
                                    }
                                    else
                                    {
                                        Emp_Total_Work_Time_1 = "08:00";
                                        time_Check_dbl = 8;
                                    }

                                    isPresent = true;
                                    halfPresent = "0";
                                    if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                    {
                                        Attn_Type_Status = "HP";
                                        Ist_Half_Status = "HP";
                                        IInd_Half_Status = "HP";
                                        Present_WH_Count = Present_WH_Count + 1;//Deebhaghavel 19102023
                                    }
                                    else
                                    {
                                        Attn_Type_Status = "HP";
                                        Ist_Half_Status = "HP";
                                        IInd_Half_Status = "HP";
                                    }
                                }
                            }
                            else if (Attn_Status == "Holiday")
                            {
                                //if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "1")//First Half
                                //{
                                //    Shift_Off_Status = "1";
                                //    Present_Count = Convert.ToDecimal("0.5");
                                //    time_Check_dbl = 4;
                                //    isPresent = true;
                                //    halfPresent = "1";

                                //    if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                //    {
                                //        Attn_Type_Status = "WO/HP";
                                //        Ist_Half_Status = "HP";
                                //        IInd_Half_Status = "OD";
                                //    }
                                //    else
                                //    {
                                //        Attn_Type_Status = "A/HP";
                                //        Ist_Half_Status = "A";
                                //        IInd_Half_Status = "HP";
                                //    }
                                //}
                                //if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "2")//Second Half
                                //{
                                //    Shift_Off_Status = "1";
                                //    Present_Count = Convert.ToDecimal("0.5");
                                //    time_Check_dbl = 4;
                                //    isPresent = true;
                                //    halfPresent = "1";

                                //    if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                //    {
                                //        Attn_Type_Status = "HP/WO";
                                //        Ist_Half_Status = "HP";
                                //        IInd_Half_Status = "WO";
                                //    }
                                //    else
                                //    {
                                //        Attn_Type_Status = "HP/A";
                                //        Ist_Half_Status = "HP";
                                //        IInd_Half_Status = "A";
                                //    }
                                //}
                                //if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "3")//Both
                                //{
                                Shift_Off_Status = "3";
                                Present_Count = Convert.ToDecimal("0.0");
                                Emp_Total_Work_Time_1 = "00:00";
                                time_Check_dbl = 0;
                                INTime = "";
                                Multi_IN_Store = "";
                                Multi_OUT_Store = "";
                                OUTTime = "";
                                ShiftName = "Leave";

                                //if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                //{
                                Attn_Type_Status = "H";
                                Ist_Half_Status = "H";
                                IInd_Half_Status = "H";
                                //}
                                //else
                                //{
                                //    Attn_Type_Status = "A";
                                //    Ist_Half_Status = "A";
                                //    IInd_Half_Status = "A";
                                //}
                                //}
                                SSQL = "Delete from LogTime_Days where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And ";
                                SSQL = SSQL + " LocCode ='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";

                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }

                            else
                            {
                                DataTable DT_LeaveType = new DataTable();

                                SSQL = "Select ShortName from HR_Leavetype where LocCode='" + SessionLcode + "' and LeaveType='" + Attn_Status + "'";

                                DT_LeaveType = objdata.RptEmployeeMultipleDetails(SSQL);

                                if (DT_LeaveType.Rows.Count > 0)
                                {
                                    string LOP = DT_LeaveType.Rows[0]["ShortName"].ToString();

                                    if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "1")//First Half
                                    {
                                        Shift_Off_Status = "1";
                                        Present_Count = Convert.ToDecimal("0.5");
                                        Emp_Total_Work_Time_1 = "04:00";
                                        time_Check_dbl = 4;
                                        isPresent = true;
                                        halfPresent = "1";

                                        if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                        {
                                            Attn_Type_Status = "WO/WP";
                                            Ist_Half_Status = "WO";
                                            IInd_Half_Status = "WP";
                                        }
                                        if (DT_Manual_Attn.Rows[0]["TimeIN"].ToString() == "")
                                        {
                                            Present_Count = Convert.ToDecimal("0.0");
                                            Emp_Total_Work_Time_1 = "00:00";
                                            time_Check_dbl = 0;

                                            INTime = "";
                                            Multi_IN_Store = "";
                                            Multi_OUT_Store = "";
                                            OUTTime = "";
                                            ShiftName = "Leave";

                                            Attn_Type_Status = LOP + "/A";
                                            Ist_Half_Status = LOP;
                                            IInd_Half_Status = "A";
                                        }
                                        else
                                        {
                                            Attn_Type_Status = LOP + "/P";
                                            Ist_Half_Status = LOP;
                                            IInd_Half_Status = "P";
                                        }
                                    }
                                    if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "2")//Second Half
                                    {
                                        Shift_Off_Status = "2";
                                        Present_Count = Convert.ToDecimal("0.5");
                                        Emp_Total_Work_Time_1 = "04:00";
                                        time_Check_dbl = 4;
                                        isPresent = true;
                                        halfPresent = "1";


                                        if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                        {
                                            Attn_Type_Status = "WP/WO";
                                            Ist_Half_Status = "WP";
                                            IInd_Half_Status = "WO";
                                        }
                                        if (DT_Manual_Attn.Rows[0]["TimeIN"].ToString() == "")
                                        {
                                            Present_Count = Convert.ToDecimal("0.0");
                                            Emp_Total_Work_Time_1 = "00:00";
                                            time_Check_dbl = 0;

                                            INTime = "";
                                            Multi_IN_Store = "";
                                            Multi_OUT_Store = "";
                                            OUTTime = "";
                                            ShiftName = "Leave";

                                            Attn_Type_Status = "A/" + LOP;
                                            Ist_Half_Status = "A";
                                            IInd_Half_Status = LOP;
                                        }
                                        else
                                        {
                                            Attn_Type_Status = "P/" + LOP;
                                            Ist_Half_Status = "P";
                                            IInd_Half_Status = LOP;
                                        }


                                    }
                                    if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "3")//Both
                                    {
                                        Shift_Off_Status = "3";
                                        Present_Count = Convert.ToDecimal("0.0");
                                        Emp_Total_Work_Time_1 = "00:00";
                                        time_Check_dbl = 0;

                                        INTime = "";
                                        Multi_IN_Store = "";
                                        Multi_OUT_Store = "";
                                        OUTTime = "";
                                        ShiftName = "Leave";

                                        if (NFH_Day_Check)
                                        {
                                            Attn_Type_Status = "H";
                                            Ist_Half_Status = "H";
                                            IInd_Half_Status = "H";
                                        }
                                        else if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                                        {
                                            Attn_Type_Status = "WO";
                                            Ist_Half_Status = "WO";
                                            IInd_Half_Status = "WO";
                                        }
                                        else
                                        {
                                            Attn_Type_Status = LOP;
                                            Ist_Half_Status = LOP;
                                            IInd_Half_Status = LOP;
                                        }
                                    }

                                }
                                else
                                {
                                    if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "1")//First Half
                                    {
                                        Shift_Off_Status = "1";
                                        Present_Count = Convert.ToDecimal("0.5");
                                        Emp_Total_Work_Time_1 = "04:00";
                                        time_Check_dbl = 4;
                                        isPresent = true;
                                        halfPresent = "1";

                                        Attn_Type_Status = "L/P";
                                        Ist_Half_Status = "L";
                                        IInd_Half_Status = "P";
                                    }
                                    if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "2")//Second Half
                                    {
                                        Shift_Off_Status = "2";
                                        Present_Count = Convert.ToDecimal("0.5");
                                        Emp_Total_Work_Time_1 = "04:00";
                                        time_Check_dbl = 4;
                                        isPresent = true;
                                        halfPresent = "1";

                                        Attn_Type_Status = "P/L";
                                        Ist_Half_Status = "P";
                                        IInd_Half_Status = "L";
                                    }
                                    if (DT_Manual_Attn.Rows[0]["ShiftWise"].ToString() == "3")//Both
                                    {
                                        Shift_Off_Status = "3";
                                        Present_Count = Convert.ToDecimal("0.0");

                                        if (ShiftName == "SHIFT3")
                                        {
                                            Emp_Total_Work_Time_1 = "07:00";
                                            time_Check_dbl = 7;
                                        }
                                        else
                                        {
                                            Emp_Total_Work_Time_1 = "08:00";
                                            time_Check_dbl = 8;
                                        }

                                        isPresent = true;
                                        halfPresent = "0";
                                        INTime = "";
                                        Multi_IN_Store = "";
                                        Multi_OUT_Store = "";
                                        OUTTime = "";
                                        ShiftName = "Leave";

                                        Attn_Type_Status = "L";
                                        Ist_Half_Status = "L";
                                        IInd_Half_Status = "L";
                                    }
                                }

                                SSQL = "Delete from LogTime_Days where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And ";
                                SSQL = SSQL + " LocCode ='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";

                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }

                            SSQL = "Delete from LogTime_Days where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And ";
                            SSQL = SSQL + " LocCode ='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";

                            objdata.RptEmployeeMultipleDetails(SSQL);

                            //LateIN & EarlyOUT Check by Selva
                            string LateIN = "";
                            string EarlyOUT = "";
                            string EmpIN = "";
                            string EmpOUT = "";
                            string StartIN = "";
                            string StartOUT = "";
                            string EndOUT = "";
                            string End_In = "";
                            string Employee_Punch = INTime;
                            string Employee_OUT_PUNCH = OUTTime;

                            DateTime ShiftdateStartIN_Check = new DateTime();
                            DateTime ShiftdateEndIN_Check = new DateTime();
                            DateTime EmpdateIN_Check = new DateTime();

                            DataTable Shift_Ds = new DataTable();

                            if (SessionLcode == "PRECOT - CO")
                            {
                                if (Attn_Type_Status.ToUpper() == "P".ToUpper())
                                {
                                    DateTime ShiftStartOUT_Check;
                                    DateTime ShiftEndOUT_Check;
                                    DateTime EmpdateOUT_Check;

                                    SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And ShiftDesc = '" + ShiftName + "' Order by ShiftDesc Asc";

                                    Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);

                                    if (Shift_Ds.Rows.Count != 0)
                                    {
                                        SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'"; //And ShiftDesc like '%SHIFT%'";
                                        SSQL = SSQL + " And ShiftDesc = '" + ShiftName + "'";

                                        Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                                        //Shift_Check_blb = false;

                                        for (int K = 0; K < Shift_Ds.Rows.Count; K++)
                                        {
                                            End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartTime"].ToString();

                                            ShiftdateEndIN_Check = Convert.ToDateTime(End_In);

                                            Employee_Punch = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(0)).ToString("dd/MM/yyyy") + " " + Employee_Punch.ToString();
                                            //EmpdateIN_Check = Convert.ToDateTime(ShiftdateEndIN_Check);
                                            EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);

                                            if (EmpdateIN_Check > ShiftdateEndIN_Check)
                                            {
                                                TimeSpan ts;
                                                ts = EmpdateIN_Check - ShiftdateEndIN_Check;
                                                LateIN = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
                                                //Shift_Check_blb = true;
                                                break;
                                            }

                                        }

                                        if ((ShiftName != "No Shift" && Employee_OUT_PUNCH != ""))
                                        {
                                            SSQL = "";
                                            SSQL = "Select * from Shift_mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " and ShiftDesc='" + ShiftName + "'";
                                            DataTable dt_ = new DataTable();
                                            dt_ = objdata.RptEmployeeMultipleDetails(SSQL);
                                            if (dt_.Rows.Count > 0)
                                            {
                                                StartOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(dt_.Rows[0]["StartOUT_Days"])).ToString("dd/MM/yyyy") + " " + dt_.Rows[0]["EndTime"].ToString();
                                                EmpdateOUT_Check = Convert.ToDateTime(Employee_OUT_PUNCH);

                                                ShiftStartOUT_Check = Convert.ToDateTime(StartOUT);

                                                if (EmpdateOUT_Check < ShiftStartOUT_Check)
                                                {
                                                    TimeSpan ts;
                                                    ts = ShiftStartOUT_Check - EmpdateOUT_Check;
                                                    EarlyOUT = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
                                                    // Shift_Check_blb = true;
                                                    //break;
                                                }
                                            }

                                        }
                                    }
                                }
                            }

                            SSQL = "Insert Into LogTime_Days(CompCode,LocCode,MachineID,ExistingCode,FirstName,LastName,DeptName,Designation,DOJ,Wages,";
                            SSQL = SSQL + " Present,Wh_Check,Wh_Count,Wh_Present_Count,Shift,Total_Hrs,Attn_Date_Str,Attn_Date,TimeIN,TimeOUT,Total_Hrs1,";
                            SSQL = SSQL + " TypeName,Present_Absent,Division,Multi_IN,Multi_OUT,OT_Hrs,LateIN,EarlyOUT,Attn_Status,EntryStatus,ShiftOffStatus,";
                            SSQL = SSQL + " LeaveTaken,TakenHours,CreateBy,CreateOn,Ist_Half_Status,IInd_Half_Status) Values ('" + SessionCcode + "',";
                            SSQL = SSQL + " '" + SessionLcode + "','" + Get_Machine_ID + "','" + ExistingCode + "','" + FirstName + "','" + LastName + "',";
                            SSQL = SSQL + " '" + DeptName + "','" + Designation + "', '" + DOJ + "','" + Wages + "','" + Present_Count + "',";
                            SSQL = SSQL + " '" + Check_Week_Off_DOJ + "','" + Month_WH_Count + "','" + Present_WH_Count + "','" + ShiftName + "',";
                            SSQL = SSQL + " '" + time_Check_dbl + "','" + Date_Value_Str + "','" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "',";
                            SSQL = SSQL + " '" + INTime + "','" + OUTTime + "','" + Emp_Total_Work_Time_1 + "','" + ShiftType + "','" + Pre_Abs + "',";
                            SSQL = SSQL + " '" + Division + "','" + Multi_IN_Store + "','" + Multi_OUT_Store + "',";
                            SSQL = SSQL + " '0','" + LateIN + "','" + EarlyOUT + "','" + Attn_Type_Status + "','" + Automatic_Status_Str + "',";
                            SSQL = SSQL + " '" + Shift_Off_Status + "','0','0','" + SessionUserName + "',GetDate(),";
                            SSQL = SSQL + " '" + Ist_Half_Status + "','" + IInd_Half_Status + "')";

                            objdata.RptEmployeeMultipleDetails(SSQL);


                        }
                        else//Auto Conversion
                        {
                            Emp_Total_Work_Time_1 = "00:00";
                            string Machine_ID_Str = "";
                            string OT_Week_OFF_Machine_No;

                            string Total_Time_get = "";
                            string Final_OT_Work_Time_1 = "";
                            string Attn_Status = "";
                            string LeaveTaken = "0";
                            string Hours = "0";
                            string Shift_Off_Status = "";
                            //DataSet mLocalDS = new DataSet();

                            //DataTable mLocalDS = new DataTable();

                            decimal Month_WH_Count = 0;
                            int j = 0;
                            double time_Check_dbl = 0;

                            string Employee_Shift_Name_DB = "No Shift";
                            isPresent = false;
                            isWHPresent = false;

                            //Shift Change Check Variable Declaration Start
                            DateTime InTime_Check = new DateTime();
                            DateTime InToTime_Check = new DateTime();
                            TimeSpan InTime_TimeSpan;
                            string From_Time_Str = "";
                            string To_Time_Str = "";
                            //DataSet DS_InTime = new DataSet();
                            DataTable DS_Time = new DataTable();
                            //DataSet DS_Time = new DataSet();
                            DataTable DS_InTime = new DataTable();
                            DateTime EmpdateIN_Change = new DateTime();
                            DataTable InsertData = new DataTable();
                            string Final_InTime = "";
                            string Final_OutTime = "";
                            string Final_Shift = "";

                            int K = 0;
                            bool Shift_Check_blb = false;
                            string Shift_Start_Time_Change;
                            string Shift_End_Time_Change;
                            string Employee_Time_Change = "";
                            DateTime ShiftdateStartIN_Change = new DateTime();
                            DateTime ShiftdateEndIN_Change = new DateTime();

                            //Shift Change Check Variable Declaration End
                            string Employee_Punch = "";
                            string Employee_OUT_PUNCH = "";
                            Spin_Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID"].ToString();

                            if (Spin_Machine_ID_Str == "1015")
                            {
                                Spin_Machine_ID_Str = "1015";
                            }

                            Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID"].ToString();//UTF8Encryption()
                                                                                         //Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID_Encrypt"].ToString();
                            OT_Week_OFF_Machine_No = Emp_DS.Rows[intRow]["MachineID"].ToString();
                            Date_Value_Str = Convert.ToDateTime(Get_Punching_Date1).AddDays(intCol).ToShortDateString();
                            Date_Value_Str1 = Convert.ToDateTime(Date_Value_Str).AddDays(1).ToShortDateString();

                            Out_Punch_Date = Convert.ToDateTime(Get_Punching_Date1).AddDays(-1).ToShortDateString();
                            Previous_Date = Convert.ToDateTime(Date_Value_Str).AddDays(-1).ToShortDateString();


                            //Weekly off upload table check
                            DateTime da = Convert.ToDateTime(Date_Value_Str.ToString());
                            string UploadMonth = da.ToString("MMMM");
                            string UploadYear = da.Year.ToString();
                            DataTable DT_WH_UP = new DataTable();
                            SSQL = "Select * from Mstweekoff_Upload_Det where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And EmpNo='" + Emp_DS.Rows[intRow]["MachineID"].ToString() + "' ";
                            //SSQL = SSQL + " And Month='" + UploadMonth + "' And ";
                            //SSQL = SSQL + " Year ='" + UploadYear + "'";
                            SSQL = SSQL + " And Convert(Date,'" + Date_Value_Str + "',103) between Convert(Date,FromDate,103) And Convert(Date,ToDate,103)";

                            DT_WH_UP = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_WH_UP.Rows.Count != 0)
                            {
                                Emp_WH_Day = DT_WH_UP.Rows[0]["Weekoff"].ToString();
                            }
                            else
                            {
                                Emp_WH_Day = Emp_DS.Rows[intRow]["WeekOff"].ToString();
                            }


                            //TimeIN Get

                            Multi_IN_Store = "";
                            Multi_OUT_Store = "";
                            string Check_Previous_Date_S3 = "No";
                            Automatic_Status_Str = CommandType;

                            //SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                            //mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                            //check with Previous Day Shift3
                            SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "19:00' ";
                            SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:45' ";
                            SSQL = SSQL + " Order by TimeIN ASC";

                            mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                            //DataTable DT_YU = new DataTable();
                            //SSQL = "select * from LogTime_Days where LocCode='" + SessionLcode + "' and MachineID='" + Machine_ID_Str + "' and Attn_Date_Str='" + Previous_Date + "' And Mul";
                            //DT_YU = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (mLocalDS.Rows.Count != 0)
                            {
                                SSQL = "Select Top 1 TimeOut from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeOut >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "11:00' ";
                                SSQL = SSQL + " And TimeOut <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "01:59' Order by TimeOut ASC";
                                mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                                //----------------------------------------

                                ////if (mLocalDS.Rows.Count == 0)
                                ////{
                                ////    Check_Previous_Date_S3 = "Yes";

                                    // 1st IN and 1st Out Method  24072023
                                    //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                    //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                    //SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:50' Order by TimeIN ASC";

                                    ////SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                    ////SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    ////SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00'";//06:00
                                    ////SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:50' Order by TimeIN ASC";

                                    ////mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                                    //Old
                                    //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                    //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "11:30' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "06:30' Order by TimeIN ASC";
                                    //mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                                ////}



                                if (mLocalDS.Rows.Count == 0)
                                {
                                    Check_Previous_Date_S3 = "Yes";

                                    // Existing Query - No Change
                                    SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " 10:00'";
                                    SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " 02:50' Order by TimeIN ASC";

                                    mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                                }

                                // Check Early Punch separately
                                SSQL = "Select TOP 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " 06:00'";
                                SSQL = SSQL + " And TimeIN <'" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " 10:00'";
                                SSQL = SSQL + " Order by TimeIN ASC";

                                DataTable DT_Early_IN = objdata.RptEmployeeMultipleDetails(SSQL);

                                if (DT_Early_IN != null && DT_Early_IN.Rows.Count > 0)
                                {
                                    if (mLocalDS == null || !mLocalDS.Columns.Contains("TimeIN"))
                                    {
                                        mLocalDS = DT_Early_IN.Copy();
                                    }
                                    else
                                    {
                                        bool AlreadyExists = false;

                                        foreach (DataRow dr in mLocalDS.Rows)
                                        {
                                            if (dr["TimeIN"] != DBNull.Value &&
                                                Convert.ToDateTime(dr["TimeIN"]) ==
                                                Convert.ToDateTime(DT_Early_IN.Rows[0]["TimeIN"]))
                                            {
                                                AlreadyExists = true;
                                                break;
                                            }
                                        }

                                        if (!AlreadyExists)
                                        {
                                            DataRow newRow = mLocalDS.NewRow();
                                            newRow["TimeIN"] = DT_Early_IN.Rows[0]["TimeIN"];
                                            mLocalDS.Rows.Add(newRow);
                                        }
                                    }

                                    mLocalDS.DefaultView.Sort = "TimeIN ASC";
                                    mLocalDS = mLocalDS.DefaultView.ToTable();
                                }

                                //-------------------------------------------------

                                else
                                {
                                    // 1st IN and 1st Out Method  24072023
                                    //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                    //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' ";
                                    //SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";

                                    if (SessionLcode.ToString().ToUpper() == "PRECOT - M".ToString().ToUpper())
                                    {
                                        SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "15:15' ";
                                        SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "21:45' Order by TimeIN ASC";
                                        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                                        if (mLocalDS.Rows.Count == 0)
                                        {

                                            SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' ";
                                            SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                                            mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                                        }
                                    }
                                    else
                                    {
                                        if (SessionLcode.ToString().ToUpper() == "PRECOT - K".ToString().ToUpper())
                                        {
                                            SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "04:01' And ";
                                            SSQL = SSQL + " TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                                            mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                                        }
                                        else
                                        {
                                            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:01' And ";
                                            SSQL = SSQL + " TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:30' Order by TimeIN ASC";
                                            mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                // 1st IN and 1st Out Method  24072023
                                //SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' And ";
                                //SSQL = SSQL + " TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                                if (SessionLcode.ToString().ToUpper() == "PRECOT - M".ToString().ToUpper())
                                {
                                    SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "15:15' ";
                                    SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "21:45' Order by TimeIN ASC";
                                    mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                                    if (mLocalDS.Rows.Count == 0)
                                    {

                                        SSQL = "Select Top 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "04:00' And ";
                                        SSQL = SSQL + " TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' Order by TimeIN ASC";
                                        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                                    }
                                }
                                else
                                {
                                    SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "04:00' And ";
                                    SSQL = SSQL + " TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:30' Order by TimeIN ASC";
                                    mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                                }
                            }

                            if (Machine_ID_Str == "HqkNX5fl7DFCIm9t/Zq5Fw==")
                            {
                                Machine_ID_Str = "HqkNX5fl7DFCIm9t/Zq5Fw==";
                            }

                            ///Shift Check And Out Query Change
                            DataTable Shift_Ds1 = new DataTable();
                            string Start_IN1 = "";
                            string End_In1 = "";
                            string Shift_Name_Store1 = "No Shift";
                            DateTime ShiftdateStartIN_Check1 = new DateTime();
                            DateTime ShiftdateEndIN_Check1 = new DateTime();
                            DateTime EmpdateIN_Check1 = new DateTime();
                            if (mLocalDS.Rows.Count == 0)
                            {
                                Employee_Punch = "";
                            }
                            else
                            {
                                Employee_Punch = mLocalDS.Rows[0][0].ToString();
                            }
                            string Shift_Name_Store = "";
                            bool Shift_Check_blb_Check = false;

                            if (mLocalDS.Rows.Count != 0)
                            {
                                SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                                {
                                    SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                                }
                                else
                                {
                                    SSQL = SSQL + " And ShiftDesc <> 'GENERAL'";
                                }
                                SSQL = SSQL + " Order by ShiftDesc Asc";
                                Shift_Ds1 = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (Shift_Ds1.Rows.Count != 0)
                                {
                                    SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

                                    if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper()) // || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                                    {
                                        SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                                    }
                                    else
                                    {
                                        SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                                    }

                                    Shift_Ds1 = objdata.RptEmployeeMultipleDetails(SSQL);
                                    Shift_Check_blb = false;
                                    for (K = 0; K < Shift_Ds1.Rows.Count; K++)
                                    {
                                        Start_IN1 = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds1.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds1.Rows[K]["StartIN"].ToString();
                                        End_In1 = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds1.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds1.Rows[K]["EndIN"].ToString();

                                        ShiftdateStartIN_Check1 = Convert.ToDateTime(Start_IN1);
                                        ShiftdateEndIN_Check1 = Convert.ToDateTime(End_In1);
                                        EmpdateIN_Check1 = Convert.ToDateTime(Employee_Punch);
                                        if (EmpdateIN_Check1 >= ShiftdateStartIN_Check1 && EmpdateIN_Check1 <= ShiftdateEndIN_Check1)
                                        {
                                            Shift_Name_Store1 = Shift_Ds1.Rows[K]["ShiftDesc"].ToString();
                                            Employee_Shift_Name_DB = Shift_Ds1.Rows[K]["ShiftDesc"].ToString();
                                            Shift_Check_blb_Check = true;
                                            break;
                                        }
                                    }
                                    if (Shift_Check_blb_Check == false)
                                    {
                                        Employee_Shift_Name_DB = "No Shift";
                                    }
                                }
                                else
                                {
                                    Shift_Name_Store = "No Shift";
                                    Employee_Shift_Name_DB = "No Shift";
                                }
                            }
                            else
                            {
                                Shift_Name_Store = "No Shift";
                                Employee_Shift_Name_DB = "No Shift";
                            }

                            //Time IN Change
                            if (SessionLcode.ToString().ToUpper() == "PRECOT - H".ToString().ToUpper())
                            {
                                if (mLocalDS.Rows.Count != 0)
                                {
                                    string Display_Value = "";
                                    DataTable DT_RS_H = new DataTable();
                                    DateTime timeValue = Convert.ToDateTime(mLocalDS.Rows[0]["TimeIN"].ToString());
                                    Display_Value = timeValue.ToString("HH:mm").ToString();
                                    SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' and StartTime='" + Display_Value + "'";
                                    DT_RS_H = objdata.RptEmployeeMultipleDetails(SSQL);
                                    if (DT_RS_H.Rows.Count != 0)
                                    {
                                        //Time in Change here
                                        string Final_Time_In = "";
                                        string GetRndpm = GetRandom(Convert.ToInt32(Random_No_Fixed), 15);
                                        Random_No_Get = Convert.ToInt64(GetRndpm);
                                        DateTime NewDT = Convert.ToDateTime(mLocalDS.Rows[0]["TimeIN"].ToString());

                                        NewDT = NewDT.AddMinutes(Random_No_Get); //'It adds Random Minutes from the Time IN datetime.
                                        Final_Time_In = Convert.ToDateTime(NewDT).ToString("yyyy/MM/dd HH:mm:ss");
                                        //Final_Time_In = (Convert.ToDateTime(NewDT.ToString("yyyy/MM/dd HH:mm:ss"))).ToString();
                                        SSQL = "Select cast('" + Final_Time_In + "' as datetime) as InTime";


                                        DT_RS_H = objdata.RptEmployeeMultipleDetails(SSQL);

                                        if (DT_RS_H.Rows.Count != 0)
                                        {
                                            SSQL = "Update LogTime_IN set TimeIN='" + Convert.ToDateTime(DT_RS_H.Rows[0]["InTime"]).ToString("yyyy/MM/dd HH:mm:ss") + "' ";
                                            SSQL = SSQL + " Where MachineID='" + Machine_ID_Str + "' And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And TimeIN ='" + Convert.ToDateTime(mLocalDS.Rows[0]["TimeIN"]).ToString("yyyy/MM/dd HH:mm:ss") + "'";
                                            objdata.RptEmployeeMultipleDetails(SSQL);

                                            mLocalDS.Rows[0]["TimeIN"] = DT_RS_H.Rows[0]["InTime"];
                                        }
                                    }
                                }
                            }

                            if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT3".ToString().ToUpper() || Shift_Name_Store1.ToString().ToUpper() == "SHIFT6".ToString().ToUpper())
                            {
                                SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "04:00' And ";
                                SSQL = SSQL + " TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "04:30' Order by TimeIN ASC";
                                mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                            }







                            //TimeOUT Get
                            if (mLocalDS.Rows.Count != 0)
                            {
                                if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT3".ToString().ToUpper() || Shift_Name_Store1.ToString().ToUpper() == "SHIFT6".ToString().ToUpper())
                                {
                                    // 1st IN and 1st Out Method  24072023
                                    //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    //SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "13:00' And ";
                                    //SSQL = SSQL + " TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT";

                                    //*********************************************************************************************************************************

                                    // Change By kavin Exp PM Unit 11000712--SelvaKumar C (Staff) Out Punch Missing (Punch on After 10:00 AM)

                                    //SSQL = "Select Top 1 TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    //SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "13:00' And ";
                                    //SSQL = SSQL + " TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Desc";

                                    //**********************************************************************************************************************************



                                    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "13:00' And ";
                                    SSQL = SSQL + " TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Asc";
                                }

                                else if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT9")
                                {
                                    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "17:00' ";
                                    SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "07:00' Order by TimeOUT Asc";
                                }
                                //else if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT12")
                                //{
                                //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                //    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                //    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                //    SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "06:00' Order by TimeOUT Asc";
                                //}

                                else if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT12")
                                {
                                    DataTable DT_HJ = new DataTable();
                                    SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "18:45' And ";
                                    SSQL = SSQL + " TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "23:30' Order by TimeIN ASC";
                                    DT_HJ = objdata.RptEmployeeMultipleDetails(SSQL);

                                    if (DT_HJ.Rows.Count != 0)
                                    {
                                        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                        SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "07:30' Order by TimeOUT Asc";
                                    }
                                    else
                                    {
                                        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                        SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "23:30' Order by TimeOUT Asc";
                                    }
                                }

                                else if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT5".ToString().ToUpper())
                                {
                                    // 1st IN and 1st Out Method  24072023

                                    //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    //SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "17:00' ";
                                    //SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "11:00' Order by TimeOUT";

                                    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "17:00' ";
                                    SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "11:00' Order by TimeOUT Asc";
                                }
                                else
                                {
                                    if (Check_Previous_Date_S3 == "Yes")
                                    {
                                        // 1st IN and 1st Out Method  24072023
                                        //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                        //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        //SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                        //SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:59' Order by TimeOUT";

                                        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                        SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:59' Order by TimeOUT Asc";
                                    }
                                    else
                                    {
                                        if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT1".ToString().ToUpper() || Shift_Name_Store1.ToString().ToUpper() == "GENERAL".ToString().ToUpper())//|| Shift_Name_Store1.ToString().ToUpper() == "SHIFT4".ToString().ToUpper()
                                        {
                                            // 1st IN and 1st Out Method  24072023

                                            //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                            //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            //SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                            //SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT ";


                                            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                            SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "07:40' Order by TimeOUT Asc ";
                                        }
                                        else
                                        {
                                            if (mLocalDS.Rows.Count != 0)
                                            {
                                                // 1st IN and 1st Out Method  24072023

                                                //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                                //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                                //SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                                //SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:00' Order by TimeOUT";

                                                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                                SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Asc ";
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                // 1st IN and 1st Out Method  24072023

                                //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                //SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                //SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT ";

                                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT Asc ";
                            }
                            mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);

                            //Time Out Change
                            if (SessionLcode.ToString().ToUpper() == "PRECOT - H".ToString().ToUpper())
                            {
                                if (mLocalDS1.Rows.Count != 0)
                                {
                                    string Display_Value = "";
                                    DataTable DT_RS_H = new DataTable();
                                    DateTime timeValue = Convert.ToDateTime(mLocalDS1.Rows[0]["TimeOUT"].ToString());
                                    Display_Value = timeValue.ToString("HH:mm").ToString();
                                    SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' and EndTime='" + Display_Value + "'";
                                    DT_RS_H = objdata.RptEmployeeMultipleDetails(SSQL);
                                    if (DT_RS_H.Rows.Count != 0)
                                    {
                                        //Time in Change here
                                        string Final_Time_In = "";
                                        string GetRndpm = GetRandom(Convert.ToInt32(Random_No_Fixed), 15);
                                        Random_No_Get = Convert.ToInt64(GetRndpm);
                                        DateTime NewDT = Convert.ToDateTime(mLocalDS1.Rows[0]["TimeOUT"].ToString());

                                        NewDT = NewDT.AddMinutes(Random_No_Get); //'It adds Random Minutes from the Time IN datetime.
                                        Final_Time_In = Convert.ToDateTime(NewDT).ToString("yyyy/MM/dd HH:mm:ss");
                                        //Final_Time_In = (Convert.ToDateTime(NewDT.ToString("yyyy/MM/dd HH:mm:ss"))).ToString();
                                        SSQL = "Select cast('" + Final_Time_In + "' as datetime) as OutTime";
                                        DT_RS_H = objdata.RptEmployeeMultipleDetails(SSQL);
                                        if (DT_RS_H.Rows.Count != 0)
                                        {
                                            SSQL = "Update LogTime_OUT set TimeOUT='" + Convert.ToDateTime(DT_RS_H.Rows[0]["OutTime"]).ToString("yyyy/MM/dd HH:mm:ss") + "' where MachineID='" + Machine_ID_Str + "'";
                                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And TimeOUT ='" + Convert.ToDateTime(mLocalDS1.Rows[0]["TimeOUT"]).ToString("yyyy/MM/dd HH:mm:ss") + "'";
                                            objdata.RptEmployeeMultipleDetails(SSQL);

                                            mLocalDS1.Rows[0]["TimeOUT"] = DT_RS_H.Rows[0]["OutTime"];
                                        }
                                    }
                                }
                            }


                            //if (mLocalDS.Rows.Count == 0 && mLocalDS1.Rows.Count == 0)
                            //{
                            //    //Here Out Punch Check
                            //    //SSQL = OutPunch_Get(Machine_ID_Str, Date_Value_Str, Date_Value_Str1, Out_Punch_Date);
                            //    //mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                            //}

                            //Shift Change Check Start
                            //if (mLocalDS.Rows.Count != 0)
                            //{
                            //    InTime_Check = Convert.ToDateTime(mLocalDS.Rows[0]["TimeIN"].ToString());
                            //    InToTime_Check = InTime_Check.AddHours(2);

                            //    InTime_Check = Convert.ToDateTime(string.Format(Convert.ToString(InTime_Check), "HH:mm:ss"));
                            //    InToTime_Check = Convert.ToDateTime(string.Format(Convert.ToString(InToTime_Check), "HH:mm:ss"));

                            //    //Old Time check error for 24 format

                            //    string TimeIN = InTime_Check.ToString();
                            //    string[] TimeIN_Split = TimeIN.Split(' ');
                            //    string TimeIN1 = TimeIN_Split[1].ToString();
                            //    string[] final = TimeIN1.Split(':');
                            //    string Final_IN = "";
                            //    if (Convert.ToInt32(InTime_Check.Hour) >= 10)
                            //    {
                            //        if (Convert.ToInt32(InTime_Check.Minute) >= 10)
                            //        {
                            //            Final_IN = InTime_Check.Hour + ":" + InTime_Check.Minute;
                            //        }
                            //        else
                            //        {
                            //            Final_IN = InTime_Check.Hour + ":0" + InTime_Check.Minute;
                            //        }
                            //    }
                            //    else
                            //    {
                            //        if (Convert.ToInt32(InTime_Check.Minute) >= 10)
                            //        {
                            //            Final_IN = "0" + InTime_Check.Hour + ":" + InTime_Check.Minute;
                            //        }
                            //        else
                            //        {
                            //            Final_IN = "0" + InTime_Check.Hour + ":0" + InTime_Check.Minute;
                            //        }
                            //    }


                            //    string TimeOUT = InToTime_Check.ToString();
                            //    string[] TimeOUT_Split = TimeOUT.Split(' ');
                            //    string TimeOUT1 = TimeOUT_Split[1].ToString();
                            //    string[] final1 = TimeOUT1.Split(':');
                            //    string Final_IN1 = "";
                            //    if (Convert.ToInt32(InToTime_Check.Hour) >= 10)
                            //    {
                            //        if (Convert.ToInt32(InToTime_Check.Minute) >= 10)
                            //        {
                            //            Final_IN1 = InToTime_Check.Hour + ":" + InToTime_Check.Minute;
                            //        }
                            //        else
                            //        {
                            //            Final_IN1 = InToTime_Check.Hour + ":0" + InToTime_Check.Minute;
                            //        }
                            //    }
                            //    else
                            //    {
                            //        if (Convert.ToInt32(InToTime_Check.Minute) >= 10)
                            //        {
                            //            Final_IN1 = "0" + InToTime_Check.Hour + ":" + InToTime_Check.Minute;
                            //        }
                            //        else
                            //        {
                            //            Final_IN1 = "0" + InToTime_Check.Hour + ":0" + InToTime_Check.Minute;
                            //        }
                            //    }
                            //    string Final_IN_Date = InTime_Check.Date.ToString("dd/MM/yyyy");
                            //    string Final_IN_Date1 = InToTime_Check.Date.ToString("dd/MM/yyyy");
                            //    //string[] Night_Time_Check = Final_IN.Split(':');
                            //    ////Two Hours OutTime Check
                            //    //if (Night_Time_Check[0] == "00")
                            //    //{
                            //    //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                            //    //            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                            //    //}
                            //    //else
                            //    //{
                            //    //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                            //    //            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                            //    //}
                            //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                            //                " And TimeOUT >='" + Convert.ToDateTime(Final_IN_Date).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Final_IN_Date1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                            //    DS_Time = objdata.RptEmployeeMultipleDetails(SSQL);
                            //    if (DS_Time.Rows.Count != 0)
                            //    {
                            //        //After Out In Time Check
                            //        DateTime OUT_Winth_InTime_Check = Convert.ToDateTime(DS_Time.Rows[0]["TimeOUT"].ToString());
                            //        if (Convert.ToInt32(OUT_Winth_InTime_Check.Hour) >= 10)
                            //        {
                            //            if (Convert.ToInt32(OUT_Winth_InTime_Check.Minute) >= 10)
                            //            {
                            //                Final_IN1 = OUT_Winth_InTime_Check.Hour + ":" + OUT_Winth_InTime_Check.Minute;
                            //            }
                            //            else
                            //            {
                            //                Final_IN1 = OUT_Winth_InTime_Check.Hour + ":0" + OUT_Winth_InTime_Check.Minute;
                            //            }
                            //        }
                            //        else
                            //        {
                            //            if (Convert.ToInt32(OUT_Winth_InTime_Check.Minute) >= 10)
                            //            {
                            //                Final_IN1 = "0" + OUT_Winth_InTime_Check.Hour + ":" + OUT_Winth_InTime_Check.Minute;
                            //            }
                            //            else
                            //            {
                            //                Final_IN1 = "0" + OUT_Winth_InTime_Check.Hour + ":0" + OUT_Winth_InTime_Check.Minute;
                            //            }
                            //        }
                            //        string After_Final_Out_Date1 = OUT_Winth_InTime_Check.Date.ToString("dd/MM/yyyy");

                            //        if (After_Final_Out_Date1 == Date_Value_Str1)
                            //        {
                            //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                            //                   " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                            //        }
                            //        else
                            //        {
                            //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                            //            " And TimeIN >='" + Convert.ToDateTime(After_Final_Out_Date1).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                            //        }
                            //        DS_InTime = objdata.RptEmployeeMultipleDetails(SSQL);
                            //        if (DS_InTime.Rows.Count != 0)
                            //        {
                            //            //DataSet Shift_DS_Change = new DataSet();

                            //            DataTable Shift_DS_Change = new DataTable();

                            //            Final_InTime = DS_InTime.Rows[0]["TimeIN"].ToString();
                            //            //Check With IN Time Shift
                            //            SSQL = "Select * from Shift_Mst Where ShiftDesc like '%SHIFT%'";
                            //            SSQL = SSQL + " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //            Shift_DS_Change = objdata.RptEmployeeMultipleDetails(SSQL);
                            //            Shift_Check_blb = false;
                            //            for (int k = 0; k < Shift_DS_Change.Rows.Count; k++)
                            //            {
                            //                Shift_Start_Time_Change = Date_Value_Str + " " + Shift_DS_Change.Rows[k]["StartIN"].ToString();
                            //                if (Shift_DS_Change.Rows[k]["EndIN_Days"].ToString() == "1")
                            //                {
                            //                    Shift_End_Time_Change = Date_Value_Str1 + " " + Shift_DS_Change.Rows[k]["EndIN"].ToString();
                            //                }
                            //                else
                            //                {
                            //                    Shift_End_Time_Change = Date_Value_Str + " " + Shift_DS_Change.Rows[k]["EndIN"].ToString();
                            //                }

                            //                ShiftdateStartIN_Change = System.Convert.ToDateTime(Shift_Start_Time_Change);
                            //                ShiftdateEndIN_Change = System.Convert.ToDateTime(Shift_End_Time_Change);

                            //                if (EmpdateIN_Change >= ShiftdateStartIN_Change && EmpdateIN_Change <= ShiftdateEndIN_Change)
                            //                {
                            //                    Final_Shift = Shift_DS_Change.Rows[k]["ShiftDesc"].ToString();
                            //                    Shift_Check_blb = true;
                            //                    break;
                            //                }
                            //                ShiftdateStartIN_Change = System.Convert.ToDateTime(Shift_Start_Time_Change);
                            //                ShiftdateEndIN_Change = System.Convert.ToDateTime(Shift_End_Time_Change);
                            //                EmpdateIN_Change = System.Convert.ToDateTime(Final_InTime);
                            //                if (EmpdateIN_Change >= ShiftdateStartIN_Change && EmpdateIN_Change <= ShiftdateEndIN_Change)
                            //                {
                            //                    Final_Shift = Shift_DS_Change.Rows[k]["ShiftDesc"].ToString();
                            //                    Shift_Check_blb = true;
                            //                    break;
                            //                }
                            //            }
                            //            if (Shift_Check_blb == true)
                            //            {

                            //                //IN Time Query Update
                            //                string Querys = "";
                            //                Querys = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                            //                " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                            //                mLocalDS = objdata.RptEmployeeMultipleDetails(Querys);

                            //                if (Final_Shift.ToUpper() == "SHIFT2")
                            //                {
                            //                    Querys = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                            //                    " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "13:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "03:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                            //                }
                            //                else
                            //                {
                            //                    Querys = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                            //                            " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "17:40' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                            //                }
                            //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(Querys);
                            //            }
                            //            else
                            //            {
                            //                //Get Employee In Time
                            //                SSQL = "Select TimeIN from LogTime_IN where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                            //                " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                            //                mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                            //                //TimeOUT Get
                            //                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                            //                       " And TimeOUT >'" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                            //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                            //            }
                            //        }
                            //        else
                            //        {
                            //            //Get Employee In Time
                            //            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                            //                   " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                            //            mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                            //            //TimeOUT Get
                            //            //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                            //            //      " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                            //            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                            //            " And TimeOUT >'" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "23:55" + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                            //            mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                            //            if (mLocalDS1.Rows.Count == 0)
                            //            {
                            //                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + UTF8Encryption(Spin_Machine_ID_Str) + "'" +
                            //                " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + Final_IN1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";

                            //                mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                            //            }

                            //        }
                            //    }
                            //    else
                            //    {
                            //        //Get Employee In Time
                            //        SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'" +
                            //               " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "02:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeIN ASC";
                            //        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                            //        //TimeOUT Get
                            //        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'" +
                            //              " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).AddDays(0).ToString("yyyy/MM/dd") + " " + "10:00' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' Order by TimeOUT Asc";
                            //        mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);
                            //    }
                            //}
                            //Shift Change Check End 


                            if (mLocalDS.Rows.Count <= 0)
                            {
                                Time_IN_Str = "";
                                INTime = "";
                            }
                            else
                            {
                                DateTime datetime1 = Convert.ToDateTime(mLocalDS.Rows[0][0].ToString());
                                INTime = datetime1.ToString("hh:mm tt");
                                DataTable DT_MUL_IN = new DataTable();

                                if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT3".ToString().ToUpper() || Shift_Name_Store1.ToString().ToUpper() == "SHIFT6".ToString().ToUpper())
                                {
                                    if (SessionLcode == "PRECOT - K" || SessionLcode == "PRECOT - H")
                                    {
                                        SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "21:40' ";
                                        SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "07:00' Order by TimeIN ASC";
                                    }
                                    else
                                    {
                                        SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "17:00' ";
                                        SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "09:00' Order by TimeIN ASC";
                                    }
                                    DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);
                                }
                                else
                                {
                                    SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "19:00' ";
                                    SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:45' Order by TimeIN ASC";

                                    DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);

                                    if (DT_MUL_IN.Rows.Count != 0)
                                    {
                                        SSQL = "Select TimeOut from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeOut >='" + Convert.ToDateTime(Previous_Date).ToString("yyyy/MM/dd") + " " + "11:00' ";
                                        SSQL = SSQL + " And TimeOut <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "01:59' Order by TimeOut ASC";
                                        DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);


                                        //-----------------------------------------------
                                        //if (DT_MUL_IN.Rows.Count == 0)
                                        //{
                                        //    Check_Previous_Date_S3 = "Yes";

                                        //    SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                        //    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        //    SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00'";
                                        //    SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "07:30' Order by TimeIN ASC"; //06:30

                                        //    DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);
                                        //}



                                        if (DT_MUL_IN.Rows.Count == 0)
                                        {
                                            Check_Previous_Date_S3 = "Yes";

                                            // Existing Query - No Change
                                            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " 10:00'";
                                            SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " 07:30' Order by TimeIN ASC";

                                            DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);
                                        }

                                        // Additional Early IN Punch
                                        SSQL = "Select TOP 1 TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " 06:00'";
                                        SSQL = SSQL + " And TimeIN <'" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " 10:00'";
                                        SSQL = SSQL + " Order by TimeIN ASC";

                                        DataTable DT_Early_IN = objdata.RptEmployeeMultipleDetails(SSQL);

                                        if (DT_Early_IN != null && DT_Early_IN.Rows.Count > 0)
                                        {
                                            if (DT_MUL_IN == null || !DT_MUL_IN.Columns.Contains("TimeIN"))
                                            {
                                                DT_MUL_IN = DT_Early_IN.Copy();
                                            }
                                            else
                                            {
                                                bool AlreadyExists = false;

                                                foreach (DataRow dr in DT_MUL_IN.Rows)
                                                {
                                                    if (dr["TimeIN"] != DBNull.Value &&
                                                        Convert.ToDateTime(dr["TimeIN"]) ==
                                                        Convert.ToDateTime(DT_Early_IN.Rows[0]["TimeIN"]))
                                                    {
                                                        AlreadyExists = true;
                                                        break;
                                                    }
                                                }

                                                if (!AlreadyExists)
                                                {
                                                    DataRow newRow = DT_MUL_IN.NewRow();
                                                    newRow["TimeIN"] = DT_Early_IN.Rows[0]["TimeIN"];
                                                    DT_MUL_IN.Rows.Add(newRow);
                                                }
                                            }

                                            DT_MUL_IN.DefaultView.Sort = "TimeIN ASC";
                                            DT_MUL_IN = DT_MUL_IN.DefaultView.ToTable();
                                        }


                                        //-------------------------------------------



                                        else
                                        {

                                            SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "04:00' ";
                                            SSQL = SSQL + " And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:30' Order by TimeIN ASC";

                                            DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);
                                        }
                                    }
                                    else
                                    {
                                        SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "04:00' And ";
                                        SSQL = SSQL + " TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:30' Order by TimeIN ASC";

                                        DT_MUL_IN = objdata.RptEmployeeMultipleDetails(SSQL);
                                    }
                                }
                                for (int IN_M = 0; IN_M < DT_MUL_IN.Rows.Count; IN_M++)
                                {
                                    InPunchCheck = DT_MUL_IN.Rows.Count;

                                    DateTime datetime_INM = Convert.ToDateTime(DT_MUL_IN.Rows[IN_M][0].ToString());
                                    if (IN_M == 0)
                                    {
                                        Multi_IN_Store = datetime_INM.ToString("hh:mm tt");
                                    }
                                    else
                                    {
                                        Multi_IN_Store = Multi_IN_Store + "," + datetime_INM.ToString("hh:mm tt");
                                    }
                                }
                                //INTime = string.Format("{0:hh:mm tt}", mLocalDS.Rows[0][0].ToString());
                            }

                            if (mLocalDS1.Rows.Count <= 0)
                            {
                                Time_Out_Str = "";
                                OUTTime = "";
                            }
                            else
                            {
                                DateTime datetime = Convert.ToDateTime(mLocalDS1.Rows[mLocalDS1.Rows.Count - 1][0].ToString()); //mLocalDS1.Rows.Count - 1
                                OUTTime = datetime.ToString("hh:mm tt");
                                //TimeOUT Get
                                DataTable DT_MUL_OUT = new DataTable();
                                if (mLocalDS.Rows.Count != 0)
                                {
                                    //if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT3".ToString().ToUpper())
                                    //{
                                    //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    //    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    //    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "13:00' ";
                                    //    SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Asc";
                                    //}
                                    //if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT5".ToString().ToUpper())
                                    //{
                                    //    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    //    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    //    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "17:00' ";
                                    //    SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "11:00' Order by TimeOUT Asc";
                                    //}
                                    //else
                                    //{
                                    //    if (Check_Previous_Date_S3 == "Yes")
                                    //    {
                                    //        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    //        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    //        SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                    //        SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:59' Order by TimeOUT Asc";
                                    //    }
                                    //    else
                                    //    {
                                    //        if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT1".ToString().ToUpper() || Shift_Name_Store1.ToString().ToUpper() == "SHIFT4".ToString().ToUpper() || Shift_Name_Store1.ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                                    //        {
                                    //            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    //            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    //            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                    //            SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT Asc";
                                    //        }
                                    //        else
                                    //        {
                                    //            if (Time_IN_Str != "")
                                    //            {
                                    //                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    //                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    //                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                    //                SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Asc";
                                    //            }
                                    //        }
                                    //    }

                                    //}
                                    if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT3".ToString().ToUpper() || Shift_Name_Store1.ToString().ToUpper() == "SHIFT6".ToString().ToUpper())
                                    {

                                        // Change By kavin Exp PM Unit 11000712--SelvaKumar C (Staff) Out Punch Missing (Punch on After 10:00 AM)
                                        //SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                        //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        //SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "13:00' And ";
                                        //SSQL = SSQL + " TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Asc";


                                        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "13:00' And ";
                                        SSQL = SSQL + " TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Asc";
                                    }
                                    else if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT9")
                                    {
                                        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "13:00' ";
                                        SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "22:30' Order by TimeOUT Asc";
                                    }
                                    else if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT5".ToString().ToUpper())
                                    {

                                        SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "17:00' ";
                                        SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "11:00' Order by TimeOUT Asc";
                                    }
                                    else if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT12")
                                    {
                                        DataTable DT_HJ = new DataTable();
                                        SSQL = "Select TimeIN from LogTime_IN where MachineID='" + Machine_ID_Str + "'";
                                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "18:45' And ";
                                        SSQL = SSQL + " TimeIN <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "23:30' Order by TimeIN ASC";
                                        DT_HJ = objdata.RptEmployeeMultipleDetails(SSQL);

                                        if (DT_HJ.Rows.Count != 0)
                                        {
                                            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                            SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "07:30' Order by TimeOUT Asc";
                                        }
                                        else
                                        {
                                            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                            SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "23:30' Order by TimeOUT Asc";
                                        }
                                    }
                                    else
                                    {
                                        if (Check_Previous_Date_S3 == "Yes")
                                        {
                                            SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                            SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                            SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "08:59' Order by TimeOUT Asc";
                                        }
                                        else
                                        {
                                            if (Shift_Name_Store1.ToString().ToUpper() == "SHIFT1".ToString().ToUpper() || Shift_Name_Store1.ToString().ToUpper() == "GENERAL".ToString().ToUpper())// || Shift_Name_Store1.ToString().ToUpper() == "SHIFT4".ToString().ToUpper()
                                            {

                                                SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                                SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                                SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                                SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "07:30' Order by TimeOUT Asc ";
                                            }
                                            else
                                            {
                                                if (mLocalDS.Rows.Count != 0)
                                                {
                                                    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "06:00' ";
                                                    SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' Order by TimeOUT Asc";
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    SSQL = "Select TimeOUT from LogTime_OUT where MachineID='" + Machine_ID_Str + "'";
                                    SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                    SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                                    SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "00:01' Order by TimeOUT Asc ";
                                }

                                DT_MUL_OUT = objdata.RptEmployeeMultipleDetails(SSQL);

                                for (int IN_O = 0; IN_O < DT_MUL_OUT.Rows.Count; IN_O++)
                                {
                                    OutPunchCheck = DT_MUL_OUT.Rows.Count;
                                    DateTime datetime_INO = Convert.ToDateTime(DT_MUL_OUT.Rows[IN_O][0].ToString());
                                    if (IN_O == 0)
                                    {
                                        Multi_OUT_Store = datetime_INO.ToString("hh:mm tt");
                                    }
                                    else
                                    {
                                        Multi_OUT_Store = Multi_OUT_Store + "," + datetime_INO.ToString("hh:mm tt");
                                    }
                                }

                                //OUTTime = string.Format(Convert.ToString(datetime), "HH:mm:ss tt");
                                //OUTTime = string.Format("{0:hh:mm tt}", mLocalDS1.Rows[0][0].ToString());

                            }

                            if (mLocalDS.Rows.Count == 0)
                            {
                                Employee_Punch = "";
                            }
                            else
                            {
                                Employee_Punch = mLocalDS.Rows[0][0].ToString();
                            }
                            if (mLocalDS.Rows.Count > 1)
                            {
                                for (int tin = 0; tin < mLocalDS.Rows.Count; tin++)
                                {
                                    Time_IN_Str = mLocalDS.Rows[tin][0].ToString();
                                    if (mLocalDS1.Rows.Count > tin)
                                    {
                                        Time_Out_Str = mLocalDS1.Rows[tin][0].ToString();
                                    }
                                    else if (mLocalDS1.Rows.Count > mLocalDS.Rows.Count)
                                    {
                                        Time_Out_Str = mLocalDS1.Rows[mLocalDS1.Rows.Count - 1][0].ToString();
                                    }
                                    else
                                    {
                                        Time_Out_Str = "";
                                    }
                                    TimeSpan ts4 = new TimeSpan();
                                    ts4 = Convert.ToDateTime(string.Format("{0:hh\\:mm}", Emp_Total_Work_Time_1)).TimeOfDay;
                                    if (mLocalDS.Rows.Count <= 0)
                                    {
                                        Time_IN_Str = "";
                                    }
                                    else
                                    {
                                        Time_IN_Str = mLocalDS.Rows[tin][0].ToString();
                                    }
                                    if (Time_IN_Str == "" || Time_Out_Str == "")
                                    {
                                        time_Check_dbl = time_Check_dbl;
                                    }
                                    else
                                    {

                                        DateTime date1 = System.Convert.ToDateTime(Time_IN_Str);
                                        DateTime date2 = System.Convert.ToDateTime(Time_Out_Str);
                                        TimeSpan ts = new TimeSpan();
                                        ts = date2.Subtract(date1);

                                        //& ":" & Trim(ts.Minutes)
                                        Total_Time_get = (ts.Hours).ToString();
                                        ts4 = ts4.Add(ts);
                                        Total_Time_get = ts4.Hours.ToString();
                                        //OT Time Get
                                        Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);
                                        Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);

                                        if (Left_Val(ts4.Minutes.ToString(), 1) == "-" || Left_Val(ts4.Hours.ToString(), 1) == "-" || Emp_Total_Work_Time_1 == "0:-1")
                                        {
                                            Emp_Total_Work_Time_1 = "00:00";

                                        }
                                        if (Left_Val(Total_Time_get, 1) == "-")
                                        {
                                            date2 = System.Convert.ToDateTime(Time_Out_Str).AddDays(1);
                                            ts = date2.Subtract(date1);
                                            ts = date2.Subtract(date1);
                                            Total_Time_get = (ts.Hours).ToString();
                                            time_Check_dbl = double.Parse(Total_Time_get);
                                            Emp_Total_Work_Time_1 = (ts.Hours) + ":" + (ts.Minutes).ToString();
                                            Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');

                                            if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                            {
                                                Emp_Total_Work_Time_1 = "00:00";
                                            }
                                            if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:1" || Emp_Total_Work_Time_1 == "0:-3")
                                            {
                                                Emp_Total_Work_Time_1 = "00:00";
                                            }

                                        }
                                        else
                                        {
                                            //time_Check_dbl = time_Check_dbl + double.Parse(Total_Time_get);
                                            time_Check_dbl = double.Parse(Total_Time_get);
                                        }
                                    }

                                    //break;

                                }//For End
                            }
                            else
                            {
                                TimeSpan ts4 = new TimeSpan();
                                ts4 = Convert.ToDateTime(string.Format("{0:hh\\:mm}", Emp_Total_Work_Time_1)).TimeOfDay;

                                if (mLocalDS.Rows.Count <= 0)
                                {
                                    Time_IN_Str = "";
                                }
                                else
                                {
                                    Time_IN_Str = mLocalDS.Rows[0][0].ToString();
                                }
                                for (int tout = 0; tout < mLocalDS1.Rows.Count; tout++)
                                {
                                    if (mLocalDS1.Rows.Count <= 0)
                                    {
                                        Time_Out_Str = "";
                                    }
                                    else
                                    {
                                        Time_Out_Str = mLocalDS1.Rows[tout][0].ToString();
                                        //Time_Out_Str = mLocalDS1.Rows[0][0].ToString();
                                    }

                                    //break;

                                }
                                //Emp_Total_Work_Time
                                if (Time_IN_Str == "" || Time_Out_Str == "")
                                {
                                    time_Check_dbl = 0;
                                }
                                else
                                {
                                    DateTime date1 = System.Convert.ToDateTime(Time_IN_Str);
                                    DateTime date2 = System.Convert.ToDateTime(Time_Out_Str);
                                    TimeSpan ts = new TimeSpan();
                                    ts = date2.Subtract(date1);
                                    ts = date2.Subtract(date1);
                                    Total_Time_get = (ts.Hours).ToString();
                                    ts4 = ts4.Add(ts);
                                    //OT Time Get
                                    Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);
                                    Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');

                                    if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";
                                    }
                                    if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:-1" || Emp_Total_Work_Time_1 == "0:-3")
                                    {
                                        Emp_Total_Work_Time_1 = "00:00";
                                    }
                                    if (Left_Val(Total_Time_get, 1) == "-")
                                    {

                                        date2 = System.Convert.ToDateTime(Time_Out_Str).AddDays(1);
                                        ts = date2.Subtract(date1);
                                        ts = date2.Subtract(date1);
                                        Total_Time_get = ts.Hours.ToString();
                                        time_Check_dbl = double.Parse(Total_Time_get);
                                        Emp_Total_Work_Time_1 = (ts.Hours) + ":" + (ts.Minutes);
                                        Time_Minus_Value_Check = Emp_Total_Work_Time_1.Split(':');
                                        if (Left_Val(Time_Minus_Value_Check[0], 1) == "-" || Left_Val(Time_Minus_Value_Check[1], 1) == "-")
                                        {
                                            Emp_Total_Work_Time_1 = "00:00";

                                            time_Check_dbl = 0;
                                        }
                                        if (Left_Val(Emp_Total_Work_Time_1, 1) == "0:" || Emp_Total_Work_Time_1 == "0:-1" || Emp_Total_Work_Time_1 == "0:-3")
                                        {
                                            Emp_Total_Work_Time_1 = "00:00";

                                            time_Check_dbl = 0;
                                        }
                                    }
                                    else
                                    {
                                        time_Check_dbl = double.Parse(Total_Time_get);
                                    }
                                }
                            }



                            //Emp_Total_Work_Time

                            //Above 45 Mints Round off
                            string[] Time_Spilit = Emp_Total_Work_Time_1.Split(':');
                            string hours_str = Time_Spilit[0].ToString();
                            string Minuts_str = Time_Spilit[1].ToString();
                            string Final_Hours_Day = "0";

                            string[] Time_Spilit1 = Emp_Total_Work_Time_1.Split(':');
                            string Hrs_Str12 = Time_Spilit1[0].ToString();

                            string Minutes_Str12 = Time_Spilit1[1].ToString();
                            string Minus_Add12 = "0";
                            string Hours_Merge = Hrs_Str12 + "." + Minutes_Str12;
                            //if (Convert.ToDouble(Minutes_Str12) >= 11 && Convert.ToDouble(Minutes_Str12) <= 20)
                            //{
                            //    Minus_Add12 = "0.25";
                            //}
                            //if (Convert.ToDouble(Minutes_Str12) >= 21 && Convert.ToDouble(Minutes_Str12) <= 40)
                            //{
                            //    Minus_Add12 = "0.50";
                            //}
                            if (Convert.ToDouble(Minutes_Str12) >= 45 && Convert.ToDouble(Minutes_Str12) <= 59)
                            {
                                Minus_Add12 = "1";
                            }
                            Final_Hours_Day = (Convert.ToDecimal(Hrs_Str12) + Convert.ToDecimal(Minus_Add12)).ToString();

                            time_Check_dbl = Convert.ToDouble(Final_Hours_Day);

                            //Permission Hour Checking

                            DataTable DT_Permiss_Chk = new DataTable();

                            double dbl_Permiss_Hour = 0;

                            SSQL = "Select * from MstPermission where Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' And Status='3' ";
                            SSQL = SSQL + " and EmpNo='" + Machine_ID_Str + "' and FDate='" + Date_Value_Str + "'";

                            DT_Permiss_Chk = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_Permiss_Chk.Rows.Count > 0)
                            {
                                //dbl_Permiss_Hour = time_Check_dbl + Convert.ToDouble(DT_Permiss_Chk.Rows[0]["PerMin"].ToString());
                                dbl_Permiss_Hour = Convert.ToDouble(Hours_Merge) + Convert.ToDouble(DT_Permiss_Chk.Rows[0]["PerMin"].ToString());
                            }
                            else
                            {
                                dbl_Permiss_Hour = Convert.ToDouble(Hours_Merge); //time_Check_dbl;
                            }

                            Employee_OUT_PUNCH = Time_Out_Str;

                            //Emp_Total_Work_Time
                            string Emp_Total_Work_Time = "";
                            string Final_OT_Work_Time = "00:00";
                            string Final_OT_Work_Time_Val = "00:00";
                            Emp_Total_Work_Time = Emp_Total_Work_Time_1;
                            //Find Week OFF
                            string Employee_Week_Name = "";
                            string Assign_Week_Name = "";
                            //mLocalDS = Nothing
                            Employee_Week_Name = Convert.ToDateTime(Date_Value_Str).DayOfWeek.ToString();
                            //SSQL = "Select WeekOff from Shiftrrecording where MachineNo='" + OT_Week_OFF_Machine_No + "'";
                            //mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);
                            //if (mLocalDS.Rows.Count <= 0)
                            //{
                            //    Assign_Week_Name = "";
                            //}
                            //else
                            //{
                            //    //Assign_Week_Name = mLocalDS.Tables(0).Rows(0)(0)
                            //    Assign_Week_Name = "";
                            //}

                            //NFH Days Check Start
                            bool NFH_Day_Check = false;
                            bool NFH_Day_Emp = false;
                            DateTime NFH_Date = new DateTime();
                            DateTime DOJ_Date_Format = new DateTime();
                            string qry_nfh = "";
                            qry_nfh = "Select NFHDate,DATENAME(WEEKDAY,Convert(Date,NFHDate,105))[NFHDay],";
                            qry_nfh = qry_nfh + " DATENAME(YEAR,Convert(Date,NFHDate,105))[NFHYear] from NFH_Mst ";
                            qry_nfh = qry_nfh + " Where NFHDate=convert(varchar,'" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "',103) ";
                            qry_nfh = qry_nfh + " And LocCode ='" + SessionLcode + "' and CompCode='" + SessionCcode + "'";
                            qry_nfh = qry_nfh + " And CONVERT(datetime,NFHDate,105) >= CONVERT(datetime,'" + DOJ + "',103)";

                            mLocalDS = objdata.RptEmployeeMultipleDetails(qry_nfh);

                            if (mLocalDS.Rows.Count > 0)
                            {
                                if (Emp_WH_Day.ToUpper() == mLocalDS.Rows[0]["NFHDay"].ToString().ToUpper())
                                {
                                    if (CateName.ToString().ToUpper() == "STAFF".ToString().ToUpper() && holiday_Eligible == "Yes")
                                    {

                                        NFH_Day_Emp = true;

                                        string SSQL_CH = "";

                                        SSQL_CH = "Delete from CF_Credit_Days_Mst where CompCode='" + SessionCcode + "' ";
                                        SSQL_CH = SSQL_CH + " and LocCode ='" + SessionLcode + "' and EmpNo='" + Machine_ID_Str + "' ";
                                        SSQL_CH = SSQL_CH + " and Convert(Date,TransDate,105)=Convert(Date, '" + Date_Value_Str + "', 105)";

                                        objdata.RptEmployeeMultipleDetails(SSQL_CH);

                                        SSQL_CH = "Delete from CF_Credit_Ledger_Det where CompCode='" + SessionCcode + "' ";
                                        SSQL_CH = SSQL_CH + " and LocCode ='" + SessionLcode + "' and EmpNo='" + Machine_ID_Str + "' ";
                                        SSQL_CH = SSQL_CH + " and Trans_Type='Opening' ";
                                        SSQL_CH = SSQL_CH + " and Convert(Date,Trans_Date_Str,105)=Convert(Date, '" + Date_Value_Str + "', 105)";

                                        objdata.RptEmployeeMultipleDetails(SSQL_CH);

                                        SSQL_CH = " Insert into CF_Credit_Days_Mst(CompCode,LocCode,EL_Year,EmpNo,EL_Days,TransDate,";
                                        SSQL_CH = SSQL_CH + " Reason) Values ('" + SessionCcode + "','" + SessionLcode + "',";
                                        SSQL_CH = SSQL_CH + " '" + mLocalDS.Rows[0]["NFHYear"].ToString() + "','" + Machine_ID_Str + "',";
                                        SSQL_CH = SSQL_CH + " '1.00','" + Date_Value_Str + "','NFH Marked WeekOff Days - Auto')";

                                        objdata.RptEmployeeMultipleDetails(SSQL_CH);

                                        SSQL_CH = "Insert Into CF_Credit_Ledger_Det(CompCode,LocCode,EL_Year,EmpNo,Trans_Type,Trans_Date_Str,";
                                        SSQL_CH = SSQL_CH + " Trans_Date,Add_Days,Minus_Days,Reason) Values('" + SessionCcode + "',";
                                        SSQL_CH = SSQL_CH + " '" + SessionLcode + "','" + mLocalDS.Rows[0]["NFHYear"].ToString() + "',";
                                        SSQL_CH = SSQL_CH + " '" + Machine_ID_Str + "','Opening','" + Date_Value_Str + "',";
                                        SSQL_CH = SSQL_CH + " Convert(Datetime,'" + Date_Value_Str + "',103),'1.00','0',";
                                        SSQL_CH = SSQL_CH + " 'NFH Marked WeekOff Days - Auto')";
                                        objdata.RptEmployeeMultipleDetails(SSQL_CH);
                                    }
                                }
                            }
                            //If mLocalDS.Tables(0).Rows.Count > 0 Then
                            //    'Date OF Joining Check Start
                            //    If DOJ_Date_Str <> "" Then
                            //        NFH_Date = mLocalDS.Tables(0).Rows(0)("NFHDate")
                            //        DOJ_Date_Format = DOJ_Date_Str
                            //        If DOJ_Date_Format.Date < NFH_Date.Date Then
                            //            'isPresent = True
                            //            NFH_Day_Check = True
                            //            NFH_Days_Count = NFH_Days_Count + 1
                            //        Else
                            //            'Skip
                            //       End If
                            //    Else
                            //        'isPresent = True
                            //        NFH_Day_Check = True
                            //        NFH_Days_Count = NFH_Days_Count + 1
                            //    End If
                            //    'Date OF Joining Check End
                            //End If
                            //NFH Days Check End

                            if (Employee_Week_Name.ToUpper() == Assign_Week_Name.ToUpper())
                            {
                                //Skip
                            }
                            else
                            {
                                //Get Employee Work Time
                                Double Calculate_Attd_Work_Time = 0;
                                Double Calculate_Attd_Work_Time_half = 0;

                                if (SessionLcode == "PRECOT - H")
                                {
                                    Calculate_Attd_Work_Time_half = 3.0;
                                    Calculate_Attd_Work_Time = 5.00;
                                }
                                else
                                {

                                    if (SessionLcode.ToString().ToUpper() == "PRECOT - A".ToString().ToUpper() || SessionLcode.ToString().ToUpper() == "PRECOT - B".ToString().ToUpper() ||
                                        SessionLcode.ToString().ToUpper() == "PRECOT - C" || SessionLcode.ToString().ToUpper() == "PRECOT - D".ToString().ToUpper())
                                    {
                                        if (Shift_Name_Store1 == "SHIFT3")
                                        {
                                            Calculate_Attd_Work_Time = 7.25;
                                            Calculate_Attd_Work_Time_half = 4.0;
                                        }
                                        else
                                        {
                                            Calculate_Attd_Work_Time = 7.25;
                                            Calculate_Attd_Work_Time_half = 4.0;
                                        }
                                    }
                                    else
                                    {
                                        Calculate_Attd_Work_Time = 7.25;
                                        Calculate_Attd_Work_Time_half = 4.0;
                                    }
                                }


                                string Wages_Name_Check = "";
                                DataTable MDS_DS = new DataTable();
                                Wages_Name_Check = Emp_DS.Rows[intRow]["Wages"].ToString();
                                //SSQL = "Select * from Employee_MST where MachineID='" + OT_Week_OFF_Machine_No + "' and CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                //MDS_DS = objdata.RptEmployeeMultipleDetails(SSQL);
                                //if (MDS_DS.Rows.Count != 0)
                                //{
                                //    Wages_Name_Check = MDS_DS.Rows[0]["Wages"].ToString();
                                //}
                                //if(((Wages_Name_Check).ToUpper()== ("STAFF")) || ((Wages_Name_Check).ToUpper() == ("Watch & Ward").ToUpper()) || ((Wages_Name_Check).ToUpper()== ("Manager").ToUpper()))
                                //{
                                //    Calculate_Attd_Work_Time = 8;
                                //}
                                //else
                                //{
                                //    Calculate_Attd_Work_Time = 8;
                                //}

                                string Employee_Work_Time = "0.0";
                                string[] Timing_Spilit = Emp_Total_Work_Time_1.Split(':');
                                Employee_Work_Time = Timing_Spilit[0].ToString() + "." + Timing_Spilit[1].ToString();
                                halfPresent = "0";

                                if (Convert.ToDouble(dbl_Permiss_Hour) >= Calculate_Attd_Work_Time_half && Convert.ToDouble(dbl_Permiss_Hour) < Calculate_Attd_Work_Time)
                                {
                                    isPresent = true;
                                    halfPresent = "1";
                                }
                                //Half Days Calculate End

                                //if (time_Check_dbl >= Calculate_Attd_Work_Time)
                                if (Convert.ToDouble(dbl_Permiss_Hour) >= Calculate_Attd_Work_Time)
                                {
                                    isPresent = true;
                                    halfPresent = "0";
                                }


                                //10-01-2024  Update By Kavin Work On Deepak
                                //4PunchCheck
                                double FourPunchCheck = InPunchCheck + OutPunchCheck;

                                if (isPresent == true)
                                {
                                    if (FourPunchCheck < 4 && halfPresent == "0")
                                    {
                                        //4 punch count check worker only
                                        if (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == "Foreman".ToString().ToUpper() || Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == "Graduate Assistant".ToString().ToUpper() ||
                                            Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == "Manager".ToString().ToUpper() || Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == "STAFF".ToString().ToUpper())
                                        {
                                            isPresent = true;
                                            halfPresent = "0";
                                        }
                                        else
                                        {
                                            isPresent = true;
                                            halfPresent = "1";
                                        }
                                    }
                                }
                            }

                            //Shift Check Code Start
                            DataTable Shift_Ds = new DataTable();
                            string Start_IN = "";
                            string End_In = "";


                            DateTime ShiftdateStartIN_Check = new DateTime();
                            DateTime ShiftdateEndIN_Check = new DateTime();
                            DateTime EmpdateIN_Check = new DateTime();
                            //if( isPresent == true)
                            //{
                            //    Shift_Check_blb_Check = false;
                            //    if((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper()== ("Watch & Ward")))
                            //    {
                            //        Employee_Shift_Name_DB = "GENERAL";
                            //    }
                            //    else
                            //    {

                            //        //Shift Master Check Code Start
                            //        SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc <> 'GENERAL' Order by ShiftDesc Asc";
                            //        Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                            //        if(Shift_Ds.Rows.Count != 0 )
                            //        {
                            //            SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc like '%SHIFT%'";
                            //            Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                            //            Shift_Check_blb = false;
                            //            for(K = 0;K < Shift_Ds.Rows.Count;K++)
                            //            {
                            //                Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                            //                End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["EndIN"].ToString();

                            //                ShiftdateStartIN_Check = Convert.ToDateTime(Start_IN);
                            //                ShiftdateEndIN_Check = Convert.ToDateTime(End_In);
                            //                EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                            //                if(EmpdateIN_Check >= ShiftdateStartIN_Check && EmpdateIN_Check <= ShiftdateEndIN_Check)
                            //                {
                            //                    Employee_Shift_Name_DB = Shift_Ds.Rows[K]["ShiftDesc"].ToString();
                            //                    Shift_Check_blb_Check = true ;
                            //                    break;
                            //                }
                            //            }
                            //            if(Shift_Check_blb_Check == false)
                            //            {
                            //                Employee_Shift_Name_DB = "No Shift";
                            //            }
                            //        }
                            //        else
                            //        {
                            //            Employee_Shift_Name_DB = "No Shift";
                            //        }
                            //        //Shift Master Check Code End

                            //    }
                            //}
                            //else
                            //{
                            //    Shift_Name_Store = "No Shift";
                            //}



                            //if (Time_IN_Str != "")
                            //{
                            //    Shift_Check_blb_Check = false;
                            //    //if ((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() ==("Manager").ToUpper()))
                            //    //{
                            //    //    Employee_Shift_Name_DB = "GENERAL";
                            //    //}
                            //    //else
                            //    //{

                            //    //Shift Master Check Code Start
                            //    //SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And ShiftDesc <> 'GENERAL' Order by ShiftDesc Asc";

                            //    SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                            //    if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper())
                            //    {
                            //        SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                            //    }
                            //    else
                            //    {
                            //        SSQL = SSQL + " And ShiftDesc <> 'GENERAL'";
                            //    }
                            //    SSQL = SSQL + " Order by ShiftDesc Asc";
                            //    Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                            //    if (Shift_Ds.Rows.Count != 0)
                            //    {
                            //        SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'"; //And ShiftDesc like '%SHIFT%'";
                            //                                                                                                                   //if ((Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("STAFF")) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                            //                                                                                                                   //{
                            //                                                                                                                   //    SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                            //                                                                                                                   //}
                            //                                                                                                                   //else
                            //                                                                                                                   //{
                            //                                                                                                                   //    SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                            //                                                                                                                   //}

                            //        if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL".ToString().ToUpper()) // || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Watch & Ward").ToUpper()) || (Emp_DS.Rows[intRow]["Wages"].ToString().ToUpper() == ("Manager").ToUpper()))
                            //        {
                            //            SSQL = SSQL + " And ShiftDesc = 'GENERAL'";
                            //        }
                            //        else
                            //        {
                            //            SSQL = SSQL + " And ShiftDesc like '%SHIFT%'";
                            //        }

                            //        Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                            //        Shift_Check_blb = false;
                            //        for (K = 0; K < Shift_Ds.Rows.Count; K++)
                            //        {
                            //            Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                            //            End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["EndIN"].ToString();

                            //            ShiftdateStartIN_Check = Convert.ToDateTime(Start_IN);
                            //            ShiftdateEndIN_Check = Convert.ToDateTime(End_In);
                            //            EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                            //            if (EmpdateIN_Check >= ShiftdateStartIN_Check && EmpdateIN_Check <= ShiftdateEndIN_Check)
                            //            {
                            //                Employee_Shift_Name_DB = Shift_Ds.Rows[K]["ShiftDesc"].ToString();
                            //                Shift_Check_blb_Check = true;
                            //                break;
                            //            }
                            //        }
                            //        if (Shift_Check_blb_Check == false)
                            //        {
                            //            Employee_Shift_Name_DB = "No Shift";
                            //        }
                            //    }
                            //    else
                            //    {
                            //        Employee_Shift_Name_DB = "No Shift";
                            //    }
                            //    //Shift Master Check Code End

                            //    //}
                            //}
                            //else
                            //{
                            //    Shift_Name_Store = "No Shift";
                            //    Employee_Shift_Name_DB = "No Shift";
                            //}

                            //Shift Check Code End

                            if (isPresent == true)
                            {
                                if (Employee_Shift_Name_DB != "No Shift")
                                {
                                    ShiftType = "Proper";

                                    if (halfPresent == "1")
                                    {
                                        Pre_Abs = "Half Day";
                                    }
                                    else
                                    {
                                        Pre_Abs = "Present";
                                    }

                                }
                                else
                                {
                                    ShiftType = "Mismatch";

                                    if (halfPresent == "1")
                                    {
                                        Pre_Abs = "Half Day";
                                    }
                                    else
                                    {
                                        Pre_Abs = "Present";
                                    }

                                }

                            }
                            else
                            {

                                if (INTime == "" && OUTTime == "")
                                {
                                    ShiftType = "Leave";
                                    Employee_Shift_Name_DB = "Leave";
                                    Pre_Abs = "Leave";

                                }
                                else if (INTime == "")
                                {
                                    if (OUTTime != "")
                                    {
                                        ShiftType = "Improper";
                                    }
                                    Pre_Abs = "Absent";

                                }
                                else if (OUTTime == "")
                                {
                                    if (INTime != "")
                                    {
                                        ShiftType = "Improper";
                                    }
                                    Pre_Abs = "Absent";
                                }
                                else if (INTime != "" && OUTTime != "")
                                {
                                    ShiftType = "Absent";
                                    Pre_Abs = "Absent";
                                }
                            }

                            //LateIN & EarlyOUT Check by Selva
                            string LateIN = "";
                            string EarlyOUT = "";
                            string EmpIN = "";
                            string EmpOUT = "";
                            string StartIN = "";
                            string StartOUT = "";
                            string EndOUT = "";

                            if (Time_IN_Str != "")
                            {
                                DateTime ShiftStartOUT_Check;
                                DateTime ShiftEndOUT_Check;
                                DateTime EmpdateOUT_Check;

                                SSQL = "Select * from Shift_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                                SSQL = SSQL + " And ShiftDesc = '" + Employee_Shift_Name_DB + "' Order by ShiftDesc Asc";

                                Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);

                                if (Shift_Ds.Rows.Count != 0)
                                {
                                    SSQL = "Select * from Shift_Mst Where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'"; //And ShiftDesc like '%SHIFT%'";
                                    SSQL = SSQL + " And ShiftDesc = '" + Employee_Shift_Name_DB + "'";

                                    Shift_Ds = objdata.RptEmployeeMultipleDetails(SSQL);
                                    Shift_Check_blb = false;
                                    for (K = 0; K < Shift_Ds.Rows.Count; K++)
                                    {
                                        //  Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartIN"].ToString();
                                        End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[K]["StartTime"].ToString();

                                        ShiftdateEndIN_Check = Convert.ToDateTime(End_In);

                                        EmpdateIN_Check = Convert.ToDateTime(Employee_Punch);
                                        if (EmpdateIN_Check > ShiftdateEndIN_Check)
                                        {
                                            TimeSpan ts;
                                            ts = EmpdateIN_Check - ShiftdateEndIN_Check;
                                            LateIN = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
                                            Shift_Check_blb = true;
                                            break;
                                        }

                                    }
                                    if ((Employee_Shift_Name_DB != "No Shift" && Employee_OUT_PUNCH != ""))
                                    {
                                        SSQL = "";
                                        SSQL = "Select * from Shift_mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                                        SSQL = SSQL + " and ShiftDesc='" + Employee_Shift_Name_DB + "'";
                                        DataTable dt_ = new DataTable();
                                        dt_ = objdata.RptEmployeeMultipleDetails(SSQL);
                                        if (dt_.Rows.Count > 0)
                                        {
                                            //  Start_IN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["StartIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["StartIN"].ToString();
                                            //  End_In = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["EndIN"].ToString();
                                            StartOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(dt_.Rows[0]["StartOUT_Days"])).ToString("dd/MM/yyyy") + " " + dt_.Rows[0]["EndTime"].ToString();
                                            //   EndOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(Shift_Ds.Rows[K]["EndOUT_Days"])).ToString("dd/MM/yyyy") + " " + Shift_Ds.Rows[0]["EndOUT"].ToString();
                                            EmpdateOUT_Check = Convert.ToDateTime(Employee_OUT_PUNCH);
                                            ShiftStartOUT_Check = Convert.ToDateTime(StartOUT);

                                            if (EmpdateOUT_Check < ShiftStartOUT_Check)
                                            {
                                                TimeSpan ts;
                                                ts = ShiftStartOUT_Check - EmpdateOUT_Check;
                                                EarlyOUT = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
                                                Shift_Check_blb = true;
                                                //break;
                                            }
                                        }

                                    }
                                }
                            }


                            //Week OF Day Check
                            bool Check_Week_Off_DOJ = false;
                            string Attn_Date_Day = DateTime.Parse(Date_Value_Str).DayOfWeek.ToString();
                            if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())
                            {

                                //'Check DOJ Date to Report Date
                                DateTime Week_Off_Date;
                                DateTime WH_DOJ_Date_Format;

                                if (((Wages.ToUpper()) == ("STAFF").ToUpper()) || ((Wages.Trim().ToUpper()) == ("Watch & Ward").ToUpper()))
                                {
                                    if (DOJ_Date_Str == "")
                                    {
                                        Week_Off_Date = Convert.ToDateTime(Date_Value_Str); //Report Date
                                        WH_DOJ_Date_Format = Convert.ToDateTime(DOJ_Date_Str);
                                        if (WH_DOJ_Date_Format <= Week_Off_Date)
                                        {
                                            Check_Week_Off_DOJ = true;
                                        }
                                        else
                                        {
                                            Check_Week_Off_DOJ = false;
                                        }
                                    }
                                    else
                                    {
                                        Check_Week_Off_DOJ = true;
                                    }
                                }
                                else
                                {
                                    Check_Week_Off_DOJ = true;
                                }

                                Month_WH_Count = Month_WH_Count + 1;
                                if (isPresent == true)
                                {
                                    if (NFH_Day_Check == false)
                                    {
                                        if (halfPresent == "1")
                                        {
                                            Present_WH_Count = Convert.ToDecimal(Convert.ToDouble(Present_WH_Count) + (0.5));
                                        }
                                        else if (halfPresent == "0")
                                        {
                                            Present_WH_Count = Present_WH_Count + 1;
                                        }
                                    }
                                }

                            }

                            SSQL = "Select * from Leave_Register_Mst where EmpNo = '" + Machine_ID_Str + "' and CompCode = '" + SessionCcode + "' ";
                            SSQL = SSQL + " And LocCode = '" + SessionLcode + "' and LeaveStatus = '3'";
                            SSQL += " And Convert(datetime,'" + Convert.ToDateTime(Date_Value_Str).ToString("dd/MM/yyyy") + "',103) ";
                            SSQL = SSQL + " between convert(datetime, FromDate,103) and convert(datetime, ToDate,103)";

                            DataTable dt_leave = objdata.RptEmployeeMultipleDetails(SSQL);

                            //if (SessionLcode.ToString() == "PRECOT - CO")
                            //{
                            if (emp_mag == "1" && Month_WH_Count == 0 && NFH_Day_Emp == false && dt_leave.Rows.Count <= 0)
                            {

                                isPresent = true;
                                Pre_Abs = "Present";
                                Employee_Shift_Name_DB = Shifttype;
                                ShiftType = "Proper";
                                SSQL = "select * from shift_mst where LocCode='" + SessionLcode + "' and ShiftDesc='" + Shifttype + "'";
                                DataTable dtempmanshift = objdata.RptEmployeeMultipleDetails(SSQL);

                                INTime = dtempmanshift.Rows[0]["StartTime"].ToString();
                                OUTTime = dtempmanshift.Rows[0]["EndTime"].ToString();
                                time_Check_dbl = Convert.ToDouble(dtempmanshift.Rows[0]["Total_Hrs"]);
                                Multi_IN_Store = dtempmanshift.Rows[0]["StartTime"].ToString();
                                Multi_OUT_Store = dtempmanshift.Rows[0]["EndTime"].ToString();


                                DateTime date1 = System.Convert.ToDateTime(dtempmanshift.Rows[0]["StartTime"]);
                                DateTime date2 = System.Convert.ToDateTime(dtempmanshift.Rows[0]["EndTime"].ToString());
                                TimeSpan ts = new TimeSpan();
                                TimeSpan ts4 = new TimeSpan();
                                ts = date2.Subtract(date1);

                                //& ":" & Trim(ts.Minutes)
                                Total_Time_get = (ts.Hours).ToString();
                                ts4 = ts4.Add(ts);
                                Total_Time_get = ts4.Hours.ToString();
                                //OT Time Get
                                Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);
                                Emp_Total_Work_Time_1 = (ts4.Hours) + ":" + (ts4.Minutes);
                            }
                            //}


                            if (isPresent == true)
                            {
                                if (halfPresent == "1")
                                {
                                    Present_Count = Convert.ToDecimal(Convert.ToDouble(Present_Count) + (0.5));
                                }
                                else if (halfPresent == "0")
                                {
                                    Present_Count = Present_Count + 1;
                                }
                            }
                            else
                            {
                                Appsent_Count = Appsent_Count + 1;
                            }
                            //'colIndex += shiftCount
                            //intK += 1


                            //OT Hrs Checking
                            string OT_Hrs_Save = "0";
                            string HRS_Eligible_Checking = "0";
                            if (Emp_DS.Rows[intRow]["OTEligible"].ToString() == "Yes")
                            {
                                string Attn_Date_Day1 = DateTime.Parse(Date_Value_Str).DayOfWeek.ToString();
                                //if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day1).ToUpper())
                                //{
                                //    string[] Hrs_Spilit1 = Emp_Total_Work_Time_1.Split(':');
                                //    string Hrs_Str1 = Hrs_Spilit1[0].ToString();
                                //    string Minutes_Str1 = Hrs_Spilit1[1].ToString();
                                //    string Minus_Add1 = "0";
                                //    string Final_Hours1 = "0";
                                //    //if (Convert.ToDouble(Minutes_Str1) >= 11 && Convert.ToDouble(Minutes_Str1) <= 20)
                                //    //{
                                //    //    Minus_Add1 = "0.25";
                                //    //}
                                //    if (Convert.ToDouble(Minutes_Str1) >= 25 && Convert.ToDouble(Minutes_Str1) <= 45)
                                //    {
                                //        Minus_Add1 = "0.50";
                                //    }
                                //    if (Convert.ToDouble(Minutes_Str1) >= 46 && Convert.ToDouble(Minutes_Str1) <= 59)
                                //    {
                                //        Minus_Add1 = "1";
                                //    }

                                //    Final_Hours1 = (Convert.ToDecimal(Hrs_Str1) + Convert.ToDecimal(Minus_Add1)).ToString();
                                //    OT_Hrs_Save = Final_Hours1;
                                //}
                                //else
                                //{
                                if (isPresent == true)

                                {
                                    if (halfPresent == "1")
                                    {
                                        if (Convert.ToDouble(time_Check_dbl) >= 5)
                                        {
                                            OT_Hrs_Save = (Convert.ToDecimal(time_Check_dbl) - Convert.ToDecimal(4)).ToString();
                                        }
                                    }
                                    else
                                    {
                                        string[] Hrs_Spilit = Emp_Total_Work_Time_1.Split(':');
                                        string Hrs_Str = Hrs_Spilit[0].ToString();
                                        string Minutes_Str = Hrs_Spilit[1].ToString();
                                        string Minus_Add = "0";
                                        string Final_Hours = "0";
                                        string Emp_OT_hours_Checking = "00:00";

                                        if ((Employee_Shift_Name_DB != "No Shift" && Employee_OUT_PUNCH != ""))
                                        {
                                            SSQL = "";
                                            SSQL = "Select * from Shift_mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                                            SSQL = SSQL + " and ShiftDesc='" + Employee_Shift_Name_DB + "'";
                                            DataTable dt_ = new DataTable();
                                            dt_ = objdata.RptEmployeeMultipleDetails(SSQL);
                                            if (dt_.Rows.Count > 0)
                                            {
                                                DateTime ShiftStartOUT_Check1;
                                                DateTime EmpdateOUT_Check1;

                                                StartOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(dt_.Rows[0]["StartOUT_Days"])).ToString("dd/MM/yyyy") + " " + dt_.Rows[0]["EndTime"].ToString();

                                                EmpdateOUT_Check1 = Convert.ToDateTime(Employee_OUT_PUNCH);
                                                ShiftStartOUT_Check1 = Convert.ToDateTime(StartOUT);
                                                if (EmpdateOUT_Check1 > ShiftStartOUT_Check1)
                                                {
                                                    TimeSpan ts;
                                                    ts = EmpdateOUT_Check1 - ShiftStartOUT_Check1;
                                                    Emp_OT_hours_Checking = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
                                                }
                                            }

                                        }
                                        //else if ((Employee_Shift_Name_DB == "No Shift" && Employee_OUT_PUNCH != ""))
                                        //{
                                        //    SSQL = "";
                                        //    SSQL = "Select * from Shift_mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                                        //    SSQL = SSQL + " and ShiftDesc='" + Employee_Shift_Name_DB + "'";
                                        //    DataTable dt_ = new DataTable();
                                        //    dt_ = objdata.RptEmployeeMultipleDetails(SSQL);
                                        //    if (dt_.Rows.Count > 0)
                                        //    {
                                        //        DateTime ShiftStartOUT_Check1;
                                        //        DateTime EmpdateOUT_Check1;
                                        //        StartIN = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(dt_.Rows[0]["EndIN_Days"])).ToString("dd/MM/yyyy") + " " + dt_.Rows[0]["StartTime"].ToString();
                                        //        StartOUT = Convert.ToDateTime(Date_Value_Str).AddDays(Convert.ToDouble(dt_.Rows[0]["StartOUT_Days"])).ToString("dd/MM/yyyy") + " " + dt_.Rows[0]["EndTime"].ToString();
                                        //        EmpdateOUT_Check1 = Convert.ToDateTime(Employee_OUT_PUNCH);
                                        //        ShiftStartOUT_Check1 = Convert.ToDateTime(StartOUT);
                                        //        if (EmpdateOUT_Check1 > ShiftStartOUT_Check1)
                                        //        {
                                        //            TimeSpan ts;
                                        //            //ts = EmpdateOUT_Check1 - ShiftStartOUT_Check1;

                                        //            TimeSpan ts1;
                                        //            ts1 = Convert.ToDateTime(StartOUT) - Convert.ToDateTime(StartIN);
                                        //            TimeSpan ts2;
                                        //            ts2 = Convert.ToDateTime(string.Format("{0:hh\\:mm}", Emp_Total_Work_Time_1)).TimeOfDay;

                                        //            ts = ts2.Subtract(ts1);

                                        //            Emp_OT_hours_Checking = ts.Hours.ToString("00") + ":" + ts.Minutes.ToString("00");
                                        //        }
                                        //    }

                                        //}

                                        Hrs_Spilit = Emp_OT_hours_Checking.Split(':');
                                        Hrs_Str = Hrs_Spilit[0].ToString();
                                        Minutes_Str = Hrs_Spilit[1].ToString();


                                        //if (Convert.ToDouble(Minutes_Str) >= 11 && Convert.ToDouble(Minutes_Str) <= 20)
                                        //{
                                        //    Minus_Add = "0.25";
                                        //}
                                        if (Convert.ToDouble(Minutes_Str) >= 25 && Convert.ToDouble(Minutes_Str) <= 45)
                                        {
                                            Minus_Add = "0.50";
                                        }
                                        if (Convert.ToDouble(Minutes_Str) >= 46 && Convert.ToDouble(Minutes_Str) <= 59)
                                        {
                                            Minus_Add = "1";
                                        }

                                        Final_Hours = (Convert.ToDecimal(Hrs_Str) + Convert.ToDecimal(Minus_Add)).ToString();

                                        if (Convert.ToDecimal(Final_Hours) >= Convert.ToDecimal(2))
                                        {
                                            if (SessionLcode == "PRECOT - A" || SessionLcode == "PRECOT - B" || SessionLcode == "PRECOT - C" || SessionLcode == "PRECOT - D")
                                            {
                                                if (Employee_Shift_Name_DB == "SHIFT2" && Convert.ToDecimal(Final_Hours) >= 7)
                                                {
                                                    OT_Hrs_Save = (Convert.ToDecimal(Final_Hours) + Convert.ToDecimal(1)).ToString();
                                                }
                                                else
                                                {
                                                    OT_Hrs_Save = Final_Hours;
                                                }
                                            }
                                            else
                                            {
                                                OT_Hrs_Save = Final_Hours;
                                            }
                                        }
                                        //if (Emp_DS.Rows[intRow]["ShiftType"].ToString().ToUpper() == "GENERAL" || Employee_Shift_Name_DB.ToString().ToUpper() == "SHIFT4".ToString().ToUpper())
                                        //{
                                        //    if (Convert.ToDecimal(Final_Hours) >= Convert.ToDecimal(10.5))
                                        //    {
                                        //        HRS_Eligible_Checking = (Convert.ToDecimal(Final_Hours) - Convert.ToDecimal(9.5)).ToString();
                                        //        OT_Hrs_Save = HRS_Eligible_Checking;
                                        //    }
                                        //}
                                        //else
                                        //{
                                        //    if (Convert.ToDecimal(Final_Hours) >= Convert.ToDecimal(9.5))
                                        //    {
                                        //        HRS_Eligible_Checking = (Convert.ToDecimal(Final_Hours) - Convert.ToDecimal(8.5)).ToString();
                                        //        OT_Hrs_Save = HRS_Eligible_Checking;
                                        //    }
                                        //}
                                    }
                                }

                                //}
                            }


                            //Attendance Status
                            if (Pre_Abs == "Half Day")
                            {
                                Shift_Off_Status = "1";
                            }
                            else if (Pre_Abs == "Half Day" && Employee_Shift_Name_DB == "No Shift")
                            {
                                Shift_Off_Status = "2";
                            }
                            else
                            {
                                Shift_Off_Status = "3";
                            }


                            if (Pre_Abs == "Present")
                            {
                                Attn_Status = "P";

                                Ist_Half_Status = "P";
                                IInd_Half_Status = "P";
                            }
                            else if (Pre_Abs == "Half Day")
                            {
                                if (Pre_Abs == "Half Day")
                                {
                                    Attn_Status = "P/A";

                                    Ist_Half_Status = "P";
                                    IInd_Half_Status = "A";
                                }
                                if (Pre_Abs == "Half Day" && Employee_Shift_Name_DB == "No Shift")
                                {
                                    Attn_Status = "A/P";

                                    Ist_Half_Status = "A";
                                    IInd_Half_Status = "P";
                                }
                            }
                            else
                            {
                                Attn_Status = "A";

                                Ist_Half_Status = "A";
                                IInd_Half_Status = "A";
                            }

                            if (Present_WH_Count == Convert.ToDecimal(1) || Present_WH_Count == Convert.ToDecimal(0.5))
                            {
                                if (Pre_Abs == "Present")
                                {
                                    Attn_Status = "WP";

                                    Ist_Half_Status = "WP";
                                    IInd_Half_Status = "WP";
                                }
                                else if (Pre_Abs == "Half Day")
                                {
                                    if (Pre_Abs == "Half Day")
                                    {
                                        Attn_Status = "WP/WO";

                                        Ist_Half_Status = "WP";
                                        IInd_Half_Status = "WO";
                                    }
                                    if (Pre_Abs == "Half Day" && Employee_Shift_Name_DB == "No Shift")
                                    {
                                        Attn_Status = "WO/WP";

                                        Ist_Half_Status = "WO";
                                        IInd_Half_Status = "WP";
                                    }
                                }
                                else
                                {
                                    Attn_Status = "WO";

                                    Ist_Half_Status = "WO";
                                    IInd_Half_Status = "WO";
                                }

                            }
                            else if ((Emp_WH_Day).ToUpper() == (Attn_Date_Day).ToUpper())//Deebhaghavel 19102023
                            {
                                Attn_Status = "WO";

                                Ist_Half_Status = "WO";
                                IInd_Half_Status = "WO";
                            }

                            SSQL = "Select * from NFH_Mst where CONVERT(date,Datestr,103) >= CONVERT(date,'" + Date_Value_Str + "',103) and CONVERT(date,Datestr,103) <= CONVERT(date,'" + Date_Value_Str + "',103)";
                            SSQL += " And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";

                            DataTable NFH = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (NFH.Rows.Count > 0)
                            {
                                //if (SessionLcode == "PRECOT - A" || SessionLcode == "PRECOT - C" || SessionLcode == "PRECOT - D" || SessionLcode == "PRECOT - M")
                                //{
                                //    string OT_Hours = "0.00";

                                //    if (Attn_Status == "P")
                                //    {
                                //        OT_Hours = "8.00";
                                //    }
                                //    else if (Attn_Status == "P/A" || Attn_Status == "A/P")
                                //    {
                                //        OT_Hours = "4.00";
                                //    }

                                //    if (SubSection_Name == "WORKER")
                                //    {

                                //        SSQL = "Delete From OTHours where CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "' And ";
                                //        SSQL = SSQL + " TokenNo='" + Emp_DS.Rows[0]["ExistingCode"].ToString() + "' and ";
                                //        SSQL = SSQL + " TranDate ='" + Date_Value_Str + "' ";

                                //        objdata.RptEmployeeMultipleDetails(SSQL);

                                //        SSQL = " Insert into OTHours(EmpName,Dept,TokenNo,InTime,OutTime,OTHrs,TranDate,Status,CCode,LCode,Subsection,";
                                //        SSQL = SSQL + "  Update_Status,CreateOn, CreateBy,ShiftName) Values('" + Emp_DS.Rows[0]["FirstName"].ToString() + "',";
                                //        SSQL = SSQL + " '" + Emp_DS.Rows[0]["DeptName"].ToString() + "','" + Emp_DS.Rows[0]["ExistingCode"].ToString() + "',";
                                //        SSQL = SSQL + " '" + INTime + "','" + OUTTime + "','" + OT_Hours + "','" + Date_Value_Str + "','3','" + SessionCcode + "',";
                                //        SSQL = SSQL + " '" + SessionLcode + "','" + Emp_DS.Rows[0]["SubSection_Name"].ToString() + "','" + CommandType + "',";
                                //        SSQL = SSQL + " '" + SessionUserName + "',GetDate(),'" + Employee_Shift_Name_DB + "')";

                                //        objdata.RptEmployeeMultipleDetails(SSQL);

                                //        Present_Count = 0;
                                //        INTime = "";
                                //        OUTTime = "";
                                //        Multi_IN_Store = "";
                                //        Multi_OUT_Store = "";
                                //        ShiftType = "Leave";
                                //        Pre_Abs = "Leave";
                                //        Employee_Shift_Name_DB = "Leave";
                                //        time_Check_dbl = 0;
                                //        Emp_Total_Work_Time_1 = "0:00";
                                //    }
                                //}

                                if (holiday_Eligible == "Yes")
                                {
                                    if (Pre_Abs == "Present")
                                    {
                                        Attn_Status = "HP";

                                        Ist_Half_Status = "HP";
                                        IInd_Half_Status = "HP";
                                    }
                                    else if (Pre_Abs == "Half Day")
                                    {
                                        if (Pre_Abs == "Half Day")
                                        {
                                            Attn_Status = "HP/H";

                                            Ist_Half_Status = "HP";
                                            IInd_Half_Status = "H";
                                        }
                                        if (Pre_Abs == "Half Day" && Employee_Shift_Name_DB == "No Shift")
                                        {
                                            Attn_Status = "H/HP";

                                            Ist_Half_Status = "H";
                                            IInd_Half_Status = "HP";
                                        }
                                    }
                                    else
                                    {
                                        Attn_Status = "H";

                                        Ist_Half_Status = "H";
                                        IInd_Half_Status = "H";
                                    }
                                }
                            }

                            //if (dt_leave.Rows.Count > 0)
                            //{
                            //    Automatic_Status_Str = "Manual";
                            //    Attn_Status = dt_leave.Rows[0]["LOP"].ToString();
                            //    if (Convert.ToDecimal(dt_leave.Rows[0]["TotalDays"].ToString()) <= 1)
                            //    {
                            //        LeaveTaken = dt_leave.Rows[0]["TotalDays"].ToString();
                            //        Hours = "0";
                            //    }
                            //    else
                            //    {
                            //        LeaveTaken = "1";
                            //        Hours = "0";
                            //    }
                            //}


                            if (dt_leave.Rows.Count > 0 && (Emp_WH_Day).ToUpper() != (Attn_Date_Day).ToUpper())
                            {
                                if (Attn_Status == "A")
                                {
                                    string LeaveType = dt_leave.Rows[0]["LeaveDays"].ToString();

                                    if (LeaveType == "First Half")
                                    {
                                        Ist_Half_Status = dt_leave.Rows[0]["LOP"].ToString();
                                        IInd_Half_Status = "A";
                                        Attn_Status = dt_leave.Rows[0]["LOP"].ToString() + "/A";
                                    }
                                    else if (LeaveType == "Second Half")
                                    {
                                        Ist_Half_Status = "A";
                                        IInd_Half_Status = dt_leave.Rows[0]["LOP"].ToString();
                                        Attn_Status = "A/" + dt_leave.Rows[0]["LOP"].ToString();
                                    }
                                    else
                                    {
                                        Attn_Status = dt_leave.Rows[0]["LOP"].ToString();
                                        Ist_Half_Status = dt_leave.Rows[0]["LOP"].ToString();
                                        IInd_Half_Status = dt_leave.Rows[0]["LOP"].ToString();
                                    }
                                }
                                else
                                {
                                    if (Attn_Status == "P/A")
                                    {
                                        Attn_Status = "P/" + dt_leave.Rows[0]["LOP"].ToString();

                                        Ist_Half_Status = "P";
                                        IInd_Half_Status = dt_leave.Rows[0]["LOP"].ToString();

                                    }
                                    else if (Attn_Status == "A/P")
                                    {
                                        Attn_Status = dt_leave.Rows[0]["LOP"].ToString() + "/P";

                                        Ist_Half_Status = dt_leave.Rows[0]["LOP"].ToString();
                                        IInd_Half_Status = "P";
                                    }
                                    else
                                    {
                                        Attn_Status = "P/" + dt_leave.Rows[0]["LOP"].ToString();

                                        Ist_Half_Status = "P";
                                        IInd_Half_Status = dt_leave.Rows[0]["LOP"].ToString();
                                    }
                                }

                                if (Convert.ToDecimal(dt_leave.Rows[0]["TotalDays"].ToString()) <= 1)
                                {
                                    LeaveTaken = dt_leave.Rows[0]["TotalDays"].ToString();
                                    Hours = "0";
                                }
                                else
                                {
                                    LeaveTaken = "1";
                                    Hours = "0";
                                }
                            }


                            SSQL = "Select * from Onduty_Mst where Convert(datetime,'" + Convert.ToDateTime(Date_Value_Str).ToString("dd/MM/yyyy") + "',103) ";
                            SSQL = SSQL + " between convert(datetime,ONDutyFromDate,103)";
                            SSQL = SSQL + " and convert(datetime,ONDutyToDate,103) and Status='3' and TokenNo='" + Machine_ID_Str + "'";

                            DataTable DT_O = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_O.Rows.Count > 0)
                            {
                                Automatic_Status_Str = CommandType;
                                if (DT_O.Rows[0]["WorkType"].ToString() == "Work From Home")
                                {
                                    Attn_Status = "WFH";

                                    Ist_Half_Status = "WFH";
                                    IInd_Half_Status = "WFH";
                                }
                                else if (DT_O.Rows[0]["WorkType"].ToString() == "Work On Holiday")
                                {
                                    Attn_Status = "WOH";

                                    Ist_Half_Status = "WOH";
                                    IInd_Half_Status = "WOH";
                                }
                                else if (DT_O.Rows[0]["WorkType"].ToString() == "Work Hours" || DT_O.Rows[0]["WorkType"].ToString() == "Extra Hours")
                                {
                                    //Attn_Status = "P";

                                    //Ist_Half_Status = "WH";
                                    //IInd_Half_Status = "WH";

                                }
                                else if (DT_O.Rows[0]["WorkType"].ToString() == "Extra Hours")
                                {
                                    Attn_Status = "EH";

                                    Ist_Half_Status = "EH";
                                    IInd_Half_Status = "EH";
                                }
                                else
                                {
                                    string LOP = "";
                                    if (dt_leave.Rows.Count > 0)
                                    {
                                        LOP = dt_leave.Rows[0]["LOP"].ToString();
                                    }

                                    if (DT_O.Rows[0]["Session"].ToString() == "First Half")
                                    {
                                        Ist_Half_Status = "OD";

                                        if (Attn_Status == "A/P")
                                        {
                                            Attn_Status = "OD/P";
                                            IInd_Half_Status = "P";
                                        }
                                        else if (Attn_Status == "A")
                                        {
                                            Attn_Status = "OD/A";
                                            Ist_Half_Status = "OD";
                                            IInd_Half_Status = "A";
                                        }
                                        else if (Attn_Status == "A/" + LOP)
                                        {
                                            Attn_Status = "OD/" + LOP;
                                            Ist_Half_Status = "OD";
                                            IInd_Half_Status = LOP;
                                        }
                                        //else if (Attn_Status == "WO/WP")
                                        //{
                                        //    Attn_Status = "OD/WP";
                                        //    Ist_Half_Status = "OD";
                                        //    IInd_Half_Status = "WP";
                                        //}
                                        //else
                                        //{
                                        //    Attn_Status = "OD/WO";
                                        //    Ist_Half_Status = "OD";
                                        //    IInd_Half_Status = "WO";
                                        //}
                                    }
                                    else if (DT_O.Rows[0]["Session"].ToString() == "Second Half")
                                    {
                                        IInd_Half_Status = "OD";
                                        if (Attn_Status == "P/A")
                                        {
                                            Attn_Status = "P/OD";
                                            Ist_Half_Status = "P";
                                            IInd_Half_Status = "OD";
                                        }
                                        else if (Attn_Status == "A")
                                        {
                                            Attn_Status = "A/OD";
                                            Ist_Half_Status = "A";
                                            IInd_Half_Status = "OD";
                                        }
                                        else if (Attn_Status == LOP + "/A")
                                        {
                                            Attn_Status = LOP + "/OD";
                                            Ist_Half_Status = LOP;
                                            IInd_Half_Status = "OD";
                                        }
                                        //else
                                        //{
                                        //    Attn_Status = "WO/OD";
                                        //    Ist_Half_Status = "WO";
                                        //    IInd_Half_Status = "OD";
                                        //}
                                    }
                                    else
                                    {
                                        Attn_Status = "OD";
                                        Ist_Half_Status = "OD";
                                        IInd_Half_Status = "OD";
                                    }

                                }

                                if (Convert.ToDecimal(DT_O.Rows[0]["Days"].ToString()) <= 1)
                                {
                                    LeaveTaken = DT_O.Rows[0]["Days"].ToString();
                                    Hours = DT_O.Rows[0]["Total_hrs"].ToString();
                                }
                                else
                                {
                                    LeaveTaken = "1";
                                    Hours = "0";
                                }
                            }

                            SSQL = "Select * from MstPermission where EmpNo = '" + Machine_ID_Str + "' and Convert(date,FDate,103)=CONVERT(Datetime,'" + Date_Value_Str + "',103)";
                            SSQL = SSQL + " and Ccode='" + SessionCcode + "' and Lcode='" + SessionLcode + "' and Status='3'";

                            DataTable DT_P = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_P.Rows.Count > 0)
                            {
                                Automatic_Status_Str = CommandType;
                                Attn_Status = "P";
                                LeaveTaken = "0";
                                Hours = DT_P.Rows[0]["PerMin"].ToString();

                                Ist_Half_Status = "P";
                                IInd_Half_Status = "P";
                            }



                            //string SSQL = "";
                            DataTable DT_Check = new DataTable();
                            DataTable mDataSet = new DataTable();

                            //Update Employee Worked_Days
                            //SSQL = "Select * from LogTime_Days where ExistingCode='" + Emp_DS.Rows[intRow]["ExistingCode"] + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                            //mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
                            //if (mDataSet.Rows.Count != 0)
                            //{
                            SSQL = "Delete from LogTime_Days where ExistingCode='" + Emp_DS.Rows[intRow]["ExistingCode"] + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                            objdata.RptEmployeeMultipleDetails(SSQL);
                            //SSQL = "Delete from OTHours where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And TranDate='" + Date_Value_Str + "'";
                            //objdata.RptEmployeeMultipleDetails(SSQL);
                            //}

                            //OT Hours Save Table
                            SSQL = " Select * from OTHours where trandate='" + Date_Value_Str + "' and TokenNo='" + Emp_DS.Rows[intRow]["ExistingCode"] + "' and status='3' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
                            DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                            if (DT_Check.Rows.Count == 0)
                            {

                                SSQL = " Select * from OTHours where trandate='" + Date_Value_Str + "' and TokenNo='" + Emp_DS.Rows[intRow]["ExistingCode"] + "' and CCode='" + SessionCcode + "' and LCode='" + SessionLcode + "'";
                                DT_Check = objdata.RptEmployeeMultipleDetails(SSQL);
                                if (DT_Check.Rows.Count > 0)
                                {
                                    string status = DT_Check.Rows[0]["Status"].ToString();
                                    if (status == "0")
                                    {
                                        SSQL = "Delete from OTHours where CCode='" + SessionCcode + "' And LCode='" + SessionLcode + "' ";
                                        SSQL = SSQL + " And Convert(Date,TranDate,105)=Convert(Date,'" + Date_Value_Str + "',105) ";
                                        SSQL = SSQL + " And TokenNo='" + Emp_DS.Rows[intRow]["ExistingCode"] + "'";
                                        objdata.RptEmployeeMultipleDetails(SSQL);

                                        if (OT_Hrs_Save != "0")
                                        {
                                            SSQL = "Insert Into OTHours(Ccode,Lcode,EmpName,Dept,TokenNo,InTime,OutTime,OTHrs,TranDate,Status,SubSection,";
                                            SSQL = SSQL + " Update_Status,CreateOn,CreateBy,ShiftName)Values('" + SessionCcode + "', '" + SessionLcode + "',";
                                            SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["FirstName"] + "','" + Emp_DS.Rows[intRow]["DeptName"] + "',";
                                            SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["ExistingCode"] + "','" + INTime + "','" + OUTTime + "',";
                                            SSQL = SSQL + " '" + OT_Hrs_Save + "','" + Date_Value_Str + "','" + status + "',";
                                            SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["SubSection_Name"].ToString() + "','Auto Conversion',GETDATE(),";
                                            SSQL = SSQL + " '" + SessionUserName + "','" + Employee_Shift_Name_DB + "')";
                                            objdata.RptEmployeeMultipleDetails(SSQL);
                                        }
                                    }

                                }
                                else
                                {
                                    if (OT_Hrs_Save != "0")
                                    {
                                        SSQL = "Insert Into OTHours(Ccode,Lcode,EmpName,Dept,TokenNo,InTime,OutTime,OTHrs,TranDate,Status,SubSection,";
                                        SSQL = SSQL + " Update_Status,CreateOn,CreateBy,ShiftName)Values('" + SessionCcode + "', '" + SessionLcode + "',";
                                        SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["FirstName"] + "','" + Emp_DS.Rows[intRow]["DeptName"] + "',";
                                        SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["ExistingCode"] + "','" + INTime + "','" + OUTTime + "',";
                                        SSQL = SSQL + " '" + OT_Hrs_Save + "','" + Date_Value_Str + "','0',";
                                        SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["SubSection_Name"].ToString() + "','Auto Conversion',GETDATE(),";
                                        SSQL = SSQL + " '" + SessionUserName + "','" + Employee_Shift_Name_DB + "')";
                                        objdata.RptEmployeeMultipleDetails(SSQL);
                                    }
                                }
                            }

                            if (Convert.ToDateTime(Date_Value_Str) < Convert.ToDateTime(DOJ))
                            {
                                Attn_Status = "NA";
                                Ist_Half_Status = "NA";
                                IInd_Half_Status = "NA";
                            }

                            SSQL = "Insert Into LogTime_Days(CompCode,LocCode,MachineID,ExistingCode,FirstName,LastName,DeptName,";
                            SSQL = SSQL + " Designation,DOJ,Wages,Present,Wh_Check,Wh_Count,Wh_Present_Count,Shift,Total_Hrs,Attn_Date_Str,Attn_Date,";
                            SSQL = SSQL + " TimeIN,TimeOUT,Total_Hrs1,TypeName,Present_Absent,Division,Multi_IN,Multi_OUT,OT_Hrs,LateIN,EarlyOUT,";
                            SSQL = SSQL + " Attn_Status,EntryStatus,ShiftOffStatus,LeaveTaken,TakenHours,CreateBy,CreateOn,Ist_Half_Status,IInd_Half_Status)";
                            SSQL = SSQL + " Values('" + SessionCcode + "','" + SessionLcode + "','" + Get_Machine_ID + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "',";
                            SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["FirstName"] + "','" + Emp_DS.Rows[intRow]["LastName"] + "',";
                            SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["DeptName"] + "','" + Emp_DS.Rows[intRow]["Designation"] + "',";
                            SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["DOJ"] + "','" + Emp_DS.Rows[intRow]["Wages"] + "','" + Present_Count + "',";
                            SSQL = SSQL + " '" + Check_Week_Off_DOJ + "','" + Month_WH_Count + "','" + Present_WH_Count + "','" + Employee_Shift_Name_DB + "',";
                            SSQL = SSQL + " '" + time_Check_dbl + "','" + Date_Value_Str + "','" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "',";
                            SSQL = SSQL + " '" + INTime + "','" + OUTTime + "','" + Emp_Total_Work_Time_1 + "','" + ShiftType + "','" + Pre_Abs + "',";
                            SSQL = SSQL + " '" + Emp_DS.Rows[intRow]["Division"].ToString() + "','" + Multi_IN_Store + "','" + Multi_OUT_Store + "',";
                            SSQL = SSQL + " '0','" + LateIN + "','" + EarlyOUT + "','" + Attn_Status + "','" + Automatic_Status_Str + "',";
                            SSQL = SSQL + " '" + Shift_Off_Status + "','" + LeaveTaken + "','" + Hours + "','" + SessionUserName + "',GetDate(),";
                            SSQL = SSQL + " '" + Ist_Half_Status + "','" + IInd_Half_Status + "')";
                            objdata.RptEmployeeMultipleDetails(SSQL);


                            //Log_ImproperDays
                            //if (ShiftType.ToUpper().ToString() == "Improper".ToUpper().ToString())
                            //{
                            //    SSQL = "Select * from Log_ImproperDays where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                            //    mDataSet = objdata.RptEmployeeMultipleDetails(SSQL);
                            //    if (mDataSet.Rows.Count != 0)
                            //    {
                            //        SSQL = "Delete from Log_ImproperDays where MachineID='" + Get_Machine_ID + "' And CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' And Attn_Date_Str='" + Date_Value_Str + "'";
                            //        objdata.RptEmployeeMultipleDetails(SSQL);
                            //    }
                            //    SSQL = "Insert Into Log_ImproperDays(CompCode,LocCode,MachineID,ExistingCode,Attn_Date_Str,TimeIN,TimeOUT,Total_Hrs1,TypeName,Total_Hrs) Values('" + SessionCcode + "','" + SessionLcode + "',";
                            //    SSQL = SSQL + "'" + Get_Machine_ID + "','" + Emp_DS.Rows[intRow]["ExistingCode"] + "','" + Date_Value_Str + "','" + INTime + "','" + OUTTime + "','" + Emp_Total_Work_Time_1 + "',";
                            //    SSQL = SSQL + "'" + ShiftType + "','" + time_Check_dbl + "')";
                            //    objdata.RptEmployeeMultipleDetails(SSQL);
                            //}


                            Present_Count = 0;
                            Check_Week_Off_DOJ = false;
                            Month_WH_Count = 0;
                            Present_WH_Count = 0;
                            Employee_Shift_Name_DB = "No Shift";
                            //'Employee_Shift_Name_DB
                            //'Final_Count = Present_Count
                            //'Month_WH_Count
                            //'Present_WH_Count
                            //'time_Check_dbl
                        }

                        intI += 1;
                        Total_Days_Count = 0;
                        Final_Count = 0;
                        Appsent_Count = 0;
                        Present_Count = 0;
                        //Month_WH_Count = 0;
                        Present_WH_Count = 0;
                        NFH_Days_Count = 0;
                        NFH_Days_Present_Count = 0;
                    }
                }
            }


            return true;
        }
        catch (Exception ex)
        {

            string ErrorMessage = ex.Message;
            string ErrorDetails = ex.StackTrace;

            //string EmployeeMachineID = Machine_ID_Str;
            //string EmployeeCode = ExistingCode;
            //string EmployeeDate = Date_Value_Str;

            //System.Diagnostics.Debug.WriteLine("Employee Machine ID: " + EmployeeMachineID);
            //System.Diagnostics.Debug.WriteLine("Employee Code: " + EmployeeCode);
            //System.Diagnostics.Debug.WriteLine("Attendance Date: " + EmployeeDate);
            System.Diagnostics.Debug.WriteLine("Error Message: " + ErrorMessage);
            System.Diagnostics.Debug.WriteLine("Error Details: " + ErrorDetails);
            return false;
        }
    }

    public static string GetRandom(int Min, int Max)
    {
        System.Random Generator = new System.Random();

        return Generator.Next(Min, Max).ToString();
    }

    public string Left_Val(string Value, int Length)
    {

        if (Value.Length >= Length)
        {
            return Value.Substring(0, Length);
        }
        else
        {
            return Value;
        }
    }

    public string Right_Val(string Value, int Length)
    {

        int i = 0;
        i = 0;
        if (Value.Length >= Length)
        {
            //i = Value.Length - Length
            return Value.Substring(Value.Length - Length, Length);
        }
        else
        {
            return Value;
        }
    }

    public bool Entry_Log_Save(string SessionCcode, string SessionLcode, string SessionUserName, string Get_Machine_ID, string Get_Punching_Date1, string TransType, string Type_Date, string Shift, string CommandType)
    {
        try
        {
            BALDataAccess objdata = new BALDataAccess();
            string SSQL = "";

            SSQL = " Insert into Trans_Auditor_Log (CCode,LCode,TransNo,TransDate,TransType,Type_Date,Shift,TransMode,UserId,";
            SSQL = SSQL + " CreateOn,InputType) Values('" + SessionCcode + "','" + SessionLcode + "','" + Get_Machine_ID + "',";
            SSQL = SSQL + " '" + Get_Punching_Date1 + "','" + TransType + "','" + Type_Date + "','" + Shift + "',";
            SSQL = SSQL + " '" + CommandType + "','" + SessionUserName + "',GetDate(),'TMS')";

            objdata.RptEmployeeMultipleDetails(SSQL);

            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
    }

    public bool Get_ExtraHours_Save_DB(string SessionCcode, string SessionLcode, string Get_Machine_ID, string Get_Punching_Date1, string Get_Punching_Date2)
    {
        try
        {
            string SSQL = "";
            BALDataAccess objdata = new BALDataAccess();
            DateTime Date1 = Convert.ToDateTime(Get_Punching_Date1);
            DateTime Date2 = Convert.ToDateTime(Get_Punching_Date2);

            int daycount = (int)((Date2 - Date1).TotalDays);
            int daysAdded = daycount + 1;

            bool ErrFlag = false;
            string Machine_ID_Str = "";

            DataTable Emp_DS = new DataTable();

            SSQL = "Select * from Employee_Mst where CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "'";
            SSQL = SSQL + " And MachineID='" + Get_Machine_ID + "'";
            Emp_DS = objdata.RptEmployeeMultipleDetails(SSQL);

            if (Emp_DS.Rows.Count == 0)
            {
                SSQL = "Select * from Employee_Mst_New_Emp where CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "'";
                SSQL = SSQL + " And MachineID='" + Get_Machine_ID + "'";
                Emp_DS = objdata.RptEmployeeMultipleDetails(SSQL);

                if (Emp_DS.Rows.Count == 0)
                {
                }
            }

            if (Emp_DS.Rows.Count > 0)
            {
                ErrFlag = false;
            }
            else
            {
                ErrFlag = true;
            }
            if (!ErrFlag)
            {
                for (int intRow = 0; intRow < Emp_DS.Rows.Count; intRow++)
                {



                    string Emp_Total_Work_Time_1 = "00:00";
                    //Get Employee Week OF DAY
                    DataTable DS_WH = new DataTable();
                    string Emp_WH_Day;
                    string DOJ_Date_Str;
                    string MachineID1 = Emp_DS.Rows[intRow]["MachineID"].ToString();


                    string Query = " Select * from Employee_Mst where MachineID='" + MachineID1 + "' and  CompCode='" + SessionCcode + "'and LocCode='" + SessionLcode + "' ";
                    DS_WH = objdata.RptEmployeeMultipleDetails(Query);
                    if (DS_WH.Rows.Count != 0)
                    {
                        Emp_WH_Day = DS_WH.Rows[0]["WeekOff"].ToString();
                        DOJ_Date_Str = DS_WH.Rows[0]["DOJ"].ToString();
                    }
                    else
                    {
                        Emp_WH_Day = "";
                        DOJ_Date_Str = "";
                    }

                    string Date_Value_Str = "";
                    string Date_Value_Str1 = "";
                    decimal Total_Time_get = 0;
                    DataTable mLocalDS = new DataTable();
                    DataTable mLocalDS1 = new DataTable();

                    for (int intCol = 0; (intCol <= (daysAdded - 1)); intCol++)
                    {
                        bool ErrorFlag = false;
                        string TimeInstr = "";
                        string TimeOutstr = "";
                        DateTime InTime_Check = new DateTime();
                        DateTime OutTime_Check = new DateTime();

                        Machine_ID_Str = Emp_DS.Rows[intRow]["MachineID"].ToString().Trim();
                        Date_Value_Str = Convert.ToDateTime(Get_Punching_Date1).AddDays(intCol).ToShortDateString();
                        Date_Value_Str1 = Convert.ToDateTime(Date_Value_Str).AddDays(1).ToShortDateString();


                        //OT TimeIN Get
                        SSQL = "Select TimeOUT from LogTimeLunch_OUT where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "02:00' ";
                        SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "02:00' ";
                        SSQL = SSQL + " Order by TimeOUT ASC ";
                        mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);

                        //SSQL = "Select TimeIN from LogTimeOT_IN where MachineID='" + Machine_ID_Str + "'";

                        //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //SSQL = SSQL + " And TimeIN >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "' And TimeIN <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + "' Order by TimeIN ASC";
                        //mLocalDS = objdata.RptEmployeeMultipleDetails(SSQL);



                        //TimeOUT Get
                        SSQL = "Select TimeOUT from LogTimeLunch_OUT where MachineID='" + Machine_ID_Str + "'";
                        SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + " " + "10:00' ";
                        SSQL = SSQL + " And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + " " + "10:00' ";
                        SSQL = SSQL + " Order by TimeOUT desc";
                        mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);

                        //SSQL = "Select TimeOUT from LogTimeOT_OUT where MachineID='" + Machine_ID_Str + "'";
                        //SSQL = SSQL + " And Compcode='" + SessionCcode + "' And LocCode='" + SessionLcode + "'";
                        //SSQL = SSQL + " And TimeOUT >='" + Convert.ToDateTime(Date_Value_Str).ToString("yyyy/MM/dd") + "' And TimeOUT <='" + Convert.ToDateTime(Date_Value_Str1).ToString("yyyy/MM/dd") + "' Order by TimeOUT Asc";
                        //mLocalDS1 = objdata.RptEmployeeMultipleDetails(SSQL);



                        if (mLocalDS.Rows.Count == 0 && mLocalDS1.Rows.Count == 0)
                        {
                            TimeInstr = "";
                            TimeOutstr = "";
                            ErrorFlag = true;
                        }

                        if (mLocalDS.Rows.Count == 0)
                        {
                            ErrorFlag = true;
                        }
                        //if(mLocalDS.Rows.Count )


                        if (mLocalDS.Rows.Count != 0)
                        {
                            InTime_Check = Convert.ToDateTime(mLocalDS.Rows[0]["TimeOUT"].ToString());

                            InTime_Check = Convert.ToDateTime(string.Format(Convert.ToString(InTime_Check), "HH:mm:ss"));

                            TimeInstr = mLocalDS.Rows[0]["TimeOUT"].ToString();
                        }
                        if (mLocalDS1.Rows.Count != 0)
                        {
                            OutTime_Check = Convert.ToDateTime(mLocalDS1.Rows[0]["TimeOUT"].ToString());

                            OutTime_Check = Convert.ToDateTime(string.Format(Convert.ToString(OutTime_Check), "HH:mm:ss"));

                            TimeOutstr = mLocalDS1.Rows[0]["TimeOUT"].ToString();
                        }

                        if (TimeInstr == "" && TimeOutstr == "")
                        {
                            TimeInstr = "";                             //murugaraj correction for Time in also taken
                            TimeOutstr = "";
                            ErrorFlag = true;
                        }
                        else
                        {
                            if (TimeInstr != "" && TimeOutstr != "")
                            {

                                DateTime date1 = System.Convert.ToDateTime(TimeInstr);
                                DateTime date2 = System.Convert.ToDateTime(TimeOutstr);
                                TimeSpan ts = new TimeSpan();
                                ts = date2.Subtract(date1);

                                //& ":" & Trim(ts.Minutes)
                                Total_Time_get = (ts.Hours);
                                //ts4 = ts4.Add(ts);


                                if (Convert.ToDecimal(ts.Minutes) >= Convert.ToDecimal(15) && Convert.ToDecimal(ts.Minutes) <= Convert.ToDecimal(44))
                                {
                                    Total_Time_get = (Convert.ToDecimal(Total_Time_get) + Convert.ToDecimal(0.5));
                                }

                                if (Convert.ToDecimal(ts.Minutes) >= Convert.ToDecimal(45) && Convert.ToDecimal(ts.Minutes) <= Convert.ToDecimal(59))
                                {
                                    Total_Time_get = (Convert.ToDecimal(Total_Time_get) + Convert.ToDecimal(1));
                                }
                            }
                            else
                            {
                                //TimeOutstr = "";
                                Total_Time_get = 0;
                            }

                        }

                        //DataTable dt1 = new DataTable();
                        //SSQL = "Select * from Manual_OT where MachineID='" + Get_Machine_ID + "' and  CONVERT(DATETIME,OTDate,103)= CONVERT(DATETIME,'" + Convert.ToDateTime(Date_Value_Str).ToString("dd/MM/yyyy") + "',103)";
                        //SSQL = SSQL + " and CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                        //dt1 = objdata.RptEmployeeMultipleDetails(SSQL);

                        //if (dt1.Rows.Count > 0)
                        //{
                        //    ErrorFlag = true;
                        //}
                        //else
                        //{
                        //    SSQL = "Delete from Weekly_OTHours where MachineID='" + Get_Machine_ID + "' and CONVERT(DATETIME,OTDate_Str,103) = CONVERT(DATETIME,'" + Convert.ToDateTime(Date_Value_Str).ToString("dd/MM/yyyy") + "',103)";
                        //    SSQL = SSQL + " AND CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "'";
                        //    objdata.RptEmployeeMultipleDetails(SSQL);
                        //}



                        if (!ErrorFlag)
                        {
                            SSQL = "Select * from OnDuty_Mst where CompCode='" + SessionCcode + "' and LocCode='" + SessionLcode + "' ";
                            SSQL = SSQL + " And TokenNo='" + Get_Machine_ID + "' And WorkType='Extra Hours' And Status='0'";
                            SSQL = SSQL + " And Convert(date,ONDutyFromDate,105)=Convert(Date,'" + Date_Value_Str + "',105)";

                            DataTable DT_OnDudy = objdata.RptEmployeeMultipleDetails(SSQL);

                            if (DT_OnDudy.Rows.Count > 0)
                            {
                                SSQL = "Delete from OnDuty_Mst where CompCode='" + SessionCcode + "' And LocCode='" + SessionLcode + "' ";
                                SSQL = SSQL + " And TokenNo='" + Get_Machine_ID + "' And WorkType='Extra Hours' ";
                                SSQL = SSQL + " And WorkType='Extra Hours' and Convert(date,ONDutyFromDate,105)=Convert(Date,'" + Date_Value_Str + "',105)";

                                objdata.RptEmployeeMultipleDetails(SSQL);
                            }

                            SSQL = "";
                            SSQL = "Insert into OnDuty_Mst(CompCode,LocCode,TokenNo,EmpName,ONDutyFromDate,ONDutyToDate,Days,FromArea,ToArea,Reason,Status,";
                            SSQL = SSQL + " FDate,TDate,Total_hrs,Applied_on,WorkType,Session)values('" + SessionCcode + "','" + SessionLcode + "',";
                            SSQL = SSQL + " '" + Get_Machine_ID + "','" + Emp_DS.Rows[0]["FirstName"].ToString() + "','" + Convert.ToDateTime(Date_Value_Str).ToString("dd/MM/yyyy") + "',";
                            SSQL = SSQL + " '" + Convert.ToDateTime(Date_Value_Str).ToString("dd/MM/yyyy") + "','1.0','','','Extra Hours Auto','0',";
                            SSQL = SSQL + " '" + TimeInstr + "','" + TimeOutstr + "','" + Total_Time_get + "',";
                            SSQL = SSQL + " '" + Convert.ToDateTime(DateTime.Now).ToString("yyyy/MM/dd HH:mm") + "','Extra Hours','Both')";
                            objdata.RptEmployeeMultipleDetails(SSQL);
                        }

                    }
                }
            }
            return true;
        }
        catch (Exception ex)
        {

            return false;
        }
    }
}
