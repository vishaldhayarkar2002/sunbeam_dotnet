using System.ComponentModel.DataAnnotations;

namespace DemoMVCCRUD.Validations
{
    public class SBValidation : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value!=null)
            {
                if (value.ToString() != "1234")
                { 
                    return true; 
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
    }
}
