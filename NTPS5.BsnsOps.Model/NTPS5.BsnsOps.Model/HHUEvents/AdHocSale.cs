namespace NTPS5.BsnsOps.Model.HHUEvents
{

	public class AdHocSale : IAdHocSale
	{
		public long SaleTime { get; set; }
		public int RoomId { get; set; }
		public int UserId { get; set; }
		public int PrdId { get; set; }
		public int Quantity { get; set; }
		public int CouponQuantity { get; set; }
		public string Prd_Name { get; set; }


		//public virtual string get_productname()
		//{
		//	return Prd_Name;
		//}
		//public virtual void set_productname(string productname)
		//{
		//	this.Prd_Name = productname;
		//}
		//public virtual long get_saleTime()
		//{
		//	return SaleTime;
		//}
		public virtual void set_saleTime(long saleTime)
		{
			this.SaleTime = saleTime;
		}
		public virtual int get_roomId()
		{
			return RoomId;
		}
		public virtual void set_roomId(int _roomId)
		{
			this.RoomId = _roomId;
		}
		//public virtual int get_userId()
		//{
		//	return UserId;
		//}
		public virtual void set_userId(int userId)
		{
			this.UserId = userId;
		}
		public virtual int get_productId()
		{
			return PrdId;
		}
		public virtual void set_productId(int productId)
		{
			this.PrdId = productId;
		}
		public virtual int get_quantity()
		{
			return Quantity;
		}
		public virtual void set_quantity(int quantity)
		{
			this.Quantity = quantity;
		}
		//public virtual int get_couponQuantity()
		//{
		//	return CouponQuantity;
		//}
		public virtual void set_couponQuantity(int couponQuantity)
		{
			this.CouponQuantity = couponQuantity;
		}

		public string ToString()
		{
			return "SaleTime=" + this.SaleTime + " RoomId=" + this.RoomId + " UserId=" + this.UserId + " PrdId=" + this.PrdId + " Quantity=" + this.Quantity;
		}

	}

}