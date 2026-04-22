
namespace NTPS5.BsnsOps.Model.HHUEvents
{
    public class MenuLocation
    {
        public sealed class LocationState
        {
            public static readonly LocationState EMPTY = new LocationState("EMPTY", InnerEnum.EMPTY, 0);
            public static readonly LocationState READY = new LocationState("READY", InnerEnum.READY, 1);
            public static readonly LocationState SOLD = new LocationState("SOLD", InnerEnum.SOLD, 2);
            public static readonly LocationState REPLACED = new LocationState("REPLACED", InnerEnum.REPLACED, 3);
            public static readonly LocationState OCCLUDED = new LocationState("OCCLUDED", InnerEnum.OCCLUDED, 4);
            public static readonly LocationState INACTIVE = new LocationState("INACTIVE", InnerEnum.INACTIVE, 5);
            public static readonly LocationState REFILLING = new LocationState("REFILLING", InnerEnum.REFILLING, 254);
            public static readonly LocationState UNKNOWN = new LocationState("UNKNOWN", InnerEnum.UNKNOWN, 255);

            private static readonly IList<LocationState> valueList = new List<LocationState>();

            static LocationState()
            {
                valueList.Add(EMPTY);
                valueList.Add(READY);
                valueList.Add(SOLD);
                valueList.Add(REPLACED);
                valueList.Add(OCCLUDED);
                valueList.Add(INACTIVE);
                valueList.Add(REFILLING);
                valueList.Add(UNKNOWN);
            }

            public enum InnerEnum
            {
                EMPTY = 0,
                READY = 1,
                SOLD = 2,
                REPLACED= 3,
                OCCLUDED = 4,
                INACTIVE = 5,
                REFILLING = 254,
                UNKNOWN = 255
            }

            public readonly InnerEnum innerEnumValue;
            private readonly string nameValue;
            private readonly int ordinalValue;
            private static int nextOrdinal = 0;

            internal readonly int _value;
            internal LocationState(string name, InnerEnum innerEnum, int value)
            {
                _value = value;

                nameValue = name;
                ordinalValue = nextOrdinal++;
                innerEnumValue = innerEnum;
            }

            public static LocationState[] GetAllLocationStates()
            {
                return new LocationState[] { EMPTY, READY, SOLD, REPLACED, OCCLUDED, INACTIVE, REFILLING, UNKNOWN };
            }

            public static LocationState fromInt(int value)
            {
                LocationState state = null;

                LocationState[] allStates = GetAllLocationStates();
                for (int i = 0; i < allStates.Length; i++)
                {
                    if (allStates[i].Value == value)
                    {
                        state = allStates[i];
                    }
                }

                return state;
            }

            public int Value
            {
                get
                {
                    return _value;
                }
            }

            public static IList<LocationState> values()
            {
                return valueList;
            }

            public int ordinal()
            {
                return ordinalValue;
            }

            public override string ToString()
            {
                return nameValue;
            }

            public static LocationState valueOf(string name)
            {
                foreach (LocationState enumInstance in LocationState.valueList)
                {
                    if (enumInstance.nameValue == name)
                    {
                        return enumInstance;
                    }
                }
                throw new System.ArgumentException(name);
            }
        }

        public sealed class ReportedState
        {
            public static readonly ReportedState PRESENT = new ReportedState("PRESENT", InnerEnum.PRESENT, 3);
            public static readonly ReportedState NOT_PRESENT = new ReportedState("NOT_PRESENT", InnerEnum.NOT_PRESENT, 4);
            public static readonly ReportedState REMOVED = new ReportedState("REMOVED", InnerEnum.REMOVED, 2);
            public static readonly ReportedState REFILLED = new ReportedState("REFILLED", InnerEnum.REFILLED, 1);
            public static readonly ReportedState NOT_REFILLED = new ReportedState("NOT_REFILLED", InnerEnum.NOT_REFILLED, 0);
            public static readonly ReportedState NONE = new ReportedState("NONE", InnerEnum.NONE, 255);

            private static readonly IList<ReportedState> valueList = new List<ReportedState>();

            static ReportedState()
            {
                valueList.Add(PRESENT);
                valueList.Add(NOT_PRESENT);
                valueList.Add(REMOVED);
                valueList.Add(REFILLED);
                valueList.Add(NOT_REFILLED);
                valueList.Add(NONE);
            }

            public enum InnerEnum
            {
                PRESENT = 3,
                NOT_PRESENT = 4,
                REMOVED = 2, 
                REFILLED = 1,
                NOT_REFILLED = 0,
                NONE = 255
            }

            public readonly InnerEnum innerEnumValue;
            public readonly string nameValue;
            public readonly int ordinalValue;
            public static int nextOrdinal = 0;

