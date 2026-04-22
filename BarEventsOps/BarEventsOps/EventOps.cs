using MySql.Data.MySqlClient;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using S5NTP.DBManagement;
using S5NTP.ErrorPublisher;
using S5NTP.MySQLCmdPrms;
using S5NTP.ResourcesBsnsOps;
using System.Data;
using System.Text;

namespace NTPS5.BsnsOps.BarEventsOps
{
    public class EventOps : MySQLCmdRet
    {
        private ApplicationDefaults _appDflts;

        public EventOps(ApplicationDefaults applicationDefaults)
        {
            _appDflts = applicationDefaults;
        }

        /// <summary>
        /// Retrieves a list of <see cref="Events"/> from the database. 
        /// If a specific <see cref="EventId"/> is provided in the parameter, only that event is returned. 
        /// The list is sorted by event creation time and includes error handling for potential failures.
        /// </summary>
        /// <param name="pc">The event object containing the filter parameters, including an optional <see cref="EventId"/>.</param>
        /// <returns>
        /// A list of <see cref="Events"/> objects representing the events from the database. 
        /// If no events are found, a list with an error message is returned.
        /// </returns>
        /// <exception cref="Exception">
        /// Thrown if an error occurs during data retrieval or processing. The error is caught, logged, and an appropriate error message is returned.
        /// </exception>
        public List<Events> GetAllEvents(Events pc)
        {
            DapperORM dpr = new(_appDflts);
            List<Events> LstPrdCatg = new();
            try
            {
                LstPrdCatg = dpr.GetAllRecordsGenericList<Events>().Cast<Events>().ToList();
                if (LstPrdCatg.Count > 0)
                {
                    if (pc.EventId != 0)
                    {
                        pc = LstPrdCatg.SingleOrDefault(i => i.EventId == pc.EventId);
                        pc.ErrorDesc = "0 | Success";
                        LstPrdCatg.Clear();
                        LstPrdCatg.Add(pc);
                    }
                    LstPrdCatg.FirstOrDefault().ErrorDesc = "0 | Success";
                    LstPrdCatg.OrderBy(o => o.Event_CreateTime).ToList();
                }
                else
                {
                    LstPrdCatg = new List<Events> { new Events { ErrorDesc = "-1 | No data found" } };
                }
            }
            catch (Exception execp)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(execp, "Internal Server Error - GetAllEvents", this.GetType().Name);
                LstPrdCatg = new List<Events> { new Events { ErrorDesc = helper_repository.strinternalerror + " - GetAllEvents" } };
            }
            LstPrdCatg = LstPrdCatg.OrderBy(i => i.Event_CreateTime).ToList();
            return LstPrdCatg;
        }

        /// <summary>
        /// Saves the event data. If the event already exists (identified by a positive <see cref="EventId"/>), 
        /// it updates the event; otherwise, it inserts a new event.
        /// </summary>
        /// <param name="pc">The event object containing the details to be saved.</param>
        /// <returns>
        /// A <see cref="Comretvalues"/> object that contains a success or error message indicating 
        /// whether the event was inserted or updated successfully, or if an error occurred.
        /// </returns>
        /// <exception cref="Exception">
        /// Thrown if an error occurs during the database operation. The error is caught, logged, and an error message is returned.
        /// </exception>
        public Comretvalues Events_Save(Events pc)
        {
            Comretvalues Cmrt = new();
            DapperORM dpr = new(_appDflts);
            try
            {
                if (pc.EventId > 0)
                {
                    int affectedFlag = dpr.UpdateGeneric<Events>(pc);
                    if (affectedFlag == 0)
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "0 | Events Updated Successfully" };

                    else
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Events Update Failed" };
                }
                else
                {
                    int affectedRowId = dpr.InsertGeneric<Events>(pc);
                    if (affectedRowId > 0)
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "0 | Events Added Successfully" };

                    else
                        Cmrt = new Comretvalues { Comm_ErrorDesc = "-1 | Events Insert Failed" };
                }

            }

            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new S5NTPErrorPublisher(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - Events_Save", this.GetType().Name);
                Cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - Events_Save" };
            }
            return Cmrt;
        }

        /// <summary>
        /// SMR - 11/21/2023 - Save Shelf Events received from bar
        /// </summary>
        /// <param name="SlsTxId"></param>
        /// <returns></returns>
        public Comretvalues SaveShelfEvents(ShelfEventStub shlfEvnt)
        {
            Comretvalues cmrt = new();
            MySqlCommand cmddb = new();
            Dictionary<string, int> dictionputassvar = new();
            StringBuilder strbuild = new();
            DataSet dst1 = new();
            S5NTPDBMngt db1 = new(_appDflts);

            try
            {
                dictionputassvar.Add("var_SE_BarId", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_SE_EvntId", (int)DataTypeId.Int);
                dictionputassvar.Add("int_SE_GipN", (int)DataTypeId.Int);
                dictionputassvar.Add("int_SE_PlgnAddr", (int)DataTypeId.Int);
                dictionputassvar.Add("var_SE_ShlfStatus", (int)DataTypeId.VarChar);
                dictionputassvar.Add("int_SE_SensorNum", (int)DataTypeId.Int);
                dictionputassvar.Add("var_SE_RawEvent", (int)DataTypeId.VarChar);

                strbuild.Append("1" + helper_repository.colsep + shlfEvnt.SE_BarId + helper_repository.colsep);
                strbuild.Append("2" + helper_repository.colsep + shlfEvnt.SE_EvntId + helper_repository.colsep);
                strbuild.Append("3" + helper_repository.colsep + shlfEvnt.SE_GipN + helper_repository.colsep);
                strbuild.Append("4" + helper_repository.colsep + shlfEvnt.SE_PlgnAddr + helper_repository.colsep);
                strbuild.Append("5" + helper_repository.colsep + shlfEvnt.SE_ShlfStatus + helper_repository.colsep);
                strbuild.Append("6" + helper_repository.colsep + shlfEvnt.SE_SensorNum + helper_repository.colsep);
                strbuild.Append("7" + helper_repository.colsep + shlfEvnt.SE_RawEvent);

                cmddb = ReturnSqlCmdwithparams(dictionputassvar, strbuild.ToString());

                dst1 = db1.DBTransact("S5NTP.ShelfEventStub_Ins", strbuild.ToString(), cmddb, S5NTPDBMngt.IsnLevel.ReadCommited);  //stored proc name,STRING,COMMAND OBJECT

                if (dst1.Tables[0].Rows.Count > 0)
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = dst1.Tables[0].Rows[0][0].ToString() + "|" + dst1.Tables[0].Rows[0][1].ToString() };
                }
                else
                {
                    cmrt = new Comretvalues { Comm_ErrorDesc = "-1|Failed" };
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(_appDflts);
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SaveShelfEvents", this.GetType().Name);
                cmrt = new Comretvalues { Comm_ErrorDesc = helper_repository.strinternalerror + " - SaveShelfEvents" };
            }
            return cmrt;
        }
    }
}
