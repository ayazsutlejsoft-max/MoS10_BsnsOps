
namespace NTPS5.BsnsOps.Model.HHUEvents
{

	public class Expiration : IExpiration
	{

		public string mBarId { get; set; }
		public int mLocationId { get; set; }
        public string mExpiration { get; set; }
        public string mLastRefillDate { get; set; }
        public int mXmlMenuIndex { get; set; }
        public bool mHasBeenUpdated = false;
		public int mShelfLife { get; set; }

        //public virtual string BarId
        //{
        //	get
        //	{
        //		return mBarId;
        //	}
        //	set
        //	{
        //		mBarId = value;
        //	}
        //}


        //public virtual int LocationId
        //{
        //	get
        //	{
        //		return mLocationId;
        //	}
        //	set
        //	{
        //		mLocationId = value;
        //	}
        //}


        //public virtual string getExpiration()
        //{
        //	return mExpiration;
        //}

        //public virtual string ExpirationDisplay
        //{
        //	get
        //	{
        //		return mExpiration.Substring(0, mExpiration.IndexOf(' '));
        //	}
        //}

        //public virtual void setExpiration(string exp)
        //{
        //	mExpiration = exp;
        //}

        //public virtual void setExpiration(int day, int month, int year)
        //{
        //	string other = mExpiration.Substring(mExpiration.IndexOf(' '));
        //          // Increase month by one because it's 0 based

        //          //Need to change as per C# syntax - -RD 25/08
        //          //mExpiration = year + "-" + (month < 10 ? "0" + month : month) + "-" + (day < 10 ? "0" + day : day) + other;
        //      }

        //      public virtual string LastRefillDate
        //{
        //	get
        //	{
        //		return mLastRefillDate;
        //	}
        //	set
        //	{
        //		mLastRefillDate = value;
        //	}
        //}


        //public virtual int XmlMenuIndex
        //{
        //	get
        //	{
        //		return mXmlMenuIndex;
        //	}
        //	set
        //	{
        //		mXmlMenuIndex = value;
        //	}
        //}


        //public virtual bool hasBeenUpdated()
        //{
        //	return mHasBeenUpdated;
        //}

        //public virtual bool HasBeenUpdated
        //{
        //	set
        //	{
        //		mHasBeenUpdated = value;
        //	}
        //}

        //public virtual int ShelfLife
        //{
        //	get
        //	{
        //		return mShelfLife;
        //	}
        //	set
        //	{
        //		mShelfLife = value;
        //	}
        //}


        /*	public virtual DateTime ExpirationAsCalendar
            {
                get
                {
                    //Need to change as per C# syntax - -RD 25/08
                    //SimpleDateFormat sdf = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss.S"); //2017-12-14 16:24:26.0
                    try
                    {


                        //DateTime date = sdf.parse(mExpiration);
                        DateTime date = DateTime.Parse(Now()mExpiration);
                        DateTime cal = new DateTime();
                        cal = new DateTime(date);
                        return cal;
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.ToString());
                        Console.Write(e.StackTrace);
                        return null;
                    }
                }
            }*/

    }

}