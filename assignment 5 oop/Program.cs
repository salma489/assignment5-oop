using assignment_5_oop.question_1;
using assignment_5_oop.question_2;
using assignment_5_oop.question3;

namespace assignment_5_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region q1
            ICircle c1 = new Circle();
            c1.r = 5;
            //c1.DisplayShapeInfo();
            IRecangle r1 = new Recangle();
            r1.width = 5;
            r1.height = 4;
            //r1.DisplayShapeInfo(); 
            #endregion
            #region q2
            //IAuthenticationService user = new BasicAuthenticationService();
            //bool isAuthenticated = user.AuthenticateUser("ahmed", "password");
            //bool isAuthorized = user.AuthorizeUser("ahmed", "role");

            //if (isAuthenticated)
            //{
            //    Console.WriteLine("User is authenticated");
            //}
            //else
            //{
            //    Console.WriteLine("Authentication failed");
            //}

            //if (isAuthorized)
            //{
            //    Console.WriteLine("User is authorized");
            //}
            //else
            //{
            //    Console.WriteLine("Authorization failed");
            //}
            #endregion
            #region q3
            //INotificationService emailService = new EmailNotificationService();
            //INotificationService smsService = new SmsNotificationService();
            //INotificationService pushService = new PushNotificationService();
            //emailService.SendNotification("salma@example.com", "hello!");
            //smsService.SendNotification("+20123456789", "Your OTP is 1234");
            //pushService.SendNotification("User123", "You have a new friend request");
            #endregion
        }
    }
}
