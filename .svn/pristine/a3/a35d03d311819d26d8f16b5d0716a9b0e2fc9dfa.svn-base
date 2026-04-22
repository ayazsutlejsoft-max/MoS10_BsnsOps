using MySql.Data.MySqlClient;
namespace S5NTP.MySQLCmdPrms
{
    //enum values for different datatypes
    public enum DataTypeId
    {
        Int = 1,
        SmallInt = 2,
        Bit = 3,
        TinyInt = 4,
        Decimal = 5,
        Float = 6,
        SmallDateTime = 7,
        DateTime = 8,
        NVarChar = 9,
        VarChar = 10,
        Real = 11,
        Xml = 12,
        BigInt = 13,
        Char = 14,
        Json = 15,
        LongText = 16,
        MediumBlob = 17
    }
    public abstract class MySQLCmdRet
    {
        //Builds sqlcommand object based on inputvariables and sp parameteres; dynamic; 
        //returns mysqlcommand
        protected virtual MySqlCommand ReturnSqlCmdwithparams(Dictionary<string, int> dictinputvar, string spParams)
        {
            MySqlCommand cmddb = new MySqlCommand();
            string colSeperator = ((char)195).ToString();
            string rowSeperator = ((char)196).ToString();
            char[] paramColSeperator = colSeperator.ToCharArray();
            char[] paramRowSeperator = rowSeperator.ToCharArray();
            string[] paramRowArray;
            string[] paramColArray;
            int intpcount = 0;

            paramRowArray = spParams.Split(paramRowSeperator);
            int rowCount = paramRowArray.Length;
            int rowLoopCount = 0;

            while (rowLoopCount < rowCount)
            {
                paramColArray = paramRowArray[rowLoopCount].Split(paramColSeperator);
                int colCount = paramColArray.Length;
                int colLoopCount = 0;


                while (colLoopCount < colCount)
                {
                    //if (paramColArray[colLoopCount + 1].ToString().Trim().Length != 0)
                    //{
                    intpcount = Int32.Parse(paramColArray[colLoopCount]);
                    intpcount--;

                    switch (getdirkeyval(intpcount, dictinputvar))
                    {

                        case 1:
                            cmddb.Parameters.Add(getdirkeytext(intpcount, dictinputvar), MySqlDbType.Int32);
                            cmddb.Parameters[getdirkeytext(intpcount, dictinputvar)].Value = Int32.Parse(paramColArray[colLoopCount + 1]);
                            break;
                        case 2:
                            cmddb.Parameters.Add(getdirkeytext(intpcount, dictinputvar), MySqlDbType.Int24);
                            cmddb.Parameters[getdirkeytext(intpcount, dictinputvar)].Value = Int16.Parse(paramColArray[colLoopCount + 1]);
                            break;
                        case 3:
                            cmddb.Parameters.Add(getdirkeytext(intpcount, dictinputvar), MySqlDbType.Bit);
                            cmddb.Parameters[getdirkeytext(intpcount, dictinputvar)].Value = Boolean.Parse(paramColArray[colLoopCount + 1]);
                            break;
                        case 4:
                            cmddb.Parameters.Add(getdirkeytext(intpcount, dictinputvar), MySqlDbType.Int16);
                            cmddb.Parameters[getdirkeytext(intpcount, dictinputvar)].Value = Int16.Parse(paramColArray[colLoopCount + 1]);
                            break;
                        case 5:
                            cmddb.Parameters.Add(getdirkeytext(intpcount, dictinputvar), MySqlDbType.Decimal);
                            cmddb.Parameters[getdirkeytext(intpcount, dictinputvar)].Value = Decimal.Parse(paramColArray[colLoopCount + 1]);
                            break;
                        case 6:
                            cmddb.Parameters.Add(getdirkeytext(intpcount, dictinputvar), MySqlDbType.Float);
                            cmddb.Parameters[getdirkeytext(intpcount, dictinputvar)].Value = Double.Parse(paramColArray[colLoopCount + 1]);
                            break;
                        case 7:
                            cmddb.Parameters.Add(getdirkeytext(intpcount, dictinputvar), MySqlDbType.DateTime);
                            cmddb.Parameters[getdirkeytext(intpcount, dictinputvar)].Value = DateTime.Parse(paramColArray[colLoopCount + 1]);
                            break;
                        case 8:
                            cmddb.Parameters.Add(getdirkeytext(intpcount, dictinputvar), MySqlDbType.DateTime);
                            cmddb.Parameters[getdirkeytext(intpcount, dictinputvar)].Value = DateTime.Parse(paramColArray[colLoopCount + 1]);
                            break;
                        case 9:
                            cmddb.Parameters.Add(getdirkeytext(intpcount, dictinputvar), MySqlDbType.VarChar);
                            cmddb.Parameters[getdirkeytext(intpcount, dictinputvar)].Value = paramColArray[colLoopCount + 1].ToString();
                            break;
                        case 10:
                            cmddb.Parameters.Add(getdirkeytext(intpcount, dictinputvar), MySqlDbType.VarChar);
                            cmddb.Parameters[getdirkeytext(intpcount, dictinputvar)].Value = paramColArray[colLoopCount + 1].ToString();
                            break;
                        case 11:
                            cmddb.Parameters.Add(getdirkeytext(intpcount, dictinputvar), MySqlDbType.Double);
                            cmddb.Parameters[getdirkeytext(intpcount, dictinputvar)].Value = float.Parse(paramColArray[colLoopCount + 1]);
                            break;
                        case 12:
                            cmddb.Parameters.Add(getdirkeytext(intpcount, dictinputvar), MySqlDbType.VarChar);
                            cmddb.Parameters[getdirkeytext(intpcount, dictinputvar)].Value = paramColArray[colLoopCount + 1];
                            break;
                        case 13:
                            cmddb.Parameters.Add(getdirkeytext(intpcount, dictinputvar), MySqlDbType.Int64);
                            cmddb.Parameters[getdirkeytext(intpcount, dictinputvar)].Value = Int64.Parse(paramColArray[colLoopCount + 1]);
                            break;
                        case 14:
                            cmddb.Parameters.Add(getdirkeytext(intpcount, dictinputvar), MySqlDbType.VarChar);
                            cmddb.Parameters[getdirkeytext(intpcount, dictinputvar)].Value = paramColArray[colLoopCount + 1];
                            break;
                        case 15:
                            cmddb.Parameters.Add(getdirkeytext(intpcount, dictinputvar), MySqlDbType.JSON);
                            cmddb.Parameters[getdirkeytext(intpcount, dictinputvar)].Value = paramColArray[colLoopCount + 1];
                            break;
                        case 16:
                            cmddb.Parameters.Add(getdirkeytext(intpcount, dictinputvar), MySqlDbType.LongText);
                            //cmddb.Parameters.AddWithValue(getdirkeytext(intpcount, dictinputvar), MySqlDbType.LongText);
                            cmddb.Parameters[getdirkeytext(intpcount, dictinputvar)].Value = paramColArray[colLoopCount + 1];
                            break;
                        case 17:
                            cmddb.Parameters.Add(getdirkeytext(intpcount, dictinputvar), MySqlDbType.MediumBlob);
                            //cmddb.Parameters.AddWithValue(getdirkeytext(intpcount, dictinputvar), MySqlDbType.LongText);
                            cmddb.Parameters[getdirkeytext(intpcount, dictinputvar)].Value = paramColArray[colLoopCount + 1];
                            break;
                        case 18:
                            cmddb.Parameters.Add(getdirkeytext(intpcount, dictinputvar), MySqlDbType.JSON);                            
                            cmddb.Parameters[getdirkeytext(intpcount, dictinputvar)].Value = paramColArray[colLoopCount + 1];
                            break;
                    }
                    // }


                    colLoopCount = colLoopCount + 2;
                }
                rowLoopCount++;
            }
            return cmddb;
        }


        private int getdirkeyval(int colno, Dictionary<string, int> dictinputvarcom)
        {

            return dictinputvarcom.ElementAt(colno).Value;

        }

        private string getdirkeytext(int colno, Dictionary<string, int> dictinputvarcom)
        {

            return dictinputvarcom.ElementAt(colno).Key;

        }

    }
}