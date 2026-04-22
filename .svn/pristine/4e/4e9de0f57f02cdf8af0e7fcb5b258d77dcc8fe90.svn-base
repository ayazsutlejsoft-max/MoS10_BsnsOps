using Newtonsoft.Json;
using NTPS5.BsnsOps.Model;
using NTPS5.Security;
using System.Globalization;
using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace S5NTP.ResourcesBsnsOps
{
    public class helper_repository
    {
        public static bool SessionCheckFlag = true;

        public static string strinternalerror = "-1" + "|Internal Error";
        public static char colsep { get { return (char)195; } }//= (char)195; Used to build params for stored procedure --
        public static string Rowsep { get { return "#R!"; } }//= "#R!";      
        public static char colsepdesc { get { return (char)201; } } // = "É" Used to send parameteres in Stored Proecedure 
        public static char rowsepdesc { get { return (char)204; } } // = "Ì" Used to send parameteres in Stored Proecedure 
        public static string Columnsep { get { return "#C!"; } }//= "#C!";   //Mostly sent from Front End.`
        public static string KeyBytes { get { return "8080808080808080"; } } //Used in Encrypt/Decrypt api data (Cryptography)
        public static string iv { get { return "8080808080808080"; } } //Used in Encrypt/Decrypt api data (Cryptography)
        public static string TracePath { get { return "C:\\ELog\\TraceFile.txt"; } } //Trace the Bar Command process flow

        public static string serviceApiUrl = "http://localhost:5120";
        public static string pmsserviceApiUrl = "http://localhost:5125";
        public static string rfladapterserviceApiUrl = "http://localhost:5140";
        public static string serviceApiName = "/Home/PcktTrnsfrToBr";
        public static string MMSSessionGenApiUrl = "https://www.minibarsmartsnax.com:8084/POS/GenSessionForLoc"; //MMS Session Generation Api Url
        public static string MMSMstrPrdApiUrl = "https://www.minibarsmartsnax.com:8084/POS/MapMstrPrdLst"; //MMS Master Product Export Report Api Url
        public static string MMSPrdSlsApiUrl = "https://www.minibarsmartsnax.com:8084/POS/PSExport"; //MMS Product Sales Export Report Api Url
        public static string MMSRfillAlysApiUrl = "https://www.minibarsmartsnax.com:8084/POS/RFExport"; //MMS Refill Analysis Export Report Api Url
        public static string MMSDltEOMApiUrl = "https://www.minibarsmartsnax.com:8084/POS/DltEOMData"; //MMS Delete all S4
        public static string MMSDAS4ApiUrl = "https://www.minibarsmartsnax.com:8084/POS/DAS4Export";

        public static string LocalMMSSessionGenApiUrl = "http://localhost:6120/POS/GenSessionForLoc"; //MMS Session Generation Api Url
        public static string LocalMMSMstrPrdApiUrl = "http://localhost:6120/POS/MapMstrPrdLst"; //MMS Master Product Export Report Api Url
        public static string LocalMMSPrdSlsApiUrl = "http://localhost:6120/POS/PSExport"; //MMS Product Sales Export Report Api Url
        public static string LocalMMSRfillAlysApiUrl = "http://localhost:6120/POS/RFExport"; //MMS Refill Analysis Export Report Api Url
        public static string LocalMMSDltEOMApiUrl = "http://localhost:6120/POS/DltEOMData"; //MMS Delete all S4
        public static string LocalMMSDAS4ApiUrl = "http://localhost:6120/POS/DAS4Export";


        public static int myAdapterPort { get { return 10001; } }

        /// <summary>
        /// MR - 16-09-2025 - Created an instance of Random class and using it to make the process sleep randomly for sometime
        /// </summary>
        static Random random = new Random();

        // public object SecurityService { get; private set; }

        /// <summary>
        /// enumerations value for Login way type
        /// </summary>
        public enum LoginByFlag : byte
        {
            LoginByEmail = 1,
            LoginByUserID = 2
        };

        public enum LoginAccess : byte
        {
            AccessToWeb = 1,
            AccessToHHU = 2,
            AccessToBoth = 3,
        }

        public enum SalesSrvcChrg : byte
        {
            SalesSrvcChrgYes = 1,
            SalesSrvcChrgNo = 0
        }

        public enum RoomBulkUpdtFlg : int
        {
            BarModelUpdt = 5,
            BarMenuUpdt = 7,
            RoomStatus = 9
        }

        /// <summary>
        /// Check for DB Null values in Object
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static bool CheckForDBNull(object obj)
        {
            bool BlnRetVal = true;
            if (obj.Equals(System.DBNull.Value))
            {
                BlnRetVal = false;
            }
            return BlnRetVal;
        }

        /// <summary>
        /// MySQL Default datetime 
        /// </summary>
        /// <returns></returns>
        public static DateTime datetimedefault()
        {
            CultureInfo provider = new CultureInfo("en-US");
            return DateTime.ParseExact("0001-01-01", new string[] { "yyyy-MM-dd" }, provider, DateTimeStyles.None);
        }

        /// <summary>
        /// SQL Default datetime 
        /// </summary>
        /// <returns></returns>
        public static DateTime datetimedefaultforsql()
        {
            CultureInfo provider = new CultureInfo("en-US");
            return DateTime.ParseExact("1753-01-01", new string[] { "yyyy-MM-dd" }, provider, DateTimeStyles.None);
        }

        /// <summary>
        /// AP -- 09/03/2022  -- Generates The Session Token based on given string in Encrypted Format
        /// </summary>
        /// <param name="strempid"></param>
        /// <returns>
        /// string object
        /// </returns>

        public string GenerateSession(string strempid)
        {
            byte[] time = BitConverter.GetBytes(DateTime.Now.ToBinary());
            string token = Convert.ToBase64String(time.ToArray());
            token = SecurityService.Encrypt(token, strempid);

            return token;
        }

        /// <summary>
        /// AP -- 09/03/2022  -- It checks The Session based on the Token whether this it is active or not
        /// </summary>
        /// <param name="token"></param>
        /// <param name="strempid"></param>
        /// <returns>
        /// string object
        /// </returns>
        public string SessionCheck(string token, string strempid, string timeOut)
        {
            string retval = "false";
            byte[] data = Convert.FromBase64String(SecurityService.Decrypt(token, strempid));
            DateTime when = DateTime.FromBinary(BitConverter.ToInt64(data, 0));
            if (when.AddMinutes(Convert.ToDouble(timeOut))
                < DateTime.Now)
            {
                /// <summary>
                /// Need to format the message
                /// </summary>
                retval = "-5|Your Session has expired";
            }
            else
            {
                retval = "0|" + GenerateSession(strempid);
            }
            return retval;
        }

        /// <summary>
        /// AP -- 09/03/2022  --  check the flag whether session need to be verfied or not -- if flag is true then check otherwise pass default value
        /// </summary>
        /// <param name="token"></param>
        /// <param name="strempid"></param>
        /// <returns>
        /// [Comretvalues - error message on sucess or failure 
        /// </returns>
        public string SessionCheckWithFlag(String token, string strempid, string timeOut)
        {
            string retval = "false";
            if (helper_repository.SessionCheckFlag)
            {
                retval = SessionCheck(token, strempid, timeOut);
            }
            return retval;
        }

        /// <summary>
        /// get the local IP address.
        /// </summary>
        /// <returns></returns>
        public static string GetLocalIP()
        {
            IPHostEntry host;
            host = Dns.GetHostEntry(Dns.GetHostName());//get system IP address

            foreach (IPAddress ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString(); //network IP address
                }
            }

            return "127.0.0.1";
        }

        /// <summary>
        /// AP -- 20/04/2022  --  Converts the date to the format mmddyy
        /// </summary>
        /// <param name="dt"></param>
        /// <returns>
        /// [Comretvalues - error message on sucess or failure 
        /// </returns>
        public static string dateFormat(DateTime dt)
        {
            return dt.Month.ToString() + "-" + dt.Day.ToString() + "-" + dt.Year.ToString();
        }

        public static string GetRandomAlphaNumeric(int length) 
        {
            Random random = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, length)
                    .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        /// <summary>
        /// MR - 16-09-2025 - Added variable maxRetries and WriteLogEntryWithRetry() method
        /// </summary>
        public static string WriteToFile(string fileContent, string? path, string? logfilesize)
        {
            string[] pi;
            string path_;
            string filename;
            DateTime datetime_file;
            string[] Zip_file_entry;
            int Zip_file_Count;
            string Zip_filename;
            int maxRetries = 3;

            string message = "";
            int FileDeadSize;
            try
            {
                //FileDeadSize = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["LOGFILESIZEMB"]);
                //string[] directiory = path.Split("\\");
                string folder = path.Substring(0, path.LastIndexOf("\\", path.Length));
                FileDeadSize = int.Parse(logfilesize);
                pi = path.Split('.')[0].Split('\\');
                path_ = path.Split('.')[0];
                filename = pi[pi.Length - 1];

                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }
                if (!File.Exists(path))
                {
                    FileStream fs1 = File.Create(path);
                    fs1.Close();
                }
                else
                {
                    FileInfo fileInfo_txt = new FileInfo(path);



                    if (fileInfo_txt.CreationTime.Date != DateTime.Now.Date)
                    {
                        datetime_file = fileInfo_txt.CreationTime.Date;
                    }
                    else
                    {
                        datetime_file = DateTime.Now;
                    }
                    //if (fileInfo_txt.Length > 500 * Math.Pow(1024, 2) || fileInfo_txt.CreationTime.Date != DateTime.Now.Date)
                    if (fileInfo_txt.Length > FileDeadSize * Math.Pow(1024, 2) || fileInfo_txt.CreationTime.Date != DateTime.Now.Date)
                    {
                        string fileInfo_zip_path = path_ + $"{datetime_file.Month}-{datetime_file.Day}-{datetime_file.Year}.zip";
                        if (!File.Exists(fileInfo_zip_path))
                        {
                            using (FileStream zipFile = File.Open(fileInfo_zip_path, FileMode.CreateNew))
                            {
                                using (var archive = new ZipArchive(zipFile, ZipArchiveMode.Update))
                                {
                                    Zip_filename = filename + $"{datetime_file.Month}-{datetime_file.Day}-{datetime_file.Year}_1.txt";
                                    archive.CreateEntryFromFile(path, Path.GetFileName(Zip_filename));
                                }
                            }
                        }
                        else
                        {
                            using (FileStream zipFile = File.Open(fileInfo_zip_path, FileMode.Open))
                            {
                                using (var archive = new ZipArchive(zipFile, ZipArchiveMode.Update))
                                {

                                    Zip_file_Count = 0;
                                    if (archive.Entries.Count > 0)
                                    {
                                        Zip_file_entry = archive.Entries.Last().Name.Split('.')[0].Split('_');
                                        Zip_file_Count = Convert.ToInt32(Zip_file_entry[Zip_file_entry.Length - 1]);
                                    }

                                    Zip_filename = filename + $"{datetime_file.Month}-{datetime_file.Day}-{datetime_file.Year}_{Zip_file_Count + 1}.txt";

                                    archive.CreateEntryFromFile(path, Path.GetFileName(Zip_filename));
                                }
                            }
                        }


                        File.Delete(path);
                        FileStream fs1 = File.Create(path);
                        fs1.Close();
                        File.SetCreationTime(path, DateTime.Now);

                    }
                }

                //using (StreamWriter fs = new StreamWriter(path, true))
                //{
                //    fs.WriteLine("------------------------------------------------");
                //    fs.WriteLine(fileContent);
                //}
                WriteLogEntryWithRetry(path, fileContent, maxRetries);

            }
            catch (Exception ex)
            {
                using (StreamWriter fs = new StreamWriter("C:\\Elog\\ERNTPS5.txt", true))
                {
                    fs.WriteLine("------------------------------------------------");
                    fs.WriteLine(DateTime.Now.ToString() + " | [ Helper_Resources : WriteToFile ] " + ex.Message);
                    //}
                    //message = "-1|Exception during writing to file";
                    //EventLog.WriteEntry("WriteToFile", "HelperRepository | Exception during writing to file.",
                    //     EventLogEntryType.Error, 9305, 26, Encoding.ASCII.GetBytes(ex.Message));
                }
            }
            return message;
        }



        /// <summary>
        /// MR - 16-09-2025 - In this method, process try to acquire lock on file(by StreamWriter) if it fails doing so, it try for another 2 times (total 3 times)
        /// </summary>
        static void WriteLogEntryWithRetry(string path, string fileContent, int maxRetries)
        {
            for (int retry = 1; retry <= maxRetries; retry++)
            {
                try
                {
                    using (FileStream file = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
                    using (StreamWriter fs = new StreamWriter(file, Encoding.Unicode))
                    {
                        fs.WriteLine("------------------------------------------------");
                        fs.WriteLine($"PID {Environment.ProcessId} - Acquired the lock on file during {retry} st/nd attempt - {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");
                        fs.WriteLine(fileContent);
                    }
                    return; // Success - exit retry loop
                }
                catch (IOException)
                {
                    if (retry < maxRetries)
                    {
                        Thread.Sleep(random.Next(10, 50)); // retry again
                    }
                    else
                    {
                        throw new IOException($"PID {Environment.ProcessId} - Failed after {maxRetries} attempts");
                    }
                }
            }
        }



        public static string ExtractPortName(string deviceName)
        {
            int startIndex = deviceName.IndexOf("(COM");
            if (startIndex != -1)
            {
                int endIndex = deviceName.IndexOf(')', startIndex);
                if (endIndex != -1)
                {
                    return deviceName.Substring(startIndex + 1, endIndex - startIndex - 1);
                }
            }

            return null; // Return null if port name extraction fails
        }

        /// KRTK - 01/04/2024 - Added to check whether it is happy hour
        public static bool isItHappyHour(DayOfWeek day, DateTime saleTime, HappyHourOptionsWrapper hhp)
        {
            if (day == null || saleTime == null)
            {
                return false;
            }

            HappyHourOptions dayRepresent = null;
            if (hhp.LstHppyHurOptn != null && hhp.LstHppyHurOptn.Count > 0)
            {
                dayRepresent = hhp.LstHppyHurOptn.Single(w => w.HppyHurOptn_DyOfTheWk.ToUpper().Trim() == day.ToString().ToUpper().Trim());
            }
            else return false;

            if (dayRepresent.HppyHurOptn_Enbled == 0)
            { //Happy Hour is not enabled for the day passed to us
                return false;
            }
            if (dayRepresent != null)
            {

                string[] start = Array.Empty<string>();
                string[] end = Array.Empty<string>();
                if (dayRepresent.HppyHurOptn_StrtTm_str != null && dayRepresent.HppyHurOptn_EndTm_str != null)
                {
                    start = dayRepresent.HppyHurOptn_StrtTm_str.Split(":");
                    end = dayRepresent.HppyHurOptn_EndTm_str.Split(":");
                }
                else
                {
                    return false;
                }
                if (start.Length < 3 || end.Length < 3) { return false; }

                DateTime dt = DateTime.Now;

                if (dt.DayOfWeek != day)
                {
                    dt = dt.AddDays(-1);
                    if (dt.DayOfWeek != day)
                    {
                        return false;
                    }
                }

                DateTime startTime = new DateTime(dt.Year, dt.Month, dt.Day, int.Parse(start[0]), int.Parse(start[1]), int.Parse(start[2]));
                DateTime endTime = new DateTime(dt.Year, dt.Month, dt.Day, int.Parse(end[0]), int.Parse(end[1]), int.Parse(end[2]));

                if (isBetweenDates(saleTime, startTime, endTime))
                {
                    return true;
                }
            }
            return false;
        }

        /// KRTK - 01/04/2024 - Added to check whether if a date is within range
        public static bool isBetweenDates(DateTime testDate, DateTime startDate, DateTime endDate)
        {
            if (testDate == null || startDate == null || endDate == null)
            {
                return false;
            }
            return !(testDate < startDate || testDate > endDate);
        }

        // <summary>
        /// ADH -- 06/28/2024  --  Converts the json string to byte array
        /// </summary>
        // <param name="strjson"></param>
        /// <returns>
        /// [byte] - returns byte array
        /// </returns>
        public static byte[] ConvertToDecombytes(string strjson)
        {

            var bytes2 = Encoding.Unicode.GetBytes(strjson);  // MAKE SURE TEMP.txt EXISTS!!!

            Console.WriteLine("INPUT FILE IS " + bytes2.Length + " bytes");

            bytes2 = Compress(bytes2);

            //Console.WriteLine("COMPRESSED FILE IS " + bytes2.Length + " bytes");

            //File.WriteAllBytes("TEMP.br", bytes2);

            //var bytes3 = Decompress(bytes2);

            //Console.WriteLine("DECOMPRESSED FILE IS " + bytes2.Length + " bytes");

            //System.IO.File.WriteAllBytes("TEMP2.txt", bytes2)

            // System.IO.File.WriteAllBytes("TEMP2.txt", bytes2);



            //return BitConverter.ToString(bytes2);
            return bytes2;
            //return bytes2.ToString();
        }

        // <summary>
        /// ADH -- 06/28/2024  --  this method is used to compress the byte array data
        /// </summary>
        // <param name="strjson"></param>
        /// <returns>
        /// [byte] - returns byte array
        /// </returns>
        public static byte[] Compress(byte[] bytes)
        {
            using (var memoryStream = new MemoryStream())
            {
                using (var brotliStream = new BrotliStream(memoryStream, CompressionLevel.Fastest))
                {
                    brotliStream.Write(bytes, 0, bytes.Length);
                }
                return memoryStream.ToArray();
            }
        }

        // <summary>
        /// ADH -- 06/28/2024  --  this method is used to decompress the byte array data
        /// </summary>
        // <param name="strjson"></param>
        /// <returns>
        /// [byte] - returns byte array
        /// </returns>
        public static byte[] Decompress(byte[] bytes)
        {
            using (var memoryStream = new MemoryStream(bytes))
            {
                using (var outputStream = new MemoryStream())
                {
                    using (var decompressStream = new BrotliStream(memoryStream, CompressionMode.Decompress))
                    {
                        decompressStream.CopyTo(outputStream);
                    }
                    return outputStream.ToArray();
                }
            }
        }

        // Helper method to check if a string is numeric
        public static bool IsNumeric(string value)
        {
            return int.TryParse(value, out _);
        }

        // KRTK - 03/10/2025 - To be used wherever int to IP conversion is required
        public static string ipAddressToString(int address)
        {
            return string.Format("{0:D}.{1:D}.{2:D}.{3:D}", ((address >> 24) & 0x00ff), ((address >> 16) & 0x00ff), ((address >> 8) & 0x00ff), (address & 0x00ff));
        }

    }



    /// <summary>
    /// GP - 06/05/2023 - Data Encryption and decryption for all data input and outputs
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class helper_security_layer<T>
    {
        /// <summary>
        /// GP - 06/05/2023 - Data Decryption from encrypted data to class data
        /// </summary>
        /// <param name="master"></param>
        /// <returns></returns>
        public T Security_Layer_DataDecryption(CipherMaster master)
        {
            //Decrypted Encrypted data into string 
            string DecryptData = SecurityService.DataDecryption(master.EncryptData);

            //converted string into class
            T user = JsonConvert.DeserializeObject<T>(DecryptData);

            return user;
        }

        /// <summary>
        /// GP - 06/05/2023 - Data Encryption from class data to encrypted data
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public CipherMaster Security_Layer_DataEncryption(T user)
        {

            CipherMaster master = new CipherMaster();

            string user_str = JsonConvert.SerializeObject(user);

            //Encrypted class string into string
            master.EncryptData = SecurityService.DataEncryption(user_str);

            return master;
        }

    }

    

}