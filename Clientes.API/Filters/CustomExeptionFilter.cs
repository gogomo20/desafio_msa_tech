using System.Globalization;
using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Clientes.Aplication.Responses;

namespace Clientes.Filters;

public class CustomExeptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        switch (context.Exception)
        {
            case ValidationException validationException:
                var errors = validationException.Errors.Select(error => $"{error.ErrorMessage}").ToList();
                var result = new ObjectResult(new GenericResponseNoData()
                {
                    Errors = errors.ToArray()
                })
                {
                    StatusCode = StatusCodes.Status400BadRequest
                };
                context.Result = result;
                context.ExceptionHandled = true;
                break;
            case KeyNotFoundException keyNotFoundException:
                var notFoundResult = new ObjectResult(new GenericResponseNoData()
                {
                    Message = "Register not Found",
                    Errors = new[] { keyNotFoundException.Message }
                })
                {
                    StatusCode = StatusCodes.Status404NotFound
                };
                context.Result = notFoundResult;
                context.ExceptionHandled = true;
                break;
            case ArgumentException argumentException:
                var argumentResult = new ObjectResult(new GenericResponseNoData()
                {
                    Message = "Os valores informados não são validos",
                    Errors = new[] { argumentException.Message }
                })
                {
                    StatusCode = 400
                };
                context.Result = argumentResult;
                context.ExceptionHandled = true;
                break;
            default:
                var errorResult = new ObjectResult(new GenericResponseNoData()
                {
                    Errors = new[] { context.Exception.Message }
                })
                {
                    StatusCode = 500
                };
                context.Result = errorResult;
                context.ExceptionHandled = true;
                break;
                
                
        }
    }
}