using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APICom.Utility;
using APICom.Model;
using System.Data.SqlClient;
//using MyTBS.Model;


namespace APICom.Translators
{
    public static class ResultatTranslator
    {
        public static ParamUserModel TranslateAsParamUser(this SqlDataReader reader, bool isList = false)
        {
            if (!isList)
            {
                if (!reader.HasRows)
                    return null;
                reader.Read();

            }
            var item = new ParamUserModel();
            
            if (reader.IsColumnExists("Matricule"))
                item.Matricule = SqlHelper.GetNullableString(reader, "Matricule");

           
            if (reader.IsColumnExists("Username"))
                item.Username = SqlHelper.GetNullableString(reader, "Username");

            
            if (reader.IsColumnExists("Email"))
                item.Email = SqlHelper.GetNullableString(reader, "Email");

            

           


           if (reader.IsColumnExists("DateNais"))
                item.DateNais = SqlHelper.GetNullableDate(reader, "DateNais");

            return item;


        }
        public static UserPhoto TranslateAsPhoUsertUser(this SqlDataReader reader, bool isList = false)
        {
            if (!isList)
            {
                if (!reader.HasRows)
                    return null;
                reader.Read();

            }
            var item = new UserPhoto();
            if (reader.IsColumnExists("ProfilePicture"))
                item.ProfilePicture = Convert.ToBase64String((byte[])reader.GetValue(1));//(byte[])reader.GetValue(1);  


            if (reader.IsColumnExists("Username"))
                item.Username = reader["Username"].ToString(); //SqlHelper.GetNullableString(reader, "Username");


            return item;
        }




        public static List<ParamUserModel> TranslateAsParamUserList(this SqlDataReader reader)
        {
            var list = new List<ParamUserModel>();
            while (reader.Read())
            {
                list.Add(TranslateAsParamUser(reader, true));
            }
            return list;
        }
       

    }
}

        
        
       
