using System;
using System.Collections.Generic;
using System.Text;

namespace HealthSupreme.Models
{
    public class CalendarModel : PropertyChangedModel
    {
        public DateTime Date { get; set; }
        private bool _isCurrentDate;

        public bool IsCurrentDate
        {
            get => _isCurrentDate;
            set => SetField(ref _isCurrentDate, value);
        }

        public CalendarModel()
        {
        }
    }
}