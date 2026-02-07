using System;

namespace App.Models.DI
{
    [AttributeUsage(AttributeTargets.Field , Inherited = true, AllowMultiple = false)]
    public class InjectAttribute : Attribute
    {
        
    }
}