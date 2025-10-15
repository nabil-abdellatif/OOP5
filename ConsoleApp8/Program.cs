using System;

namespace Assignment5_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 - IShape, ICircle, IRectangle

            ICircle circle = new Circle(5);
            IRectangle rectangle = new Rectangle(4, 6);

            circle.DisplayShapeInfo();
            rectangle.DisplayShapeInfo();

            Console.WriteLine();

            #endregion

            #region Q2 - IAuthenticationService

            IAuthenticationService authService = new BasicAuthenticationService();

            bool isAuthenticated = authService.AuthenticateUser("admin", "1234");
            bool isAuthorized = authService.AuthorizeUser("admin", "Admin");

            Console.WriteLine($"Authenticated: {isAuthenticated}");
            Console.WriteLine($"Authorized: {isAuthorized}");

            Console.WriteLine();

            #endregion

            #region Q3 - INotificationService

            INotificationService emailService = new EmailNotificationService();
            INotificationService smsService = new SmsNotificationService();
            INotificationService pushService = new PushNotificationService();

            emailService.SendNotification("nabilshabara@gmail.com", "Welcome via Email!");
            smsService.SendNotification("+201018365382", "Welcome via SMS!");
            pushService.SendNotification("User123", "Welcome via Push Notification!");

            #endregion
        }
    }

    #region Q1 Classes

    interface IShape
    {
        double Area { get; }
        void DisplayShapeInfo();
    }

    interface ICircle : IShape { }

    interface IRectangle : IShape { }

    class Circle : ICircle
    {
        public double Radius { get; }

        public double Area => Math.PI * Radius * Radius;

        public Circle(double radius)
        {
            Radius = radius;
        }

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Circle -> Radius: {Radius}, Area: {Area:F2}");
        }
    }

    class Rectangle : IRectangle
    {
        public double Width { get; }
        public double Height { get; }

        public double Area => Width * Height;

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Rectangle -> Width: {Width}, Height: {Height}, Area: {Area}");
        }
    }

    #endregion

    #region Q2 Classes

    interface IAuthenticationService
    {
        bool AuthenticateUser(string username, string password);
        bool AuthorizeUser(string username, string role);
    }

    class BasicAuthenticationService : IAuthenticationService
    {
        private string storedUsername = "admin";
        private string storedPassword = "1234";
        private string storedRole = "Admin";

        public bool AuthenticateUser(string username, string password)
        {
            return username == storedUsername && password == storedPassword;
        }

        public bool AuthorizeUser(string username, string role)
        {
            return username == storedUsername && role == storedRole;
        }
    }

    #endregion

    #region Q3 Classes

    interface INotificationService
    {
        void SendNotification(string recipient, string message);
    }

    class EmailNotificationService : INotificationService
    {
        public void SendNotification(string recipient, string message)
        {
            Console.WriteLine($"Email sent to {recipient}: {message}");
        }
    }

    class SmsNotificationService : INotificationService
    {
        public void SendNotification(string recipient, string message)
        {
            Console.WriteLine($"SMS sent to {recipient}: {message}");
        }
    }

    class PushNotificationService : INotificationService
    {
        public void SendNotification(string recipient, string message)
        {
            Console.WriteLine($"Push Notification sent to {recipient}: {message}");
        }
    }

    #endregion
}