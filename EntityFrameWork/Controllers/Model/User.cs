using System.ComponentModel.DataAnnotations;

namespace EntityFrameWork.Controllers.Model
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
