namespace DemoMVCCRUD.Loggers
{
    public class Logger
    {
        private static Logger logger = new Logger();
        private Logger()
        {
        }

        public static Logger CurrentLogger
        {
            get { return logger; }
        }

        public void Log(string message)
        {
            //File Log related code
            FileStream stream = null;


            string path = "D:\\SunbeamPGCPAC\\PGCPAC\\log.txt";


            if(File.Exists(path))
            {
                stream = new FileStream(path, FileMode.Append, FileAccess.Write);
            }
            else
            {
                stream = new FileStream(path, FileMode.Create, FileAccess.Write);
            }

            StreamWriter writer = new StreamWriter(stream);
            string formattedMessage = DateTime.Now.ToString() + " : " + message;
            writer.WriteLine(formattedMessage);

            writer.Close();
            stream.Close();
            writer= null;
            stream = null;
            
        }
    }
}
