using Book_Management_API.model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Book_Management_API.filter
{
    public class Publishedyearattribute : ActionFilterAttribute
    {

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            foreach(var arg in context.ActionArguments.Values)
            {

                if (arg is Book book) 
                {
                    int currentyear = DateTime.Now.Year;


                    if(book.PublishedYear.HasValue && book.PublishedYear.Value> currentyear)
                    {
                        context.Result = new BadRequestObjectResult($"published must less than {currentyear}");
                    }
                }


            }



        }
    }
}
