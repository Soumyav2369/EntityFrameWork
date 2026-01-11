using EntityFrameWork.Controllers.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace EntityFrameWork.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UserContext userContext;
        private int id;

        public UsersController(UserContext userContext)
        {
            this.userContext = userContext;
        }
        [HttpGet]
        [Route("GetUsers")]
        public List<User> GetUsers()
        {
            return userContext.Users.ToList();
        }
        [HttpGet]
        [Route("getuser")]
        public User GetUser(int id)
        {
            return userContext.Users.Where(x => x.Id == id).FirstOrDefault();
        }


        [HttpPost]
        [Route("AddUser")]
        public string AddUser(User user)
        {
            string response = string.Empty;
            userContext.Users.Add(user);
            userContext.SaveChanges();
            return "User Added Successfully";
        }
        [HttpPut]
        [Route("UpdateUser")]
        public string Updateuser(User user)
        {
            userContext.Entry(user).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            userContext.SaveChanges();
            return "User Updated Successfully";
        }
        [HttpDelete]
        [Route("DeleteUser")]
        public string DeleteUser(int id)
        {
            User user = userContext.Users.Where(x => x.Id == id).FirstOrDefault();

            if (user != null)
            {
                userContext.Users.Remove(user);
                userContext.SaveChanges();
                return "user deleted";
            }
            else
                return "return no user found";
        }
    }
}
