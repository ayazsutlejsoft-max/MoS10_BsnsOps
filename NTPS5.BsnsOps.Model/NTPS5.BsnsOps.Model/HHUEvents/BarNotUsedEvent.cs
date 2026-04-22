

namespace NTPS5.BsnsOps.Model.HHUEvents
{

	public class BarNotUsedEvent : BarEvent, IHHUEvent
	{
		public long _timestamp { get; set; }
        public int _barId { get; set; }
        public int _refillId { get; set; }
        public int _userId { get; set; }

        public readonly int TIMESTAMP_LENGTH = 4;
        public readonly int BARID_LENGTH = 2;
        public readonly int REFILLID_LENGTH = 2;
        public readonly int USERID_LENGTH = 2;

		public BarNotUsedEvent()
		{
			_eventType = BarEventType.BAR_NOT_USED;
			_transactionType = TransactionType.STANDALONE;
		}

        //      public sbyte[] encodeTimestamp()
        //{
        //	sbyte[] timestampBytes = new sbyte[TIMESTAMP_LENGTH];
        //          int unsignedTimestamp = (int)(_timestamp / 1000);
        //          ByteHelpers.WriteBytes(unsignedTimestamp, timestampBytes, 0, TIMESTAMP_LENGTH, true);
        //	return timestampBytes;
        //}

        //      public sbyte[] encodeBarId()
        //{
        //	sbyte[] barIdBytes = new sbyte[BARID_LENGTH];
        //	ByteHelpers.WriteBytes(_barId, barIdBytes, 0, BARID_LENGTH, true);
        //	return barIdBytes;
        //}

        //      public sbyte[] encodeRefillId()
        //{
        //	sbyte[] refillIdBytes = new sbyte[REFILLID_LENGTH];
        //	ByteHelpers.WriteBytes(_refillId, refillIdBytes, 0, REFILLID_LENGTH, true);
        //	return refillIdBytes;
        //}

        //      public sbyte[] encodeUserId()
        //{
        //	sbyte[] userIdBytes = new sbyte[USERID_LENGTH];
        //	ByteHelpers.WriteBytes(_userId, userIdBytes, 0, USERID_LENGTH, true);
        //	return userIdBytes;
        //}

        //public override sbyte[] encode()
        //{
        //	sbyte[] parentBuffer = base.encode();
        //	sbyte[] timestampBuffer = encodeTimestamp();
        //	sbyte[] barIdBuffer = encodeBarId();
        //	sbyte[] refillIdBuffer = encodeRefillId();
        //	sbyte[] userIdBuffer = encodeUserId();

        //	sbyte[] buffer = new sbyte[parentBuffer.Length + TIMESTAMP_LENGTH + BARID_LENGTH + REFILLID_LENGTH + USERID_LENGTH];
        //	int offset = 0;
        //	ByteHelpers.copyBuffer(parentBuffer, buffer, 0, parentBuffer.Length);
        //	offset += parentBuffer.Length;
        //	ByteHelpers.copyBuffer(timestampBuffer, buffer, offset, TIMESTAMP_LENGTH);
        //	offset += TIMESTAMP_LENGTH;
        //	ByteHelpers.copyBuffer(barIdBuffer, buffer, offset, BARID_LENGTH);
        //	offset += BARID_LENGTH;
        //	ByteHelpers.copyBuffer(refillIdBuffer, buffer, offset, REFILLID_LENGTH);
        //	offset += REFILLID_LENGTH;
        //	ByteHelpers.copyBuffer(userIdBuffer, buffer, offset, USERID_LENGTH);
        //	offset += USERID_LENGTH;

        //	return buffer;
        //}

        //public virtual long get_timestamp()
        //{
        //	return _timestamp;
        //}

        //public virtual void set_timestamp(long _timestamp)
        //{
        //	this._timestamp = _timestamp;
        //}

        //public override int get_barId()
        //{
        //	return _barId;
        //}

        //public override void set_barId(int _barId)
        //{
        //	this._barId = _barId;
        //}

        //public virtual int get_refillId()
        //{
        //	return _refillId;
        //}

        //public virtual void set_refillId(int _refillId)
        //{
        //	this._refillId = _refillId;
        //}

        //public virtual int get_userId()
        //{
        //	return _userId;
        //}

        //public virtual void set_userId(int _userId)
        //{
        //	this._userId = _userId;
        //}

        public override void decode(sbyte[] data)
        {
            int offset = 1;

            sbyte[] timestamp = ByteHelpers.copyBuffer(data, offset, TIMESTAMP_LENGTH);
            Array.Reverse(timestamp);
            _timestamp = ByteHelpers.byteArrayToInt(timestamp);
            offset += TIMESTAMP_LENGTH;

            sbyte[] barid = ByteHelpers.copyBuffer(data, offset, BARID_LENGTH);
            Array.Reverse(barid);
            _barId = ByteHelpers.byteArrayToInt(barid);
            offset += BARID_LENGTH;

            sbyte[] refillid = ByteHelpers.copyBuffer(data, offset, REFILLID_LENGTH);
            Array.Reverse(refillid);
            _refillId = ByteHelpers.byteArrayToInt(refillid);
            offset += REFILLID_LENGTH;

            sbyte[] userId = ByteHelpers.copyBuffer(data, offset, USERID_LENGTH);
            Array.Reverse(userId);
            _userId = ByteHelpers.byteArrayToInt(userId);

        }

        public override string ToString()
        {
            return this.GetType() + ": " + " _timestamp=" + _timestamp + " _refillId=" + _refillId + " _userId=" + _userId + " _barId=" + _barId;
        }
    }

}