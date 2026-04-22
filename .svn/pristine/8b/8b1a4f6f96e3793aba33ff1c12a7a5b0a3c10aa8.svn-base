using NTPS5.BsnsOps.Model;
using S5NTP.DBManagement;
using S5NTP.ErrorPublisher;
using S5NTP.MySQLCmdPrms;
using S5NTP.ResourcesBsnsOps;
using System.Data;

namespace BarModelBsnsOps
{
    public class BarModelLkUpCRUDOps : MySQLCmdRet
    {
        private ApplicationDefaults _appDflts;
        public BarModelLkUpCRUDOps(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
        }

        /// <summary>
        /// ADH -- 22/03/2022 -- Insert or Update Devices Info
        /// </summary>
        /// <param name="ds">Devices</param>
        /// <returns>
        /// [Comretvalues] - Flag (success/fail)
        /// </returns>
        public Comretvalues Devices_Save(Devices ds)
        {
            Comretvalues Cmrt = new();
            DapperORM dpr = new(_appDflts);
            try
            {
                if (ds.DeviceID > 0)
                {
                    int affectedFlag = dpr.UpdateGeneric<Devices>(ds);
                    if (affectedFlag==0)
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "0 | Device Updated Successfully" };
                    else if (affectedFlag == -3)
                    Cmrt = new Comretvalues { Comm_ErrorDesc = "-3 | Duplicate Device Name" };
                    else
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Device Update Failed" };
                }
                else
                {
                    int affectedRowId = dpr.InsertGeneric<Devices>(ds);
                    if (affectedRowId > 0)
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "0 | Device Added Successfully" };
                    else if (affectedRowId == -3)
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "-3 | Duplicate Device Name" };

                    else
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Device Insert Failed" };
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new S5NTPErrorPublisher(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Devices_Save()", this.GetType().Name);
                Cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - Devices_Save()" };
            }
            return Cmrt;
        }

        /// <summary>
        /// Get All Devices Details and Individual Devices based on ID
        /// </summary>
        /// <param name="ds">Devices</param>
        /// <returns>
        /// List data - having one or more Devices info
        /// </returns>
        public List<Devices> GetAllDevicesDtls(Devices ds)
        {
            DapperORM dpr = new(_appDflts);
            List<Devices> Lstdevices = new();
            try
            {
                Lstdevices = dpr.GetAllRecordsGenericList<Devices>().Cast<Devices>().ToList();
                if (Lstdevices.Count > 0)
                {
                    if (ds.DeviceID != 0)
                    {
                        ds = Lstdevices.SingleOrDefault(i => i.DeviceID == ds.DeviceID);
                        ds.ErrorDesc = "0 | Success";
                        Lstdevices.Clear();
                        Lstdevices.Add(ds);
                    }
                    Lstdevices.FirstOrDefault().ErrorDesc = "0 | Success";
                }
                else
                {
                    Lstdevices = new List<Devices> { new Devices { ErrorDesc = "-1 | No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetAllDevicesDtls()", this.GetType().Name);
                Lstdevices = new List<Devices> { new Devices { ErrorDesc = helper_repository.strinternalerror + " - GetAllDevicesDtls()" } };
            }
            return Lstdevices;
        }
    }
}
