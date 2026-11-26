using System;
using System.Collections.Generic;
using System.Text;
using Xunit.Abstractions;
using Xunit.Sdk;

namespace Recipes_Testing
{  //Xunit järjesti mis implementeerib ITestCaseOrderer liidese ja sealt "OrderTestCases" meetodi, ning testid nende käivitamise hetkel järjestakse vastavalt "Order" omadusele.
    public class PriorityOrder : ITestCaseOrderer
    { //meetod võtab sisse kõik testid
      
        public IEnumerable<TTestCase> OrderTestCases<TTestCase>(IEnumerable<TTestCase> testCases) where TTestCase : ITestCase
        {
           //ja tagastab nad järjestuna arendaja defineeritud järjesti järgi
            return testCases.OrderBy(test =>
            {
                //leitakse omadus
                var method = test.TestMethod.Method.GetCustomAttributes(typeof(OrderAttribute)).FirstOrDefault();
                //kui ei leita
                if (method == null)
                {
                    //antakse testile suurim võimalik täisarv
                    return int.MaxValue;
                }
                else
                {
                    //vastasel juhul tagastakse omaduse order väärtus
                    return method.GetNamedArgument<int>(nameof(OrderAttribute.Value));
                }
            }
            ).ToList(); //tekitatakse loend sorteeritud testidest
        }
    }
}
