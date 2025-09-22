namespace react_taskapp.Server.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty; 
        public DateTime DueDate { get; set; }   
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }
    }
}
