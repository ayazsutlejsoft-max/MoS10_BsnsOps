

namespace NTPS5.BsnsOps.Model.HHUEvents
{

	public class MenuChangeEvent : BarEvent, IMenuChangeEvent
	{
		public int _menuId { get; set; }

		public MenuChangeEvent()
		{
			this._eventType = BarEventType.MENU_CHANGE;
		}

		//public override sbyte[] encode()
		//{
		//	sbyte[] parentBuffer = base.encode();

		//	sbyte[] buffer = new sbyte[parentBuffer.Length + 2];
		//	int offset = parentBuffer.Length;
		//	ByteHelpers.copyBuffer(parentBuffer, buffer, 0, parentBuffer.Length);

		//	ByteHelpers.WriteBytes(_menuId, buffer, offset, 2, true);

		//	return buffer;
		//}

		//public virtual int get_menuId()
		//{
		//	return _menuId;
		//}

		//public virtual void set_menuId(int _menuId)
		//{
		//	this._menuId = _menuId;
		//}

		public override void decode(sbyte[] data)
		{
            // KRTK - 03/06/2026 - Changed offset from 1 to 0 as array gets reversed going further
            int offset = 0;

			// KRTK - 03/06/2026 - Reversing array as input is in Little Endian format
			sbyte[] menuIdBytes = ByteHelpers.copyBuffer(data.Reverse().ToArray(), offset, 2);
			_menuId = ByteHelpers.byteArrayToInt(menuIdBytes);

		}

        public override string ToString()
        {
            return this.GetType() + ": " + " _menuId=" + this._menuId;
        }

    }

}