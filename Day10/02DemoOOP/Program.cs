namespace _02DemoOOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ILogger logger = LogFactory.GetLogger("EMail");
            Database db = new Database(logger);
            db.Insert();
        }
    }

    //IOC : Inversion of Control
    public class LogFactory
    {

        public static ILogger GetLogger(string loggerType)
        {
            if (loggerType == "TextFile")
            {
                return new TextFileLogger();
            }
            else if (loggerType == "EMail")
            {
                return new EMailLogger();
            }
            else if (loggerType == "WhatsApp")
            {
                return new WhatsAppLogger();
            }
            else
            {
                return null;
            }
        }
    }

    public class Database
    {
        private ILogger _logger = null;
              
        public Database(ILogger logger)
        {
          if(logger==null)
            {
                _logger = new TextFileLogger();
            }
          else
            {
                _logger = logger;
            }
        }
       
        public void Insert()
        {
            Console.WriteLine("DB Insert Done..");
           
            _logger.Log("Insert is done");
        }

        public void Update()
        {
            Console.WriteLine("DB Update Done..");
           
            _logger.Log("Update is done");
        }

      
    }
    public interface ILogger
    {
        void Log(string message);
    }

    public class TextFileLogger: ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine(message);
            Console.WriteLine("Log code for logging into TXT File");
        }
    }

    public class EMailLogger: ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine(message);
            Console.WriteLine("Log code for logging into EMail ");
        }
    }

    public class WhatsAppLogger: ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine(message);
            Console.WriteLine("Log code for logging into WhatsApp ");
        }
    }
}
