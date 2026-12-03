namespace DemoMVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            //Get a helper object which will help set the application
            //flow etc
            var builder = WebApplication.CreateBuilder(args);

            ////Below line is telling to helper object
            ////that we need:
            ////DefaultControllerFactory,  RazorViewEngine
            builder.Services.AddControllersWithViews();

            //Below line creates DefaultController Object,
            //RazorViewEngine based on services conveyed on earlier
            //lines and returns us app object 
            //compare this with app object in NODE JS
            var app = builder.Build();

            app.UseStaticFiles();

            app.UseRouting(); //Define RouteCollection 


            //Now add route patterns into the collection:

            //app.MapControllerRoute(
            //    name: "MyPattern",
            //    pattern: "{controller=Home}/{action=Show}/{id?}/{name?}/{address?}");

            //add route patterns into the collection
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Show}/{id?}");

            app.Run();

            //Now, we have in memory 
            //DefaultControllerFactory - creates a controller object
            //RazorViewEngine - Finds the view file and renders it into HTML
            //RoutesCollection - has patterns for route added
            //eg - to identify which is controller and which is method
            
            //Imagine a built in middleware written like below
            //app.Use((request, response, next) =>
            //{
                //This code gets called when actual request is received.
                //request.url is captured and split by '/'
                //Example URL has: "Home/Index"
                //After Split : ["Home" , "Index"]
                //URL also compared with Route Collection - Patterns
                //Ex. It matches with default pattern!
                
                //THis means :
                //First part is Controller
                //Second part is Action Method
                //["Home" , "Index"] - Home is a Controller
                //Index is a method
                
                //Now, defaultController factory is called to create
                //HomeController object

                //defaultControllerFactory uses reflection to create the
                //object - remember example of reflection - Maths Class
                //using reflection only the method is also called 
                //i.e Index is called.


                //Index returns View("MyView)
                //Now a call is given to RazorViewEngine to find the view
                //file

                //RazorView Engine Processes the file and add HTML
                //response into response object 
                //response.send() finally sends the response to browser!


            //    next();
            //});

        }
    }
}