            internal readonly int _value;
            internal ReportedState(string name, InnerEnum innerEnum, int value)
            {
                _value = value;

                nameValue = name;
                ordinalValue = nextOrdinal++;
                innerEnumValue = innerEnum;
            }

            public static ReportedState[] GetAllReportedStates()
            {
                return new ReportedState[] { PRESENT, NOT_PRESENT, REMOVED, REFILLED, NOT_REFILLED, NONE };
            }

            public static ReportedState fromInt(int value)
            {
                ReportedState state = null;

                ReportedState[] allStates = GetAllReportedStates();
                for (int i = 0; i < allStates.Length; i++)
                {
                    if (allStates[i].Value == value)
                    {
                        state = allStates[i];
                    }
                }

                return state;
            }

            public int Value
            {
                get
                {
                    return _value;
                }
            }

            public override string ToString()
            {
                string state = "";
                if (_value == PRESENT._value)
                {
                    state = "Present";
                }
                else if (_value == NOT_PRESENT._value)
                {
                    state = "Not Present";
                }
                else if (_value == REMOVED._value)
                {
                    state = "Removed";
                }
                else if (_value == NOT_REFILLED._value)
                {
                    state = "Not refilled";
                }
                else if (_value == NONE._value)
                {
                    state = "None";
                }

                return state;
            }


            public static IList<ReportedState> values()
            {
                return valueList;
            }

            public int ordinal()
            {
                return ordinalValue;
            }

            public static ReportedState valueOf(string name)
            {
                foreach (ReportedState enumInstance in ReportedState.valueList)
                {
                    if (enumInstance.nameValue == name)
                    {
                        return enumInstance;
                    }
                }
                throw new System.ArgumentException(name);
            }
        }

        public Size _size;
        public Point _location;
        public int _shelfIndex;
        public int _productId;
        public Product _product;
        public LocationState _locationState;
        public ReportedState _reportedState;
        public bool _filled;
        public bool _sensorLess;

        public ReportedState _originalReportedState;
        public Expiration _expiration;
        public int _expirationIndex;
        public string Prd_ExpryDt { get; set; }
        public string Prd_ExprtnPrd { get; set; }
        public long RmBrInvLocId { get; set; }

        public int _menuLocationId;

        public virtual Size get_size()
        {
            return _size;
        }
        public virtual void set_size(Size _size)
        {
            this._size = _size;
        }
        public virtual Point get_location()
        {
            return _location;
        }
        public virtual void set_location(Point _location)
        {
            this._location = _location;
        }
        public virtual int get_productId()
        {
            return _productId;
        }
        public virtual void set_productId(int _productId)
        {
            this._productId = _productId;
        }
        public virtual Product get_product()
        {
            return _product;
        }
        public virtual void set_product(Product _product)
        {
            this._product = _product;
        }
        public virtual LocationState get_locationState()
        {
            return _locationState;
        }
        public virtual void set_locationState(LocationState _locationState)
        {
            this._locationState = _locationState;
        }
        public virtual ReportedState get_reportedState()
        {
            return _reportedState;
        }
        public virtual void set_reportedState(ReportedState _reportedState)
        {
            this._reportedState = _reportedState;
        }
        public virtual int get_shelfIndex()
        {
            return _shelfIndex;
        }
        public virtual void set_shelfIndex(int _shelfIndex)
        {
            this._shelfIndex = _shelfIndex;
        }
        public virtual bool is_filled()
        {
            return _filled;
        }
        public virtual void set_filled(bool _filled)
        {
            this._filled = _filled;
        }
        public virtual bool is_sensorLess()
        {
            return _sensorLess;
        }
        public virtual void set_sensorLess(bool _sensorLess)
        {
            this._sensorLess = _sensorLess;
        }

        public virtual bool IsPresent()
        {
            return _locationState == LocationState.OCCLUDED || _locationState == LocationState.READY || _locationState == LocationState.REPLACED;
        }

        public virtual void setOriginalState(ReportedState value)
        {
            _originalReportedState = value;

        }
        public virtual ReportedState getOriginalState()
        {
            return _originalReportedState;
        }


        public virtual Expiration Expiration
        {
            set
            {
                _expiration = value;
            }
            get
            {
                return _expiration;
            }
        }


        public virtual int ExpirationIndex
        {
            set
            {
                _expirationIndex = value;
            }
            get
            {
                return _expirationIndex;
            }
        }


        public virtual int get_menuLocationId()
        {
            return _menuLocationId;
        }

        public virtual void set_menuLocationId(int locationId)
        {
            _menuLocationId = locationId;
        }

    }

}