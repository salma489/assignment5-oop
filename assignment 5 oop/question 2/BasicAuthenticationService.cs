using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_5_oop.question_2
{
    internal class BasicAuthenticationService : IAuthenticationService
    {

        private string storedname = "ahmed";
        private string storedpassword = "password";
        private string storedRole = "Admin";
        public bool AuthenticateUser(string username ,string password)
        {
           if(username == storedname && password ==storedpassword)
                return true;
           else
                return false;
        }

        public bool AuthorizeUser(string username , string role)
        {
            if (username == storedname && role == storedRole)
                return true;
            else
                return false;
        }
    }
}
