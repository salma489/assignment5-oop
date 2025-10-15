using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_5_oop.question_2
{
    internal interface IAuthenticationService
    {
        public bool AuthenticateUser(string username ,string password);
        public bool AuthorizeUser(string username ,string role);
    }
}
