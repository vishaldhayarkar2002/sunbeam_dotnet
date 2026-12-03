namespace _00DemoOOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ReportFactory reportFactory = new ReportFactory();

            Console.WriteLine("1: PDF, 2: DOCX, 3 : TXT , 4: JSON");
            int choice = Convert.ToInt32(Console.ReadLine());

            Report report = reportFactory.GetReport(choice);
            report.GenerateReport();
            Console.ReadLine();
        }
    }

    public abstract class Report
    {
        protected abstract void Create();
        protected abstract void Parse();
        protected abstract void Validate();
        protected abstract void Save();

        public virtual void GenerateReport()
        {
            Create();
            Parse();
            Validate();
            Save();
        }
    }

    public class PDF : Report
    {
        protected override void Create()
        {
            Console.WriteLine("PDF Report Created");
        }
        protected override void Parse()
        {
            Console.WriteLine("PDF Data Parsed");
        }
        protected override void Validate()
        {
            Console.WriteLine("PDF Data Validated");
        }
        protected override void Save()
        {
            Console.WriteLine("PDF Report Saved");
        }
       
    }

    public class DOCX : Report
    {
        protected override void Create()
        {
            Console.WriteLine("DOCX Report Created");
        }
        protected override void Parse()
        {
            Console.WriteLine("DOCX Data Parsed");
        }
        protected override void Validate()
        {
            Console.WriteLine("DOCX Data Validated");
        }
        protected override void Save()
        {
            Console.WriteLine("DOCX Report Saved");
        }
       
    }


    public abstract class SpecialReport : Report
    {
        protected abstract void ReValidate();

        public override void GenerateReport()
        {
            Create();
            Parse();
            Validate();
            ReValidate();
            Save();
        }
    }

    public class TXT : SpecialReport
    {
        protected override void Create()
        {
            Console.WriteLine("TXT Report Created");
        }
        protected override void Parse()
        {
            Console.WriteLine("TXT Data Parsed");
        }
        protected override void Validate()
        {
            Console.WriteLine("TXT Data Validated");
        }
        protected override void Save()
        {
            Console.WriteLine("TXT Report Saved");
        }
        protected override void ReValidate()
        {
            Console.WriteLine("TXT Report ReValidated");
        }

      

    }

    public class JSON : SpecialReport
    {
        protected override void Create()
        {
            Console.WriteLine("JSON Report Created");
        }
        protected override void Parse()
        {
            Console.WriteLine("JSON Data Parsed");
        }
        protected override void Validate()
        {
            Console.WriteLine("JSON Data Validated");
        }
        protected override void Save()
        {
            Console.WriteLine("JSON Report Saved");
        }
        protected override void ReValidate()
        {
            Console.WriteLine("JSON Report ReValidated");
        }

     

    }
    public class ReportFactory
    {
        public Report GetReport(int choice)
        {
            if (choice == 1)
            {
                return new PDF();
            }
            else if (choice == 2)
            {
                return new DOCX();
            }
            else if(choice == 3)
            {
                return new TXT();
            }
            else
            {
                return new JSON();
            }
        }
    }
}
