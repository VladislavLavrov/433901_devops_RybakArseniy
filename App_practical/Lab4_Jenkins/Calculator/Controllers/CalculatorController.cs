using System.Globalization;
using Calculator.Models;
using Microsoft.AspNetCore.Mvc;

namespace Calculator.Controllers;

public class CalculatorController : Controller
{
    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(double num1, double num2, Operation operation)
    {
        ViewBag.Num1 = num1;
        ViewBag.Num2 = num2;
        ViewBag.Operation = operation.ToString();

        if (!Enum.IsDefined(typeof(Operation), operation))
        {
            ViewBag.Error = "Выберите арифметическую операцию.";
            return View();
        }

        if (operation == Operation.Divide && num2 == 0)
        {
            ViewBag.Error = "Деление на ноль невозможно.";
            return View();
        }

        var result = CalculatorLibrary.CalculateOperation(num1, num2, operation);
        ViewBag.Result = result.ToString("G", CultureInfo.CurrentCulture);
        return View();
    }

    public IActionResult Error() => View();
}
