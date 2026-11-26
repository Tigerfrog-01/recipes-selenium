using System;
using System.Collections.Generic;
using System.Text;

namespace Recipes_Testing
{
    public class OrderAttribute : Attribute
    {
        public int Value { get; }
        public  OrderAttribute(int value)
        {
            Value = value;
        }
    }
}
