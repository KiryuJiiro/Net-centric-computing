// Models/StudentViewModel.cs
using System.Collections.Generic;

namespace MvcDemo.Models
{
    public class StudentViewModel
    {
        public Student Student { get; set; }
        public List<string> AvailableCourses { get; set; }
    }
}
