
using APICom.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APICom.Translators;
using System.Data.SqlClient;
using System.Data;
using APICom.Model;
using static System.Runtime.InteropServices.JavaScript.JSType;
//using MyTBS.Model;

namespace APICom.Repository
{
    public class ResultatDbClient
    {
               
       

        public List<ParamUserModel> GetParmUser(string MatEtud, string Role, string connString)
        {
            // var item = new ResultatsModel();
            SqlParameter[] param = {
                new SqlParameter("@MatUser",MatEtud),
                new SqlParameter("@Role",Role)

            };
            return SqlHelper.ExtecuteProcedureReturnData<List<ParamUserModel>>(connString,
                "GetParmUser", r => r.TranslateAsParamUserList(), param);
        }

       







       

        

        

    }    
}
