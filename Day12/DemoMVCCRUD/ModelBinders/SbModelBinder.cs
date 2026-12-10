using Microsoft.AspNetCore.Mvc.ModelBinding;
using DemoMVCCRUD.Models;

namespace DemoMVCCRUD.ModelBinders
{
    public class SBModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            List<Employee> employees = new List<Employee>();

            Employee employee1 = new Employee();
            employee1.No = Convert.ToInt32(bindingContext.ValueProvider.GetValue("No1").ToString());
            employee1.Name = bindingContext.ValueProvider.GetValue("Name1").ToString();
            employee1.Address = bindingContext.ValueProvider.GetValue("Address1").ToString();

            Employee employee2 = new Employee();
            employee2.No = Convert.ToInt32(bindingContext.ValueProvider.GetValue("No2").ToString());
            employee2.Name = bindingContext.ValueProvider.GetValue("Name2").ToString();
            employee2.Address = bindingContext.ValueProvider.GetValue("Address2").ToString();

            employees.Add(employee1);
            employees.Add(employee2);

            bindingContext.Result = ModelBindingResult.Success(employees);

            return Task.CompletedTask;
        }
    }
}
