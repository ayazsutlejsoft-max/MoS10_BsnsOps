
namespace NTPS5.BsnsOps.Model.HHUEvents
{
	public class BarEvent : IBarEvent
	{
		public sealed class BarEventType
		{
			public static readonly BarEventType DND = new BarEventType("DND", InnerEnum.DND, 100);
			public static readonly BarEventType REFILL_START = new BarEventType("REFILL_START", InnerEnum.REFILL_START, 101);
			public static readonly BarEventType MENU_CHANGE = new BarEventType("MENU_CHANGE", InnerEnum.MENU_CHANGE, 104);
			public static readonly BarEventType REFILL_END = new BarEventType("REFILL_END", InnerEnum.REFILL_END, 105);
			public static readonly BarEventType BAR_NOT_USED = new BarEventType("BAR_NOT_USED", InnerEnum.BAR_NOT_USED, 106);
			public static readonly BarEventType ADHOC_SALE = new BarEventType("ADHOC_SALE", InnerEnum.ADHOC_SALE, 107);
			public static readonly BarEventType LOCATION_REPORT = new BarEventType("LOCATION_REPORT", InnerEnum.LOCATION_REPORT, 109);
			public static readonly BarEventType GRS = new BarEventType("GRS", InnerEnum.GRS, 110);
            public static readonly BarEventType PIB = new BarEventType("PIB", InnerEnum.PIB, 111);

            private static readonly IList<BarEventType> valueList = new List<BarEventType>();

			 public BarEventType()
			{
				valueList.Add(DND);
				valueList.Add(REFILL_START);
				valueList.Add(MENU_CHANGE);
				valueList.Add(REFILL_END);
				valueList.Add(BAR_NOT_USED);
				valueList.Add(ADHOC_SALE);
				valueList.Add(LOCATION_REPORT);
				valueList.Add(GRS);
                valueList.Add(PIB);
            }

			public enum InnerEnum
			{
				DND,
				REFILL_START,
				MENU_CHANGE,
				REFILL_END,
				BAR_NOT_USED,
				ADHOC_SALE,
				LOCATION_REPORT,
				GRS,
				PIB
			}

			public readonly InnerEnum innerEnumValue;
            public readonly string nameValue;
            public readonly int ordinalValue;
            public static int nextOrdinal = 0;

			public readonly int value;

            public BarEventType(string name, InnerEnum innerEnum, int value)
			{
				this.value = value;

				nameValue = name;
				ordinalValue = nextOrdinal++;
				innerEnumValue = innerEnum;
			}

            public int Value
            {
                get
                {
                    return value;
                }
            }

            public static BarEventType[] GetAllEventTypes()
            {
                return new BarEventType[] { DND, REFILL_START, MENU_CHANGE, REFILL_END, BAR_NOT_USED, ADHOC_SALE, LOCATION_REPORT, GRS, PIB };
            }

            public static BarEventType fromInt(int value)
            {
                BarEventType eType = null;

                BarEventType[] allEvents = GetAllEventTypes();
                for (int i = 0; i < allEvents.Length; i++)
                {
                    if (allEvents[i].Value == value)
                    {
                        eType = allEvents[i];
                    }
                }

                return eType;
            }

            //public static IList<BarEventType> values()
            //{
            //	return valueList;
            //}

            //public int ordinal()
            //{
            //	return ordinalValue;
            //}

            //public override string ToString()
            //{
            //    return nameValue;
            //}

            //public static BarEventType valueOf(string name)
            //{
            //	foreach (BarEventType enumInstance in BarEventType.valueList)
            //	{
            //		if (enumInstance.nameValue == name)
            //		{
            //			return enumInstance;
            //		}
            //	}
            //	throw new System.ArgumentException(name);
            //}
        }

		public enum TransactionType
		{
			START,
			STANDALONE,
			BODY,
			END
		}

        public virtual string ToString()
        {
            return "";
        }

        public static int MAX_STATE_SIZE = 16;
        public BarEventType _eventType { get; set; }
        public int _id { get; set; }
        public int _barId { get; set; }
        public bool _sent { get; set; }
        public sbyte[] _encodedData { get; set; }

        public TransactionType _transactionType { get; set; }


        //public virtual sbyte[] encode()
        //{
        //    sbyte[] buffer = new sbyte[1];
        //    buffer[0] = (sbyte)_eventType.Value;

        //    return buffer;
        //}

        public virtual void decode(sbyte[] data)
        {
        }

        public static BarEvent parse(sbyte[] data)
        {
            BarEvent @event = null;
            int eventType = data[0];
            BarEventType barEventType = BarEventType.fromInt(eventType);
            switch (barEventType.innerEnumValue)
            {
                case NTPS5.BsnsOps.Model.HHUEvents.BarEvent.BarEventType.InnerEnum.REFILL_START:
                    @event = new RefillStartEvent();
                    break;
                case NTPS5.BsnsOps.Model.HHUEvents.BarEvent.BarEventType.InnerEnum.LOCATION_REPORT:
                    @event = new LocationReportEvent();
                    break;
                case NTPS5.BsnsOps.Model.HHUEvents.BarEvent.BarEventType.InnerEnum.REFILL_END:
                    @event = new RefillEndEvent();
                    break;
                case NTPS5.BsnsOps.Model.HHUEvents.BarEvent.BarEventType.InnerEnum.ADHOC_SALE:
                    @event = new AdHocSaleEvent();
                    break;
                case NTPS5.BsnsOps.Model.HHUEvents.BarEvent.BarEventType.InnerEnum.DND:
                    @event = new DNDEvent();
                    break;
                case NTPS5.BsnsOps.Model.HHUEvents.BarEvent.BarEventType.InnerEnum.GRS:
                    @event = new GRSEvent();
                    break;
                case NTPS5.BsnsOps.Model.HHUEvents.BarEvent.BarEventType.InnerEnum.BAR_NOT_USED:
                    @event = new BarNotUsedEvent();
                    break;
                case NTPS5.BsnsOps.Model.HHUEvents.BarEvent.BarEventType.InnerEnum.MENU_CHANGE:
                    @event = new MenuChangeEvent();
                    break;
                case NTPS5.BsnsOps.Model.HHUEvents.BarEvent.BarEventType.InnerEnum.PIB:
                    @event = new PIBEvent();
                    break;
            }
            @event.decode(data);

            return @event;
        }

        //public virtual int get_barId()
        //{
        //	return _barId;
        //}

        public virtual void set_barId(int barId)
        {
            this._barId = barId;
        }

        //public virtual BarEventType get_eventType()
        //{
        //	return _eventType;
        //}

        public virtual void set_eventType(BarEventType _eventType)
        {
            this._eventType = _eventType;
        }

        //public virtual bool is_sent()
        //{
        //	return _sent;
        //}

        //public virtual void set_sent(bool _sent)
        //{
        //	this._sent = _sent;
        //}

        //public virtual TransactionType get_transactionType()
        //{
        //	return _transactionType;
        //}

        //public virtual int get_id()
        //{
        //	return _id;
        //}

        //public virtual void set_id(int _id)
        //{
        //	this._id = _id;
        //}

        //public virtual sbyte[] get_encodedData()
        //{
        //    if (_encodedData == null)
        //    {
        //        _encodedData = encode();
        //    }
        //    return _encodedData;
        //}

        public virtual void set_encodedData(sbyte[] _encodedData)
        {
            this._encodedData = _encodedData;
        }

    }

}