namespace NTPS5.BsnsOps.Model.HHUEvents
{
	public class AdHocSaleEvent : BarEvent
	{
		public AdHocSale _sale;

		public readonly int TIMESTAMP_LENGTH = 4;
        public readonly int ROOMID_LENGTH = 2;
        public readonly int USERID_LENGTH = 2;
        public readonly int PRODUCTID_LENGTH = 2;
        public readonly int QUANTITY_LENGTH = 1;
        public readonly int COUPON_QUANTITY_LENGTH = 1;

		public AdHocSaleEvent()
		{
			_eventType = BarEventType.ADHOC_SALE;
			_transactionType = TransactionType.STANDALONE;
		}

		//private sbyte[] encodeTimestamp()
		//{
		//	sbyte[] timestampBytes = new sbyte[TIMESTAMP_LENGTH];
		//	int saleTime = (int)(_sale.get_saleTime() / 1000);
		//	ByteHelpers.WriteBytes(saleTime, timestampBytes, 0, TIMESTAMP_LENGTH, true);
		//	return timestampBytes;
		//}

		//public sbyte[] encodeRoomId()
		//{
		//	sbyte[] roomIdBytes = new sbyte[ROOMID_LENGTH];
		//	ByteHelpers.WriteBytes(_sale.get_roomId(), roomIdBytes, 0, ROOMID_LENGTH, true);
		//	return roomIdBytes;
		//}

		//      public sbyte[] encodeUserId()
		//{
		//	sbyte[] userIdBytes = new sbyte[USERID_LENGTH];
		//	ByteHelpers.WriteBytes(_sale.get_userId(), userIdBytes, 0, USERID_LENGTH, true);
		//	return userIdBytes;
		//}

		//      public sbyte[] encodeProductId()
		//{
		//	sbyte[] productIdBytes = new sbyte[PRODUCTID_LENGTH];
		//	ByteHelpers.WriteBytes(_sale.get_productId(), productIdBytes, 0, PRODUCTID_LENGTH, true);
		//	return productIdBytes;
		//}

		//public override sbyte[] encode()
		//{
		//	sbyte[] parentBuffer = base.encode();
		//	sbyte[] timestampBuffer = encodeTimestamp();
		//	sbyte[] roomIdBuffer = encodeRoomId();
		//	sbyte[] userIdBuffer = encodeUserId();
		//	sbyte[] productIdBuffer = encodeProductId();

		//	sbyte[] buffer = new sbyte[parentBuffer.Length + TIMESTAMP_LENGTH + ROOMID_LENGTH + USERID_LENGTH + PRODUCTID_LENGTH + QUANTITY_LENGTH + COUPON_QUANTITY_LENGTH];
		//	int offset = 0;
		//	ByteHelpers.copyBuffer(parentBuffer, buffer, 0, parentBuffer.Length);
		//	offset += parentBuffer.Length;

		//	ByteHelpers.copyBuffer(timestampBuffer, buffer, offset, TIMESTAMP_LENGTH);
		//	offset += TIMESTAMP_LENGTH;

		//	ByteHelpers.copyBuffer(roomIdBuffer, buffer, offset, ROOMID_LENGTH);
		//	offset += ROOMID_LENGTH;

		//	ByteHelpers.copyBuffer(userIdBuffer, buffer, offset, USERID_LENGTH);
		//	offset += USERID_LENGTH;

		//	ByteHelpers.copyBuffer(productIdBuffer, buffer, offset, PRODUCTID_LENGTH);
		//	offset += PRODUCTID_LENGTH;

		//	buffer[offset] = (sbyte)_sale.get_quantity();
		//	offset++;

		//	buffer[offset] = (sbyte)_sale.get_couponQuantity();
		//	offset++;

		//	return buffer;
		//}

		//public virtual AdHocSale get_sale()
		//{
		//	return _sale;
		//}

		//public virtual void set_sale(AdHocSale _sale)
		//{
		//	this._sale = _sale;
		//}

		public override void decode(sbyte[] data)
		{
			int offset = 1;
			AdHocSale sale = new AdHocSale();

			sbyte[] timestamp = ByteHelpers.copyBuffer(data, offset, TIMESTAMP_LENGTH);
			Array.Reverse(timestamp);
			int timeStampValue = ByteHelpers.byteArrayToInt(timestamp);
			sale.set_saleTime(timeStampValue);
			offset += TIMESTAMP_LENGTH;

			sbyte[] roomid = ByteHelpers.copyBuffer(data, offset, ROOMID_LENGTH);
            Array.Reverse(roomid);
            int roomIdValue = ByteHelpers.byteArrayToInt(roomid);
			sale.set_roomId(roomIdValue);
			offset += ROOMID_LENGTH;

			sbyte[] userId = ByteHelpers.copyBuffer(data, offset, USERID_LENGTH);
            Array.Reverse(userId);
            int userIdValue = ByteHelpers.byteArrayToInt(userId);
			sale.set_userId(userIdValue);
			offset += USERID_LENGTH;

			sbyte[] productId = ByteHelpers.copyBuffer(data, offset, PRODUCTID_LENGTH);
            Array.Reverse(productId);
            int productIdValue = ByteHelpers.byteArrayToInt(productId);
			sale.set_productId(productIdValue);
			offset += PRODUCTID_LENGTH;

			int quantity = data[offset];
			sale.set_quantity(quantity);
			offset += 1;

			//int couponQuanity = data[offset];
			//sale.set_couponQuantity(couponQuanity);

			this._sale = sale;
		}

        public override string ToString()
        {
            return this.GetType()+": " + _sale.ToString();

		}

    }

}