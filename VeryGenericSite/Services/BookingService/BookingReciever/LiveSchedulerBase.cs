//using Microsoft.CodeAnalysis.CSharp.Syntax;
//
//using System.Collections;
//
//namespace VeryGenericSite.Services.BookingService.BookingReciever
//{
//    public abstract class LiveSchedulerBase<T> : ISchedulerBase<T>
//    {
//        //  this need to be extracted out too config file
//        //  Makes it possible to scale up the algorithms depeding on the hardware capabilities available.
//        //  Just need to find a way to actually DI this as all of it is protected and a interface will not do the job.
//
//        protected bool _allowDoubleBookings;
//        protected bool _allowFullTargetBookings;
//        protected int _expand;
//        protected int _taken = 0;
//        protected int _initiallSize;
//        protected T[] _target { get; set; }
//        protected IComparer<T> _comparer { get; set; }
//
//        public bool AllowDouble => _allowDoubleBookings;
//
//        public bool AllowFull => _allowFullTargetBookings;
//
//        public int Taken => _taken;
//
//        public int InitSize => _initiallSize;
//
//        public int IncreaseSize => _expand;
//
//        public T[] Target => _target;
//
//        public IComparer<T> Compare => _comparer;
//
//        public virtual void Resize()
//        {
//            var pHold = new T[_target.Length + _expand];
//            Array.Copy(_target, pHold, _target.Length);
//            _target = pHold;
//            Array.Sort(pHold, _comparer);
//        }
//
//        public LiveSchedulerBase(
//            bool allowDoubleBookings,
//            bool allowFullTargetBookings,
//            int expand,
//            IComparer<T> comparer)
//        {
//            _allowDoubleBookings = allowDoubleBookings;
//            _allowFullTargetBookings = allowFullTargetBookings;
//            _expand = expand;
//            _target = new T[_initiallSize];
//            _comparer = comparer;
//        }
//    }
//}