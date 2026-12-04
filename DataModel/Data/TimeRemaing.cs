using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class TimeRemaing
    {
        private DateTime _dtStartDateTime = DateTime.UtcNow;
        private DateTime _dtEndDateTime = DateTime.UtcNow;
        private TimeSpan _tsRemainingTime = TimeSpan.MinValue;

        protected TimeRemaing() { }

        public TimeRemaing(DateTime dtStarteDateTime, DateTime dtEndDateTime) 
        {
            _dtStartDateTime = dtStarteDateTime;
            _dtEndDateTime = dtEndDateTime;
            TimeSpan _tsRemainingTime = _dtEndDateTime - _dtStartDateTime;
        }

        public int Days
        {
            get 
            {
                return _tsRemainingTime.Days;
            }
        }

        public int Hours
        {
            get
            {
                return _tsRemainingTime.Hours;
            }
        }

        public int Minutes
        {
            get
            {
                return _tsRemainingTime.Minutes;
            }
        }

        public int Seconds
        {
            get
            {
                return _tsRemainingTime.Seconds;
            }
        }
    }
}
