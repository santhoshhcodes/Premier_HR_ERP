using System;
using System.Collections;
using System.ComponentModel;
using System.Web;
using System.Web.UI.WebControls;
using System.IO;
using System.Text;
using System.Web.SessionState;
using System.Resources;
using System.Globalization;
using System.Collections.Specialized;
using System.Data;

namespace Payroll
{
    using Payroll.Data;
    using Payroll.Configuration;

    public class ScholarDBUtilities
    {
        public static void addSessionCount()
        {
            DataAccessObject dao = Settings.scholarDataAccessObject;
            try
            {
                dao.ExecuteNonQuery("update MstProperties set SessionCount=SessionCount+1");
            }
            catch (Exception ex)
            {
                dao.Dispose(); throw ex;
            }
        }

       
             
        

    }
}


