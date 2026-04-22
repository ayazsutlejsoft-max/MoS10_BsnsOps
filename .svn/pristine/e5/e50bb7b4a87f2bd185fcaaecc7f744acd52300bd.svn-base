

//using static Mos10App.Models.entities.MenuLocation;

using static NTPS5.BsnsOps.Model.HHUEvents.MenuLocation;

namespace NTPS5.BsnsOps.Model.HHUEvents
{

	public class LocationReportEvent : BarEvent, ILocationReportEvent
	{
        public int _logicalNumber { get; set; }
        public int _offset { get; set; }
        public ReportedState[] _reportStates { get; set; }

		public LocationReportEvent()
		{
			this.set_eventType(BarEventType.LOCATION_REPORT);
			_transactionType = TransactionType.BODY;
		}

		//public virtual int get_logicalNumber()
		//{
		//	return _logicalNumber;
		//}

		//public virtual void set_logicalNumber(int _logicalNumber)
		//{
		//	this._logicalNumber = _logicalNumber;
		//}

		//public virtual int get_offset()
		//{
		//	return _offset;
		//}

		//public virtual void set_offset(int _offset)
		//{
		//	this._offset = _offset;
		//}

		//public virtual ReportedState[] get_reportStates()
		//{
		//	return _reportStates;
		//}

		//public virtual void set_reportStates(ReportedState[] _reportStates)
		//{
		//	this._reportStates = _reportStates;
		//}

		//public override sbyte[] encode()
		//{
		//	sbyte[] parentBuffer = base.encode();
		//	sbyte[] buffer = new sbyte[parentBuffer.Length + 2 + _reportStates.Length];
		//	ByteHelpers.copyBuffer(parentBuffer, buffer, 0, parentBuffer.Length);
		//	int offset = parentBuffer.Length;
		//	buffer[offset] = (sbyte)_logicalNumber;
		//	offset++;
		//	buffer[offset] = (sbyte)_offset;
		//	offset++;
		//	for (int i = 0;i < _reportStates.Length;i++)
		//	{
		//		buffer[offset] = (sbyte)_reportStates[i].Value;
		//		offset++;
		//	}

		//	return buffer;
		//}

		public override void decode(sbyte[] data)
		{
			int offset = 1;
			_logicalNumber = data[offset];
			offset++;
			_offset = data[offset];
			offset++;
			_reportStates = new ReportedState[data.Length];
			for (int i = offset; i < data.Length; i++)
			{
				int reportedValue = (int)data[i];
				_reportStates[i] = ReportedState.fromInt(reportedValue);
			}
		}

        public override string ToString()
        {
			string str = this.GetType() + ": " + " _logicalNumber=" + _logicalNumber + " _offset=" + _offset + " _reportStates=" + "{ ";

			foreach(ReportedState k in _reportStates)
			{
				str += "["+ k.ToString() + "]";

				str += ", ";
			}

			str = str.Substring(0, str.Length - 2);
			str += " }";
			return str;
        }
    }

}